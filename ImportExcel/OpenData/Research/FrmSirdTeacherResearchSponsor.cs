using ImportExcel.Interface;
using ImportExcel.OpenDataInputModel;
using IP_Web.DataAccess.IP;
using NPOI.SS.UserModel;
using NPOI.XSSF.UserModel;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Data;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Windows.Forms;

namespace ImportExcel.OpenData
{
    public partial class FrmSirdTeacherResearchSponsor : BaseForm, InputDataAction<SIRD_TEACHER_RESEARCH_SPONSOR>
    {
        public string strYear = string.Empty;
        public string strSemester = string.Empty;
        public string strStatus = string.Empty;
        public string UniName = string.Empty;
        public string TempUniName = string.Empty;
        private string FileName = string.Empty;
        public string DataSource = string.Empty;
        public string Regular = string.Empty;
        public Dictionary<string, string> DynamicArgList;
        private XSSFWorkbook workbook;
        private ISheet ISheet;

        public FrmSirdTeacherResearchSponsor()
        {
            InitializeComponent();
        }

        public FrmSirdTeacherResearchSponsor(string strGet)
        {
            InitializeComponent();
            this.strAuto = strGet;
        }

        public bool Initial()
        {
            if (FileName.Contains("高教"))
                DataSource = "HEDB";
            if (FileName.Contains("技專"))
                DataSource = "TVEDB";
            if (FileName.Contains("統計處"))
                DataSource = "STAT";
            return true;
        }

        public bool Check()
        {
            throw new NotImplementedException();
        }

        public bool ProcessSummary()
        {
            OpenFileDialog openFileDialog = new OpenFileDialog
            {
                InitialDirectory = "c:\\",
                Filter = "txt files (*.txt)|*.txt|All files (*.*)|*.*",
                FilterIndex = 2,
                RestoreDirectory = true
            };
            if (openFileDialog.ShowDialog() == DialogResult.OK)
            {
                if (!File.Exists(openFileDialog.FileName))
                {
                    return false;
                }
                FileStream fs = File.OpenRead(openFileDialog.FileName);
                FileName = openFileDialog.FileName;
                Initial();
                workbook = new XSSFWorkbook(fs);
                for (int i = 0; i < 1; i++)
                {
                    ISheet = workbook.GetSheetAt(i);
                    if (ISheet == null)
                        continue;
                    try
                    {
                        StudentImport(ISheet);
                    }
                    catch (Exception ex)
                    {
                    }
                }

                workbook = null;
                ISheet = null;
            }
            return true;
        }

        public bool StudentImport(ISheet Sheet)
        {
            DataFormatter dataFormatter = new DataFormatter(CultureInfo.CurrentCulture);
            IRow iheaderRow = ISheet.GetRow(0);
            IEnumerator rows = ISheet.GetRowEnumerator();
            List<SIRD_TEACHER_RESEARCH_SPONSOR> requirementList = new List<SIRD_TEACHER_RESEARCH_SPONSOR>();
            while (rows.MoveNext())
            {
                //DataRow dr = dt.NewRow();
                IRow row = (IRow)rows.Current;
                if (row.RowNum.Equals(0))
                    continue;
                if (row.Cells.All(d => d.CellType == CellType.Blank)) break;

                #region Cell填值

                SIRD_TEACHER_RESEARCH_SPONSOR objRequirement = new SIRD_TEACHER_RESEARCH_SPONSOR();
                foreach (ICell cell in row.Cells)
                {
                    if (cell.CellType.Equals(CellType.Blank) && cell.ColumnIndex > row.Cells.Count)
                        break;
                    string cellValue = dataFormatter.FormatCellValue(cell).Trim();
                    string HeaderValue = iheaderRow.GetCell(cell.ColumnIndex).ToString().Trim();
                    if (HeaderValue == "年度")
                    {
                        objRequirement.YEAR = cellValue.ToString();
                        continue;
                    }
                    if (HeaderValue.Trim() == "學校代碼")
                    {
                        objRequirement.UNIVERSITY_ID = cellValue.ToString().PadLeft(4, '0');
                        objRequirement.UNIVERSITY_KEY = Public.GetUniversityKey(objRequirement.UNIVERSITY_ID.ToString());
                        continue;
                    }
                    ///舊制學系代碼	學系代碼	學系名稱	計畫主持人類別	計畫名稱
                    if (HeaderValue == "舊制統計處代碼")
                    {
                        objRequirement.DEPARTMENT_ID = cellValue.ToString();
                        continue;
                    }
                    if (HeaderValue == "學系代碼")
                    {
                        objRequirement.ISCED_ID = cellValue.ToString();
                        continue;
                    }
                    if (HeaderValue == "學系名稱")
                    {
                        objRequirement.DEPARTMENT_NAME = cellValue.ToString();
                        continue;
                    }
                    if (HeaderValue == "計畫主持人類別")
                    {
                        switch (cellValue.ToString())
                        {
                            case "專任教師":
                                objRequirement.DIRECTOR_TYPE = "A";
                                break;

                            case "其他專任教師":
                                objRequirement.DIRECTOR_TYPE = "B";
                                break;

                            case "行政人員":
                                objRequirement.DIRECTOR_TYPE = "C";
                                break;

                            case "學校":
                                objRequirement.DIRECTOR_TYPE = "D";
                                break;

                            case "研究人員":
                                objRequirement.DIRECTOR_TYPE = "E";
                                break;

                            default:
                                objRequirement.DIRECTOR_TYPE = cellValue.ToString();
                                break;
                        }
                        continue;
                    }
                    if (HeaderValue == "計畫名稱")
                    {
                        objRequirement.PROJECT_NAME = cellValue.ToString();
                        continue;
                    }
                    ///教育部 科技部 經濟部 勞動部 農委會 其他政府部門  企業資助金額(B)其他單位資助金額(C) 學校自籌金額(D)
                    //G1：教育部
                    //G2：科技部
                    //G3：經濟部
                    //G4：勞動部
                    //G5：農委會
                    //G6：其他政府部門
                    //E：企業資助
                    //O：其他單位資助
                    //S：學校自籌

                    if (HeaderValue.Trim() == "教育部")
                    {
                        objRequirement.SponsorList.Add(new Sponsor { SPONSOR = "G1", DOLLAR = int.Parse(cellValue.ToString(), NumberStyles.AllowParentheses | NumberStyles.AllowThousands | NumberStyles.AllowDecimalPoint | NumberStyles.AllowLeadingSign) });
                        continue;
                    }
                    if (HeaderValue.Trim() == "科技部")
                    {
                        objRequirement.SponsorList.Add(new Sponsor { SPONSOR = "G2", DOLLAR = int.Parse(cellValue.ToString(), NumberStyles.AllowParentheses | NumberStyles.AllowThousands | NumberStyles.AllowDecimalPoint | NumberStyles.AllowLeadingSign) });
                        continue;
                    }
                    if (HeaderValue.Trim() == "經濟部")
                    {
                        objRequirement.SponsorList.Add(new Sponsor { SPONSOR = "G3", DOLLAR = int.Parse(cellValue.ToString(), NumberStyles.AllowParentheses | NumberStyles.AllowThousands | NumberStyles.AllowDecimalPoint | NumberStyles.AllowLeadingSign) });
                        continue;
                    }
                    if (HeaderValue.Trim() == "勞動部")
                    {
                        objRequirement.SponsorList.Add(new Sponsor { SPONSOR = "G4", DOLLAR = int.Parse(cellValue.ToString(), NumberStyles.AllowParentheses | NumberStyles.AllowThousands | NumberStyles.AllowDecimalPoint | NumberStyles.AllowLeadingSign) });
                        continue;
                    }
                    if (HeaderValue.Trim() == "農委會")
                    {
                        objRequirement.SponsorList.Add(new Sponsor { SPONSOR = "G5", DOLLAR = int.Parse(cellValue.ToString(), NumberStyles.AllowParentheses | NumberStyles.AllowThousands | NumberStyles.AllowDecimalPoint | NumberStyles.AllowLeadingSign) });
                        continue;
                    }
                    if (HeaderValue.Trim() == "其他政府部門")
                    {
                        objRequirement.SponsorList.Add(new Sponsor { SPONSOR = "G6", DOLLAR = int.Parse(cellValue.ToString(), NumberStyles.AllowParentheses | NumberStyles.AllowThousands | NumberStyles.AllowDecimalPoint | NumberStyles.AllowLeadingSign) });
                        continue;
                    }
                    if (HeaderValue.Trim() == "企業資助金額(B)")
                    {
                        objRequirement.SponsorList.Add(new Sponsor { SPONSOR = "E", DOLLAR = int.Parse(cellValue.ToString(), NumberStyles.AllowParentheses | NumberStyles.AllowThousands | NumberStyles.AllowDecimalPoint | NumberStyles.AllowLeadingSign) });
                        continue;
                    }
                    if (HeaderValue.Trim() == "其他單位資助金額(C)")
                    {
                        objRequirement.SponsorList.Add(new Sponsor { SPONSOR = "O", DOLLAR = int.Parse(cellValue.ToString(), NumberStyles.AllowParentheses | NumberStyles.AllowThousands | NumberStyles.AllowDecimalPoint | NumberStyles.AllowLeadingSign) });
                        continue;
                    }
                    if (HeaderValue.Trim() == "學校自籌金額(D)")
                    {
                        objRequirement.SponsorList.Add(new Sponsor { SPONSOR = "S", DOLLAR = int.Parse(cellValue.ToString(), NumberStyles.AllowParentheses | NumberStyles.AllowThousands | NumberStyles.AllowDecimalPoint | NumberStyles.AllowLeadingSign) });
                        continue;
                    }
                }

                #endregion Cell填值

                if (objRequirement.SponsorList.Any(x => x.DOLLAR < 0))
                {
                    Console.WriteLine($"學校代碼：{objRequirement.UNIVERSITY_ID}；金額負數");
                }
                else
                    requirementList.Add(objRequirement);
            }
            Execute(requirementList);
            return true;
        }

        public void Execute(IEnumerable<SIRD_TEACHER_RESEARCH_SPONSOR> dataList)
        {
            dataList.ToList().ForEach(x => x.DATA_SOURCE = DataSource);
            int dataRowCount = dataList.FirstOrDefault().SponsorList.Count();
            List<string> lstsql = new List<string>();
            string[] key = IPEntities.GetsysKey("SEQ_RPT", dataList.Count() * dataRowCount);
            int i = 0;
            DataTable insertDataTable = Data();
            insertDataTable.TableName = "SIRD_TEACHER_RESEARCH_SPONSOR";
            foreach (var data in dataList)
            {
                foreach (var item in data.SponsorList)
                {
                    DataRow dr = insertDataTable.NewRow();
                    dr["RESEARCH_SPONSOR_KEY"] = key[i].Replace('[', ' ').Replace(']', ' ').Trim();
                    dr["RESEARCH_SPONSOR_SERIAL_KEY"] = 1;
                    dr["YEAR"] = data.YEAR;
                    dr["DATA_SOURCE"] = data.DATA_SOURCE;
                    dr["UNIVERSITY_KEY"] = data.UNIVERSITY_KEY;
                    dr["DEPARTMENT_ID"] = data.DEPARTMENT_ID;
                    dr["ISCED_ID"] = data.ISCED_ID;
                    dr["DEPARTMENT_NAME"] = data.DEPARTMENT_NAME;
                    dr["DIRECTOR_TYPE"] = data.DIRECTOR_TYPE;
                    dr["DIRECTOR"] = data.DIRECTOR;
                    dr["PROJECT_ID"] = data.PROJECT_ID;
                    dr["PROJECT_NAME"] = data.PROJECT_NAME;
                    dr["SPONSOR"] = item.SPONSOR;
                    dr["DOLLAR"] = item.DOLLAR;
                    dr["HAVE_DATA"] = Public.YN.Y.ToString();
                    dr["ACTIVE"] = Public.YN.N.ToString();
                    dr["TRX_DATE"] = IPEntities.GetSysDateTime();
                    dr["TRX_USER_KEY"] = "Robot";
                    dr["TRX_USER_SERIAL_KEY"] = 1;
                    insertDataTable.Rows.Add(dr);
                    i++;
                }
            }
            string Error = string.Empty;
            Agent_Conn.ActiveucClient.ExecuteSqlBulkInsert(insertDataTable);
        }

        public DataTable Data()
        {
            DataTable obj = new DataTable();
            //DataColumn dc = obj.Columns.Add("RPT_SEQ", typeof(int));
            //dc.AutoIncrement = true;
            obj.Columns.Add("RESEARCH_SPONSOR_KEY");
            obj.Columns.Add("RESEARCH_SPONSOR_SERIAL_KEY", typeof(int));
            obj.Columns.Add("YEAR", typeof(int));
            obj.Columns.Add("DATA_SOURCE");
            obj.Columns.Add("UNIVERSITY_KEY");
            obj.Columns.Add("DEPARTMENT_ID");
            obj.Columns.Add("ISCED_ID");
            obj.Columns.Add("DEPARTMENT_NAME");
            obj.Columns.Add("DIRECTOR_TYPE");
            obj.Columns.Add("DIRECTOR");
            obj.Columns.Add("PROJECT_ID");
            obj.Columns.Add("PROJECT_NAME");
            obj.Columns.Add("SPONSOR");
            obj.Columns.Add("DOLLAR", typeof(int));
            obj.Columns.Add("HAVE_DATA");
            obj.Columns.Add("ACTIVE");
            obj.Columns.Add("TRX_DATE");
            obj.Columns.Add("TRX_USER_KEY");
            obj.Columns.Add("TRX_USER_SERIAL_KEY", typeof(int));
            return obj;
        }
    }
}