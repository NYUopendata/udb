using ImportExcel.Interface;
using ImportExcel.OpenDataInputModel.Student;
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

namespace ImportExcel.OpenData.Student
{
    public partial class FrmSirdCollegeGrandPeopleStatisticsAndDegreeInfo : BaseForm, InputDataAction<SirdCollegeGrandPeopleStatisticsAndDegreeInfoImportModel>
    {
        public string strYear = string.Empty;
        public string strSemester = string.Empty;
        public string strStatus = string.Empty;
        public string UniName = string.Empty;
        public string TempUniName = string.Empty;
        public string DataSource = string.Empty;
        public string StudentStatus = string.Empty;
        public string FileName = string.Empty;
        public Dictionary<string, string> DynamicArgList;
        private XSSFWorkbook workbook;
        private ISheet ISheet;

        public FrmSirdCollegeGrandPeopleStatisticsAndDegreeInfo()
        {
            InitializeComponent();
        }

        public FrmSirdCollegeGrandPeopleStatisticsAndDegreeInfo(string strGet)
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

        public DataTable Data()
        {
            DataTable obj = new DataTable();
            DataColumn dc = obj.Columns.Add("RPT_SEQ", typeof(int));
            dc.AutoIncrement = true;
            obj.Columns.Add("ACADEMIC_YEAR", typeof(decimal));
            obj.Columns.Add("UNIVERSITY_KEY");
            obj.Columns.Add("COLLEGE_NAME");
            obj.Columns.Add("ISCED_ID");
            obj.Columns.Add("DEPARTMENT_NAME");
            obj.Columns.Add("EDU_SYSTEM_ID");
            obj.Columns.Add("DEPARTMENT_GROUP");
            obj.Columns.Add("DEGREE_CHINESE_NAME");
            obj.Columns.Add("DEGREE_ENGLISH_NAME");
            obj.Columns.Add("DEGREE_ENGLISH_SHORT_NAME");
            obj.Columns.Add("GRADUATION_MALE_COUNT", typeof(decimal));
            obj.Columns.Add("GRADUATION_FEMALE_COUNT", typeof(decimal));
            obj.Columns.Add("HAVE_DATA");
            obj.Columns.Add("ACTIVE");
            obj.Columns.Add("TRX_DATE");
            obj.Columns.Add("TRX_USER_KEY");
            obj.Columns.Add("TRX_USER_SERIAL_KEY", typeof(int));
            obj.Columns.Add("DATA_SOURCE");
            return obj;
        }

        public void Execute(IEnumerable<SirdCollegeGrandPeopleStatisticsAndDegreeInfoImportModel> dataList)
        {
            dataList.ToList().ForEach(x => x.DATA_SOURCE = DataSource);
            List<string> lstsql = new List<string>();
            int i = 0;
            DataTable insertDataTable = Data();
            insertDataTable.TableName = "SIRD_COLLEGE_GRAND_PEOPLE_STATISTICS_AND_DEGREE_INFO";
            foreach (var data in dataList)
            {
                DataRow dr = insertDataTable.NewRow();
                dr["ACADEMIC_YEAR"] = data.ACADEMIC_YEAR;
                dr["UNIVERSITY_KEY"] = data.UNIVERSITY_KEY;
                dr["COLLEGE_NAME"] = data.COLLEGE_NAME;
                dr["ISCED_ID"] = data.ISCED_ID;
                dr["DEPARTMENT_NAME"] = data.DEPARTMENT_NAME;
                dr["EDU_SYSTEM_ID"] = string.IsNullOrEmpty(data.EDU_SYSTEM_ID) ? "-" : data.EDU_SYSTEM_ID;
                dr["DEPARTMENT_GROUP"] = string.IsNullOrEmpty(data.DEPARTMENT_GROUP) ? "-" : data.DEPARTMENT_GROUP; ;
                dr["DEGREE_CHINESE_NAME"] = string.IsNullOrEmpty(data.DEGREE_CHINESE_NAME) ? "-" : data.DEGREE_CHINESE_NAME;
                dr["DEGREE_ENGLISH_NAME"] = string.IsNullOrEmpty(data.DEGREE_ENGLISH_NAME) ? "-" : data.DEGREE_ENGLISH_NAME;
                dr["DEGREE_ENGLISH_SHORT_NAME"] = string.IsNullOrEmpty(data.DEGREE_ENGLISH_SHORT_NAME) ? "-" : data.DEGREE_ENGLISH_SHORT_NAME;
                dr["GRADUATION_MALE_COUNT"] = data.GRADUATION_MALE_COUNT;
                dr["GRADUATION_FEMALE_COUNT"] = data.GRADUATION_FEMALE_COUNT;
                dr["HAVE_DATA"] = Public.YN.Y.ToString();
                dr["ACTIVE"] = Public.YN.N.ToString();
                dr["TRX_DATE"] = IPEntities.GetSysDateTime();
                dr["TRX_USER_KEY"] = "Robot";
                dr["TRX_USER_SERIAL_KEY"] = 1;
                dr["DATA_SOURCE"] = data.DATA_SOURCE;
                insertDataTable.Rows.Add(dr);
                i++;
            }
            string Error = string.Empty;
            Agent_Conn.ActiveucClient.ExecuteSqlBulkInsert(insertDataTable);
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
                this.FileName = openFileDialog.FileName;

                workbook = new XSSFWorkbook(fs);
                for (int i = 0; i < 1; i++)
                {
                    ISheet = workbook.GetSheetAt(i);
                    if (ISheet == null)
                        continue;
                    try
                    {
                        Initial();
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
            List<SirdCollegeGrandPeopleStatisticsAndDegreeInfoImportModel> requirementList = new List<SirdCollegeGrandPeopleStatisticsAndDegreeInfoImportModel>();
            while (rows.MoveNext())
            {
                //DataRow dr = dt.NewRow();
                IRow row = (IRow)rows.Current;
                if (row.RowNum.Equals(0))
                    continue;
                if (row.Cells.All(d => d.CellType == CellType.Blank)) break;

                #region Cell填值

                SirdCollegeGrandPeopleStatisticsAndDegreeInfoImportModel objRequirement = new SirdCollegeGrandPeopleStatisticsAndDegreeInfoImportModel();
                foreach (ICell cell in row.Cells)
                {
                    if (cell.CellType.Equals(CellType.Blank) && cell.ColumnIndex > row.Cells.Count)
                        break;
                    string cellValue = dataFormatter.FormatCellValue(cell).Trim();
                    string HeaderValue = iheaderRow.GetCell(cell.ColumnIndex).ToString().Trim();
                    StatImportFormatby107(HeaderValue, cellValue, ref objRequirement);
                }

                #endregion Cell填值

                bool Validation = true;
                if (requirementList.Any(x => x.UNIVERSITY_KEY.Equals(objRequirement.UNIVERSITY_KEY)
                && x.COLLEGE_NAME.Equals(objRequirement.COLLEGE_NAME)
                && x.ISCED_ID.Equals(objRequirement.ISCED_ID)
                && x.DEPARTMENT_NAME.Equals(objRequirement.DEPARTMENT_NAME)
                && x.EDU_SYSTEM_ID.Equals(objRequirement.EDU_SYSTEM_ID)
                && x.DEPARTMENT_GROUP.Equals(objRequirement.DEPARTMENT_GROUP)
                && x.DEGREE_CHINESE_NAME.Equals(objRequirement.DEGREE_CHINESE_NAME)
                && x.DEGREE_ENGLISH_NAME.Equals(objRequirement.DEGREE_ENGLISH_NAME)))
                {
                    Console.WriteLine($"學校代碼：{objRequirement.UNIVERSITY_ID}；學院代碼{objRequirement.COLLEGE_NAME}；學系代碼{objRequirement.ISCED_ID }；學系名稱：{objRequirement.DEPARTMENT_NAME}；學制代碼{objRequirement.EDU_SYSTEM_ID}；" +
                  $"學籍分組：{objRequirement.DEPARTMENT_GROUP}；學位中文名稱：{objRequirement.DEGREE_CHINESE_NAME}；學位英文名稱：{objRequirement.DEGREE_ENGLISH_NAME}；原因：重覆資料列)");
                    Validation = false;
                }
                if (string.IsNullOrEmpty(objRequirement.DEGREE_CHINESE_NAME))
                {
                    Console.WriteLine($"學校代碼：{objRequirement.UNIVERSITY_ID}；學院代碼{objRequirement.COLLEGE_NAME}；學系代碼{objRequirement.ISCED_ID }；學系名稱：{objRequirement.DEPARTMENT_NAME}；學制代碼{objRequirement.EDU_SYSTEM_ID}；" +
                        $"學籍分組：{objRequirement.DEPARTMENT_GROUP}；學位中文名稱：{objRequirement.DEGREE_CHINESE_NAME}；原因：學位中文名稱空白)");
                    //Validation = false;
                }
                if (string.IsNullOrEmpty(objRequirement.DEGREE_ENGLISH_NAME))
                {
                    Console.WriteLine($"學校代碼：{objRequirement.UNIVERSITY_ID}；學院代碼{objRequirement.COLLEGE_NAME}；學系代碼{objRequirement.ISCED_ID }；學系名稱：{objRequirement.DEPARTMENT_NAME}；學制代碼{objRequirement.EDU_SYSTEM_ID}；" +
                    $"學籍分組：{objRequirement.DEPARTMENT_GROUP}；學位英文名稱：{objRequirement.DEGREE_ENGLISH_NAME}；原因：學位英文名稱空白)");
                    //Validation = false;
                }
                if (string.IsNullOrEmpty(objRequirement.DEGREE_ENGLISH_SHORT_NAME))
                {
                    Console.WriteLine($"學校代碼：{objRequirement.UNIVERSITY_ID}；學院代碼{objRequirement.COLLEGE_NAME}；學系代碼{objRequirement.ISCED_ID }；學系名稱：{objRequirement.DEPARTMENT_NAME}；學制代碼{objRequirement.EDU_SYSTEM_ID}；" +
                    $"學籍分組：{objRequirement.DEPARTMENT_GROUP}；學位英文簡稱：{objRequirement.DEGREE_ENGLISH_SHORT_NAME}；原因：學位英文簡稱空白)");
                    //Validation = false;
                }

                if (Validation)
                    requirementList.Add(objRequirement);
            }
            Execute(requirementList);
            return true;
        }

        public void StatImportFormatby107(string headerValue, string cellValue, ref SirdCollegeGrandPeopleStatisticsAndDegreeInfoImportModel objRequirement)
        {
            if (headerValue == "學年度")
            {
                objRequirement.ACADEMIC_YEAR = int.Parse(cellValue.ToString());
            }
            if (headerValue.Trim() == "學校代碼")
            {
                objRequirement.UNIVERSITY_ID = cellValue.ToString().PadLeft(4, '0');
                objRequirement.UNIVERSITY_KEY = Public.GetUniversityKey(objRequirement.UNIVERSITY_ID.ToString());
            }
            if (headerValue.Trim() == "學院")
            {
                objRequirement.COLLEGE_NAME = cellValue.ToString();
            }
            if (headerValue.Trim() == "科系代碼")
            {
                objRequirement.ISCED_ID = cellValue.ToString();
            }
            if (headerValue.Trim() == "科系名稱")
            {
                objRequirement.DEPARTMENT_NAME = cellValue.ToString();
            }
            if (headerValue.Trim() == "學制代碼")
            {
                objRequirement.EDU_SYSTEM_ID = Public.GetSchoolSystembyID(cellValue.ToString());
            }
            if (headerValue.Trim() == "學制名稱")
            {
                objRequirement.EDU_SYSTEM_ID = Public.GetSchoolSystembyName(cellValue.ToString());
            }
            if (headerValue.Trim() == "學籍分組")
            {
                if (string.IsNullOrEmpty(cellValue.ToString()))
                    objRequirement.DEPARTMENT_GROUP = "-";
                else
                    objRequirement.DEPARTMENT_GROUP = cellValue.ToString();

            }

            //類別 國別代碼    國別名稱
            if (headerValue.Trim() == "畢業授予學位中文名稱")
            {
                objRequirement.DEGREE_CHINESE_NAME = cellValue.ToString();
            }
            if (headerValue.Trim() == "畢業授予學位英文名稱全稱")
            {
                objRequirement.DEGREE_ENGLISH_NAME = cellValue.ToString();
            }
            if (headerValue.Trim() == "畢業授予學位英文名稱簡稱")
            {
                objRequirement.DEGREE_ENGLISH_SHORT_NAME = cellValue.Replace(" ", "").ToString();
            }
            if (headerValue.Trim() == "畢業總人數男")
            {
                objRequirement.GRADUATION_MALE_COUNT = int.Parse(cellValue.ToString());
            }
            if (headerValue.Trim() == "畢業總人數女")
            {
                objRequirement.GRADUATION_FEMALE_COUNT = int.Parse(cellValue.ToString());
            }
        }
    }
}