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

namespace ImportExcel.OpenData
{
    public partial class FrmSirdCompulsoryCourseCredits : BaseForm, InputDataAction<SIRD_COMPULSORY_COURSE_CREDITS>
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

        public FrmSirdCompulsoryCourseCredits()
        {
            InitializeComponent();
        }

        public FrmSirdCompulsoryCourseCredits(string strGet)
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
            List<SIRD_COMPULSORY_COURSE_CREDITS> requirementList = new List<SIRD_COMPULSORY_COURSE_CREDITS>();
            while (rows.MoveNext())
            {
                //DataRow dr = dt.NewRow();
                IRow row = (IRow)rows.Current;
                if (row.RowNum.Equals(0))
                    continue;
                if (row.Cells.All(d => d.CellType == CellType.Blank)) break;

                #region Cell填值

                SIRD_COMPULSORY_COURSE_CREDITS objRequirement = new SIRD_COMPULSORY_COURSE_CREDITS();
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
                    if (HeaderValue == "學期")
                    {
                        switch (cellValue.ToString())
                        {
                            case "上":
                                objRequirement.SEMESTER = "1";
                                break;

                            case "下":
                                objRequirement.SEMESTER = "2";
                                break;

                            default:
                                objRequirement.SEMESTER = cellValue.ToString();
                                break;
                        }
                    }
                    if (HeaderValue.Trim() == "學校代碼")
                    {
                        objRequirement.UNIVERSITY_ID = cellValue.ToString().PadLeft(4, '0');
                        objRequirement.UNIVERSITY_KEY = Public.GetUniversityKey(objRequirement.UNIVERSITY_ID.ToString());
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
                    if (HeaderValue.Trim() == "學系代碼")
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
                    }
                    if (HeaderValue.Trim() == "學制代碼")
                    {
                        objRequirement.SYSTEM_ID = Public.GetSchoolSystembyID(cellValue); ;
                    }

                    if (HeaderValue.Trim() == "專業必修學分數")
                    {
                        objRequirement.COMPULSORY_CREDITS = decimal.Parse(cellValue.ToString());
                    }
                    if (HeaderValue.Trim() == "專業選修學分數")
                    {
                        objRequirement.ELECTIVE_CREDITS = decimal.Parse(cellValue.ToString());
                    }
                }

                #endregion Cell填值

                if (string.IsNullOrEmpty(objRequirement.UNIVERSITY_KEY))
                {
                    Console.WriteLine(string.Format("學校代碼：{0}；學校識別碼：{1}", objRequirement.UNIVERSITY_ID, "空白"));
                    objRequirement.ISCED_ID = "-";
                }

                if (string.IsNullOrEmpty(objRequirement.ISCED_ID))
                {
                    Console.WriteLine(string.Format("學校代碼：{0}；學系代碼：{1}", objRequirement.UNIVERSITY_ID, "空白"));
                    objRequirement.ISCED_ID = "-";
                }

                if (string.IsNullOrEmpty(objRequirement.DEPARTMENT_NAME))
                {
                    Console.WriteLine(string.Format("學校代碼：{0}；學系名稱：{1}", objRequirement.UNIVERSITY_ID, "空白"));
                    objRequirement.DEPARTMENT_NAME = "-";
                }

                requirementList.Add(objRequirement);
            }
            Execute(requirementList);
            return true;
        }

        public void Execute(IEnumerable<SIRD_COMPULSORY_COURSE_CREDITS> dataList)
        {
            var periods = dataList.Select(x => new { Year = x.YEAR, Semester = x.SEMESTER }).Distinct().ToList();
            foreach (var period in periods)
            {
                string Mstkey = Public.GetRptMstKey(period.Year, period.Semester);
                dataList.Where(x => x.YEAR.Equals(period.Year) && x.SEMESTER.Equals(period.Semester)).ToList().ForEach(x => x.RPT_MST_KEY = Mstkey);
            }
            dataList.ToList().ForEach(x => x.DATA_SOURCE = DataSource);
            List<string> lstsql = new List<string>();
            //SysSeq api = new SysSeq();
            //int.Parse(dataList.Select(x => new { Count = x.DetialStudentList.Count() }).SingleOrDefault().ToString());
            string[] key = IPEntities.GetsysKey("SEQ_RPT", dataList.Count());
            int i = 0;
            DataTable insertDataTable = Data();
            insertDataTable.TableName = "SIRD_COMPULSORY_COURSE_CREDITS";
            foreach (var data in dataList)
            {
                DataRow dr = insertDataTable.NewRow();
                dr["COURSE_CREDITS_KEY"] = key[i].Replace('[', ' ').Replace(']', ' ').Trim();
                dr["COURSE_CREDITS_SERIAL_KEY"] = 1;
                dr["RPT_MST_KEY"] = data.RPT_MST_KEY;
                dr["DATA_SOURCE"] = data.DATA_SOURCE;
                dr["UNIVERSITY_KEY"] = data.UNIVERSITY_KEY;
                dr["COLLAGE_NAME"] = data.COLLAGE_NAME;
                dr["DEPARTMENT_ID"] = data.DEPARTMENT_ID;
                dr["ISCED_ID"] = data.ISCED_ID;
                dr["DEPARTMENT_NAME"] = data.DEPARTMENT_NAME;
                dr["SYSTEM_ID"] = data.SYSTEM_ID;
                dr["COMPULSORY_CREDITS"] = data.COMPULSORY_CREDITS;
                dr["ELECTIVE_CREDITS"] = data.ELECTIVE_CREDITS;
                dr["HAVE_DATA"] = Public.YN.Y.ToString();
                dr["ACTIVE"] = Public.YN.N.ToString();
                dr["TRX_DATE"] = IPEntities.GetSysDateTime();
                dr["TRX_USER_KEY"] = "Robot";
                dr["TRX_USER_SERIAL_KEY"] = 1;
                insertDataTable.Rows.Add(dr);
                i++;
            }
            string Error = string.Empty;
            Agent_Conn.ActiveucClient.ExecuteSqlBulkInsert(insertDataTable);
        }

        public DataTable Data()
        {
            DataTable obj = new DataTable();
            DataColumn dc = obj.Columns.Add("RPT_SEQ", typeof(int));
            dc.AutoIncrement = true;
            obj.Columns.Add("COURSE_CREDITS_KEY");
            obj.Columns.Add("COURSE_CREDITS_SERIAL_KEY", typeof(int));
            obj.Columns.Add("RPT_MST_KEY");
            obj.Columns.Add("DATA_SOURCE");
            obj.Columns.Add("UNIVERSITY_KEY");
            obj.Columns.Add("COLLAGE_NAME");
            obj.Columns.Add("ISCED_ID");
            obj.Columns.Add("DEPARTMENT_ID");
            obj.Columns.Add("DEPARTMENT_NAME");
            obj.Columns.Add("SYSTEM_ID");
            obj.Columns.Add("COMPULSORY_CREDITS", typeof(decimal));
            obj.Columns.Add("ELECTIVE_CREDITS", typeof(decimal));
            obj.Columns.Add("HAVE_DATA");
            obj.Columns.Add("ACTIVE");
            obj.Columns.Add("TRX_DATE");
            obj.Columns.Add("TRX_USER_KEY");
            obj.Columns.Add("TRX_USER_SERIAL_KEY", typeof(int));
            return obj;
        }
    }
}