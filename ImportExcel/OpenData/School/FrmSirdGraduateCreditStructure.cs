using ImportExcel.Interface;
using ImportExcel.OpenDataInputModel;
using IP_Web.DataAccess.IP;
using NPOI.SS.UserModel;
using NPOI.XSSF.UserModel;
using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using ImportExcel.Specifications; // added

namespace ImportExcel.OpenData
{
    public partial class FrmSirdGraduateCreditStructure : BaseForm, InputDataAction<CreateGraduateCreditStructureCommand>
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

        public FrmSirdGraduateCreditStructure()
        {
            InitializeComponent();
        }

        public FrmSirdGraduateCreditStructure(string strGet)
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
            List<CreateGraduateCreditStructureCommand> requirementList = new List<CreateGraduateCreditStructureCommand>();
            string[] areaId= IPEntities.GetsysKey("SEQ_RPT", ISheet.LastRowNum);
            int rowIndex = 1;
            var noCenterSpec = new NoCenterSpecification(); // added
            while (rows.MoveNext())
            {
                IRow row = (IRow)rows.Current;
                if (row.RowNum.Equals(0))
                    continue;
                if (row.Cells.All(d => d.CellType == CellType.Blank)) break;

                #region Cell填值

                CreateGraduateCreditStructureCommand objRequirement = new CreateGraduateCreditStructureCommand();
                foreach (ICell cell in row.Cells)
                {
                    if (cell.CellType.Equals(CellType.Blank) && cell.ColumnIndex > row.Cells.Count)
                        break;
                    string cellValue = dataFormatter.FormatCellValue(cell).Trim();
                    string HeaderValue = iheaderRow.GetCell(cell.ColumnIndex).ToString().Trim();
                    if (HeaderValue == "學年度")
                    {
                        objRequirement.YEAR = cellValue.ToString();
                    }
                    if (HeaderValue.Trim() == "學校代碼")
                    {
                        objRequirement.UNIVERSITY_ID = cellValue.ToString().PadLeft(4, '0');
                        objRequirement.UNIVERSITY_KEY = Public.GetUniversityKey(objRequirement.UNIVERSITY_ID.ToString());
                    }
                    if (HeaderValue == "學校名稱")
                    {
                        objRequirement.UniversityName = cellValue.ToString();
                    }
                    ///學院	學系代碼(舊制統計處)	學系代碼(新制統計處代碼)
                    ///學系名稱	學制名稱	專業必修學分數	專業選修學分數

                    if (HeaderValue.Trim() == "學院名稱")
                    {
                        objRequirement.COLLAGE_NAME = cellValue.ToString();
                    }
                    if (HeaderValue.Trim() == "學系代碼(舊制統計處)")
                    {
                        objRequirement.DEPARTMENT_ID = cellValue.ToString();
                    }
                    if (HeaderValue.Trim() == "學系代碼(新制統計處代碼)")
                    {
                        objRequirement.ISCED_ID = cellValue.ToString();
                    }
                    if (HeaderValue.Trim() == "學系名稱")
                    {
                        objRequirement.DEPARTMENT_NAME = cellValue.ToString();
                    }
                    if (HeaderValue.Trim() == "學制名稱")
                    {
                        objRequirement.SYSTEM_ID = Public.GetSchoolSystembyName(cellValue);
                        objRequirement.EduSystemName = cellValue;
                    }
                    if (HeaderValue.Trim() == "學制代碼")
                    {
                        objRequirement.SYSTEM_ID = Public.GetSchoolSystembyID(cellValue); ;
                    }
                    ///畢業專業學分數必修	畢業專業學分數選修
                    ///畢業通識/共同學分數必修	畢業通識/共同學分數選修
                    ///畢業實習學分數校內必修	畢業實習學分數校內選修
                    ///畢業實習學分數校外必修	畢業實習學分數校外選修
                    ///其他畢業學分數	畢業總學分數

                    //專業：Profession
                    //通識 / 共同：Common
                    //校內實習：InPractical
                    //校外實習：OutSidePractical
                    //其他：Other
                    //總學分：Total
                    //必修:Compulsory
                    //選修: Elective
                    //無：N

                    if (HeaderValue.Trim() == "畢業專業學分數必修")
                    {
                        objRequirement.SubjectTypeList.Add(new SubjectType { CLASS = "Profession", SUBJECT_TYPE = "Compulsory", CREDITS = decimal.Parse(cellValue) });
                        continue;
                    }
                    if (HeaderValue.Trim() == "畢業專業學分數選修")
                    {
                        objRequirement.SubjectTypeList.Add(new SubjectType { CLASS = "Profession", SUBJECT_TYPE = "Elective", CREDITS = decimal.Parse(cellValue) });
                        continue;
                    }
                    if (HeaderValue.Trim() == "畢業通識/共同學分數必修")
                    {
                        objRequirement.SubjectTypeList.Add(new SubjectType { CLASS = "Common", SUBJECT_TYPE = "Compulsory", CREDITS = decimal.Parse(cellValue) });
                        continue;
                    }
                    if (HeaderValue.Trim() == "畢業通識/共同學分數選修")
                    {
                        objRequirement.SubjectTypeList.Add(new SubjectType { CLASS = "Common", SUBJECT_TYPE = "Elective", CREDITS = decimal.Parse(cellValue) });
                        continue;
                    }
                    if (HeaderValue.Trim() == "畢業實習學分數校內必修")
                    {
                        objRequirement.SubjectTypeList.Add(new SubjectType { CLASS = "InPractical", SUBJECT_TYPE = "Compulsory", CREDITS = decimal.Parse(cellValue) });
                        continue;
                    }
                    if (HeaderValue.Trim() == "畢業實習學分數校內選修")
                    {
                        objRequirement.SubjectTypeList.Add(new SubjectType { CLASS = "InPractical", SUBJECT_TYPE = "Elective", CREDITS = decimal.Parse(cellValue) });
                        continue;
                    }
                    if (HeaderValue.Trim() == "畢業實習學分數校外必修")
                    {
                        objRequirement.SubjectTypeList.Add(new SubjectType { CLASS = "OutSidePractical", SUBJECT_TYPE = "Compulsory", CREDITS = decimal.Parse(cellValue) });
                        continue;
                    }
                    if (HeaderValue.Trim() == "畢業實習學分數校外選修")
                    {
                        objRequirement.SubjectTypeList.Add(new SubjectType { CLASS = "OutSidePractical", SUBJECT_TYPE = "Elective", CREDITS = decimal.Parse(cellValue) });
                        continue;
                    }
                    if (HeaderValue.Trim() == "其他畢業學分數")
                    {
                        objRequirement.SubjectTypeList.Add(new SubjectType { CLASS = "Other", SUBJECT_TYPE = "N", CREDITS = decimal.Parse(cellValue) });
                        continue;
                    }
                    if (HeaderValue.Trim() == "畢業總學分數")
                    {
                        objRequirement.SubjectTypeList.Add(new SubjectType { CLASS = "Total", SUBJECT_TYPE = "N", CREDITS = decimal.Parse(cellValue) });
                        continue;
                    }
                }

                #endregion Cell填值

                if (string.IsNullOrEmpty(objRequirement.DEPARTMENT_ID))
                    objRequirement.DEPARTMENT_ID = "-";
                if (objRequirement.SubjectTypeList.Where(x => x.CLASS.Equals("Total")).FirstOrDefault().CREDITS.Equals(0))
                {
                    Console.WriteLine($"資料列：{rowIndex},學年度：{objRequirement.YEAR},學校代碼：{objRequirement.UNIVERSITY_ID},學校名稱：{objRequirement.UniversityName},學院名稱：{objRequirement.COLLAGE_NAME}" +
                        $",學系代碼(新制統計處代碼)：{ objRequirement.DEPARTMENT_ID},學系名稱：{objRequirement.DEPARTMENT_NAME},學制代碼：{objRequirement.SYSTEM_ID},錯誤原因：畢業總學分等於0");
                }

                if(requirementList.Any(x=>x.UNIVERSITY_ID==objRequirement.UNIVERSITY_ID && x.COLLAGE_NAME==objRequirement.COLLAGE_NAME && x.ISCED_ID==objRequirement.ISCED_ID && x.DEPARTMENT_NAME==objRequirement.DEPARTMENT_NAME&&x.SYSTEM_ID==objRequirement.SYSTEM_ID))
                    {
                    Console.WriteLine($"資料列：{rowIndex},學年度：{objRequirement.YEAR},學校代碼：{objRequirement.UNIVERSITY_ID},學校名稱：{objRequirement.UniversityName},學院名稱：{objRequirement.COLLAGE_NAME}" +
                        $",學系代碼(新制統計處代碼)：{ objRequirement.DEPARTMENT_ID},學系名稱：{objRequirement.DEPARTMENT_NAME},學制名稱：{objRequirement.EduSystemName},學制代碼：{objRequirement.SYSTEM_ID},資料列重覆");
                }

                // apply specification filter
                if (!noCenterSpec.IsSatisfiedBy(objRequirement))
                {
                    rowIndex++;
                    continue;
                }

                objRequirement.AreaId = areaId[rowIndex-1];
                requirementList.Add(objRequirement);
                rowIndex++;
            }
            Execute(requirementList);
            return true;
        }

        public void Execute(IEnumerable<CreateGraduateCreditStructureCommand> dataList)
        {

            dataList.ToList().ForEach(x => x.DATA_SOURCE = DataSource);
            int dataRowCount = dataList.FirstOrDefault().SubjectTypeList.Count();
            List<string> lstsql = new List<string>();
            string[] key = IPEntities.GetsysKey("SEQ_RPT", dataList.Count() * dataRowCount);
            int i = 0;
            DataTable insertDataTable = Data();
            insertDataTable.TableName = "SIRD_GRADUATE_CREDIT_STRUCTURE";
            foreach (var data in dataList)
            {
                foreach (var item in data.SubjectTypeList)
                {
                    DataRow dr = insertDataTable.NewRow();
                    dr["CREDIT_STRUCTURE_KEY"] = key[i].Replace('[', ' ').Replace(']', ' ').Trim();
                    dr["CREDIT_STRUCTURE_SERIAL_KEY"] = 1;
                    dr["YEAR"] = data.YEAR;
                    dr["AREA_ID"] = data.AreaId;
                    dr["DATA_SOURCE"] = data.DATA_SOURCE;
                    dr["UNIVERSITY_KEY"] = data.UNIVERSITY_KEY;
                    dr["COLLAGE_NAME"] = data.COLLAGE_NAME;
                    dr["DEPARTMENT_ID"] = data.DEPARTMENT_ID;
                    dr["ISCED_ID"] = data.ISCED_ID;
                    dr["DEPARTMENT_NAME"] = data.DEPARTMENT_NAME;
                    dr["SYSTEM_ID"] = data.SYSTEM_ID;
                    dr["CLASS"] = item.CLASS;
                    dr["SUBJECT_TYPE"] = item.SUBJECT_TYPE;
                    dr["CREDITS"] = item.CREDITS;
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
            DataColumn dc = obj.Columns.Add("RPT_SEQ", typeof(int));
            dc.AutoIncrement = true;
            obj.Columns.Add("CREDIT_STRUCTURE_KEY");
            obj.Columns.Add("CREDIT_STRUCTURE_SERIAL_KEY", typeof(int));
            obj.Columns.Add("YEAR");
            obj.Columns.Add("DATA_SOURCE");
            obj.Columns.Add("UNIVERSITY_KEY");
            obj.Columns.Add("COLLAGE_NAME");
            obj.Columns.Add("ISCED_ID");
            obj.Columns.Add("DEPARTMENT_ID");
            obj.Columns.Add("DEPARTMENT_NAME");
            obj.Columns.Add("SYSTEM_ID");
            obj.Columns.Add("CLASS");
            obj.Columns.Add("SUBJECT_TYPE");
            obj.Columns.Add("CREDITS", typeof(decimal));
            obj.Columns.Add("HAVE_DATA");
            obj.Columns.Add("ACTIVE");
            obj.Columns.Add("TRX_DATE");
            obj.Columns.Add("TRX_USER_KEY");
            obj.Columns.Add("TRX_USER_SERIAL_KEY", typeof(int));
            obj.Columns.Add("AREA_ID");
            return obj;
        }
    }
}}