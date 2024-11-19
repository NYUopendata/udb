using ImportExcel.Interface;
using ImportExcel.OpenDataInputModel;
using ImportExcel.OpenDataInputModel.Student.SirdContinuingEducationAndExchangeStudents;
using ImportExcel.OpenDataInputModel.Student.SirdContinuingEducationAndExchangeStudents.AppService;
using ImportExcel.OpenDataInputModel.Student.SirdContinuingEducationAndExchangeStudents.Entities;
using ImportExcel.Queries;
using ImportExcel.Registry;
using ImportExcel.Tool;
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
using Unity;

namespace ImportExcel.OpenData
{
    public partial class FrmSirdContinuingEducationAndExchangeStudentStatistics : BaseForm, InputDataAction<ContinuingEducationAndExchangeStudent>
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
        protected readonly IPeriodQueryService _periodQueryService;
        public readonly IUniversityQueryService _universityQueryService;
        public FrmSirdContinuingEducationAndExchangeStudentStatistics()
        {
            InitializeComponent();
        }

        public FrmSirdContinuingEducationAndExchangeStudentStatistics(
            string strGet)
        {
            _periodQueryService= UnityConfig.Container.Resolve<IPeriodQueryService>();
            _universityQueryService = UnityConfig.Container.Resolve<IUniversityQueryService>();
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
            ContinuingEducationAndExchangeStudentsAppService service = new ContinuingEducationAndExchangeStudentsAppService(_periodQueryService, _universityQueryService);
            while (rows.MoveNext())
            {
                IRow row = (IRow)rows.Current;
                if (row.RowNum.Equals(0))
                    continue;
                if (row.Cells.All(d => d.CellType == CellType.Blank)) break;

                #region Cell填值

                //ContinuingEducationAndExchangeStudents dataRow = new ContinuingEducationAndExchangeStudents(row.RowNum);
                ContinuingEducationAndExchangeStudentsDto dataRow = new ContinuingEducationAndExchangeStudentsDto(row.RowNum);
                foreach (ICell cell in row.Cells)
                {
                    if (cell.CellType.Equals(CellType.Blank) && cell.ColumnIndex > row.Cells.Count)
                        break;
                    string cellValue = dataFormatter.FormatCellValue(cell).Trim();
                    string HeaderValue = iheaderRow.GetCell(cell.ColumnIndex).ToString().Trim();
                    if (HeaderValue.Equals("學年度"))
                        dataRow.UpdateYear(cellValue);
                    if (HeaderValue.Equals("學期"))
                    {
                        dataRow.UpdateSemester(cellValue);
                    }
                    if (HeaderValue.Equals("學校代碼"))
                    {
                        dataRow.UpdateUniversityId(cellValue);
                    }
                    if (HeaderValue.Equals("學院名稱"))
                    {
                        dataRow.UpdateCollege(cellValue);
                    }
                    if (HeaderValue.Equals("學系代碼"))
                    {
                        dataRow.UpdateDepartmentId(cellValue);
                    }
                    if (HeaderValue.Equals("學系名稱"))
                    {
                        dataRow.UpdateDepartmentName(cellValue);
                    }
                    if (HeaderValue.Equals("學制代碼"))
                        dataRow.UpdateEduSystemId(cellValue.Trim());
                    if (HeaderValue.Equals("學制名稱"))
                        dataRow.UpdateEduSystemName(cellValue.Trim());
                    if (HeaderValue.Equals("國別代碼"))
                        dataRow.UpdateNationId(cellValue.Trim());
                    if (HeaderValue.Equals("對方學校國別名稱"))
                        dataRow.UpdateNationName(cellValue);
                    if (HeaderValue.Equals("中文名稱"))
                        dataRow.UpdateOrganizeChineseName(cellValue.Trim().Replace("'", "''").Trim());
                    if (HeaderValue.Equals("英文名稱"))
                        dataRow.UpdateOrganizeEnglishName(cellValue.Replace("'", "''").Trim());
                    if (HeaderValue.Equals("出國進修、交流期間"))
                    {
                        dataRow.UpdateCategory(cellValue.ToString());
                    }
                    if (HeaderValue.Equals("附設華語文中心"))
                        dataRow.UpdateLearnChinese(cellValue.Trim());
                    if (HeaderValue.Equals("男"))
                        dataRow.UpdateMale(cellValue);
                    if (HeaderValue.Equals("女"))
                        dataRow.UpdateFemale(cellValue);
                }

                #endregion Cell填值
                service.AddRow(dataRow);
            }
            service.Verify();
            if(service.Errors.Count()>0)
            {
                ExportService<ContinuingEducationAndExchangeStudent>.ExportError(service.Errors, $"{service.FileName}問題", "錯誤", service.ErrorHeaders);
                foreach(var value in service.StringSimilarityList.Keys)
                {
                    ExportService<ContinuingEducationAndExchangeStudent>.ExportError(service.StringSimilarityList[value], $"{service.FileName}{value}%界限", "錯誤", service.ErrorHeaders);
                }
            }
                
            Execute(service.Rows);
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

        public void Execute(IEnumerable<ContinuingEducationAndExchangeStudent> dataList)
        {
            //var periods = dataList.Select(x => new { Year = x.Period.Year, Semester = x.Period.Semester }).Distinct().ToList();
            //foreach (var period in periods)
            //{
            //    string Mstkey = Public.GetRptMstKey(period.Year.ToString(), period.Semester);
            //    dataList.Where(x => x.Period.Year.Equals(period.Year) && x.Period.Semester.Equals(period.Semester)).ToList().ForEach(x => x.RPT_MST_KEY = Mstkey);
            //}
            //dataList.ToList().ForEach(x => x.DATA_SOURCE = DataSource);
            List<string> lstsql = new List<string>();

            //SysSeq api = new SysSeq();

            var MaleQuery = dataList.Select(x => new SIRD_CONTINUING_EDUCATION_AND_EXCHANGE_STUDENTS_STATISTICS
            {
                RPT_MST_KEY = x.Period.Key,
                DATA_SOURCE = DataSource,
                UNIVERSITY_ID = x.University.Id,
                UNIVERSITY_KEY = x.University,
                COLLEGE_NAME = x.Unit.College,
                ISCED_ID = x.Unit.Department.ISCED,
                EXTERNAL_DEPARTMENT_ID = "",
                DEPARTMENT_ID = x.Unit.Department.ISCED,
                DEPARTMENT_NAME = x.Unit.Department.Name,
                SYSTEM_ID = x.EducationSystem,
                NATION = x.Nation.Id,
                COOPERATION_NAME = x.Organize.ChineseName,
                COOPERATION_E_NAME = x.Organize.EnglishName,
                DATE_TYPE = x.Category.Id,
                LEARN_CHINESE = x.LearnChinese.Value,
                GENDER = x.Male.Gender,
                COUNT = x.Male.Count.Value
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
                RPT_MST_KEY = x.Period.Key,
                DATA_SOURCE = DataSource,
                UNIVERSITY_ID = x.University.Id,
                UNIVERSITY_KEY = x.University,
                COLLEGE_NAME = x.Unit.College,
                ISCED_ID = x.Unit.Department.ISCED,
                EXTERNAL_DEPARTMENT_ID = "",
                DEPARTMENT_ID = x.Unit.Department.ISCED,
                DEPARTMENT_NAME = x.Unit.Department.Name,
                SYSTEM_ID = x.EducationSystem,
                NATION = x.Nation.Id,
                COOPERATION_NAME = x.Organize.ChineseName,
                COOPERATION_E_NAME = x.Organize.EnglishName,
                DATE_TYPE = x.Category.Id,
                LEARN_CHINESE = x.LearnChinese.Value,
                GENDER = x.Female.Gender,
                COUNT = x.Female.Count.Value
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