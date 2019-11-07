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
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace ImportExcel.OpenData
{
    public partial class FrmSirdContinuingEducationAndExchangeStudentStatistics : BaseForm, InputDataAction<SIRD_CONTINUING_EDUCATION_AND_EXCHANGE_STUDENTS_STATISTICS>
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

        public FrmSirdContinuingEducationAndExchangeStudentStatistics()
        {
            InitializeComponent();
        }

        public FrmSirdContinuingEducationAndExchangeStudentStatistics(string strGet)
        {
            InitializeComponent();
            this.strAuto = strGet;
        }

        public bool Initial()
        {
            throw new NotImplementedException();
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
                if (openFileDialog.FileName.Contains("高教"))
                    DataSource = "HEDB";
                if (openFileDialog.FileName.Contains("技專"))
                    DataSource = "TVEDB";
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
            List<SIRD_CONTINUING_EDUCATION_AND_EXCHANGE_STUDENTS_STATISTICS> requirementList = new List<SIRD_CONTINUING_EDUCATION_AND_EXCHANGE_STUDENTS_STATISTICS>();
            while (rows.MoveNext())
            {
                //DataRow dr = dt.NewRow();
                IRow row = (IRow)rows.Current;
                if (row.RowNum.Equals(0))
                    continue;
                if (row.Cells.All(d => d.CellType == CellType.Blank)) break;

                #region Cell填值

                SIRD_CONTINUING_EDUCATION_AND_EXCHANGE_STUDENTS_STATISTICS objRequirement = new SIRD_CONTINUING_EDUCATION_AND_EXCHANGE_STUDENTS_STATISTICS();
                foreach (ICell cell in row.Cells)
                {
                    if (cell.CellType.Equals(CellType.Blank) && cell.ColumnIndex > row.Cells.Count)
                        break;
                    string cellValue = dataFormatter.FormatCellValue(cell).Trim();
                    string HeaderValue = iheaderRow.GetCell(cell.ColumnIndex).ToString().Trim();
                    if (HeaderValue.Equals("學年度"))
                        objRequirement.YEAR = cellValue;
                    if (HeaderValue.Equals("學期"))
                    {
                        switch (cellValue)
                        {
                            case "上":
                                objRequirement.SEMESTER = "1";
                                break;

                            case "下":
                                objRequirement.SEMESTER = "2";
                                break;

                            default:
                                objRequirement.SEMESTER = cellValue;
                                break;
                        }
                    }
                    if (HeaderValue.Equals("學校代碼"))
                    {
                        objRequirement.UNIVERSITY_ID = cellValue;
                        objRequirement.UNIVERSITY_KEY = Public.GetUniversityKey(objRequirement.UNIVERSITY_ID.ToString());
                    }
                    if (HeaderValue.Equals("學系代碼(新制統計處代碼)"))
                    {
                        objRequirement.ISCED_ID = cellValue;
                    }
                    if (HeaderValue.Equals("學系代碼(資料庫學系識別碼"))
                    {
                        objRequirement.EXTERNAL_DEPARTMENT_ID = cellValue;
                    }
                    if (HeaderValue.Equals("學系代碼(舊制統計處)"))
                    {
                        objRequirement.DEPARTMENT_ID = cellValue;
                    }
                    if (HeaderValue.Equals("學院名稱"))
                    {
                        objRequirement.COLLEGE_NAME = cellValue;
                    }
                    if (HeaderValue.Equals("學系名稱"))
                    {
                        objRequirement.DEPARTMENT_NAME = cellValue;
                    }
                    if (HeaderValue.Equals("學制代碼"))
                        objRequirement.SYSTEM_ID = Public.GetSchoolSystembyID(cellValue.Trim());
                    if (HeaderValue.Equals("學制名稱"))
                        objRequirement.SYSTEM_ID = Public.GetSchoolSystembyName(cellValue.Trim());
                    if (HeaderValue.Equals("國別分類"))
                        objRequirement.NATION = cellValue.Trim();
                    if (HeaderValue.Equals("對方學校國別名稱"))
                        objRequirement.NATION = Public.GetNationid(cellValue);
                    if (HeaderValue.Equals("國別代碼"))
                        objRequirement.NATION = cellValue;
                    if (HeaderValue.Equals("中文名稱"))
                        objRequirement.COOPERATION_NAME = cellValue.Trim().Replace("'", "''").Trim();
                    if (HeaderValue.Equals("英文名稱"))
                        objRequirement.COOPERATION_E_NAME = cellValue.Replace("'", "''").Trim();
                    if (HeaderValue.Equals("出國進修、交流期間名稱"))
                    {
                        switch (cellValue.Trim())
                        {
                            case "就讀一學期(含)以上未滿一學年(修讀學分者)":
                                objRequirement.DATE_TYPE = "003";
                                break;

                            case "就讀一學期(含)以上未滿一學年(未修讀學分者)":
                                objRequirement.DATE_TYPE = "004";
                                break;

                            case "就讀一學年(含)以上(修讀學分者)":
                                objRequirement.DATE_TYPE = "001";
                                break;

                            case "就讀一學年(含)以上(未修讀學分者)":
                                objRequirement.DATE_TYPE = "002";
                                break;

                            case "校方正式簽訂協議之短期研習或遊學團(修讀學分者)(包括寒暑假)":
                                objRequirement.DATE_TYPE = "007";
                                break;

                            case "校方正式簽訂協議之短期研習或遊學團(未修讀學分者)(包括寒暑假)":
                                objRequirement.DATE_TYPE = "008";
                                break;

                            case "交流期間超過2個月(含)以上，但未滿一學期(修讀學分者)":
                                objRequirement.DATE_TYPE = "005";
                                break;

                            case "交流期間超過2個月(含)以上，但未滿一學期(未修讀學分者)":
                                objRequirement.DATE_TYPE = "006";
                                break;

                            case "其他":
                                objRequirement.DATE_TYPE = "010";
                                break;

                            case "個人身份選讀生":
                                objRequirement.DATE_TYPE = "009";
                                break;

                            default:
                                objRequirement.DATE_TYPE = cellValue.Replace("'", "''").Trim();
                                break;
                        }
                    }
                    if (HeaderValue.Equals("出國進修、交流期間"))
                        objRequirement.DATE_TYPE = cellValue.Replace("'", "''").Trim();
                    if (HeaderValue.Equals("來臺進修、交流期間"))
                        objRequirement.DATE_TYPE = cellValue.Replace("'", "''").Trim();
                    if (HeaderValue.Equals("進修、交流期間"))
                    {
                        string TypeID = string.Empty;
                        switch (cellValue.Trim())
                        {
                            case "1":
                                TypeID = "001";
                                break;

                            case "2":
                                TypeID = "002";
                                break;

                            case "3":
                                TypeID = "003";
                                break;

                            case "4":
                                TypeID = "004";
                                break;

                            case "5":
                                TypeID = "005";
                                break;

                            case "6":
                                TypeID = "006";
                                break;

                            case "7":
                                TypeID = "007";
                                break;

                            case "8":
                                TypeID = "008";
                                break;

                            case "9":
                                TypeID = "009";
                                break;

                            case "10":
                                TypeID = "010";
                                break;

                            default:
                                TypeID = "000";
                                break;
                        }
                        objRequirement.DATE_TYPE = TypeID;
                    }
                    if (HeaderValue.Equals("附設華語文中心"))
                        objRequirement.LEARN_CHINESE = cellValue.Trim();
                    if (HeaderValue.Equals("性別"))
                        objRequirement.GENDER = cellValue;
                    if (HeaderValue.Equals("男"))
                        objRequirement.MALE_COUNT = int.Parse(cellValue);
                    if (HeaderValue.Equals("女"))
                        objRequirement.FEMALE_COUNT = int.Parse(cellValue);
                }

                #endregion Cell填值

                if (!Regex.IsMatch(objRequirement.COOPERATION_E_NAME, @"(?![0-9 &()（）,，’'-.;\/、]+$)(^[a-zA-Z0-9 　&()（）,，’'-.;\/、]+$)"))
                {
                    Console.WriteLine($"學校代碼：{objRequirement.UNIVERSITY_ID}；對方中文學校名稱：{objRequirement.COOPERATION_NAME}；對方英文學校名稱{objRequirement.COOPERATION_E_NAME}；原因：英文學校名稱含有其他字元");
                }

                requirementList.Add(objRequirement);
            }
            Execute(requirementList);
            return true;
        }

        public string CreateSql(SIRD_CONTINUING_EDUCATION_AND_EXCHANGE_STUDENTS_STATISTICS obj, string key)
        {
            string ExecuteSql = string.Format(@"INSERT INTO SIRD_CONTINUING_EDUCATION_AND_EXCHANGE_STUDENTS_STATISTICS
(
EXCHANGE_STUDENTS_KEY
,EXCHANGE_STUDENTS_SERIAL_KEY
,RPT_MST_KEY
,DATA_SOURCE
,UNIVERSITY_KEY
,COLLEGE_NAME
,ISCED_ID
,EXTERNAL_DEPARTMENT_ID
,DEPARTMENT_ID
,DEPARTMENT_NAME
,SYSTEM_ID
,NATION
,COOPERATION_NAME
,COOPERATION_E_NAME
,DATE_TYPE
,LEARN_CHINESE
,GENDER
,COUNT
,HAVE_DATA
,ACTIVE
,TRX_DATE
,TRX_USER_KEY
,TRX_USER_SERIAL_KEY)
VALUES
('{0}','{1}','{2}','{3}','{4}','{5}','{6}','{7}','{8}','{9}','{10}','{11}',N'{12}',N'{13}','{14}'
,N'{15}',N'{16}','{17}'
,'{18}','{19}','{20}','{21}','{22}')",
key
, 1
, obj.RPT_MST_KEY
, obj.DATA_SOURCE
, obj.UNIVERSITY_KEY
, obj.COLLEGE_NAME
, obj.ISCED_ID
, obj.EXTERNAL_DEPARTMENT_ID
, obj.DEPARTMENT_ID
, obj.DEPARTMENT_NAME
, obj.SYSTEM_ID
, obj.NATION
, obj.COOPERATION_NAME
, obj.COOPERATION_E_NAME
, obj.DATE_TYPE
, obj.LEARN_CHINESE == string.Empty ? "N" : obj.LEARN_CHINESE
, obj.GENDER
, obj.COUNT
, 'Y'
, "N", DateTime.Now.ToString("yyyy/MM/dd HH:mm:ss"), "Robot", 1);
            return ExecuteSql;
        }

        public void Execute(IEnumerable<SIRD_CONTINUING_EDUCATION_AND_EXCHANGE_STUDENTS_STATISTICS> dataList)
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

            var MaleQuery = dataList.Select(x => new SIRD_CONTINUING_EDUCATION_AND_EXCHANGE_STUDENTS_STATISTICS
            {
                RPT_MST_KEY = x.RPT_MST_KEY
                ,
                DATA_SOURCE = DataSource
                ,
                UNIVERSITY_ID = x.UNIVERSITY_ID
                ,
                UNIVERSITY_KEY = x.UNIVERSITY_KEY
                ,
                COLLEGE_NAME = x.COLLEGE_NAME
                ,
                ISCED_ID = x.ISCED_ID
                ,
                EXTERNAL_DEPARTMENT_ID = x.EXTERNAL_DEPARTMENT_ID
                ,
                DEPARTMENT_ID = x.DEPARTMENT_ID
                ,
                DEPARTMENT_NAME = x.DEPARTMENT_NAME
                ,
                SYSTEM_ID = x.SYSTEM_ID
                ,
                NATION = x.NATION
                ,
                COOPERATION_NAME = x.COOPERATION_NAME
                ,
                COOPERATION_E_NAME = x.COOPERATION_E_NAME
                ,
                DATE_TYPE = x.DATE_TYPE
                ,
                LEARN_CHINESE = x.LEARN_CHINESE
                ,
                GENDER = Public.Gender.Male.ToString()
                ,
                COUNT = x.MALE_COUNT
            }).ToList();
            string[] key = IPEntities.GetsysKey("SEQ_RPT", MaleQuery.Count());
            int i = 0;
            foreach (var data in MaleQuery)
            {
                lstsql.Add(CreateSql(data, key[i].Replace('[', ' ').Replace(']', ' ').Trim()));
                i++;
            }
            var FemaleQuery = dataList.Select(x => new SIRD_CONTINUING_EDUCATION_AND_EXCHANGE_STUDENTS_STATISTICS
            {
                RPT_MST_KEY = x.RPT_MST_KEY
                ,
                DATA_SOURCE = DataSource
                ,
                UNIVERSITY_ID = x.UNIVERSITY_ID
                ,
                UNIVERSITY_KEY = x.UNIVERSITY_KEY
                ,
                COLLEGE_NAME = x.COLLEGE_NAME
                ,
                ISCED_ID = x.ISCED_ID
                ,
                EXTERNAL_DEPARTMENT_ID = x.EXTERNAL_DEPARTMENT_ID
                ,
                DEPARTMENT_ID = x.DEPARTMENT_ID
                ,
                DEPARTMENT_NAME = x.DEPARTMENT_NAME
                ,
                SYSTEM_ID = x.SYSTEM_ID
                ,
                NATION = x.NATION
                ,
                COOPERATION_NAME = x.COOPERATION_NAME
                ,
                COOPERATION_E_NAME = x.COOPERATION_E_NAME
                ,
                DATE_TYPE = x.DATE_TYPE
                ,
                LEARN_CHINESE = x.LEARN_CHINESE
                ,
                GENDER = Public.Gender.Female.ToString()
                ,
                COUNT = x.FEMALE_COUNT
            }).ToList();
            string[] Femalekey = IPEntities.GetsysKey("SEQ_RPT", FemaleQuery.Count());
            int j = 0;
            foreach (var data in FemaleQuery)
            {
                lstsql.Add(CreateSql(data, Femalekey[j].Replace('[', ' ').Replace(']', ' ').Trim()));
                j++;
            }
            string Error = string.Empty;
            Agent_Conn.ActiveucClient.SQLExec(lstsql.ToArray(), out Error);
        }
    }
}