using ImportExcel.ExternalInputModel;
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

namespace ImportExcel
{
    public partial class FrmStudentParticipateResult : BaseForm, ImportAction
    {
        public string strYear = string.Empty;
        public string strSemester = string.Empty;
        public string strStatus = string.Empty;
        public string UniName = string.Empty;
        public string TempUniName = string.Empty;
        public string DataSource = string.Empty;
        public Dictionary<string, string> DynamicArgList;
        private XSSFWorkbook workbook;
        private ISheet ISheet;

        public FrmStudentParticipateResult()
        {
            InitializeComponent();
        }

        public FrmStudentParticipateResult(string strGet)
        {
            InitializeComponent();
            this.strAuto = strGet;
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
                if (openFileDialog.FileName.Contains("高教"))
                    DataSource = "HEDB";
                if (openFileDialog.FileName.Contains("技專"))
                    DataSource = "TVEDB";
                workbook = new XSSFWorkbook(fs);
                for (int i = 0; i < 1; i++)
                {
                    ISheet = workbook.GetSheetAt(i);

                    DataTable table = Data();
                    if (ISheet == null)
                        continue;
                    try
                    {
                        StudentImport(ISheet, ref table);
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

        public bool StudentImport(ISheet Sheet, ref DataTable dt)
        {
            DataFormatter dataFormatter = new DataFormatter(CultureInfo.CurrentCulture);
            IRow iheaderRow = ISheet.GetRow(0);
            IEnumerator rows = ISheet.GetRowEnumerator();
            List<StudentParticipateResult> requirementList = new List<StudentParticipateResult>();

            while (rows.MoveNext())
            {
                //DataRow dr = dt.NewRow();
                IRow row = (IRow)rows.Current;
                if (row.RowNum.Equals(0))
                    continue;
                if (row.Cells.All(d => d.CellType == CellType.Blank)) break;

                #region Cell填值

                StudentParticipateResult objRequirement = new StudentParticipateResult();
                foreach (ICell cell in row.Cells)
                {
                    if (cell.CellType.Equals(CellType.Blank) && cell.ColumnIndex > row.Cells.Count)
                        break;
                    string cellValue = dataFormatter.FormatCellValue(cell);
                    if (iheaderRow.GetCell(cell.ColumnIndex).ToString().Trim() == "學年度")
                        objRequirement.YEAR = cellValue.ToString();
                    if (iheaderRow.GetCell(cell.ColumnIndex).ToString().Trim() == "學期")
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
                    if ((iheaderRow.GetCell(cell.ColumnIndex).ToString().Trim() == "學校代碼"))
                    {
                        objRequirement.UNIVERSITY_ID = cellValue.PadLeft(4, '0');
                        objRequirement.UNIVERSITY_KEY = Public.GetUniversityKey(objRequirement.UNIVERSITY_ID);
                    }
                    if (iheaderRow.GetCell(cell.ColumnIndex).ToString().Trim() == "新制學系代碼")
                    {
                        objRequirement.ISCED_ID = cellValue.ToString();
                    }
                    if (iheaderRow.GetCell(cell.ColumnIndex).ToString().Trim() == "學系代碼")
                    {
                        objRequirement.ISCED_ID = cellValue.ToString();
                        objRequirement.DEPARTMENT_ID = cellValue.ToString();
                    }

                    if (iheaderRow.GetCell(cell.ColumnIndex).ToString().Trim() == "舊制學系代碼")
                    {
                        objRequirement.DEPARTMENT_ID = cellValue.ToString();
                    }
                    if (iheaderRow.GetCell(cell.ColumnIndex).ToString().Trim() == "學系名稱")
                    {
                        objRequirement.DEPARTMENT_NAME = cellValue.ToString();
                    }
                    if (iheaderRow.GetCell(cell.ColumnIndex).ToString().Trim() == "學制代碼")
                        objRequirement.DEP_DET_ID = Public.GetSchoolSystembyID(cellValue.ToString().Trim());
                    if (iheaderRow.GetCell(cell.ColumnIndex).ToString().Trim() == "學制名稱")
                        objRequirement.DEP_DET_ID = Public.GetSchoolSystembyName(cellValue.ToString().Trim());
                    if ((iheaderRow.GetCell(cell.ColumnIndex).ToString().Trim() == "學生在學情況"))
                    {
                        switch (cellValue.ToString())
                        {
                            case "在學學生":
                                objRequirement.IN_SCHOOL = "INSTUDY";
                                break;

                            case "當學年度畢業生":
                                objRequirement.IN_SCHOOL = "GRADUATE";
                                break;

                            default:
                                objRequirement.IN_SCHOOL = cellValue;
                                break;
                        }
                    }
                    if ((iheaderRow.GetCell(cell.ColumnIndex).ToString().Trim() == "臺灣地區參與競賽獲獎人次"))
                    {
                        objRequirement.TAIWAN_COMPETITION_RESULT = int.Parse(cellValue);
                    }
                    if ((iheaderRow.GetCell(cell.ColumnIndex).ToString().Trim() == "大陸、港、澳地區參與競賽獲獎人次"))
                    {
                        objRequirement.CHINA_COMPETITION_RESULT = int.Parse(cellValue);
                    }
                    if ((iheaderRow.GetCell(cell.ColumnIndex).ToString().Trim() == "其他地區參與競賽獲獎人次"))
                    {
                        objRequirement.OTHER_COMPETITION_RESULT = int.Parse(cellValue);
                    }
                    if ((iheaderRow.GetCell(cell.ColumnIndex).ToString().Trim() == "學生論文出版及展演活動篇數"))
                    {
                        objRequirement.THESIS_RESULT_NUMBER_OF_ARTICLES = int.Parse(cellValue);
                    }
                    if ((iheaderRow.GetCell(cell.ColumnIndex).ToString().Trim() == "學生論文出版及展演活動人次"))
                    {
                        objRequirement.THESIS_RESULT_TOTAL_PUBLISHING = int.Parse(cellValue);
                    }
                    if ((iheaderRow.GetCell(cell.ColumnIndex).ToString().Trim() == "臺灣地區在學學生出席國際會議人次"))
                    {
                        objRequirement.TAIWAN_INTERNATIONAL_CONFERENCE_NUMBER = int.Parse(cellValue);
                    }
                    if ((iheaderRow.GetCell(cell.ColumnIndex).ToString().Trim() == "大陸、港、澳地區在學學生出席國際會議人次"))
                    {
                        objRequirement.CHINA_INTERNATIONAL_CONFERENCE_NUMBER = int.Parse(cellValue);
                    }
                    if ((iheaderRow.GetCell(cell.ColumnIndex).ToString().Trim() == "其他地區在學學生出席國際會議人次"))
                    {
                        objRequirement.OTHER_INTERNATIONAL_CONFERENCE_NUMBER = int.Parse(cellValue);
                    }
                }
                requirementList.Add(objRequirement);

                #endregion Cell填值
            }
            SqlobjExecute(requirementList);
            return true;
        }

        public void SqlobjExecute(List<StudentParticipateResult> requirementList)
        {
            List<string> lstsql = new List<string>();
            string Mstkey = Public.GetRptMstKey(requirementList.FirstOrDefault().YEAR, requirementList.FirstOrDefault().SEMESTER);
            requirementList.ForEach(x => x.RPT_MST_KEY = Mstkey);

            var UniversityList = requirementList.Select(x => new
            {
                UNIVERSITY_KEY = x.UNIVERSITY_KEY,
                ISCED_ID = x.ISCED_ID,
                DEPARTMENT_ID = x.DEPARTMENT_ID,
                DEPARTMENT_NAME = x.DEPARTMENT_NAME,
                DEP_DET_ID = x.DEP_DET_ID,
                IN_SCHOOL = x.IN_SCHOOL
            }).Distinct().ToList();

            string[] key = IPEntities.GetsysKey("SEQ_RPT", UniversityList.Count());
            int i = 0;
            foreach (var uniKey in UniversityList)
            {
                requirementList.Where(
                   u => u.UNIVERSITY_KEY.Equals(uniKey.UNIVERSITY_KEY)
                   && u.ISCED_ID.Equals(uniKey.ISCED_ID)
                && u.DEPARTMENT_ID.Equals(uniKey.DEPARTMENT_ID)
                && u.DEPARTMENT_NAME.Equals(uniKey.DEPARTMENT_NAME)
                && u.IN_SCHOOL.Equals(uniKey.IN_SCHOOL)
                && u.DEP_DET_ID.Equals(uniKey.DEP_DET_ID)
                ).ToList()
                    .ForEach(x =>
                    {
                        x.STUDENT_PARTICIPATE_KEY = key[i].Replace('[', ' ').Replace(']', ' ').Trim();
                        x.STUDENT_PARTICIPATE_SERIAL_KEY = 1;
                        x.RPT_MST_KEY = Mstkey;
                    });
                i++;
            }

            var MstUniversityQuery = requirementList.Select(x => new
            {
                STUDENT_PARTICIPATE_KEY = x.STUDENT_PARTICIPATE_KEY,
                STUDENT_PARTICIPATE_SERIAL_KEY = x.STUDENT_PARTICIPATE_SERIAL_KEY,
                RPT_MST_KEY = x.RPT_MST_KEY,
                UNIVERSITY_KEY = x.UNIVERSITY_KEY,
                ISCED_ID = x.ISCED_ID,
                DEPARTMENT_ID = x.DEPARTMENT_ID,
                DEPARTMENT_NAME = x.DEPARTMENT_NAME,
                DEP_DET_ID = x.DEP_DET_ID,
                IN_SCHOOL = x.IN_SCHOOL,
            }).Distinct().ToList();
            foreach (var obj in MstUniversityQuery)
            {
                string Sql = string.Format(@"
INSERT INTO SBR_STUDENT_PARTICIPATE
(STUDENT_PARTICIPATE_KEY
,STUDENT_PARTICIPATE_SERIAL_KEY
,RPT_MST_KEY
,UNIVERSITY_KEY

,DEPARTMENT_ID
,DEPARTMENT_NAME
,DEP_DET_ID
,IN_SCHOOL
,ACTIVE
,TRX_DATE
,TRX_USER_KEY
,TRX_USER_SERIAL_KEY,ISCED_ID)
VALUES
('{0}','{1}','{2}','{3}','{4}','{5}','{6}','{7}','{8}','{9}','{10}','{11}','{12}')"
                    , obj.STUDENT_PARTICIPATE_KEY, obj.STUDENT_PARTICIPATE_SERIAL_KEY
                    , obj.RPT_MST_KEY, obj.UNIVERSITY_KEY, obj.DEPARTMENT_ID, obj.DEPARTMENT_NAME, obj.DEP_DET_ID, obj.IN_SCHOOL
                    , 'N', DateTime.Now.ToString("yyyy/MM/dd HH:mm:ss"), "Robot", 1, obj.ISCED_ID);
                lstsql.Add(Sql);

                var DetailQuery = requirementList.Where(
                        x => x.UNIVERSITY_KEY.Equals(obj.UNIVERSITY_KEY)
                        && x.ISCED_ID.Equals(obj.ISCED_ID)
                        && x.DEPARTMENT_ID.Equals(obj.DEPARTMENT_ID)
                     && x.DEPARTMENT_NAME.Equals(obj.DEPARTMENT_NAME)
                     && x.DEP_DET_ID.Equals(obj.DEP_DET_ID)
                     && x.IN_SCHOOL.Equals(obj.IN_SCHOOL)
                     ).ToList();
                if (DetailQuery != null || DetailQuery.Count() > 0)
                {
                    string[] DetailQuerykey = IPEntities.GetsysKey("SEQ_RPT", DetailQuery.Count() * 8);
                    int intDetailQuery = 0;
                    foreach (StudentParticipateResult Detailobj in DetailQuery)
                    {
                        int Count = 0;
                        lstsql.Add(CreateCompetitionSql(Detailobj, DetailQuerykey[intDetailQuery].Replace('[', ' ').Replace(']', ' ').Trim(), "TAIWAN", Detailobj.TAIWAN_COMPETITION_RESULT));
                        intDetailQuery++;
                        lstsql.Add(CreateCompetitionSql(Detailobj, DetailQuerykey[intDetailQuery].Replace('[', ' ').Replace(']', ' ').Trim(), "CHINA", Detailobj.CHINA_COMPETITION_RESULT));
                        intDetailQuery++;
                        lstsql.Add(CreateCompetitionSql(Detailobj, DetailQuerykey[intDetailQuery].Replace('[', ' ').Replace(']', ' ').Trim(), "OTHER", Detailobj.OTHER_COMPETITION_RESULT));
                        intDetailQuery++;

                        lstsql.Add(CreateThesisSql(Detailobj, DetailQuerykey[intDetailQuery].Replace('[', ' ').Replace(']', ' ').Trim(), "ARTICLES", Detailobj.THESIS_RESULT_NUMBER_OF_ARTICLES));
                        intDetailQuery++;
                        lstsql.Add(CreateThesisSql(Detailobj, DetailQuerykey[intDetailQuery].Replace('[', ' ').Replace(']', ' ').Trim(), "PUBLISHING", Detailobj.THESIS_RESULT_TOTAL_PUBLISHING));
                        intDetailQuery++;

                        lstsql.Add(CreateConferenceSql(Detailobj, DetailQuerykey[intDetailQuery].Replace('[', ' ').Replace(']', ' ').Trim(), "TAIWAN", Detailobj.TAIWAN_INTERNATIONAL_CONFERENCE_NUMBER));
                        intDetailQuery++;
                        lstsql.Add(CreateConferenceSql(Detailobj, DetailQuerykey[intDetailQuery].Replace('[', ' ').Replace(']', ' ').Trim(), "CHINA", Detailobj.CHINA_INTERNATIONAL_CONFERENCE_NUMBER));
                        intDetailQuery++;
                        lstsql.Add(CreateConferenceSql(Detailobj, DetailQuerykey[intDetailQuery].Replace('[', ' ').Replace(']', ' ').Trim(), "OTHER", Detailobj.OTHER_INTERNATIONAL_CONFERENCE_NUMBER));
                        intDetailQuery++;
                    }
                }
            }
            string Error = string.Empty;
            Agent_Conn.ActiveucClient.SQLExec(lstsql.ToArray(), out Error);
        }

        public string CreateCompetitionSql(StudentParticipateResult obj, string key, string Area, int Count)
        {
            string SubYMaleQuerySql = string.Format(@"INSERT INTO
PARTICIPATE_COMPETITION_RESULT
(COMPETITION_RESULT_KEY
,COMPETITION_RESULT_SERIAL_KEY
,STUDENT_PARTICIPATE_KEY
,AREA
,TOTAL_PARTICIPANTS
,HAVE_DATA
,ACTIVE
,TRX_DATE
,TRX_USER_KEY
,TRX_USER_SERIAL_KEY)
VALUES
('{0}','{1}','{2}','{3}','{4}','{5}','{6}','{7}','{8}','{9}')",
key
, 1
, obj.STUDENT_PARTICIPATE_KEY
, Area
, Count
, "Y"
, 'N', DateTime.Now.ToString("yyyy/MM/dd HH:mm:ss"), "Robot", 1);
            return SubYMaleQuerySql;
        }

        public string CreateThesisSql(StudentParticipateResult obj, string key, string Articles, int Count)
        {
            string SubYMaleQuerySql = string.Format(@"INSERT INTO
PARTICIPATE_THESIS_RESULT
(THESIS_RESULT_KEY
,THESIS_RESULT_SERIAL_KEY
,STUDENT_PARTICIPATE_KEY
,ARTICLES
,COUNT
,HAVE_DATA
,ACTIVE
,TRX_DATE
,TRX_USER_KEY
,TRX_USER_SERIAL_KEY)
VALUES
('{0}','{1}','{2}','{3}','{4}','{5}','{6}','{7}','{8}','{9}')",
key
, 1
, obj.STUDENT_PARTICIPATE_KEY
, Articles
, Count
, "Y"
, 'N', DateTime.Now.ToString("yyyy/MM/dd HH:mm:ss"), "Robot", 1);
            return SubYMaleQuerySql;
        }

        public string CreateConferenceSql(StudentParticipateResult obj, string key, string Area, int NumberOfVisited)
        {
            string SubYMaleQuerySql = string.Format(@"INSERT INTO
PARTICIPATE_INTERNATIONAL_CONFERENCE_RESULT
(CONFERENCE_RESULT_KEY
,CONFERENCE_RESULT_SERIAL_KEY
,STUDENT_PARTICIPATE_KEY
,AREA
,NUMBER_OF_VISITED
,HAVE_DATA
,ACTIVE
,TRX_DATE
,TRX_USER_KEY
,TRX_USER_SERIAL_KEY)
VALUES
('{0}','{1}','{2}','{3}','{4}','{5}','{6}','{7}','{8}','{9}')",
key
, 1
, obj.STUDENT_PARTICIPATE_KEY
, Area
, NumberOfVisited
, "Y"
, 'N', DateTime.Now.ToString("yyyy/MM/dd HH:mm:ss"), "Robot", 1);
            return SubYMaleQuerySql;
        }

        public void SqlExecute(DataTable data)
        {
            throw new NotImplementedException();
        }

        public DataTable Data()
        {
            DataTable obj = new DataTable();
            return obj;
        }
    }
}