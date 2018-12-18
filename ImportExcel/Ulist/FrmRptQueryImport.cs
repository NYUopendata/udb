using IP_Web.Damain.Helper.Extension;
using IP_Web.DataAccess.IP;
using IP_Web.DataAccess.Repository.DbContextFactory;
using IP_Web.Domain.System;
using IP_Web.ReportBase.ExecuteResult;
using IP_Web.Service.BaseInterface;
using IP_Web.Service.ReportVerification;
using IP_Web.Service.ReportVerification.ViewModel;
using IP_Web.Service.System;
using IP_Web.Service.Ulist;
using IP_Web.Service.Ulist.ViewModel;
using NPOI.SS.UserModel;
using NPOI.XSSF.UserModel;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Data;
using System.Data.Entity;
using System.Diagnostics;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Net;
using System.Net.Mail;
using System.Net.Sockets;
using System.Text;
using System.Text.RegularExpressions;
using System.Web;
using System.Windows.Forms;

namespace ImportExcel
{
    public partial class FrmRptQueryImport : BaseForm, ImportAction
    {
        public string strYear = string.Empty;
        public string strSemester = string.Empty;
        public string strStatus = string.Empty;
        public string UniName = string.Empty;
        public string TempUniName = string.Empty;
        public Dictionary<string, string> DynamicArgList;
        private Dictionary<string, Univerty> UniversityList;
        private List<Error> ErrorList;
        private List<string> ErrorSqlList;

        private XSSFWorkbook workbook;
        private ISheet ISheet;
        private string[] SheetNames = { "表1、學校基本資料(1)", "表2、學校基本資料(2)", "表3、學校校區資料", "表4、學院 學群資料", "表5、學系所資料 ", "表6、一系多所資料", "表7、學制資料", "表8、校長、一級行政主管、一級學術主管及各類中心主管明細資料表", "表9、學院(學群)主管明細資料表", "表10、學系所主管明細資料表", "表11、一級行政單位及一級學術單位及各類中心聘任教師", "表12、學院 學群聘任教師", "表13、學系所聘教師", "表14、一級行政單位、一級學術單位及各類中心基本資料表" };
        private string DATA_SOURCE = string.Empty;
        private string IMPORT_TYPE = string.Empty;
        private SysSequenceService Seq = new SysSequenceService();
        private List<string> lstsql = new List<string>();
        private List<string> ErrorListSql = new List<string>();

        private List<College> ErrorCollegeList = new List<College>();
        private List<Department> ErrorDepartmentList = new List<Department>();
        private List<Educationalsystem> ErrorSchoolSystemList = new List<Educationalsystem>();
        private List<Teacher> ErrorTeacherList = new List<Teacher>();
        private List<ReportImportErrorViewModel> ImportErrorList = new List<ReportImportErrorViewModel>();

        public FrmRptQueryImport()
        {
            InitializeComponent();
        }

        public FrmRptQueryImport(string strGet)
        {
            InitializeComponent();
            this.strAuto = strGet;
        }

        public class ArrayEnumerator<T> : IEnumerator<T>
        {
            public ArrayEnumerator(T[] arr)
            {
                collection = arr;
                length = arr.Length;
            }

            private readonly T[] collection;
            private int index = -1;
            private readonly int length;

            public T Current { get { return collection[index]; } }

            object IEnumerator.Current { get { return Current; } }

            public bool MoveNext()
            {
                index++; return index < length;
            }

            public void Reset()
            {
                index = -1;
            }

            public void Dispose()
            {
                /* Nothing to dispose. */
            }
        }

        public bool ProcessSummary()
        {
            Stopwatch s = new Stopwatch();
            //開始計時
            s.Start();

            OpenFileDialog openFileDialog = new OpenFileDialog
            {
                InitialDirectory = "c:\\",
                Filter = "txt files (*.txt)|*.txt|All files (*.*)|*.*",
                FilterIndex = 2,
                RestoreDirectory = true
            };
            //InitialTable();
            if (openFileDialog.ShowDialog() == DialogResult.OK)
            {
                if (!File.Exists(openFileDialog.FileName))
                {
                    return false;
                }

                FileStream fs = File.OpenRead(openFileDialog.FileName);
                if (openFileDialog.FileName.Contains("高教"))
                    DATA_SOURCE = "HEDB";
                if (openFileDialog.FileName.Contains("技專"))
                    DATA_SOURCE = "TVEDB";
                if (openFileDialog.FileName.Contains("軍校"))
                    DATA_SOURCE = "MIL";
                if (openFileDialog.FileName.Contains("第一次"))
                    IMPORT_TYPE = "FIRST";
                if (openFileDialog.FileName.Contains("第二次"))
                    IMPORT_TYPE = "SECOND";
                if (openFileDialog.FileName.Contains("第三次"))
                    IMPORT_TYPE = "THIRD";
                workbook = new XSSFWorkbook(fs);
                UniversityList = new Dictionary<string, Univerty>();
                ErrorList = new List<Error>();
                ErrorSqlList = new List<string>();
                for (int i = 0; i < SheetNames.Length; i++)
                {
                    if (i >= workbook.NumberOfSheets)
                        continue;
                    ISheet = workbook.GetSheetAt(i);

                    DataTable table = new DataTable();
                    if (ISheet == null)
                        continue;
                    //TestMthod(ISheet);
                    StudentImport(ISheet, ref table);
                }
                ImportUniversity(UniversityList);

                workbook = null;
                ISheet = null;
            }
            //停止計時
            s.Stop();
            var e = string.Format("ImportUlist It takes {0}", s.Elapsed.ToString());
            Trace.WriteLine(e);
            s.Reset();
            return true;
        }

        public bool StudentImport(ISheet ISheet, ref DataTable dt)
        {
            int startRowCnt = 1;
            string SheetName = ISheet.SheetName;
            for (int i = startRowCnt; i < ISheet.LastRowNum + 1; i++)
            {
                DataRow dr = dt.NewRow();
                IRow crow = ISheet.GetRow(i);
                IRow headerRow = ISheet.GetRow(0);
                if (crow == null)
                    break;
                switch (SheetName)
                {
                    case "學校":
                        AddUniversity(crow, headerRow);
                        break;

                    case "學校(2)":
                        Details(crow, headerRow);
                        break;

                    case "校區":
                        AddUniverArea(crow, headerRow);
                        break;

                    case "學院":
                        AddCollege(crow, headerRow);
                        break;

                    case "學系":
                        AddDeppartment(crow, headerRow);
                        break;

                    case "學制":
                        AddDeppartment_Det(crow, headerRow);
                        break;

                    case "系聘教師":
                        AddTeacher(crow, headerRow, "Teacher", "Department");
                        break;

                    case "系所主管":
                        AddTeacher(crow, headerRow, "Manager", "Department");
                        break;

                    case "院聘教師":
                        AddTeacher(crow, headerRow, "Teacher", "College");
                        break;

                    case "院聘主管":
                        AddTeacher(crow, headerRow, "Manager", "College");
                        break;

                    case "行政主管":
                        AddTeacher(crow, headerRow, "Manager", "University");
                        break;

                    case "行政教師":
                        AddTeacher(crow, headerRow, "Teacher", "University");
                        break;

                    case "行政單位":
                        AddUnit(crow, headerRow);
                        break;
                }
            }
            return true;
        }

        #region 讀取excel資料

        /// <summary>
        /// 新增學校簡史
        /// </summary>
        /// <param name="datarow"></param>
        /// <param name="headerRow"></param>
        private void AddUniversity(IRow datarow, IRow headerRow)
        {
            Univerty un = new Univerty();
            UniversityViewModel uni = new UniversityViewModel();

            un.Year = GetCellValue(datarow, headerRow, "學年度");
            un.CUSTOMIEZ_UNIVERSITY_ID = GetCellValue(datarow, headerRow, "系統定義學校PK");
            un.Univerty_ID = GetCellValue(datarow, headerRow, "學校代碼");
            un.Univerty_Name = GetCellValue(datarow, headerRow, "學校中文名稱");
            un.Eng_Univerty_Name = GetCellValue(datarow, headerRow, "學校英文名稱");

            string strBuildType = GetCellValue(datarow, headerRow, "國私立");
            switch (strBuildType)
            {
                case "Public":
                    un.BuildType = BuildType.Public;
                    break;

                case "Private":
                    un.BuildType = BuildType.Private;
                    break;

                case "國立":
                    un.BuildType = BuildType.Public;
                    break;

                case "私立":
                    un.BuildType = BuildType.Private;
                    break;
            }
            un.Uuniverty_Type = GetCellValue(datarow, headerRow, "學校類別");
            string strWebAddress = GetCellValue(datarow, headerRow, "學校網址");
            if (strWebAddress.Contains("http://") || strWebAddress.Contains("https://"))
                un.WebAddress = strWebAddress;
            else
                un.WebAddress = string.Format(@"http://{0}", strWebAddress);

            un.Comment = GetCellValue(datarow, headerRow, "學校簡史");

            if (un.Univerty_ID != string.Empty)
            {
                if (!UniversityList.Any(x => x.Key.Equals(un.CUSTOMIEZ_UNIVERSITY_ID)))
                    UniversityList.Add(un.CUSTOMIEZ_UNIVERSITY_ID, un);
            }
        }

        /// <summary>
        /// 新增沿革
        /// </summary>
        /// <param name="datarow"></param>
        /// <param name="headerRow"></param>
        private void Details(IRow datarow, IRow headerRow)
        {
            Detail obj = new Detail();

            string UniversityKey = string.Empty;
            UniversityKey = GetCellValue(datarow, headerRow, "系統定義學校PK");
            obj.UNIVERSITY_ID = GetCellValue(datarow, headerRow, "學校代碼");

            string strModify = GetCellValue(datarow, headerRow, "學校沿革");
            switch (strModify)
            {
                case "創校":
                    obj.MODFIY_TYPE = "Build";
                    break;

                case "改名":
                    obj.MODFIY_TYPE = "Modify";
                    break;

                case "改制":
                    obj.MODFIY_TYPE = "Reform";
                    break;

                case "改制科大":
                    obj.MODFIY_TYPE = "Reform";
                    obj.COMMENT = "改制科大";
                    break;

                case "校名變更":
                    obj.MODFIY_TYPE = "Modify";
                    obj.COMMENT = "校名變更";
                    break;

                case "改名科大":
                    obj.MODFIY_TYPE = "Reform";
                    obj.COMMENT = "改名科大";
                    break;

                default:
                    obj.MODFIY_TYPE = strModify.Replace("'", "''");
                    break;
            }
            string strDate = GetCellValue(datarow, headerRow, "年月");
            if (!string.IsNullOrEmpty(strDate))
            {
                DateTime HistoryDate;
                if (DateTime.TryParse(strDate, out HistoryDate))
                    obj.DATE = HistoryDate.ToString("yyyy/MM/dd");
                else
                    obj.DATE = strDate;
            }

            string strComment = GetCellValue(datarow, headerRow, "備註");
            if (!string.IsNullOrEmpty(strComment))
                obj.COMMENT = strComment;

            if (UniversityList.Any(x => x.Key.Equals(UniversityKey)))
                UniversityList[UniversityKey].AddDetail(obj);
        }

        /// <summary>
        /// 新增校區
        /// </summary>
        /// <param name="datarow"></param>
        /// <param name="headerRow"></param>
        private void AddUniverArea(IRow datarow, IRow headerRow)
        {
            Univerty_Area Area = new Univerty_Area();

            Area.CUSTOMIEZ_UNIVERSITY_ID = GetCellValue(datarow, headerRow, "系統定義學校PK");
            Area.ID = GetCellValue(datarow, headerRow, "系統定義校區PK");
            Area.Name = GetCellValue(datarow, headerRow, "校區名稱");
            string strType = GetCellValue(datarow, headerRow, "校區分類");
            switch (strType)
            {
                case "本部":
                    Area.Type = "0";
                    break;

                case "校本部":
                    Area.Type = "0";
                    break;

                case "分部":
                    Area.Type = "1";
                    break;

                case "分校":
                    Area.Type = "1";
                    break;

                case "分部/分校":
                    Area.Type = "1";
                    break;

                case "校外教學":
                    Area.Type = "2";
                    break;

                case "校區":
                    Area.Type = "3";
                    break;
            }
            Area.THIRD_DISTRICT = GetCellValue(datarow, headerRow, "第三級行政區");
            Area.Area_id = GetCellValue(datarow, headerRow, "郵遞區號");
            Area.County = GetCellValue(datarow, headerRow, "縣市別代碼");
            Area.Address = GetCellValue(datarow, headerRow, "地址");
            Area.WebAddress = GetCellValue(datarow, headerRow, "網址");
            Area.Area_Phone = GetCellValue(datarow, headerRow, "電話區碼").GetNumber().Trim().Replace("'", "''");
            Area.Phone = GetCellValue(datarow, headerRow, "電話號碼").TransferPhoneAddDash();
            string strExtension = GetCellValue(datarow, headerRow, "分機號碼");
            if (string.IsNullOrEmpty(strExtension.Replace("'", "''")))
                Area.EXTENSION = "無";
            else
                Area.EXTENSION = strExtension.Replace("'", "''");
            Area.Area_Fax = GetCellValue(datarow, headerRow, "傳真區碼").GetNumber().Trim().Replace("'", "''");
            Area.Fax = GetCellValue(datarow, headerRow, "傳真號碼").TransferPhoneAddDash();
            Area.Col_of_Leeter = GetCellValue(datarow, headerRow, "公函發送地");

            if (string.IsNullOrEmpty(Area.ID))
                Area.ID = Guid.NewGuid().ToString();
            if (UniversityList.Any(u => u.Value.CUSTOMIEZ_UNIVERSITY_ID.Equals(Area.CUSTOMIEZ_UNIVERSITY_ID)))
                UniversityList[Area.CUSTOMIEZ_UNIVERSITY_ID].AddUnivertyArea(Area.ID, Area);
            else
            {
                Console.Write(string.Format("UNIVERSITY_ID:{0};AREA_ID:{1};AREA_NAME:{2}", Area.CUSTOMIEZ_UNIVERSITY_ID, Area.Area_id, Area.Name));
            }
        }

        /// <summary>
        /// 新增學院
        /// </summary>
        /// <param name="datarow"></param>
        /// <param name="headerRow"></param>
        private void AddCollege(IRow datarow, IRow headerRow)
        {
            College objcollege = new College();
            objcollege.CUSTOMIEZ_UNIVERSITY_ID = GetCellValue(datarow, headerRow, "系統定義學校PK");
            objcollege.CUSTOMIEZ_COLLEGE_ID = GetCellValue(datarow, headerRow, "系統定義學院PK");
            objcollege.Name = GetCellValue(datarow, headerRow, "學院名稱");

            if (UniversityList.Any(x => x.Key.Equals(objcollege.CUSTOMIEZ_UNIVERSITY_ID)))
                UniversityList[objcollege.CUSTOMIEZ_UNIVERSITY_ID].CollegeList.Add(objcollege.CUSTOMIEZ_COLLEGE_ID, objcollege);
            else
            {
                AddErrorCollegeRow(objcollege);
                //ErrorCollegeList.Add(objcollege);
                //ErrorListSql.Add(AddWrongCollege(objcollege));
            }
        }

        /// <summary>
        /// 新增學院無法匯入資料紀錄
        /// </summary>
        /// <param name="obj"></param>
        /// <returns></returns>
        private string AddWrongCollege(College obj)
        {
            string Sql = string.Format(@"INSERT INTO SYS_B_COLLEGE_WRONG
(COLLEGE_KEY,COLLEGE_SERIAL_KEY
,CUSTOMIEZ_UNIVERSITY_ID,DATA_SOURCE,CUSTOMIEZ_COLLEGE_ID,COLLEGE_NAME
,ACTIVE,TRX_DATE,TRX_USER_KEY,TRX_USER_SERIAL_KEY)
VALUES('{0}','{1}','{2}','{3}','{4}','{5}','{6}','{7}','{8}','{9}')"
                , Seq.GetsysKey("SEQ_RPT"), 1
                , DATA_SOURCE, obj.CUSTOMIEZ_UNIVERSITY_ID, obj.CUSTOMIEZ_COLLEGE_ID, obj.Name
                , "Y", Seq.GetSysDateTime(), "Robot", 1);
            string Error = string.Empty;
            return Sql;
        }

        /// <summary>
        /// 行政單位、其他學術單位、各類中心
        /// </summary>
        /// <param name="datarow"></param>
        /// <param name="headerRow"></param>
        private void AddUnit(IRow datarow, IRow headerRow)
        {
            Unit objUnit = new Unit();
            objUnit.CUSTOMIEZ_UNIVERSITY_ID = GetCellValue(datarow, headerRow, "系統定義學校PK");
            objUnit.CUSTOMIEZ_UNIT_ID = GetCellValue(datarow, headerRow, "系統定義單位PK");
            objUnit.Name = GetCellValue(datarow, headerRow, "單位名稱");
            string strUnitType = GetCellValue(datarow, headerRow, "單位類型");
            switch (strUnitType.Replace("'", "''"))
            {
                case "一級學術單位":
                    objUnit.TYPE = "Science";
                    break;

                case "一級行政單位":
                    objUnit.TYPE = "Admin";
                    break;

                case "其他單位":
                    objUnit.TYPE = "Other";
                    break;

                default:
                    objUnit.TYPE = strUnitType.Replace("'", "''");
                    break;
            }
            objUnit.WEB_ADDRESS = GetCellValue(datarow, headerRow, "網址");
            objUnit.AREA_PHONE = GetCellValue(datarow, headerRow, "電話區碼").GetNumber();
            objUnit.PHONE = GetCellValue(datarow, headerRow, "電話號碼").TransferPhoneAddDash();
            string strExtension = GetCellValue(datarow, headerRow, "分機號碼");
            if (string.IsNullOrEmpty(strExtension.Replace("'", "''")))
                objUnit.EXTENSION = "無";
            else
                objUnit.EXTENSION = strExtension.Replace("'", "''");
            objUnit.AREA_FAX = GetCellValue(datarow, headerRow, "傳真區碼").GetNumber();
            objUnit.FAX = GetCellValue(datarow, headerRow, "傳真號碼").TransferPhoneAddDash();
            objUnit.E_MAIL = GetCellValue(datarow, headerRow, "電子郵件");
            string strIndependentEngage = GetCellValue(datarow, headerRow, "是否獨立聘任教師");
            switch (strIndependentEngage.Replace("'", "''"))
            {
                case "是":
                    objUnit.INDEPENDENT_ENGAGE = "Y";
                    break;

                case "否":
                    objUnit.INDEPENDENT_ENGAGE = "N";
                    break;

                default:
                    if (string.IsNullOrEmpty(strIndependentEngage.Replace("'", "''")))
                        objUnit.INDEPENDENT_ENGAGE = "無";
                    else
                        objUnit.INDEPENDENT_ENGAGE = strIndependentEngage.Replace("'", "''").ToUpper();
                    break;
            }
            string strIndependentResearch = GetCellValue(datarow, headerRow, "是否有獨立研究成效者");
            switch (strIndependentResearch.Replace("'", "''"))
            {
                case "是":
                    objUnit.INDEPENDENT_RESEARCH = "Y";
                    break;

                case "否":
                    objUnit.INDEPENDENT_RESEARCH = "N";
                    break;

                default:
                    if (string.IsNullOrEmpty(strIndependentResearch.Replace("'", "''")))
                        objUnit.INDEPENDENT_RESEARCH = "無";
                    else
                        objUnit.INDEPENDENT_RESEARCH = strIndependentResearch.Replace("'", "''").ToUpper();
                    break;
            }
            if (UniversityList.Any(x => x.Key.Equals(objUnit.CUSTOMIEZ_UNIVERSITY_ID)))
            {
                if (!UniversityList[objUnit.CUSTOMIEZ_UNIVERSITY_ID].UnitList.Any(unit => unit.Key.Equals(objUnit.CUSTOMIEZ_UNIT_ID)))
                {
                    UniversityList[objUnit.CUSTOMIEZ_UNIVERSITY_ID].UnitList.Add(objUnit.CUSTOMIEZ_UNIT_ID, objUnit);
                }
            }
        }

        /// <summary>
        /// 學系所
        /// </summary>
        /// <param name="datarow"></param>
        /// <param name="headerRow"></param>
        private void AddDeppartment(IRow datarow, IRow headerRow)
        {
            Department objDep = new Department();
            objDep.Year = GetCellValue(datarow, headerRow, "學年度");
            objDep.CUSTOMIEZ_UNIVERSITY_ID = GetCellValue(datarow, headerRow, "系統定義學校PK");
            objDep.CUSTOMIEZ_COLLEGE_ID = GetCellValue(datarow, headerRow, "系統定義學院PK");
            objDep.CUSTOMIEZ_DEPARTMENT_ID = GetCellValue(datarow, headerRow, "系統定義學系PK");
            objDep.ISCED_ID = GetCellValue(datarow, headerRow, "學系代碼");
            objDep.Department_id = GetCellValue(datarow, headerRow, "舊制學系代碼");
            objDep.Department_Name = GetCellValue(datarow, headerRow, "學系名稱");
            objDep.Web_Address = GetCellValue(datarow, headerRow, "學系網址");
            objDep.Email = GetCellValue(datarow, headerRow, "電子郵件");
            objDep.Area_Fax = GetCellValue(datarow, headerRow, "傳真區碼").GetNumber();
            string strFax = GetCellValue(datarow, headerRow, "傳真號碼");
            if (!string.IsNullOrEmpty(strFax))
                objDep.Fax = strFax.TransferPhoneAddDash();

            objDep.Area_Phone = GetCellValue(datarow, headerRow, "電話區碼").GetNumber();
            string strPhone = GetCellValue(datarow, headerRow, "電話號碼");
            if (!string.IsNullOrEmpty(strPhone))
                objDep.Phone = strPhone.TransferPhoneAddDash();
            string strExtension = GetCellValue(datarow, headerRow, "分機號碼");
            if (string.IsNullOrEmpty(strExtension))
                objDep.EXTENSION = "無";
            else
                objDep.EXTENSION = strExtension;
            bool IsAdded = false;
            if (UniversityList.Any(x => x.Key.Equals(objDep.CUSTOMIEZ_UNIVERSITY_ID)))
            {
                if (UniversityList[objDep.CUSTOMIEZ_UNIVERSITY_ID].CollegeList.Any(c => c.Key.Equals(objDep.CUSTOMIEZ_COLLEGE_ID)))
                {
                    UniversityList[objDep.CUSTOMIEZ_UNIVERSITY_ID].CollegeList[objDep.CUSTOMIEZ_COLLEGE_ID].DepartmentList.Add(objDep.CUSTOMIEZ_DEPARTMENT_ID, objDep);
                    IsAdded = true;
                }
            }
            if (!IsAdded)
            {
                AddErrorDepartmentRow(objDep);
                //ErrorDepartmentList.Add(objDep);
                //ErrorListSql.Add(AddWrongDepartment(objDep));
            }
        }

        /// <summary>
        /// 新增學系無法匯入資料紀錄
        /// </summary>
        /// <param name="obj">Department</param>
        /// <returns></returns>
        private string AddWrongDepartment(Department obj)
        {
            string Sql = string.Format(@"INSERT INTO SYS_B_DEPARTMENT_WRONG
(DEPARTMENT_KEY,DEPARTMENT_SERIAL_KEY
,DATA_SOURCE
,CUSTOMIEZ_UNIVERSITY_ID,CUSTOMIEZ_COLLEGE_ID,CUSTOMIEZ_DEPARTMENT_ID
,DEPARTMENT_ID,DEPARTMENT_NAME
,E_MAIL,AREA_FAX_NUMBER,FAX,AREA_PHONE_NUMBER,PHONE,EXTENSION,WEB_ADDRESS,ACTIVE,TRX_DATE,TRX_USER_KEY,TRX_USER_SERIAL_KEY)
VALUES('{0}','{1}','{2}','{3}','{4}','{5}','{6}','{7}','{8}','{9}','{10}','{11}','{12}','{13}','{14}','{15}','{16}','{17}','{18}')"
                , Seq.GetsysKey("SEQ_RPT"), 1
                , DATA_SOURCE
                , obj.CUSTOMIEZ_UNIVERSITY_ID, obj.CUSTOMIEZ_COLLEGE_ID, obj.CUSTOMIEZ_DEPARTMENT_ID
                , obj.Department_id, obj.Department_Name
                , obj.Email, obj.Area_Fax, obj.Fax, obj.Area_Phone, obj.Phone, obj.EXTENSION, obj.Web_Address
                , "Y", Seq.GetSysDateTime(), "Robot", 1);
            return Sql;
        }

        /// <summary>
        /// 新增學制
        /// </summary>
        /// <param name="datarow"></param>
        /// <param name="headerRow"></param>
        private void AddDeppartment_Det(IRow datarow, IRow headerRow)
        {
            Educationalsystem objedu = new Educationalsystem();
            string School = string.Empty;
            string Area = string.Empty;
            string Collegeid = string.Empty;
            string Departmentid = string.Empty;
            objedu.CUSTOMIEZ_UNIVERSITY_ID = GetCellValue(datarow, headerRow, "系統定義學校PK");
            Area = GetCellValue(datarow, headerRow, "系統定義校區PK");
            objedu.CUSTOMIEZ_COLLEGE_ID = GetCellValue(datarow, headerRow, "系統定義學院PK");
            objedu.CUSTOMIEZ_DEPARTMENT_ID = GetCellValue(datarow, headerRow, "系統定義學系PK");
            objedu.System_id = Public.GetSchoolSystembyDataBaseCode(GetCellValue(datarow, headerRow, "學制代碼"));
            objedu.Class_Name = GetCellValue(datarow, headerRow, "班別名稱");
            objedu.System_Name = GetCellValue(datarow, headerRow, "學制名稱");
            try
            {
                objedu.Required_Credit = decimal.Parse(GetCellValue(datarow, headerRow, "畢業學分"));
            }
            catch (Exception ex)
            {
            }
            objedu.Required_Year = decimal.Parse(GetCellValue(datarow, headerRow, "一般修業年限"));
            objedu.Max_Required_Year = decimal.Parse(GetCellValue(datarow, headerRow, "最高修業年限"));
            string strSystemStatus = GetCellValue(datarow, headerRow, "學制狀態");
            switch (strSystemStatus)
            {
                case "正常":
                    objedu.Stop = "Y";
                    break;

                case "停招":
                    objedu.Stop = "N";
                    break;

                default:
                    objedu.Stop = strSystemStatus;
                    break;
            }
            objedu.Comment = GetCellValue(datarow, headerRow, "補充說明");

            bool SystemNotFind = false;
            if (!string.IsNullOrEmpty(objedu.CUSTOMIEZ_UNIVERSITY_ID))
            {
                if (UniversityList.Any(x => x.Key.Equals(objedu.CUSTOMIEZ_UNIVERSITY_ID)))
                {
                    if (UniversityList[objedu.CUSTOMIEZ_UNIVERSITY_ID].CollegeList.Any(c => c.Key.Equals(objedu.CUSTOMIEZ_COLLEGE_ID)))
                    {
                        if (UniversityList[objedu.CUSTOMIEZ_UNIVERSITY_ID].CollegeList[objedu.CUSTOMIEZ_COLLEGE_ID].DepartmentList.Any(d => d.Key.Equals(objedu.CUSTOMIEZ_DEPARTMENT_ID)))
                        {
                            if (UniversityList[objedu.CUSTOMIEZ_UNIVERSITY_ID].CollegeList[objedu.CUSTOMIEZ_COLLEGE_ID].DepartmentList[objedu.CUSTOMIEZ_DEPARTMENT_ID]
                        .SystemList.Any(system => system.System_id.Equals(objedu.System_id) && system.Class_Name.Equals(objedu.Class_Name)))
                            {
                                AddWrongSystem(objedu, "重複資料列");
                                SystemNotFind = true;
                            }
                            else
                            {
                                UniversityList[objedu.CUSTOMIEZ_UNIVERSITY_ID].CollegeList[objedu.CUSTOMIEZ_COLLEGE_ID].DepartmentList[objedu.CUSTOMIEZ_DEPARTMENT_ID].SystemList.Add(objedu);
                                SystemNotFind = true;
                            }
                        }
                    }
                }
            }
            if (!SystemNotFind)
            {
                objedu.Comment = "無法匯入資料列";
                AddErrorSchoolSystemRow(objedu);
                //ErrorSchoolSystemList.Add(objedu);
                //ErrorListSql.Add(AddWrongSystem(objedu, "無法匯入資料列"));
            }
        }

        /// <summary>
        /// 新增學制資料無法匯入
        /// </summary>
        /// <param name="objedu"></param>
        /// <param name="ErrorMessage"></param>
        /// <returns></returns>
        private string AddWrongSystem(Educationalsystem objedu, string ErrorMessage)
        {
            string Sql = string.Format(@"INSERT INTO SYS_B_DEP_DET_WRONG
(DET_WRONG_KEY,DET_WRONG_SERIAL_KEY
,DATA_SOURCE
,CUSTOMIEZ_UNIVERSITY_ID,CUSTOMIEZ_COLLEGE_ID,CUSTOMIEZ_DEPARTMENT_ID
,DEP_DET_ID,DEP_CLASS_NAME,DEP_DET_NAME
,STATUS,DEGREE,TOTAL_CLASS,MAX_REQUIRED_CREDIT,REQUIRED_CREDIT,MAX_REQUIRED_YEAR,REQUIRED_YEAR,COMMENT,ACTIVE,TRX_DATE,TRX_USER_KEY,TRX_USER_SERIAL_KEY)
VALUES('{0}','{1}','{2}','{3}','{4}','{5}','{6}','{7}','{8}','{9}','{10}','{11}','{12}','{13}','{14}','{15}','{16}','{17}','{18}','{19}','{20}')"
                , Seq.GetsysKey("SEQ_RPT"), 1
                , DATA_SOURCE
                , objedu.CUSTOMIEZ_UNIVERSITY_ID, objedu.CUSTOMIEZ_COLLEGE_ID, objedu.CUSTOMIEZ_DEPARTMENT_ID
                , objedu.System_id, objedu.Class_Name, objedu.System_Name
                , objedu.Stop, objedu.System_id, 0, objedu.Required_Credit, objedu.Required_Credit, objedu.Max_Required_Year, objedu.Required_Year, ErrorMessage
                , "Y", Seq.GetSysDateTime(), "Robot", 1);
            return Sql;
        }

        /// <summary>
        ///教師
        /// </summary>
        /// <param name="datarow"></param>
        /// <param name="headerRow"></param>
        /// <param name="TeacherType"></param>
        private void AddTeacher(IRow datarow, IRow headerRow, string TeacherType, string Unit)
        {
            Teacher objTeacher = new Teacher();
            string School = string.Empty;
            string Area = string.Empty;
            string Collegeid = string.Empty;
            string Departmentid = string.Empty;

            objTeacher.YEAR = GetCellValue(datarow, headerRow, "學年度");
            objTeacher.CUSTOMIEZ_UNIVERSITY_ID = GetCellValue(datarow, headerRow, "系統定義學校PK");
            objTeacher.CUSTOMIEZ_COLLEGE_ID = GetCellValue(datarow, headerRow, "系統定義學院PK");
            objTeacher.CUSTOMIEZ_COLLEGE_NAME = GetCellValue(datarow, headerRow, "學院名稱");

            objTeacher.Office = GetCellValue(datarow, headerRow, "系統定義行政單位PK");
            objTeacher.CUSTOMIEZ_UNIT_ID = GetCellValue(datarow, headerRow, "系統定義行政單位PK");
            objTeacher.CUSTOMIEZ_UNIT_NAME = GetCellValue(datarow, headerRow, "系統定義行政單位PK");

            objTeacher.CUSTOMIEZ_DEPARTMENT_ID = GetCellValue(datarow, headerRow, "系統定義學系PK");
            objTeacher.CUSTOMIEZ_DEPARTMENT_NAME = GetCellValue(datarow, headerRow, "學系名稱");

            objTeacher.Type = TeacherType;
            objTeacher.CUSTOMIEZ_TEACHER_ID = GetCellValue(datarow, headerRow, "系統定義教師PK");
            string TeacherName = GetCellValue(datarow, headerRow, "教師姓名");
            if (TeacherName.IsChinese())
            {
                if (TeacherName.Trim().Contains("&#"))
                    TeacherName.Replace("'", "''").HtmlDecodeGenerateCorrectChineseWord();
                else
                    objTeacher.Name = TeacherName.Replace("'", "''");
            }
            else
                objTeacher.Name = TeacherName.Replace("'", "''");

            string Gender = GetCellValue(datarow, headerRow, "性別");
            switch (Gender.Replace("'", "''"))
            {
                case "男":
                    objTeacher.Gender = "Male";
                    break;

                case "女":
                    objTeacher.Gender = "Fmale";
                    break;

                default:
                    objTeacher.Gender = Gender.Replace("'", "''");
                    break;
            }

            objTeacher.Employedstate = GetCellValue(datarow, headerRow, "任職狀態");
            objTeacher.Organ = GetCellValue(datarow, headerRow, "單位名稱");
            objTeacher.Job_Title = GetCellValue(datarow, headerRow, "職稱");
            objTeacher.IS_REGULAR = GetCellValue(datarow, headerRow, "專兼任");
            string strExpertise = GetCellValue(datarow, headerRow, "學術專長及研究");
            char[] TrimChar = { '；', '、', ',', '.' };
            string Expertise = string.Empty;
            Expertise = strExpertise.TrimEnd(TrimChar);
            objTeacher.Expertise = Expertise.Replace("'", "''");

            objTeacher.EducationSchool = GetCellValue(datarow, headerRow, "最高學歷學校");
            objTeacher.EducationDepartment = GetCellValue(datarow, headerRow, "最高學歷學系");
            objTeacher.Education_Rank = GetCellValue(datarow, headerRow, "最高學歷");
            objTeacher.Office = GetCellValue(datarow, headerRow, "辦公室");
            objTeacher.Area_Phone = GetCellValue(datarow, headerRow, "電話區碼").GetNumber();

            string strphone = GetCellValue(datarow, headerRow, "電話號碼");
            if (!string.IsNullOrEmpty(strphone))
                objTeacher.Phone = strphone.TransferPhoneAddDash();

            objTeacher.Extension = GetCellValue(datarow, headerRow, "分機號碼");
            objTeacher.Area_Fax = GetCellValue(datarow, headerRow, "傳真區碼");

            string strfax = GetCellValue(datarow, headerRow, "傳真號碼");
            if (!string.IsNullOrEmpty(strphone))
                objTeacher.Fax = strfax.TransferPhoneAddDash();

            objTeacher.Email = GetCellValue(datarow, headerRow, "電子郵件信箱");

            string strRank = GetCellValue(datarow, headerRow, "聘書職級");
            switch (strRank.Replace("'", "''"))
            {
                case "教授":
                    objTeacher.Rank = "1";
                    break;

                case "副教授":
                    objTeacher.Rank = "2";
                    break;

                case "助理教授":
                    objTeacher.Rank = "3";
                    break;

                case "講師":
                    objTeacher.Rank = "4";
                    break;

                case "86年03月21日前之助教":
                    objTeacher.Rank = "5";
                    break;

                case "軍護教師":
                    objTeacher.Rank = "6";
                    break;

                case "運動教練":
                    objTeacher.Rank = "7";
                    break;

                default:
                    objTeacher.Rank = strRank.Replace("'", "''");
                    break;
            }

            objTeacher.TRANSFER = GetCellValue(datarow, headerRow, "借調");
            string strIsAgent = GetCellValue(datarow, headerRow, "是否代理");
            switch (strIsAgent)
            {
                case "是":
                    objTeacher.IS_AGENT = "Y";
                    break;

                case "否":
                    objTeacher.IS_AGENT = "N";
                    break;

                case "NULL":
                    objTeacher.IS_AGENT = "N";
                    break;

                default:
                    objTeacher.IS_AGENT = strIsAgent;
                    break;
            }
            string AgentName = GetCellValue(datarow, headerRow, "代理人姓名");
            objTeacher.AGENT_NAME = AgentName == string.Empty ? "無" : AgentName;

            bool Teacher_Not_Find = false;
            if (Unit.Equals("Department"))
            {
                if (string.IsNullOrEmpty(objTeacher.CUSTOMIEZ_TEACHER_ID))
                    objTeacher.CUSTOMIEZ_TEACHER_ID = Guid.NewGuid().ToString();
                if (UniversityList.ContainsKey(objTeacher.CUSTOMIEZ_UNIVERSITY_ID))
                {
                    if (UniversityList[objTeacher.CUSTOMIEZ_UNIVERSITY_ID].CollegeList.Any(c => c.Key.Equals(objTeacher.CUSTOMIEZ_COLLEGE_ID)))
                    {
                        if (UniversityList[objTeacher.CUSTOMIEZ_UNIVERSITY_ID].CollegeList[objTeacher.CUSTOMIEZ_COLLEGE_ID].DepartmentList.Any(d => d.Key.Equals(objTeacher.CUSTOMIEZ_DEPARTMENT_ID)))
                        {
                            UniversityList[objTeacher.CUSTOMIEZ_UNIVERSITY_ID].CollegeList[objTeacher.CUSTOMIEZ_COLLEGE_ID].DepartmentList[objTeacher.CUSTOMIEZ_DEPARTMENT_ID].TeacherList.Add(objTeacher);
                            Teacher_Not_Find = true;
                        }
                    }
                }
                if (!Teacher_Not_Find)
                {
                    AddErrorTeacherRow(objTeacher, GetPeriod(objTeacher.YEAR));
                    //ErrorTeacherList.Add(objTeacher);
                    //ErrorListSql.Add(AddWrongTeacher(objTeacher));
                }
            }
            if (Unit.Equals("College"))
            {
                if (string.IsNullOrEmpty(objTeacher.CUSTOMIEZ_TEACHER_ID))
                    objTeacher.CUSTOMIEZ_TEACHER_ID = Guid.NewGuid().ToString();
                if (UniversityList.ContainsKey(objTeacher.CUSTOMIEZ_UNIVERSITY_ID))
                {
                    if (UniversityList[objTeacher.CUSTOMIEZ_UNIVERSITY_ID].CollegeList.Any(c => c.Key.Equals(objTeacher.CUSTOMIEZ_COLLEGE_ID)))
                    {
                        UniversityList[objTeacher.CUSTOMIEZ_UNIVERSITY_ID].CollegeList[objTeacher.CUSTOMIEZ_COLLEGE_ID].TeacherList.Add(objTeacher);
                        Teacher_Not_Find = true;
                    }
                }
                if (!Teacher_Not_Find)
                {
                    AddErrorTeacherRow(objTeacher, GetPeriod(objTeacher.YEAR));
                    //ErrorTeacherList.Add(objTeacher);
                    //ErrorListSql.Add(AddWrongTeacher(objTeacher));
                }
            }
            if (Unit.Equals("University"))
            {
                if (string.IsNullOrEmpty(objTeacher.CUSTOMIEZ_TEACHER_ID))
                    objTeacher.CUSTOMIEZ_TEACHER_ID = Guid.NewGuid().ToString();
                if (UniversityList.ContainsKey(objTeacher.CUSTOMIEZ_UNIVERSITY_ID))
                {
                    UniversityList[objTeacher.CUSTOMIEZ_UNIVERSITY_ID].TeacherList.Add(objTeacher);
                }
                else
                {
                    AddErrorTeacherRow(objTeacher, GetPeriod(objTeacher.YEAR));
                    //ErrorTeacherList.Add(objTeacher);
                    //ErrorListSql.Add(AddWrongTeacher(objTeacher));
                }
            }
        }

        private string GetCellValue(IRow datarow, IRow headerRow, string HeaderColumnName)
        {
            string Value = string.Empty;
            try
            {
                if (headerRow.Cells.Any(x => x.RichStringCellValue.String.Trim().Equals(HeaderColumnName)))
                {
                    int ColumnIndex = headerRow.Cells.Where(x => x.RichStringCellValue.String.Trim().Equals(HeaderColumnName)).FirstOrDefault().ColumnIndex;
                    if (ColumnIndex < datarow.Cells.Count)
                        Value = datarow.GetCell(ColumnIndex).ToString().Trim().Replace("'", "''"); ;
                }
            }
            catch (Exception ex)
            {
            }
            return Value;
        }

        private string IsRegular(string Values)
        {
            string postion = string.Empty;
            switch (Values)
            {
                case "專任":
                    postion = "Full";
                    break;

                case "兼任":
                    postion = "Part";
                    break;

                default:
                    postion = Values;
                    break;
            }
            return postion;
        }

        private string AddWrongTeacher(Teacher objTeacher)
        {
            string Year = Agent_Conn.ActiveucClient.GetDataReader(string.Format(@"    SELECT PERIOD_KEY FROM SYS_B_PERIOD WHERE YEAR='{0}' AND SEMESTER=2", objTeacher.YEAR), "").Rows[0]["PERIOD_KEY"].ToString();
            string Sql = string.Format(@"INSERT INTO SYS_B_TEACHER_WRONG
(TEACHER_WRONG_KEY
,TEACHER_WRONG_SERIAL_KEY
,RPT_MST_KEY
,DATA_SOURCE
,CUSTOMIEZ_UNIVERSITY_ID
,CUSTOMIEZ_COLLEGE_ID
,CUSTOMIEZ_DEPARTMENT_ID
,CUSTOMIEZ_TEACHER_ID
,TEACHER_TYPE
,TEACHER_NAME
,JOB_TITLE
,RANK
,ORGAN
,EXPERTISE,EDUCATION_SCHOOL,EDUCATION_DEPARTMENT
,EDUCATION_RANK,OFFICE,AREA_PHONE_NUMBER,PHONE,EXTENSION,AREA_FAX_NUMBER,FAX,EMAIL,TRANSFER,COMMENT
,ACTIVE,TRX_DATE,TRX_USER_KEY,TRX_USER_SERIAL_KEY
,GENDER,EMPLOYED_STATE
,CUSTOMIEZ_UNIT_ID
,CUSTOMIEZ_UNIT_NAME
,CUSTOMIEZ_COLLEGE_NAME
,CUSTOMIEZ_DEPARTMENT_NAME
)
VALUES(N'{0}',N'{1}',N'{2}',N'{3}',N'{4}',N'{5}',N'{6}',N'{7}',N'{8}',N'{9}',N'{10}'
,N'{11}',N'{12}',N'{13}',N'{14}',N'{15}',N'{16}',N'{17}',N'{18}',N'{19}',N'{20}'
,N'{21}',N'{22}',N'{23}',N'{24}',N'{25}',N'{26}',N'{27}',N'{28}',N'{29}',N'{30}',N'{31}'
,N'{32}',N'{33}',N'{34}',N'{35}'
)"
                , Seq.GetsysKey("SEQ_RPT"), 1, Year
                , DATA_SOURCE
                , objTeacher.CUSTOMIEZ_UNIVERSITY_ID, objTeacher.CUSTOMIEZ_COLLEGE_ID
                , objTeacher.CUSTOMIEZ_DEPARTMENT_ID
                , objTeacher.CUSTOMIEZ_TEACHER_ID, objTeacher.Type, objTeacher.Name
                , objTeacher.Job_Title, objTeacher.Rank, objTeacher.Organ, objTeacher.Expertise, objTeacher.EducationSchool, objTeacher.EducationDepartment, objTeacher.Education_Rank, objTeacher.Office
                , objTeacher.Area_Phone, objTeacher.Phone, objTeacher.Extension, objTeacher.Area_Fax, objTeacher.Fax, objTeacher.Email, objTeacher.TRANSFER
                , "無法匯入資料"
                , "Y", Seq.GetSysDateTime(), "Robot", 1, objTeacher.Gender
                , objTeacher.Employedstate, objTeacher.CUSTOMIEZ_UNIT_ID, objTeacher.CUSTOMIEZ_UNIT_NAME
                , objTeacher.CUSTOMIEZ_COLLEGE_NAME, objTeacher.CUSTOMIEZ_DEPARTMENT_NAME);
            return Sql;
        }

        #endregion 讀取excel資料

        private bool CheckPhoneNumber(string AreaNumber, string Number)
        {
            bool Format = false;
            if (string.IsNullOrEmpty(AreaNumber) && string.IsNullOrEmpty(Number))
                return Format;
            if (!string.IsNullOrEmpty(AreaNumber))
            {
                if (AreaNumber.Contains("無") || Number.Contains("無"))
                    return true;
            }
            if (!string.IsNullOrEmpty(Number))
            {
                if (Number.Contains("無"))
                    return true;
            }
            if (Number.Contains("轉"))
                Number = Number.Substring(0, Number.IndexOf("轉"));
            switch (AreaNumber)
            {
                case "02":
                    if (Number.Replace("-", "").Length == 8) Format = true;
                    break;

                case "03":
                    if (Number.Replace("-", "").Length == 7) Format = true;
                    break;

                case "037":
                    if (Number.Replace("-", "").Length == 6) Format = true;
                    break;

                case "04":
                    if (Number.StartsWith("2") || Number.StartsWith("3"))
                        if (Number.Replace("-", "").Length == 8) Format = true;
                    if (Number.StartsWith("7") || Number.StartsWith("8"))
                        if (Number.Replace("-", "").Length == 7) Format = true;
                    break;

                case "049":
                    if (Number.Replace("-", "").Length == 7) Format = true;
                    break;

                case "05":
                    if (Number.Replace("-", "").Length == 7) Format = true;
                    break;

                case "06":
                    if (Number.Replace("-", "").Length == 7) Format = true;
                    break;

                case "07":
                    if (Number.Replace("-", "").Length == 7) Format = true;
                    break;

                case "089":
                    if (Number.Replace("-", "").Length == 6) Format = true;
                    break;

                case "08":
                    if (Number.Replace("-", "").Length == 7) Format = true;
                    break;

                case "082":
                    if (Number.Replace("-", "").Length == 6) Format = true;
                    break;
            }
            return Format;
        }

        public bool IsValid(string emailaddress)
        {
            if (string.IsNullOrEmpty(emailaddress))
                return false;
            if (emailaddress.Contains("無"))
                return true;
            try
            {
                MailAddress m = new MailAddress(emailaddress);

                return true;
            }
            catch (FormatException)
            {
                return false;
            }
        }

        public bool IsValidEmail(string Email)
        {
            bool IsValid = false;
            if (String.IsNullOrEmpty(Email))
                return false;
            string pattern = @"[a-z0-9!#$%&'*+/=?^_`{|}~-]+(?:\.[a-z0-9!#$%&'*+/=?^_`{|}~-]+)*@(?:[a-z0-9](?:[a-z0-9-]*[a-z0-9])?\.)+[a-z0-9](?:[a-z0-9-]*[a-z0-9])?";
            Regex reg = new Regex(pattern, RegexOptions.Compiled | RegexOptions.IgnoreCase);
            if (!reg.IsMatch(Email))
                return IsValid = false;
            return IsValid;
        }

        private bool WebSiteIsValid(string website)
        {
            return Uri.TryCreate(website, UriKind.Absolute, out Uri result);
            //bool IsValid = true;
            //string pattern = @"^(http|https|ftp|)\://|[a-zA-Z0-9\-\.]+\.[a-zA-Z](:[a-zA-Z0-9]*)?/?([a-zA-Z0-9\-\._\?\,\'/\\\+&amp;%\$#\=~])*[^\.\,\)\(\s]$";
            //Regex reg = new Regex(pattern, RegexOptions.Compiled | RegexOptions.IgnoreCase);
            //if (!reg.IsMatch(website))
            //    return IsValid = false;
            //return IsValid;
        }

        private int KeyIndex = 0;

        private string GetKey(string[] KeyList)
        {
            string Key = string.Empty;
            try
            {
                Key = KeyList[KeyIndex];
            }
            catch (Exception ex)
            {
            }

            KeyIndex++;
            return Key;
        }

        public DataTable InsertUniversityDataTable { get; set; }

        public DataTable University()
        {
            DataTable obj = new DataTable();
            obj.TableName = "SYS_B_UNIVERSITY";
            obj.Columns.Add("UNIVERSITY_KEY");
            obj.Columns.Add("UNIVERSITY_SERIAL_KEY", typeof(int));
            obj.Columns.Add("RPT_MST_KEY");
            obj.Columns.Add("CUSTOMIEZ_UNIVERSITY_ID");
            obj.Columns.Add("UNIVERSITY_ID");
            obj.Columns.Add("UNIVERSITY_TYPE");
            obj.Columns.Add("UNIVERSITY_KIND");
            obj.Columns.Add("UNIVERSITY_SORT");
            obj.Columns.Add("IMPORT_TYPE");
            obj.Columns.Add("UNIVERSITY_NAME");
            obj.Columns.Add("SHORT_NAME");
            obj.Columns.Add("ENGLISH_NAME");
            obj.Columns.Add("WEB_ADDRESS");
            obj.Columns.Add("COMMENT");
            obj.Columns.Add("ACTIVE");
            obj.Columns.Add("TRX_DATE");
            obj.Columns.Add("TRX_USER_KEY");
            obj.Columns.Add("TRX_USER_SERIAL_KEY", typeof(int));
            DataColumn dc = obj.Columns.Add("RPT_SEQ", typeof(int));
            dc.AutoIncrement = true;
            return obj;
        }

        public void AddUniversityRow(Univerty objuniversity, string UniversityKey, string PeriodKey)
        {
            if (InsertUniversityDataTable is null)
                InsertUniversityDataTable = University();
            DataRow drnew = InsertUniversityDataTable.NewRow();
            drnew["UNIVERSITY_KEY"] = UniversityKey;
            drnew["UNIVERSITY_SERIAL_KEY"] = 1;
            drnew["RPT_MST_KEY"] = PeriodKey;
            drnew["CUSTOMIEZ_UNIVERSITY_ID"] = objuniversity.CUSTOMIEZ_UNIVERSITY_ID;
            drnew["UNIVERSITY_ID"] = objuniversity.Univerty_ID;
            if (objuniversity.Uuniverty_Type.Contains("大學"))
                objuniversity.Uuniverty_Type = "Reg";
            if (objuniversity.Uuniverty_Type.Contains("技職"))
                objuniversity.Uuniverty_Type = "Tech";
            if (objuniversity.Univerty_ID.Contains("R"))
                objuniversity.Uuniverty_Type = "Rel";
            if (objuniversity.Univerty_Name.Contains("空中"))
                objuniversity.Uuniverty_Type = "Air";
            drnew["UNIVERSITY_TYPE"] = objuniversity.Uuniverty_Type;
            drnew["UNIVERSITY_KIND"] = objuniversity.BuildType;
            string Sort = string.Empty;
            if (objuniversity.Univerty_Name.Contains("大學"))
                Sort = "Uni";
            if (objuniversity.Univerty_Name.Contains("學院"))
                Sort = "Col";
            if (objuniversity.Univerty_Name.Contains("專科"))
                Sort = "Tra";
            drnew["UNIVERSITY_SORT"] = Sort;
            drnew["IMPORT_TYPE"] = IMPORT_TYPE;
            drnew["UNIVERSITY_NAME"] = objuniversity.Univerty_Name;
            drnew["SHORT_NAME"] = string.Empty;
            drnew["ENGLISH_NAME"] = objuniversity.Eng_Univerty_Name;
            drnew["WEB_ADDRESS"] = objuniversity.WebAddress;
            drnew["COMMENT"] = objuniversity.Comment;
            drnew["ACTIVE"] = Public.YN.N.ToString();
            drnew["TRX_DATE"] = IPEntities.GetSysDateTime();
            drnew["TRX_USER_KEY"] = "Robot";
            drnew["TRX_USER_SERIAL_KEY"] = 1;
            InsertUniversityDataTable.Rows.Add(drnew);
        }

        public DataTable InsertUniversityDetailDataTable { get; set; }

        public DataTable UniversityDetial()
        {
            DataTable obj = new DataTable();
            obj.TableName = "SYS_B_UNIVERSITY_DETAIL";
            obj.Columns.Add("DETAIL_KEY");
            obj.Columns.Add("DETAIL_SERIAL_KEY", typeof(int));
            obj.Columns.Add("UNIVERSITY_KEY");
            obj.Columns.Add("MODFIY_TYPE");
            obj.Columns.Add("DATE");
            obj.Columns.Add("COMMENT");
            obj.Columns.Add("ACTIVE");
            obj.Columns.Add("TRX_DATE");
            obj.Columns.Add("TRX_USER_KEY");
            obj.Columns.Add("TRX_USER_SERIAL_KEY", typeof(int));
            DataColumn dc = obj.Columns.Add("RPT_SEQ", typeof(int));
            dc.AutoIncrement = true;
            return obj;
        }

        public void AddUniversityDetailRow(Detail objDetail, string UniversityKey, string DetailKey)
        {
            if (InsertUniversityDetailDataTable is null)
                InsertUniversityDetailDataTable = UniversityDetial();
            DataRow drnew = InsertUniversityDetailDataTable.NewRow();
            drnew["DETAIL_KEY"] = DetailKey;
            drnew["DETAIL_SERIAL_KEY"] = 1;
            drnew["UNIVERSITY_KEY"] = UniversityKey;
            drnew["MODFIY_TYPE"] = objDetail.MODFIY_TYPE;
            drnew["DATE"] = objDetail.DATE;
            drnew["COMMENT"] = objDetail.COMMENT;
            drnew["ACTIVE"] = Public.YN.N.ToString();
            drnew["TRX_DATE"] = IPEntities.GetSysDateTime();
            drnew["TRX_USER_KEY"] = "Robot";
            drnew["TRX_USER_SERIAL_KEY"] = 1;
            InsertUniversityDetailDataTable.Rows.Add(drnew);
        }

        public DataTable InsertUniversityAreaDataTable { get; set; }

        public DataTable UniversityArea()
        {
            DataTable obj = new DataTable();
            obj.TableName = "SYS_B_UNIVERSITY_AREA";
            obj.Columns.Add("UNIVERSITY_AREA_KEY");
            obj.Columns.Add("UNIVERSITY_AREA_SERIAL_KEY", typeof(int));
            obj.Columns.Add("UNIVERSITY_KEY");
            obj.Columns.Add("AREA_NAME");
            obj.Columns.Add("UNIVERSITY_TYPE");
            obj.Columns.Add("ADDRESS_NUMBER");
            obj.Columns.Add("ADDRESS");
            obj.Columns.Add("AREA_PHONE_NUMBER");
            obj.Columns.Add("PHONE");
            obj.Columns.Add("WEB_ADDRESS");
            obj.Columns.Add("AREA_FAX_NUMBER");
            obj.Columns.Add("FAX");
            obj.Columns.Add("EXTENSION");
            obj.Columns.Add("COUNTY_ID");
            obj.Columns.Add("COL_OF_LEETER");
            obj.Columns.Add("ACTIVE");
            obj.Columns.Add("TRX_DATE");
            obj.Columns.Add("TRX_USER_KEY");
            obj.Columns.Add("TRX_USER_SERIAL_KEY", typeof(int));
            DataColumn dc = obj.Columns.Add("RPT_SEQ", typeof(int));
            dc.AutoIncrement = true;
            obj.Columns.Add("THIRD_DISTRICT");
            return obj;
        }

        public void AddUniversityAreaRow(Univerty_Area Area, string UniversityKey)
        {
            if (InsertUniversityAreaDataTable is null)
                InsertUniversityAreaDataTable = UniversityArea();
            DataRow drnew = InsertUniversityAreaDataTable.NewRow();
            drnew["UNIVERSITY_AREA_KEY"] = Area.Area_key;
            drnew["UNIVERSITY_AREA_SERIAL_KEY"] = 1;
            drnew["UNIVERSITY_KEY"] = UniversityKey;
            drnew["AREA_NAME"] = Area.Name;
            drnew["UNIVERSITY_TYPE"] = Area.Type;
            drnew["ADDRESS_NUMBER"] = Area.Area_id;
            drnew["ADDRESS"] = Area.Address;
            drnew["AREA_PHONE_NUMBER"] = Area.Area_Phone;
            drnew["PHONE"] = Area.Phone;
            drnew["WEB_ADDRESS"] = Area.WebAddress;
            drnew["AREA_FAX_NUMBER"] = Area.Area_Fax;
            drnew["FAX"] = Area.Fax;
            drnew["EXTENSION"] = Area.EXTENSION;
            drnew["COUNTY_ID"] = Area.County;
            drnew["COL_OF_LEETER"] = Area.Col_of_Leeter;
            drnew["ACTIVE"] = Public.YN.N.ToString();
            drnew["TRX_DATE"] = IPEntities.GetSysDateTime();
            drnew["TRX_USER_KEY"] = "Robot";
            drnew["TRX_USER_SERIAL_KEY"] = 1;
            drnew["THIRD_DISTRICT"] = Area.THIRD_DISTRICT;
            InsertUniversityAreaDataTable.Rows.Add(drnew);
        }

        public DataTable UniversityTeacher()
        {
            DataTable obj = new DataTable();
            obj.TableName = "SYS_B_UNI_TEA";
            obj.Columns.Add("UNI_TEA_KEY");
            obj.Columns.Add("UNI_TEA_SERIAL_KEY", typeof(int));
            obj.Columns.Add("UNIVERSITY_KEY");
            obj.Columns.Add("TEACHER_KEY");
            obj.Columns.Add("REGULAR");
            obj.Columns.Add("ACTIVE");
            obj.Columns.Add("TRX_DATE");
            obj.Columns.Add("TRX_USER_KEY");
            obj.Columns.Add("TRX_USER_SERIAL_KEY", typeof(int));
            DataColumn dc = obj.Columns.Add("RPT_SEQ", typeof(int));
            dc.AutoIncrement = true;
            return obj;
        }

        public DataTable InsertUniversityTeacherDataTable { get; set; }

        public void AddUniversityTeacherRow(Teacher objTeacher, string UniversityKey, string UniversityTeacherKey)
        {
            if (InsertUniversityTeacherDataTable is null)
                InsertUniversityTeacherDataTable = UniversityTeacher();
            DataRow drnew = InsertUniversityTeacherDataTable.NewRow();
            drnew["UNI_TEA_KEY"] = UniversityTeacherKey;
            drnew["UNI_TEA_SERIAL_KEY"] = 1;
            drnew["UNIVERSITY_KEY"] = UniversityKey;
            drnew["TEACHER_KEY"] = objTeacher.TeacherKey;
            drnew["REGULAR"] = objTeacher.IS_REGULAR;
            drnew["ACTIVE"] = Public.YN.N.ToString();
            drnew["TRX_DATE"] = IPEntities.GetSysDateTime();
            drnew["TRX_USER_KEY"] = "Robot";
            drnew["TRX_USER_SERIAL_KEY"] = 1;
            InsertUniversityTeacherDataTable.Rows.Add(drnew);
        }

        public DataTable Unit()
        {
            DataTable obj = new DataTable();
            obj.TableName = "SYS_B_UNIT";
            DataColumn dc = obj.Columns.Add("RPT_SEQ", typeof(int));
            dc.AutoIncrement = true;
            obj.Columns.Add("UNIT_KEY");
            obj.Columns.Add("UNIT_SERIAL_KEY", typeof(int));
            obj.Columns.Add("UNIVERSITY_KEY");
            obj.Columns.Add("CUSTOMIEZ_UNIT_ID");
            obj.Columns.Add("UNIT_NAME");
            obj.Columns.Add("UNIT_TYPE");
            obj.Columns.Add("E_MAIL");
            obj.Columns.Add("AREA_FAX_NUMBER");
            obj.Columns.Add("FAX");
            obj.Columns.Add("AREA_PHONE_NUMBER");
            obj.Columns.Add("PHONE");
            obj.Columns.Add("EXTENSION");
            obj.Columns.Add("WEB_ADDRESS");
            obj.Columns.Add("INDEPENDENT_ENGAGE");
            obj.Columns.Add("INDEPENDENT_RESEARCH");
            obj.Columns.Add("ACTIVE");
            obj.Columns.Add("TRX_DATE");
            obj.Columns.Add("TRX_USER_KEY");
            obj.Columns.Add("TRX_USER_SERIAL_KEY", typeof(int));

            return obj;
        }

        public DataTable InsertUnitDataTable { get; set; }

        public void AddUnitRow(Unit objUnit, string UniversityKey)
        {
            if (InsertUnitDataTable is null)
                InsertUnitDataTable = Unit();
            DataRow drnew = InsertUnitDataTable.NewRow();
            drnew["UNIT_KEY"] = objUnit.UnitKey;
            drnew["UNIT_SERIAL_KEY"] = 1;
            drnew["UNIVERSITY_KEY"] = UniversityKey;
            drnew["CUSTOMIEZ_UNIT_ID"] = objUnit.CUSTOMIEZ_UNIT_ID;
            drnew["UNIT_NAME"] = objUnit.Name;
            drnew["UNIT_TYPE"] = objUnit.TYPE;
            drnew["E_MAIL"] = objUnit.E_MAIL;
            drnew["AREA_FAX_NUMBER"] = objUnit.AREA_FAX;
            drnew["FAX"] = objUnit.FAX;
            drnew["AREA_PHONE_NUMBER"] = objUnit.AREA_PHONE;
            drnew["PHONE"] = objUnit.PHONE;
            drnew["EXTENSION"] = objUnit.EXTENSION;
            drnew["WEB_ADDRESS"] = objUnit.WEB_ADDRESS;
            drnew["INDEPENDENT_ENGAGE"] = objUnit.INDEPENDENT_ENGAGE;
            drnew["INDEPENDENT_RESEARCH"] = objUnit.INDEPENDENT_RESEARCH;
            drnew["ACTIVE"] = Public.YN.N.ToString();
            drnew["TRX_DATE"] = IPEntities.GetSysDateTime();
            drnew["TRX_USER_KEY"] = "Robot";
            drnew["TRX_USER_SERIAL_KEY"] = 1;
            InsertUnitDataTable.Rows.Add(drnew);
        }

        public DataTable College()
        {
            DataTable obj = new DataTable();
            obj.TableName = "SYS_B_COLLEGE";
            obj.Columns.Add("COLLEGE_KEY");
            obj.Columns.Add("COLLEGE_SERIAL_KEY", typeof(int));
            obj.Columns.Add("UNIVERSITY_KEY");
            obj.Columns.Add("CUSTOMIEZ_COLLEGE_ID");
            obj.Columns.Add("COLLEGE_NAME");
            obj.Columns.Add("ACTIVE");
            obj.Columns.Add("TRX_DATE");
            obj.Columns.Add("TRX_USER_KEY");
            obj.Columns.Add("TRX_USER_SERIAL_KEY", typeof(int));
            DataColumn dc = obj.Columns.Add("RPT_SEQ", typeof(int));
            dc.AutoIncrement = true;
            return obj;
        }

        public DataTable ErrorCollege()
        {
            DataTable obj = new DataTable();
            obj.TableName = "SYS_B_COLLEGE_WRONG";
            obj.Columns.Add("COLLEGE_KEY");
            obj.Columns.Add("COLLEGE_SERIAL_KEY", typeof(int));
            obj.Columns.Add("DATA_SOURCE");
            obj.Columns.Add("CUSTOMIEZ_UNIVERSITY_ID");
            obj.Columns.Add("CUSTOMIEZ_COLLEGE_ID");
            obj.Columns.Add("COLLEGE_NAME");
            obj.Columns.Add("ACTIVE");
            obj.Columns.Add("TRX_DATE");
            obj.Columns.Add("TRX_USER_KEY");
            obj.Columns.Add("TRX_USER_SERIAL_KEY", typeof(int));
            DataColumn dc = obj.Columns.Add("RPT_SEQ", typeof(int));
            dc.AutoIncrement = true;
            return obj;
        }

        public DataTable InsertErrrorCollegeDataTable { get; set; }

        public void AddErrorCollegeRow(College objCollege)
        {
            if (InsertErrrorCollegeDataTable is null)
                InsertErrrorCollegeDataTable = ErrorCollege();
            DataRow drnew = InsertErrrorCollegeDataTable.NewRow();
            drnew["COLLEGE_KEY"] = objCollege.CollegeKey;
            drnew["COLLEGE_SERIAL_KEY"] = 1;
            drnew["DATA_SOURCE"] = DATA_SOURCE;
            drnew["CUSTOMIEZ_UNIVERSITY_ID"] = objCollege.CUSTOMIEZ_UNIVERSITY_ID;
            drnew["CUSTOMIEZ_COLLEGE_ID"] = objCollege.CUSTOMIEZ_COLLEGE_ID;
            drnew["COLLEGE_NAME"] = objCollege.Name;
            drnew["ACTIVE"] = Public.YN.N.ToString();
            drnew["TRX_DATE"] = IPEntities.GetSysDateTime();
            drnew["TRX_USER_KEY"] = "Robot";
            drnew["TRX_USER_SERIAL_KEY"] = 1;
            InsertErrrorCollegeDataTable.Rows.Add(drnew);
        }

        public DataTable InsertCollegeDataTable { get; set; }

        public void AddCollegeRow(College objCollege, string UniversityKey)
        {
            if (InsertCollegeDataTable is null)
                InsertCollegeDataTable = College();
            DataRow drnew = InsertCollegeDataTable.NewRow();
            drnew["COLLEGE_KEY"] = objCollege.CollegeKey;
            drnew["COLLEGE_SERIAL_KEY"] = 1;
            drnew["UNIVERSITY_KEY"] = UniversityKey;
            drnew["CUSTOMIEZ_COLLEGE_ID"] = objCollege.CUSTOMIEZ_COLLEGE_ID;
            drnew["COLLEGE_NAME"] = objCollege.Name;
            drnew["ACTIVE"] = Public.YN.N.ToString();
            drnew["TRX_DATE"] = IPEntities.GetSysDateTime();
            drnew["TRX_USER_KEY"] = "Robot";
            drnew["TRX_USER_SERIAL_KEY"] = 1;
            InsertCollegeDataTable.Rows.Add(drnew);
        }

        public DataTable CollegeTeacher()
        {
            DataTable obj = new DataTable();
            obj.TableName = "SYS_B_COL_TEA";
            obj.Columns.Add("COL_TEA_KEY");
            obj.Columns.Add("COL_TEA_SERIAL_KEY", typeof(int));
            obj.Columns.Add("COLLEGE_KEY");
            obj.Columns.Add("TEACHER_KEY");
            obj.Columns.Add("REGULAR");
            obj.Columns.Add("ACTIVE");
            obj.Columns.Add("TRX_DATE");
            obj.Columns.Add("TRX_USER_KEY");
            obj.Columns.Add("TRX_USER_SERIAL_KEY", typeof(int));
            DataColumn dc = obj.Columns.Add("RPT_SEQ", typeof(int));
            dc.AutoIncrement = true;
            return obj;
        }

        public DataTable InsertCollegeTeacherDataTable { get; set; }

        public void AddCollegeTeacherRow(College objCollege, Teacher objTeacher, string CollegeTeacherKey)
        {
            if (InsertCollegeTeacherDataTable is null)
                InsertCollegeTeacherDataTable = CollegeTeacher();
            DataRow drnew = InsertCollegeTeacherDataTable.NewRow();
            drnew["COL_TEA_KEY"] = CollegeTeacherKey;
            drnew["COL_TEA_SERIAL_KEY"] = 1;
            drnew["COLLEGE_KEY"] = objCollege.CollegeKey;
            drnew["TEACHER_KEY"] = objTeacher.TeacherKey;
            drnew["REGULAR"] = objTeacher.IS_REGULAR;
            drnew["ACTIVE"] = Public.YN.N.ToString();
            drnew["TRX_DATE"] = IPEntities.GetSysDateTime();
            drnew["TRX_USER_KEY"] = "Robot";
            drnew["TRX_USER_SERIAL_KEY"] = 1;
            InsertCollegeTeacherDataTable.Rows.Add(drnew);
        }

        public DataTable CollegeGroup()
        {
            DataTable obj = new DataTable();
            obj.TableName = "SYS_B_COLLEGE_GROUP";
            obj.Columns.Add("COLLEGE_GROUP_KEY");
            obj.Columns.Add("COLLEGE_GROUP_SERIAL_KEY", typeof(int));
            obj.Columns.Add("COLLEGE_KEY");
            obj.Columns.Add("DEPARTMENT_KEY");
            obj.Columns.Add("ACTIVE");
            obj.Columns.Add("TRX_DATE");
            obj.Columns.Add("TRX_USER_KEY");
            obj.Columns.Add("TRX_USER_SERIAL_KEY", typeof(int));
            DataColumn dc = obj.Columns.Add("RPT_SEQ", typeof(int));
            dc.AutoIncrement = true;
            return obj;
        }

        public DataTable InsertCollegeGroupDataTable { get; set; }

        public void AddCollegeGroupRow(College objCollege, Department objDepartment, string CollegeGroupKey)
        {
            if (InsertCollegeGroupDataTable is null)
                InsertCollegeGroupDataTable = CollegeGroup();
            DataRow drnew = InsertCollegeGroupDataTable.NewRow();
            drnew["COLLEGE_GROUP_KEY"] = CollegeGroupKey;
            drnew["COLLEGE_GROUP_SERIAL_KEY"] = 1;
            drnew["COLLEGE_KEY"] = objCollege.CollegeKey;
            drnew["DEPARTMENT_KEY"] = objDepartment.DepartmentKey;
            drnew["ACTIVE"] = Public.YN.N.ToString();
            drnew["TRX_DATE"] = IPEntities.GetSysDateTime();
            drnew["TRX_USER_KEY"] = "Robot";
            drnew["TRX_USER_SERIAL_KEY"] = 1;
            InsertCollegeGroupDataTable.Rows.Add(drnew);
        }

        public DataTable Department()
        {
            DataTable obj = new DataTable();
            obj.TableName = "SYS_B_DEPARTMENT";
            obj.Columns.Add("DEPARTMENT_KEY", typeof(string));
            obj.Columns.Add("DEPARTMENT_SERIAL_KEY", typeof(int));
            obj.Columns.Add("RPT_MST_KEY", typeof(string));
            obj.Columns.Add("CUSTOMIEZ_DEPARTMENT_ID", typeof(string));
            obj.Columns.Add("DEPARTMENT_ID", typeof(string));
            obj.Columns.Add("DEPARTMENT_NAME", typeof(string));
            obj.Columns.Add("E_MAIL", typeof(string));
            obj.Columns.Add("AREA_FAX_NUMBER", typeof(string));
            obj.Columns.Add("FAX", typeof(string));
            obj.Columns.Add("AREA_PHONE_NUMBER", typeof(string));
            obj.Columns.Add("PHONE", typeof(string));
            obj.Columns.Add("EXTENSION", typeof(string));
            obj.Columns.Add("WEB_ADDRESS", typeof(string));
            obj.Columns.Add("IMPORT_TYPE", typeof(string));
            obj.Columns.Add("ACTIVE", typeof(string));
            obj.Columns.Add("TRX_DATE", typeof(string));
            obj.Columns.Add("TRX_USER_KEY", typeof(string));
            obj.Columns.Add("TRX_USER_SERIAL_KEY", typeof(int));
            DataColumn dc = obj.Columns.Add("RPT_SEQ", typeof(int));
            dc.AutoIncrement = true;
            obj.Columns.Add("ISCED_ID");
            return obj;
        }

        public DataTable ErrorDepartment()
        {
            DataTable obj = new DataTable();
            obj.TableName = "SYS_B_DEPARTMENT_WRONG";
            obj.Columns.Add("DEPARTMENT_KEY");
            obj.Columns.Add("DEPARTMENT_SERIAL_KEY", typeof(int));
            obj.Columns.Add("DATA_SOURCE");
            obj.Columns.Add("CUSTOMIEZ_UNIVERSITY_ID");
            obj.Columns.Add("CUSTOMIEZ_COLLEGE_ID");
            obj.Columns.Add("CUSTOMIEZ_DEPARTMENT_ID");
            obj.Columns.Add("DEPARTMENT_ID");
            obj.Columns.Add("DEPARTMENT_NAME");
            obj.Columns.Add("E_MAIL");
            obj.Columns.Add("AREA_FAX_NUMBER");
            obj.Columns.Add("FAX");
            obj.Columns.Add("AREA_PHONE_NUMBER");
            obj.Columns.Add("PHONE");
            obj.Columns.Add("EXTENSION");
            obj.Columns.Add("WEB_ADDRESS");
            obj.Columns.Add("ACTIVE");
            obj.Columns.Add("TRX_DATE");
            obj.Columns.Add("TRX_USER_KEY");
            obj.Columns.Add("TRX_USER_SERIAL_KEY", typeof(int));
            DataColumn dc = obj.Columns.Add("RPT_SEQ", typeof(int));
            dc.AutoIncrement = true;
            return obj;
        }

        public DataTable InsertErrorDepartmentDataTable { get; set; }

        public DataTable InsertDepartmentDataTable { get; set; }

        public void AddErrorDepartmentRow(Department objDepartment)
        {
            if (InsertErrorDepartmentDataTable is null)
                InsertErrorDepartmentDataTable = ErrorDepartment();
            DataRow drnew = InsertErrorDepartmentDataTable.NewRow();
            drnew["DEPARTMENT_KEY"] = objDepartment.DepartmentKey;
            drnew["DEPARTMENT_SERIAL_KEY"] = 1;
            drnew["DATA_SOURCE"] = DATA_SOURCE;
            drnew["CUSTOMIEZ_UNIVERSITY_ID"] = objDepartment.CUSTOMIEZ_UNIVERSITY_ID;
            drnew["CUSTOMIEZ_COLLEGE_ID"] = objDepartment.CUSTOMIEZ_COLLEGE_ID;
            drnew["CUSTOMIEZ_DEPARTMENT_ID"] = objDepartment.CUSTOMIEZ_DEPARTMENT_ID;
            drnew["DEPARTMENT_ID"] = objDepartment.ISCED_ID;
            drnew["DEPARTMENT_NAME"] = objDepartment.Department_Name;
            drnew["E_MAIL"] = objDepartment.Email;
            drnew["AREA_FAX_NUMBER"] = objDepartment.Area_Fax;
            drnew["FAX"] = objDepartment.Fax;
            drnew["AREA_PHONE_NUMBER"] = objDepartment.Area_Phone;
            drnew["PHONE"] = objDepartment.Phone;
            drnew["EXTENSION"] = objDepartment.EXTENSION;
            drnew["WEB_ADDRESS"] = objDepartment.Web_Address;
            drnew["ACTIVE"] = Public.YN.N.ToString();
            drnew["TRX_DATE"] = IPEntities.GetSysDateTime();
            drnew["TRX_USER_KEY"] = "Robot";
            drnew["TRX_USER_SERIAL_KEY"] = 1;
            InsertErrorDepartmentDataTable.Rows.Add(drnew);
        }

        public void AddDepartmentRow(Department objDepartment, string PeriodKey)
        {
            if (InsertDepartmentDataTable is null)
                InsertDepartmentDataTable = Department();
            DataRow drnew = InsertDepartmentDataTable.NewRow();
            drnew["DEPARTMENT_KEY"] = objDepartment.DepartmentKey;
            drnew["DEPARTMENT_SERIAL_KEY"] = 1;
            drnew["RPT_MST_KEY"] = PeriodKey;
            drnew["CUSTOMIEZ_DEPARTMENT_ID"] = objDepartment.CUSTOMIEZ_DEPARTMENT_ID;
            drnew["DEPARTMENT_ID"] = objDepartment.ISCED_ID;
            drnew["ISCED_ID"] = objDepartment.ISCED_ID;
            drnew["DEPARTMENT_NAME"] = objDepartment.Department_Name;
            drnew["E_MAIL"] = objDepartment.Email;
            drnew["AREA_FAX_NUMBER"] = objDepartment.Area_Fax;
            drnew["FAX"] = objDepartment.Fax;
            drnew["AREA_PHONE_NUMBER"] = objDepartment.Area_Phone;
            drnew["PHONE"] = objDepartment.Phone;
            drnew["EXTENSION"] = objDepartment.EXTENSION;
            drnew["WEB_ADDRESS"] = objDepartment.Web_Address;
            drnew["IMPORT_TYPE"] = IMPORT_TYPE;
            drnew["ACTIVE"] = Public.YN.N.ToString();
            drnew["TRX_DATE"] = IPEntities.GetSysDateTime();
            drnew["TRX_USER_KEY"] = "Robot";
            drnew["TRX_USER_SERIAL_KEY"] = 1;
            InsertDepartmentDataTable.Rows.Add(drnew);
        }

        public DataTable ErrorSchoolSystem()
        {
            DataTable obj = new DataTable();
            obj.TableName = "SYS_B_DEP_DET_WRONG";
            obj.Columns.Add("DET_WRONG_KEY");
            obj.Columns.Add("DET_WRONG_SERIAL_KEY", typeof(int));
            obj.Columns.Add("DATA_SOURCE");
            obj.Columns.Add("CUSTOMIEZ_UNIVERSITY_ID");
            obj.Columns.Add("CUSTOMIEZ_COLLEGE_ID");
            obj.Columns.Add("CUSTOMIEZ_DEPARTMENT_ID");
            obj.Columns.Add("DEP_DET_ID");
            obj.Columns.Add("DEP_CLASS_NAME");
            obj.Columns.Add("DEP_DET_NAME");
            obj.Columns.Add("STATUS");
            obj.Columns.Add("DEGREE", typeof(int));
            obj.Columns.Add("TOTAL_CLASS", typeof(int));
            obj.Columns.Add("MAX_REQUIRED_CREDIT", typeof(decimal));
            obj.Columns.Add("REQUIRED_CREDIT", typeof(decimal));
            obj.Columns.Add("MAX_REQUIRED_YEAR", typeof(decimal));
            obj.Columns.Add("REQUIRED_YEAR", typeof(decimal));
            obj.Columns.Add("COMMENT");
            obj.Columns.Add("ACTIVE");
            obj.Columns.Add("TRX_DATE");
            obj.Columns.Add("TRX_USER_KEY");
            obj.Columns.Add("TRX_USER_SERIAL_KEY", typeof(int));
            DataColumn dc = obj.Columns.Add("RPT_SEQ", typeof(int));
            dc.AutoIncrement = true;
            return obj;
        }

        public DataTable SchoolSystem()
        {
            DataTable obj = new DataTable();
            obj.TableName = "SYS_B_DEP_DET";
            obj.Columns.Add("DEP_DET_KEY");
            obj.Columns.Add("DEP_DET_SERIAL_KEY", typeof(int));
            obj.Columns.Add("CUSTOMIEZ_SYSTEM_ID");
            obj.Columns.Add("DEPARTMENT_KEY");
            obj.Columns.Add("DEP_DET_ID");
            obj.Columns.Add("DEP_CLASS_NAME");
            obj.Columns.Add("DEP_DET_NAME");
            obj.Columns.Add("STATUS");
            obj.Columns.Add("DEGREE", typeof(int));
            obj.Columns.Add("TOTAL_CLASS", typeof(int));
            obj.Columns.Add("MAX_REQUIRED_CREDIT", typeof(decimal));
            obj.Columns.Add("REQUIRED_CREDIT", typeof(decimal));
            obj.Columns.Add("MAX_REQUIRED_YEAR", typeof(decimal));
            obj.Columns.Add("REQUIRED_YEAR", typeof(decimal));
            obj.Columns.Add("COMMENT");
            obj.Columns.Add("ACTIVE");
            obj.Columns.Add("TRX_DATE");
            obj.Columns.Add("TRX_USER_KEY");
            obj.Columns.Add("TRX_USER_SERIAL_KEY", typeof(int));
            DataColumn dc = obj.Columns.Add("RPT_SEQ", typeof(int));
            dc.AutoIncrement = true;
            return obj;
        }

        public DataTable InsertErrorSchoolSystemDataTable { get; set; }

        public DataTable InsertSchoolSystemDataTable { get; set; }

        public void AddErrorSchoolSystemRow(Educationalsystem System)
        {
            if (InsertErrorSchoolSystemDataTable is null)
                InsertErrorSchoolSystemDataTable = ErrorSchoolSystem();
            DataRow drnew = InsertErrorSchoolSystemDataTable.NewRow();
            drnew["DET_WRONG_KEY"] = System.SchoolSystemKey;
            drnew["DET_WRONG_SERIAL_KEY"] = 1;
            drnew["DATA_SOURCE"] = DATA_SOURCE;
            drnew["CUSTOMIEZ_UNIVERSITY_ID"] = System.CUSTOMIEZ_UNIVERSITY_ID;
            drnew["CUSTOMIEZ_COLLEGE_ID"] = System.CUSTOMIEZ_COLLEGE_ID;
            drnew["CUSTOMIEZ_DEPARTMENT_ID"] = System.CUSTOMIEZ_DEPARTMENT_ID;
            drnew["DEP_DET_ID"] = System.System_id;
            drnew["DEP_CLASS_NAME"] = System.Class_Name;
            drnew["DEP_DET_NAME"] = System.System_Name;
            drnew["STATUS"] = System.Stop;
            drnew["REQUIRED_CREDIT"] = System.Required_Credit;
            drnew["MAX_REQUIRED_YEAR"] = System.Max_Required_Year;
            drnew["REQUIRED_YEAR"] = System.Required_Year;
            drnew["COMMENT"] = System.Comment;
            drnew["ACTIVE"] = Public.YN.N.ToString();
            drnew["TRX_DATE"] = IPEntities.GetSysDateTime();
            drnew["TRX_USER_KEY"] = "Robot";
            drnew["TRX_USER_SERIAL_KEY"] = 1;
            InsertErrorSchoolSystemDataTable.Rows.Add(drnew);
        }

        public void AddSchoolSystemRow(Department objDepartment, Educationalsystem System)
        {
            if (InsertSchoolSystemDataTable is null)
                InsertSchoolSystemDataTable = SchoolSystem();
            DataRow drnew = InsertSchoolSystemDataTable.NewRow();
            drnew["DEP_DET_KEY"] = System.SchoolSystemKey;
            drnew["DEP_DET_SERIAL_KEY"] = 1;
            drnew["CUSTOMIEZ_SYSTEM_ID"] = System.CUSTOMIEZ_SYSTEM_ID == null ? "-" : System.CUSTOMIEZ_SYSTEM_ID;
            drnew["DEPARTMENT_KEY"] = objDepartment.DepartmentKey;
            drnew["DEP_DET_ID"] = System.System_id;
            drnew["DEP_CLASS_NAME"] = System.Class_Name;
            drnew["DEP_DET_NAME"] = System.System_Name;
            drnew["STATUS"] = System.Stop;
            drnew["REQUIRED_CREDIT"] = System.Required_Credit;
            drnew["MAX_REQUIRED_YEAR"] = System.Max_Required_Year;
            drnew["REQUIRED_YEAR"] = System.Required_Year;
            drnew["COMMENT"] = System.Comment;
            drnew["ACTIVE"] = Public.YN.N.ToString();
            drnew["TRX_DATE"] = IPEntities.GetSysDateTime();
            drnew["TRX_USER_KEY"] = "Robot";
            drnew["TRX_USER_SERIAL_KEY"] = 1;
            InsertSchoolSystemDataTable.Rows.Add(drnew);
        }

        public DataTable DepartmentTeacher()
        {
            DataTable obj = new DataTable();
            obj.TableName = "SYS_B_DEP_TEA";
            obj.Columns.Add("DEP_TEA_KEY");
            obj.Columns.Add("DEP_TEA_SERIAL_KEY", typeof(int));
            obj.Columns.Add("DEPARTMENT_KEY");
            obj.Columns.Add("TEACHER_KEY");
            obj.Columns.Add("REGULAR");
            obj.Columns.Add("ACTIVE");
            obj.Columns.Add("TRX_DATE");
            obj.Columns.Add("TRX_USER_KEY");
            obj.Columns.Add("TRX_USER_SERIAL_KEY", typeof(int));
            DataColumn dc = obj.Columns.Add("RPT_SEQ", typeof(int));
            dc.AutoIncrement = true;
            return obj;
        }

        public DataTable InsertDepartmentTeacherDataTable { get; set; }

        public void AddDepartmentTeacherRow(Department objDepartment, Teacher objTeacher, string DepartmentTeacherKey)
        {
            if (InsertDepartmentTeacherDataTable is null)
                InsertDepartmentTeacherDataTable = DepartmentTeacher();
            DataRow drnew = InsertDepartmentTeacherDataTable.NewRow();
            drnew["DEP_TEA_KEY"] = DepartmentTeacherKey;
            drnew["DEP_TEA_SERIAL_KEY"] = 1;
            drnew["DEPARTMENT_KEY"] = objDepartment.DepartmentKey;
            drnew["TEACHER_KEY"] = objTeacher.TeacherKey;
            drnew["REGULAR"] = objTeacher.IS_REGULAR;
            drnew["ACTIVE"] = Public.YN.N.ToString();
            drnew["TRX_DATE"] = IPEntities.GetSysDateTime();
            drnew["TRX_USER_KEY"] = "Robot";
            drnew["TRX_USER_SERIAL_KEY"] = 1;
            InsertDepartmentTeacherDataTable.Rows.Add(drnew);
        }

        public DataTable Teacher()
        {
            DataTable obj = new DataTable();
            obj.TableName = "SYS_B_TEACHER";
            obj.Columns.Add("TEACHER_KEY");
            obj.Columns.Add("TEACHER_SERIAL_KEY", typeof(int));
            obj.Columns.Add("RPT_MST_KEY");
            obj.Columns.Add("CUSTOMIEZ_TEACHER_ID");
            obj.Columns.Add("TEACHER_TYPE");
            obj.Columns.Add("TEACHER_NAME", typeof(string));
            obj.Columns.Add("JOB_TITLE", typeof(string));
            obj.Columns.Add("RANK", typeof(string));
            obj.Columns.Add("ORGAN", typeof(string));
            obj.Columns.Add("EXPERTISE", typeof(string));
            obj.Columns.Add("EDUCATION_SCHOOL", typeof(string));
            obj.Columns.Add("EDUCATION_DEPARTMENT", typeof(string));
            obj.Columns.Add("EDUCATION_RANK", typeof(string));
            obj.Columns.Add("OFFICE", typeof(string));
            obj.Columns.Add("AREA_PHONE_NUMBER", typeof(string));
            obj.Columns.Add("PHONE", typeof(string));
            obj.Columns.Add("EXTENSION", typeof(string));
            obj.Columns.Add("AREA_FAX_NUMBER", typeof(string));
            obj.Columns.Add("FAX", typeof(string));
            obj.Columns.Add("EMAIL", typeof(string));
            obj.Columns.Add("TRANSFER", typeof(string));
            obj.Columns.Add("IMPORT_TYPE", typeof(string));
            obj.Columns.Add("ACTIVE");
            obj.Columns.Add("TRX_DATE");
            obj.Columns.Add("TRX_USER_KEY");
            obj.Columns.Add("TRX_USER_SERIAL_KEY", typeof(int));
            DataColumn dc = obj.Columns.Add("RPT_SEQ", typeof(int));
            dc.AutoIncrement = true;
            obj.Columns.Add("GENDER");
            obj.Columns.Add("EMPLOYED_STATE");
            obj.Columns.Add("IS_AGENT");
            obj.Columns.Add("AGENT_NAME");
            return obj;
        }

        public DataTable ErrorTeacher()
        {
            DataTable obj = new DataTable();
            obj.TableName = "SYS_B_TEACHER_WRONG";
            obj.Columns.Add("TEACHER_WRONG_KEY");
            obj.Columns.Add("TEACHER_WRONG_SERIAL_KEY", typeof(int));
            obj.Columns.Add("RPT_MST_KEY");
            obj.Columns.Add("DATA_SOURCE");
            obj.Columns.Add("CUSTOMIEZ_UNIVERSITY_ID");
            obj.Columns.Add("CUSTOMIEZ_COLLEGE_ID", typeof(string));
            obj.Columns.Add("CUSTOMIEZ_DEPARTMENT_ID", typeof(string));
            obj.Columns.Add("CUSTOMIEZ_TEACHER_ID", typeof(string));
            obj.Columns.Add("TEACHER_TYPE", typeof(string));
            obj.Columns.Add("TEACHER_NAME", typeof(string));
            obj.Columns.Add("JOB_TITLE", typeof(string));
            obj.Columns.Add("RANK", typeof(string));
            obj.Columns.Add("ORGAN", typeof(string));
            obj.Columns.Add("EXPERTISE", typeof(string));
            obj.Columns.Add("EDUCATION_SCHOOL", typeof(string));
            obj.Columns.Add("EDUCATION_DEPARTMENT", typeof(string));
            obj.Columns.Add("EDUCATION_RANK", typeof(string));
            obj.Columns.Add("OFFICE", typeof(string));
            obj.Columns.Add("AREA_PHONE_NUMBER", typeof(string));
            obj.Columns.Add("PHONE", typeof(string));
            obj.Columns.Add("EXTENSION", typeof(string));
            obj.Columns.Add("AREA_FAX_NUMBER", typeof(string));
            obj.Columns.Add("FAX", typeof(string));
            obj.Columns.Add("EMAIL", typeof(string));
            obj.Columns.Add("TRANSFER", typeof(string));
            obj.Columns.Add("COMMENT", typeof(string));
            obj.Columns.Add("ACTIVE");
            obj.Columns.Add("TRX_DATE");
            obj.Columns.Add("TRX_USER_KEY");
            obj.Columns.Add("TRX_USER_SERIAL_KEY", typeof(int));
            obj.Columns.Add("GENDER");
            obj.Columns.Add("EMPLOYED_STATE");
            DataColumn dc = obj.Columns.Add("RPT_SEQ", typeof(int));
            dc.AutoIncrement = true;
            obj.Columns.Add("CUSTOMIEZ_COLLEGE_NAME");
            obj.Columns.Add("CUSTOMIEZ_DEPARTMENT_NAME");
            obj.Columns.Add("CUSTOMIEZ_UNIT_ID");
            obj.Columns.Add("CUSTOMIEZ_UNIT_NAME");
            return obj;
        }

        public DataTable InsertErrorTeacherDataTable { get; set; }

        public void AddErrorTeacherRow(Teacher objTeacher, string PeriodKey)
        {
            if (InsertErrorTeacherDataTable is null)
                InsertErrorTeacherDataTable = ErrorTeacher();
            DataRow drnew = InsertErrorTeacherDataTable.NewRow();
            drnew["TEACHER_WRONG_KEY"] = objTeacher.TeacherKey;
            drnew["TEACHER_WRONG_SERIAL_KEY"] = 1;
            drnew["RPT_MST_KEY"] = PeriodKey;
            drnew["DATA_SOURCE"] = DATA_SOURCE;
            drnew["CUSTOMIEZ_UNIVERSITY_ID"] = objTeacher.CUSTOMIEZ_UNIVERSITY_ID;
            drnew["CUSTOMIEZ_COLLEGE_ID"] = objTeacher.CUSTOMIEZ_COLLEGE_ID;
            drnew["CUSTOMIEZ_DEPARTMENT_ID"] = objTeacher.CUSTOMIEZ_DEPARTMENT_ID;
            drnew["CUSTOMIEZ_COLLEGE_NAME"] = objTeacher.CUSTOMIEZ_COLLEGE_NAME;
            drnew["CUSTOMIEZ_DEPARTMENT_NAME"] = objTeacher.CUSTOMIEZ_DEPARTMENT_NAME;
            drnew["CUSTOMIEZ_UNIT_ID"] = objTeacher.CUSTOMIEZ_UNIT_ID;
            drnew["CUSTOMIEZ_UNIT_NAME"] = objTeacher.CUSTOMIEZ_UNIT_NAME;
            drnew["CUSTOMIEZ_TEACHER_ID"] = objTeacher.CUSTOMIEZ_TEACHER_ID;
            drnew["TEACHER_TYPE"] = objTeacher.Type;
            drnew["TEACHER_NAME"] = objTeacher.Name;
            drnew["JOB_TITLE"] = objTeacher.Job_Title;
            drnew["RANK"] = objTeacher.Rank;
            drnew["ORGAN"] = objTeacher.Organ;
            drnew["EXPERTISE"] = objTeacher.Expertise;
            drnew["EDUCATION_SCHOOL"] = objTeacher.EducationSchool;
            drnew["EDUCATION_DEPARTMENT"] = objTeacher.EducationDepartment;
            drnew["EDUCATION_RANK"] = objTeacher.Education_Rank;
            drnew["OFFICE"] = objTeacher.Office;
            drnew["PHONE"] = objTeacher.Phone;
            drnew["EXTENSION"] = objTeacher.Extension;
            drnew["FAX"] = objTeacher.Fax;
            drnew["EMAIL"] = objTeacher.Email;
            drnew["TRANSFER"] = objTeacher.TRANSFER;
            drnew["AREA_PHONE_NUMBER"] = objTeacher.Area_Phone;
            drnew["AREA_FAX_NUMBER"] = objTeacher.Area_Fax;
            drnew["GENDER"] = objTeacher.Gender;
            drnew["EMPLOYED_STATE"] = objTeacher.Employedstate;
            drnew["ACTIVE"] = Public.YN.N.ToString();
            drnew["TRX_DATE"] = IPEntities.GetSysDateTime();
            drnew["TRX_USER_KEY"] = "Robot";
            drnew["TRX_USER_SERIAL_KEY"] = 1;
            InsertErrorTeacherDataTable.Rows.Add(drnew);
        }

        public DataTable InsertTeacherDataTable { get; set; }

        public void AddTeacherRow(Teacher objTeacher, string PeriodKey)
        {
            if (InsertTeacherDataTable is null)
                InsertTeacherDataTable = Teacher();
            DataRow drnew = InsertTeacherDataTable.NewRow();
            if (objTeacher.Job_Title.Contains("校長"))
                objTeacher.Type = "President";
            if (objTeacher.Job_Title.Contains("副校長"))
                objTeacher.Type = "V_President";

            drnew["TEACHER_KEY"] = objTeacher.TeacherKey;
            drnew["TEACHER_SERIAL_KEY"] = 1;
            drnew["RPT_MST_KEY"] = PeriodKey;
            drnew["CUSTOMIEZ_TEACHER_ID"] = objTeacher.CUSTOMIEZ_TEACHER_ID;
            drnew["TEACHER_TYPE"] = objTeacher.Type;
            drnew["TEACHER_NAME"] = objTeacher.Name;
            drnew["JOB_TITLE"] = objTeacher.Job_Title;
            drnew["RANK"] = objTeacher.Rank;
            drnew["ORGAN"] = objTeacher.Organ;
            drnew["EXPERTISE"] = objTeacher.Expertise;
            drnew["EDUCATION_SCHOOL"] = objTeacher.EducationSchool;
            drnew["EDUCATION_DEPARTMENT"] = objTeacher.EducationDepartment;
            drnew["EDUCATION_RANK"] = objTeacher.Education_Rank;
            drnew["OFFICE"] = objTeacher.Office;
            drnew["PHONE"] = objTeacher.Phone;
            drnew["EXTENSION"] = objTeacher.Extension;
            drnew["FAX"] = objTeacher.Fax;
            drnew["EMAIL"] = objTeacher.Email;
            drnew["TRANSFER"] = objTeacher.TRANSFER;
            drnew["AREA_PHONE_NUMBER"] = objTeacher.Area_Phone;
            drnew["AREA_FAX_NUMBER"] = objTeacher.Area_Fax;
            drnew["IMPORT_TYPE"] = IMPORT_TYPE;
            drnew["GENDER"] = objTeacher.Gender;
            drnew["EMPLOYED_STATE"] = objTeacher.Employedstate;
            drnew["IS_AGENT"] = objTeacher.IS_AGENT;
            drnew["AGENT_NAME"] = objTeacher.AGENT_NAME;
            drnew["ACTIVE"] = Public.YN.N.ToString();
            drnew["TRX_DATE"] = IPEntities.GetSysDateTime();
            drnew["TRX_USER_KEY"] = "Robot";
            drnew["TRX_USER_SERIAL_KEY"] = 1;
            InsertTeacherDataTable.Rows.Add(drnew);
        }

        public DataTable ErrorMessage()
        {
            DataTable obj = new DataTable();
            obj.TableName = "SBR_IMPORT_ERROR";
            DataColumn dc = obj.Columns.Add("RPT_SEQ", typeof(int));
            dc.AutoIncrement = true;
            obj.Columns.Add("IMPORT_ERROR_KEY");
            obj.Columns.Add("IMPORT_ERROR_SERIAL_KEY", typeof(int));
            obj.Columns.Add("UNIVERSITY_KEY");
            obj.Columns.Add("TABLE_NAME");
            obj.Columns.Add("DATA_KEY");
            obj.Columns.Add("ERROR_DATA_FORM");
            obj.Columns.Add("ERROR_DATA_KIND");
            obj.Columns.Add("COMMENT");
            obj.Columns.Add("ACTIVE");
            obj.Columns.Add("TRX_DATE");
            obj.Columns.Add("TRX_USER_KEY");
            obj.Columns.Add("TRX_USER_SERIAL_KEY", typeof(int));
            return obj;
        }

        public DataTable InsertErrorMessageDataTable { get; set; }

        public void AddErrorMessageRow(string UniversityKey, string DataKey, string TableName, string ErrorDataForm, string ErrorDataKind, string Comment)
        {
            if (InsertErrorMessageDataTable is null)
                InsertErrorMessageDataTable = ErrorMessage();
            DataRow drnew = InsertErrorMessageDataTable.NewRow();
            drnew["IMPORT_ERROR_KEY"] = string.Empty;
            drnew["IMPORT_ERROR_SERIAL_KEY"] = 1;
            drnew["UNIVERSITY_KEY"] = UniversityKey;
            drnew["TABLE_NAME"] = TableName;
            drnew["DATA_KEY"] = DataKey;
            drnew["ERROR_DATA_FORM"] = ErrorDataForm;
            drnew["ERROR_DATA_KIND"] = ErrorDataKind;
            drnew["COMMENT"] = Comment;
            drnew["ACTIVE"] = Public.YN.N.ToString();
            drnew["TRX_DATE"] = IPEntities.GetSysDateTime();
            drnew["TRX_USER_KEY"] = "Robot";
            drnew["TRX_USER_SERIAL_KEY"] = 1;
            InsertErrorMessageDataTable.Rows.Add(drnew);
        }

        private bool ImportUniversity(Dictionary<string, Univerty> objList)
        {
            try
            {
                #region

                string Error = string.Empty;

                #region 匯入檢查
                int UniversityCount = objList.Count;
                int DetailCount = objList.Values.Sum(x => x.Details.Count);
                int AreaCount = objList.Values.Sum(x => x.UnivertyArea.Count);
                int UnitCount = objList.Values.Sum(x => x.UnitList.Count);
                int UniversityTeacherCount = objList.Values.Sum(x => x.TeacherList.Count) * 2;
                int CollegeCount = objList.Values.Sum(x => x.CollegeList.Count);

                int CollegeTeacherCount = objList.Values.Sum(x => x.CollegeList.Values.Sum(c => c.TeacherList.Count)) * 2;
                int DepartmentCount = objList.Values.Sum(x => x.CollegeList.Values.Sum(c => c.DepartmentList.Count));
                int CollegeDepartmentRelation = CollegeCount * DepartmentCount;
                int DepartmentTeacherCount = objList.Values.Sum(x => x.CollegeList.Values.Sum(c => c.DepartmentList.Values.Sum(d => d.TeacherList.Count))) * 2;
                int SchoolSystemCount = objList.Values.Sum(x => x.CollegeList.Values.Sum(c => c.DepartmentList.Values.Sum(d => d.SystemList.Count)));

                int TotalDataCount = UniversityCount + DetailCount + AreaCount + UnitCount + UniversityTeacherCount + CollegeCount + CollegeTeacherCount + DepartmentCount + DepartmentTeacherCount + SchoolSystemCount + CollegeDepartmentRelation;

                string[] DatakeyList = IPEntities.GetsysKey("SEQ_RPT", TotalDataCount);

                foreach (Univerty objuni in objList.Values)
                {
                    lstsql.Clear();
                    string PeriodKey = GetPeriod(objuni.Year);
                    string UniversityKey = GetKey(DatakeyList);
                    ///新增學校

                    AddUniversityRow(objuni, UniversityKey, PeriodKey);
                    //IResult Result = InsertUniversity(objuni, UniversityKey, PeriodKey);
                    //if (!Result.Success)
                    //    break;
                    CheckUniversityComment(objuni, UniversityKey);
                    ///網址格式錯誤
                    //if (!WebSiteIsValid(objuni.WebAddress))
                    //    lstsql.Add(InsertImportError(UniKey, "", "SYS_B_UNIVERSITY", "U_DATA", "ERROR_WEBSITE", "網址格式錯誤"));
                    bool NonDate = false;

                    #region 創校沿革
                    foreach (Detail uniDet in objuni.Details)
                    {
                        AddUniversityDetailRow(uniDet, UniversityKey, GetKey(DatakeyList));
                        //lstsql.Add(insertDetail(uniDet, UniKey, GetKey(DatakeyList)));
                        if (uniDet.MODFIY_TYPE == "Build")
                            NonDate = true;
                    }
                    ///無創校沿革
                    if (!NonDate)
                    {
                        AddErrorMessageRow(UniversityKey, string.Empty, "SYS_B_UNIVERSITY_DETAIL", "U_DATE", "ERROR_DATE", "無創校沿革");
                        //lstsql.Add(InsertImportError(UniversityKey, "", "SYS_B_UNIVERSITY_DETAIL", "U_DATE", "ERROR_DATE", "無創校沿革"));
                    }

                    #endregion 創校沿革

                    #region 行政主管

                    bool UniNonmanager = false;
                    foreach (Teacher uniTea in objuni.TeacherList)
                    {
                        uniTea.TeacherKey = GetKey(DatakeyList);
                        string uniTeakey = string.Empty;
                        AddTeacherRow(uniTea, PeriodKey);
                        AddUniversityTeacherRow(uniTea, UniversityKey, GetKey(DatakeyList));
                        //lstsql.Add(InsertTea(uniTea, GetKey(DatakeyList), out uniTeakey));
                        //lstsql.Add(InsertUnitoTea(uniTeakey, GetKey(DatakeyList), UniversityKey, uniTea.IS_REGULAR));
                        if (uniTea.Type == "Manager")
                        {
                            UniNonmanager = true;
                            ///行政主管電話格式
                            if (!CheckPhoneNumber(uniTea.Area_Phone, uniTea.Phone))
                            {
                                AddErrorMessageRow(UniversityKey, uniTea.TeacherKey, "SYS_B_UNI_TEA", "U_MANAGER", "ERROR_PHONE", "行政主管電話格式");
                                //lstsql.Add(InsertImportError(UniversityKey, uniTeakey, "SYS_B_UNI_TEA", "U_MANAGER", "ERROR_PHONE", "行政主管電話格式"));
                            }

                            ///行政主管傳真格式
                            if (!CheckPhoneNumber(uniTea.Area_Fax, uniTea.Fax))
                            {
                                AddErrorMessageRow(UniversityKey, uniTea.TeacherKey, "SYS_B_UNI_TEA", "U_MANAGER", "ERROR_FAX", "行政主管傳真格式");

                                //lstsql.Add(InsertImportError(UniversityKey, uniTeakey, "SYS_B_UNI_TEA", "U_MANAGER", "ERROR_FAX", "行政主管傳真格式"));
                            }

                            ///行政主管電子郵件格式
                            if (!IsValid(uniTea.Email))
                            {
                                AddErrorMessageRow(UniversityKey, uniTea.TeacherKey, "SYS_B_UNI_TEA", "U_MANAGER", "ERROR_MAIL", "行政主管電子郵件格式");

                                //lstsql.Add(InsertImportError(UniversityKey, uniTeakey, "SYS_B_UNI_TEA", "U_MANAGER", "ERROR_MAIL", "行政主管電子郵件格式"));
                            }

                            ///行政主管姓名亂碼
                            if (uniTea.Name.Contains("?") || uniTea.Name.Contains("&#"))
                            {
                                AddErrorMessageRow(UniversityKey, uniTea.TeacherKey, "SYS_B_UNI_TEA", "U_MANAGER", "ERROR_STRING", "行政主管姓名亂碼");

                                //lstsql.Add(InsertImportError(UniversityKey, uniTeakey, "SYS_B_UNI_TEA", "U_MANAGER", "ERROR_STRING", "行政主管姓名亂碼"));
                            }
                        }
                        if (uniTea.Type == "Teacher")
                        {
                            ///校聘教師姓名亂碼
                            if (uniTea.Name.Contains("?") || uniTea.Name.Contains("&#"))
                            {
                                AddErrorMessageRow(UniversityKey, uniTea.TeacherKey, "SYS_B_UNI_TEA", "U_TEACHER", "ERROR_STRING", "校聘教師姓名亂碼");

                                //lstsql.Add(InsertImportError(UniversityKey, uniTeakey, "SYS_B_UNI_TEA", "U_TEACHER", "ERROR_STRING", "校聘教師姓名亂碼"));
                            }

                            ///校聘教師學術專長亂碼
                            if (!string.IsNullOrEmpty(uniTea.Expertise) && uniTea.Expertise.Contains("?"))
                            {
                                AddErrorMessageRow(UniversityKey, uniTea.TeacherKey, "SYS_B_UNI_TEA", "U_TEACHER", "ERROR_STRING", "校聘教師學術專長亂碼");

                                //lstsql.Add(InsertImportError(UniversityKey, uniTeakey, "SYS_B_UNI_TEA", "U_TEACHER", "ERROR_STRING", "校聘教師學術專長亂碼"));
                            }
                        }
                    }
                    ///學校無任何行政主管
                    if (!UniNonmanager)
                    {
                        AddErrorMessageRow(UniversityKey, string.Empty, "SYS_B_UNI_TEA", "U_MANAGER", "ERROR_UNI_M", "學校無任何行政主管");

                        //lstsql.Add(InsertImportError(UniversityKey, "", "SYS_B_UNI_TEA", "U_MANAGER", "ERROR_UNI_M", "學校無任何行政主管"));
                    }

                    #endregion 行政主管

                    #region 校區

                    ///學校無任何校區
                    if (objuni.UnivertyArea.Count == 0)
                    {
                        AddErrorMessageRow(UniversityKey, string.Empty, "SYS_B_UNIVERSITY_AREA", "U_AREA", "ERROR_ADDRESS", "學校無任何校區");

                        //lstsql.Add(InsertImportError(UniversityKey, "", "SYS_B_UNIVERSITY_AREA", "U_AREA", "ERROR_ADDRESS", "學校無任何校區"));
                    }

                    foreach (Univerty_Area objArea in objuni.UnivertyArea.Values)
                    {
                        objArea.Area_key = GetKey(DatakeyList);
                        string AreaKey = string.Empty;

                        AddUniversityAreaRow(objArea, UniversityKey);

                        //lstsql.Add(InsertArea(objArea, GetKey(DatakeyList), UniversityKey, out AreaKey));
                        ///郵遞區號錯誤
                        if (string.IsNullOrEmpty(objArea.Area_id) || objArea.Area_id == "NULL")
                        {
                            AddErrorMessageRow(UniversityKey, objArea.Area_key, "SYS_B_UNIVERSITY_AREA", "U_AREA", "ERROR_AREA_ID", "郵遞區號錯誤");

                            //lstsql.Add(InsertImportError(UniversityKey, AreaKey, "SYS_B_UNIVERSITY_AREA", "U_AREA", "ERROR_AREA_ID", "郵遞區號錯誤"));
                        }

                        ///校區電話格式錯誤
                        if (!CheckPhoneNumber(objArea.Area_Phone, objArea.Phone))
                        {
                            AddErrorMessageRow(UniversityKey, objArea.Area_key, "SYS_B_UNIVERSITY_AREA", "U_AREA", "ERROR_PHONE", "校區電話格式錯誤");

                            //lstsql.Add(InsertImportError(UniversityKey, AreaKey, "SYS_B_UNIVERSITY_AREA", "U_AREA", "ERROR_PHONE", "校區電話格式錯誤"));
                        }
                        ///校區傳真格式錯誤
                        if (!CheckPhoneNumber(objArea.Area_Fax, objArea.Fax))
                        {
                            AddErrorMessageRow(UniversityKey, objArea.Area_key, "SYS_B_UNIVERSITY_AREA", "U_AREA", "ERROR_FAX", "校區傳真格式錯誤");

                            //lstsql.Add(InsertImportError(UniversityKey, AreaKey, "SYS_B_UNIVERSITY_AREA", "U_AREA", "ERROR_FAX", "校區傳真格式錯誤"));
                        }

                        ///校區地址亂碼
                        if (objArea.Address.Contains("?") || objArea.Name.Contains("&#"))
                        {
                            AddErrorMessageRow(UniversityKey, objArea.Area_key, "SYS_B_UNIVERSITY_AREA", "U_AREA", "ERROR_STRING", "校區地址亂碼");

                            //lstsql.Add(InsertImportError(UniversityKey, AreaKey, "SYS_B_UNIVERSITY_AREA", "U_AREA", "ERROR_STRING", "校區地址亂碼"));
                        }
                    }

                    #endregion 校區

                    #region 一級行政單位、一級學術單位及各類中心

                    foreach (Unit objunit in objuni.UnitList.Values)
                    {
                        objunit.UnitKey = GetKey(DatakeyList);
                        string UnitKey = string.Empty;

                        AddUnitRow(objunit, UniversityKey);

                        //lstsql.Add(InsertUnit(objunit, GetKey(DatakeyList), UniversityKey, out UnitKey));
                        ///單位電話格式
                        if (!CheckPhoneNumber(objunit.AREA_PHONE, objunit.PHONE))
                        {
                            AddErrorMessageRow(UniversityKey, objunit.UnitKey, "SYS_B_UNIT", "U_UNIT", "ERROR_PHONE", "單位電話格式");

                            //lstsql.Add(InsertImportError(UniversityKey, UnitKey, "SYS_B_UNIT", "U_UNIT", "ERROR_PHONE", "單位電話格式"));
                        }

                        ///單位傳真格式
                        if (!CheckPhoneNumber(objunit.AREA_FAX, objunit.FAX))
                        {
                            AddErrorMessageRow(UniversityKey, objunit.UnitKey, "SYS_B_UNIT", "U_UNIT", "ERROR_FAX", "單位傳真格式");

                            //lstsql.Add(InsertImportError(UniversityKey, UnitKey, "SYS_B_UNIT", "U_UNIT", "ERROR_FAX", "單位傳真格式"));
                        }

                        ///單位電子郵件格式
                        if (!IsValid(objunit.E_MAIL))
                        {
                            AddErrorMessageRow(UniversityKey, objunit.UnitKey, "SYS_B_UNIT", "U_UNIT", "ERROR_MAIL", "單位電子郵件格式");

                            //lstsql.Add(InsertImportError(UniversityKey, UnitKey, "SYS_B_UNIT", "U_UNIT", "ERROR_MAIL", "單位電子郵件格式"));
                        }

                        ///網址格式
                        if (!WebSiteIsValid(objunit.WEB_ADDRESS))
                        {
                            AddErrorMessageRow(UniversityKey, objunit.UnitKey, "SYS_B_UNIT", "U_UNIT", "ERROR_WEBSITE", "網址格式錯誤");

                            //lstsql.Add(InsertImportError(UniversityKey, UnitKey, "SYS_B_UNIT", "U_UNIT", "ERROR_WEBSITE", "網址格式錯誤"));
                        }
                    }

                    #endregion 一級行政單位、一級學術單位及各類中心

                    #region 學院與學系單位

                    ///學校無任何學院
                    if (objuni.CollegeList.Count == 0)
                    {
                        AddErrorMessageRow(UniversityKey, string.Empty, "SYS_B_COLLEGE", "U_COLLEGE", "ERROR_COL", "學校無任何學院");

                        //lstsql.Add(InsertImportError(UniversityKey, "", "SYS_B_COLLEGE", "U_COLLEGE", "ERROR_COL", "學校無任何學院"));
                    }

                    foreach (College objcol in objuni.CollegeList.Values)
                    {
                        objcol.CollegeKey = GetKey(DatakeyList);
                        string colkey = string.Empty;

                        AddCollegeRow(objcol, UniversityKey);

                        //lstsql.Add(InsertCol(objcol, GetKey(DatakeyList), UniversityKey, objuni.Univerty_ID, "", out colkey));
                        //lstsql.Add(InsertAreatoCol(AreaKey, colkey));
                        bool ColNonmanager = false;

                        #region 學院主管與學院聘任教師

                        foreach (Teacher colTea in objcol.TeacherList)
                        {
                            colTea.TeacherKey = GetKey(DatakeyList);
                            string colTeakey = string.Empty;

                            AddTeacherRow(colTea, PeriodKey);
                            AddCollegeTeacherRow(objcol, colTea, GetKey(DatakeyList));

                            //lstsql.Add(InsertTea(colTea, GetKey(DatakeyList), out colTeakey));
                            //lstsql.Add(InsertColtoTea(colTeakey, GetKey(DatakeyList), colkey, colTea));
                            if (colTea.Type == "Manager")
                            {
                                ColNonmanager = true;
                                ///學院主管電話格式
                                if (!CheckPhoneNumber(colTea.Area_Phone, colTea.Phone))
                                {
                                    AddErrorMessageRow(UniversityKey, colTea.TeacherKey, "SYS_B_COL_TEA", "C_MANAGER", "ERROR_PHONE", "學院主管電話格式");

                                    //lstsql.Add(InsertImportError(UniversityKey, colTeakey, "SYS_B_COL_TEA", "C_MANAGER", "ERROR_PHONE", "學院主管電話格式"));
                                }

                                ///學院主管傳真格式
                                if (!CheckPhoneNumber(colTea.Area_Fax, colTea.Fax))
                                {
                                    AddErrorMessageRow(UniversityKey, colTea.TeacherKey, "SYS_B_COL_TEA", "C_MANAGER", "ERROR_FAX", "學院主管傳真格式");

                                    //lstsql.Add(InsertImportError(UniversityKey, colTeakey, "SYS_B_COL_TEA", "C_MANAGER", "ERROR_FAX", "學院主管傳真格式"));
                                }

                                ///學院主管電子郵件格式
                                if (!IsValid(colTea.Email))
                                {
                                    AddErrorMessageRow(UniversityKey, colTea.TeacherKey, "SYS_B_COL_TEA", "C_MANAGER", "ERROR_MAIL", "學院主管電子郵件格式");

                                    //lstsql.Add(InsertImportError(UniversityKey, colTeakey, "SYS_B_COL_TEA", "C_MANAGER", "ERROR_MAIL", "學院主管電子郵件格式"));
                                }

                                ///學院主管姓名亂碼
                                if (colTea.Name.Contains("?") || colTea.Name.Contains("&#"))
                                {
                                    AddErrorMessageRow(UniversityKey, colTea.TeacherKey, "SYS_B_COL_TEA", "C_MANAGER", "ERROR_STRING", "學院主管姓名亂碼");

                                    //lstsql.Add(InsertImportError(UniversityKey, colTeakey, "SYS_B_COL_TEA", "C_MANAGER", "ERROR_STRING", "學院主管姓名亂碼"));
                                }
                            }
                            if (colTea.Type == "Teacher")
                            {
                                ///學院聘教師姓名亂碼
                                if (colTea.Name.Contains("?") || colTea.Name.Contains("&#"))
                                {
                                    AddErrorMessageRow(UniversityKey, colTea.TeacherKey, "SYS_B_COL_TEA", "C_TEACHER", "ERROR_STRING", "學院聘教師姓名亂碼");

                                    //lstsql.Add(InsertImportError(UniversityKey, colTeakey, "SYS_B_COL_TEA", "C_TEACHER", "ERROR_STRING", "學院聘教師姓名亂碼"));
                                }

                                //學院聘教師學術專長亂碼
                                if (!string.IsNullOrEmpty(colTea.Expertise) && colTea.Expertise.Contains("?"))
                                {
                                    AddErrorMessageRow(UniversityKey, colTea.TeacherKey, "SYS_B_COL_TEA", "C_TEACHER", "ERROR_STRING", "學院聘教師學術專長亂碼");

                                    //lstsql.Add(InsertImportError(UniversityKey, colkey, "SYS_B_COL_TEA", "C_TEACHER", "ERROR_STRING", "學院聘教師學術專長亂碼"));
                                }
                            }
                        }
                        ///學院無任何學院主管
                        if (!ColNonmanager)
                        {
                            AddErrorMessageRow(UniversityKey, objcol.CollegeKey, "SYS_B_COL_TEA", "C_MANAGER", "ERROR_COL_M", "學院無任何學院主管");

                            //lstsql.Add(InsertImportError(UniversityKey, colkey, "SYS_B_COL_TEA", "C_MANAGER", "ERROR_COL_M", "學院無任何學院主管"));
                        }

                        #endregion 學院主管與學院聘任教師

                        ///學院無任何學系
                        if (objcol.DepartmentList.Count == 0)
                        {
                            AddErrorMessageRow(UniversityKey, objcol.CollegeKey, "SYS_B_COLLEGE_GROUP", "U_DEPARTMENT", "ERROR_COL_D", "學院無任何學系");

                            //lstsql.Add(InsertImportError(UniversityKey, colkey, "SYS_B_COLLEGE_GROUP", "U_DEPARTMENT", "ERROR_COL_D", "學院無任何學系"));
                        }

                        #region 學系

                        foreach (Department dep in objcol.DepartmentList.Values)
                        {
                            #region 學系基本資料
                            dep.DepartmentKey = GetKey(DatakeyList);

                            string depkey = string.Empty;

                            AddDepartmentRow(dep, PeriodKey);
                            AddCollegeGroupRow(objcol, dep, GetKey(DatakeyList));

                            //lstsql.Add(Insertdep(dep, GetKey(DatakeyList), colkey, out depkey));
                            //lstsql.Add(InsertColtoDep(colkey, depkey));
                            ///網址格式錯誤
                            if (!WebSiteIsValid(dep.Web_Address))
                            {
                                AddErrorMessageRow(UniversityKey, dep.DepartmentKey, "SYS_B_DEPARTMENT", "U_DEPARTMENT", "ERROR_WEBSITE", "網址格式錯誤");

                                //lstsql.Add(InsertImportError(UniversityKey, depkey, "SYS_B_DEPARTMENT", "U_DEPARTMENT", "ERROR_WEBSITE", "網址格式錯誤"));
                            }

                            ///學系電話格式
                            if (!CheckPhoneNumber(dep.Area_Phone, dep.Phone))
                            {
                                AddErrorMessageRow(UniversityKey, dep.DepartmentKey, "SYS_B_DEPARTMENT", "U_DEPARTMENT", "ERROR_PHONE", "學系電話格式");

                                //lstsql.Add(InsertImportError(UniversityKey, depkey, "SYS_B_DEPARTMENT", "U_DEPARTMENT", "ERROR_PHONE", "學系電話格式"));
                            }

                            ///學系傳真格式
                            if (!CheckPhoneNumber(dep.Area_Fax, dep.Fax))
                            {
                                AddErrorMessageRow(UniversityKey, dep.DepartmentKey, "SYS_B_DEPARTMENT", "U_DEPARTMENT", "ERROR_FAX", "學系傳真格式");

                                //lstsql.Add(InsertImportError(UniversityKey, depkey, "SYS_B_DEPARTMENT", "U_DEPARTMENT", "ERROR_FAX", "學系傳真格式"));
                            }

                            ///學系電子郵件格式
                            if (!IsValid(dep.Email))
                            {
                                AddErrorMessageRow(UniversityKey, dep.DepartmentKey, "SYS_B_DEPARTMENT", "U_DEPARTMENT", "ERROR_MAIL", "學系電子郵件格式");

                                //lstsql.Add(InsertImportError(UniversityKey, depkey, "SYS_B_DEPARTMENT", "U_DEPARTMENT", "ERROR_MAIL", "學系電子郵件格式"));
                            }

                            //foreach (string RelDep in dep.Realation.Keys)
                            //{
                            //    string RelDepname = dep.Realation[RelDep];
                            //    lstsql.Add(InsertRelation(UniversityKey, depkey, RelDep, RelDepname));
                            //}

                            #endregion 學系基本資料

                            #region 學系主管及教師

                            bool DepNonmanager = false;
                            foreach (Teacher tea in dep.TeacherList)
                            {
                                tea.TeacherKey = GetKey(DatakeyList);
                                string TeaKey = string.Empty;

                                AddTeacherRow(tea, PeriodKey);
                                AddDepartmentTeacherRow(dep, tea, GetKey(DatakeyList));

                                //lstsql.Add(InsertTea(tea, GetKey(DatakeyList), out TeaKey));
                                //lstsql.Add(insertDettoTea(TeaKey, GetKey(DatakeyList), depkey, tea));
                                if (tea.Type == "Manager")
                                {
                                    DepNonmanager = true;
                                    ///學系主管電話格式
                                    if (!CheckPhoneNumber(tea.Area_Phone, tea.Phone))
                                    {
                                        AddErrorMessageRow(UniversityKey, tea.TeacherKey, "SYS_B_DEP_TEA", "D_MANAGER", "ERROR_PHONE", "學系主管電話格式");

                                        //lstsql.Add(InsertImportError(UniversityKey, TeaKey, "SYS_B_DEP_TEA", "D_MANAGER", "ERROR_PHONE", "學系主管電話格式"));
                                    }

                                    ///學系主管傳真格式
                                    if (!CheckPhoneNumber(tea.Area_Fax, tea.Fax))
                                    {
                                        AddErrorMessageRow(UniversityKey, tea.TeacherKey, "SYS_B_DEP_TEA", "D_MANAGER", "ERROR_FAX", "學系主管傳真格式");

                                        //lstsql.Add(InsertImportError(UniversityKey, TeaKey, "SYS_B_DEP_TEA", "D_MANAGER", "ERROR_FAX", "學系主管傳真格式"));
                                    }

                                    ///學系主管電子郵件格式
                                    if (!IsValid(tea.Email))
                                    {
                                        AddErrorMessageRow(UniversityKey, tea.TeacherKey, "SYS_B_DEP_TEA", "D_MANAGER", "ERROR_MAIL", "學系主管電子郵件格式");

                                        //lstsql.Add(InsertImportError(UniversityKey, TeaKey, "SYS_B_DEP_TEA", "D_MANAGER", "ERROR_MAIL", "學系主管電子郵件格式"));
                                    }

                                    ///學系主管姓名亂碼
                                    if (tea.Name.Contains("?") || tea.Name.Contains("&#"))
                                    {
                                        AddErrorMessageRow(UniversityKey, tea.TeacherKey, "SYS_B_DEP_TEA", "D_MANAGER", "ERROR_STRING", "學系主管姓名亂碼");

                                        //lstsql.Add(InsertImportError(UniversityKey, TeaKey, "SYS_B_DEP_TEA", "D_MANAGER", "ERROR_STRING", "學系主管姓名亂碼"));
                                    }
                                }
                                if (tea.Type == "Teacher")
                                {
                                    ///學系聘教師姓名亂碼
                                    if (tea.Name.Contains("?") || tea.Name.Contains("&#"))
                                    {
                                        AddErrorMessageRow(UniversityKey, tea.TeacherKey, "SYS_B_DEP_TEA", "D_TEACHER", "ERROR_STRING", "學系聘教師姓名亂碼");

                                        //lstsql.Add(InsertImportError(UniversityKey, TeaKey, "SYS_B_DEP_TEA", "D_TEACHER", "ERROR_STRING", "學系聘教師姓名亂碼"));
                                    }

                                    ///學系聘教師學術專長亂碼
                                    if (!string.IsNullOrEmpty(tea.Expertise) && tea.Expertise.Contains("?"))
                                    {
                                        AddErrorMessageRow(UniversityKey, tea.TeacherKey, "SYS_B_DEP_TEA", "D_TEACHER", "ERROR_STRING", "學系聘教師學術專長亂碼");

                                        //lstsql.Add(InsertImportError(UniversityKey, TeaKey, "SYS_B_DEP_TEA", "D_TEACHER", "ERROR_STRING", "學系聘教師學術專長亂碼"));
                                    }

                                    //if ( !string.IsNullOrEmpty(tea.Expertise)|| tea.Expertise.Contains("?"))
                                    //    lstsql.Add(InsertImportError(UniKey, TeaKey, "SYS_B_DEP_TEA", "D_TEACHER", "ERROR_EMPTY", ""));
                                }
                            }
                            ///學系無任何主管
                            if (!DepNonmanager && dep.SystemList.Any(x => x.Stop.Equals("Y")))
                            {
                                AddErrorMessageRow(UniversityKey, dep.DepartmentKey, "SYS_B_DEP_TEA", "D_MANAGER", "ERROR_DEP_M", "學系無任何主管");

                                //lstsql.Add(InsertImportError(UniversityKey, depkey, "SYS_B_DEPARTMENT", "D_MANAGER", "ERROR_DEP_M", "學系無任何主管"));
                            }

                            #endregion 學系主管及教師

                            #region 學制

                            foreach (Educationalsystem edu in dep.SystemList)
                            {
                                edu.SchoolSystemKey = GetKey(DatakeyList);
                                AddSchoolSystemRow(dep, edu);
                                //string dep_det_key = string.Empty;
                                //lstsql.Add(Insertedu(edu, GetKey(DatakeyList), depkey, out dep_det_key));
                                if (edu.Stop == "Y")
                                {
                                    ///畢業學分或修業年限為0
                                    if (edu.Required_Year.Equals(decimal.Zero))
                                    {
                                        AddErrorMessageRow(UniversityKey, edu.SchoolSystemKey, "SYS_B_DEP_DET", "U_DEP_DET", "ERROR_DEP_DET", "畢業學分或修業年限為0");

                                        //lstsql.Add(InsertImportError(UniversityKey, dep_det_key, "SYS_B_DEP_DET", "U_DEP_DET", "ERROR_DEP_DET", "畢業學分或修業年限為0"));
                                    }

                                    if (edu.Max_Required_Year.Equals(decimal.Zero))
                                    {
                                        AddErrorMessageRow(UniversityKey, edu.SchoolSystemKey, "SYS_B_DEP_DET", "U_DEP_DET", "ERROR_DEP_DET", "畢業學分或修業年限為0");

                                        //lstsql.Add(InsertImportError(UniversityKey, dep_det_key, "SYS_B_DEP_DET", "U_DEP_DET", "ERROR_DEP_DET", "畢業學分或修業年限為0"));
                                    }

                                    if (edu.Required_Credit.Equals(decimal.Zero))
                                    {
                                        AddErrorMessageRow(UniversityKey, edu.SchoolSystemKey, "SYS_B_DEP_DET", "U_DEP_DET", "ERROR_DEP_DET", "畢業學分或修業年限為0");

                                        //lstsql.Add(InsertImportError(UniversityKey, dep_det_key, "SYS_B_DEP_DET", "U_DEP_DET", "ERROR_DEP_DET", "畢業學分或修業年限為0"));
                                    }

                                    if (edu.Required_Year == 0)
                                    {
                                        AddErrorMessageRow(UniversityKey, edu.SchoolSystemKey, "SYS_B_DEP_DET", "U_DEP_DET", "ERROR_DEP_DET", "畢業學分或修業年限為0");

                                        //lstsql.Add(InsertImportError(UniversityKey, dep_det_key, "SYS_B_DEP_DET", "U_DEP_DET", "ERROR_DEP_DET", "畢業學分或修業年限為0"));
                                    }

                                    if (edu.Max_Required_Year == 0)
                                    {
                                        AddErrorMessageRow(UniversityKey, edu.SchoolSystemKey, "SYS_B_DEP_DET", "U_DEP_DET", "ERROR_DEP_DET", "畢業學分或修業年限為0");

                                        //lstsql.Add(InsertImportError(UniversityKey, dep_det_key, "SYS_B_DEP_DET", "U_DEP_DET", "ERROR_DEP_DET", "畢業學分或修業年限為0"));
                                    }

                                    if (edu.Required_Credit == 0)
                                    {
                                        AddErrorMessageRow(UniversityKey, edu.SchoolSystemKey, "SYS_B_DEP_DET", "U_DEP_DET", "ERROR_DEP_DET", "畢業學分或修業年限為0");

                                        //lstsql.Add(InsertImportError(UniversityKey, dep_det_key, "SYS_B_DEP_DET", "U_DEP_DET", "ERROR_DEP_DET", "畢業學分或修業年限為0"));
                                    }
                                }
                            }
                            ///學系無任何學制
                            if (dep.SystemList.Count == 0)
                            {
                                AddErrorMessageRow(UniversityKey, dep.DepartmentKey, "SYS_B_DEP_DET", "U_DEP_DET", "ERROR_DEP", "學系無任何學制");

                                //lstsql.Add(InsertImportError(UniversityKey, depkey, "SYS_B_DEP_DET", "U_DEP_DET", "ERROR_DEP", "學系無任何學制"));
                            }

                            #endregion 學制
                        }

                        #endregion 學系
                    }

                    #endregion 學院與學系單位

                    //Agent_Conn.ActiveucClient.SQLExec(lstsql.ToArray(), out Error);

                    //if (string.IsNullOrEmpty(Error))
                    //    return true;
                    //else
                    //    return false;
                }
                Console.WriteLine(KeyIndex.ToString());
                Agent_Conn.ActiveucClient.ExecuteSqlBulkInsert(InsertUniversityDataTable);
                Agent_Conn.ActiveucClient.ExecuteSqlBulkInsert(InsertUniversityDetailDataTable);
                Agent_Conn.ActiveucClient.ExecuteSqlBulkInsert(InsertUniversityAreaDataTable);
                Agent_Conn.ActiveucClient.ExecuteSqlBulkInsert(InsertUnitDataTable);
                Agent_Conn.ActiveucClient.ExecuteSqlBulkInsert(InsertUniversityTeacherDataTable);
                Agent_Conn.ActiveucClient.ExecuteSqlBulkInsert(InsertCollegeDataTable);
                Agent_Conn.ActiveucClient.ExecuteSqlBulkInsert(InsertCollegeTeacherDataTable);
                Agent_Conn.ActiveucClient.ExecuteSqlBulkInsert(InsertCollegeGroupDataTable);
                Agent_Conn.ActiveucClient.ExecuteSqlBulkInsert(InsertDepartmentDataTable);
                Agent_Conn.ActiveucClient.ExecuteSqlBulkInsert(InsertDepartmentTeacherDataTable);
                Agent_Conn.ActiveucClient.ExecuteSqlBulkInsert(InsertSchoolSystemDataTable);
                Agent_Conn.ActiveucClient.ExecuteSqlBulkInsert(InsertTeacherDataTable);

                #endregion 匯入檢查
                string[] ErrorMessageKey, ErrorCollegeKey, ErrorDepartmentKey, ErrorSchoolSystemKey, ErrorTeacherKey;
                ErrorMessageKey = IPEntities.GetsysKey("SEQ_RPT", InsertErrorMessageDataTable.Rows.Count);
                ErrorCollegeKey = IPEntities.GetsysKey("SEQ_RPT", InsertErrrorCollegeDataTable.Rows.Count);
                ErrorDepartmentKey = IPEntities.GetsysKey("SEQ_RPT", InsertErrorDepartmentDataTable.Rows.Count);
                ErrorSchoolSystemKey = IPEntities.GetsysKey("SEQ_RPT", InsertErrorSchoolSystemDataTable.Rows.Count);
                ErrorTeacherKey = IPEntities.GetsysKey("SEQ_RPT", InsertErrorTeacherDataTable.Rows.Count);
                InertKeytoDataTable(InsertErrorMessageDataTable, ErrorMessageKey, "IMPORT_ERROR_KEY");
                InertKeytoDataTable(InsertErrrorCollegeDataTable, ErrorCollegeKey, "COLLEGE_KEY");
                InertKeytoDataTable(InsertErrorDepartmentDataTable, ErrorDepartmentKey, "DEPARTMENT_KEY");
                InertKeytoDataTable(InsertErrorSchoolSystemDataTable, ErrorSchoolSystemKey, "DET_WRONG_KEY");
                InertKeytoDataTable(InsertErrorTeacherDataTable, ErrorTeacherKey, "TEACHER_WRONG_KEY");
                //Agent_Conn.ActiveucClient.SQLExec(ErrorListSql.ToArray(), out Error);
                Agent_Conn.ActiveucClient.ExecuteSqlBulkInsert(InsertErrorMessageDataTable);
                Agent_Conn.ActiveucClient.ExecuteSqlBulkInsert(InsertErrrorCollegeDataTable);
                Agent_Conn.ActiveucClient.ExecuteSqlBulkInsert(InsertErrorDepartmentDataTable);
                Agent_Conn.ActiveucClient.ExecuteSqlBulkInsert(InsertErrorSchoolSystemDataTable);
                Agent_Conn.ActiveucClient.ExecuteSqlBulkInsert(InsertErrorTeacherDataTable);
                #endregion
            }
            catch (Exception ex)
            {
            }

            return true;
        }

        public void InertKeytoDataTable(DataTable TargetTable, string[] KeyList, string PrimaryKey)
        {
            int RowIndex = 0;
            foreach (string Key in KeyList)
            {
                TargetTable.Rows[RowIndex][PrimaryKey] = Key;
                RowIndex++;
            }
        }

        #region 匯入資料庫

        public static string GetLocalIPAddress()
        {
            var host = Dns.GetHostEntry(Dns.GetHostName());
            foreach (var ip in host.AddressList)
            {
                if (ip.AddressFamily == AddressFamily.InterNetwork)
                {
                    return ip.ToString();
                }
            }
            throw new Exception("No network adapters with an IPv4 address in the system!");
        }

        private string GetPeriod(string Year)
        {
            return Agent_Conn.ActiveucClient.GetDataReader(string.Format(@"    SELECT PERIOD_KEY FROM SYS_B_PERIOD WHERE YEAR='{0}' AND SEMESTER=2", Year), "").Rows[0]["PERIOD_KEY"].ToString();
        }

        private IResult InsertUniversity(Univerty objuni, string DataKey, string Period)
        {
            UniversityViewModel university = new UniversityViewModel();
            UniversityService universityService = new UniversityService();
            university.RPT_MST_KEY = Period;
            university.UNIVERSITY_KEY = DataKey;
            university.UNIVERSITY_SERIAL_KEY = 1;
            university.CUSTOMIEZ_UNIVERSITY_ID = objuni.CUSTOMIEZ_UNIVERSITY_ID;
            university.UNIVERSITY_ID = objuni.Univerty_ID;
            university.UNIVERSITY_NAME = objuni.Univerty_Name;
            university.ENGLISH_NAME = objuni.Eng_Univerty_Name;
            if (objuni.Uuniverty_Type.Contains("大學"))
                objuni.Uuniverty_Type = "Reg";
            if (objuni.Uuniverty_Type.Contains("技職"))
                objuni.Uuniverty_Type = "Tech";
            if (objuni.Univerty_ID.Contains("R"))
                objuni.Uuniverty_Type = "Rel";
            if (objuni.Univerty_Name.Contains("空中"))
                objuni.Uuniverty_Type = "Air";
            university.UNIVERSITY_TYPE = objuni.Uuniverty_Type;
            university.UNIVERSITY_KIND = objuni.BuildType.ToString();
            string Sort = string.Empty;
            if (university.UNIVERSITY_NAME.Contains("大學"))
                Sort = "Uni";
            if (university.UNIVERSITY_NAME.Contains("學院"))
                Sort = "Col";
            if (university.UNIVERSITY_NAME.Contains("專科"))
                Sort = "Tra";
            university.UNIVERSITY_SORT = Sort;
            university.WEB_ADDRESS = objuni.WebAddress;
            university.COMMENT = objuni.Comment;
            university.IMPORT_TYPE = IMPORT_TYPE;
            university.ACTIVE = "N";
            university.TRX_MODE = "AddNew";
            university.TRX_DATE = Seq.GetSysDateTime();
            university.TRX_USER_KEY = "Robot";
            university.TRX_USER_SERIAL_KEY = 1;
            university.LOCAL_HOST_IP = GetLocalIPAddress();
            university.LOCAL_HOST_NAME = Dns.GetHostName();
            return universityService.Add(university);
        }

        #region 驗證---未完成

        private string CheckUniversity(Univerty Uni)
        {
            string UNIVERSITY_KEY = string.Empty;
            string Sql = string.Format(@"SELECT * FROM SYS_B_UNIVERSITY WHERE UNIVERSITY_ID='{0}'", Uni.Univerty_ID);
            DataTable Dt = Agent_Conn.ActiveucClient.GetDataReader(Sql, "SYS_B_UNIVERSITY");
            if (Dt.Rows.Count > 0)
            {
                UNIVERSITY_KEY = Dt.Rows[0]["UNIVERSITY_KEY"].ToString();
                if (Uni.WebAddress != Dt.Rows[0]["WEB_ADDRESS"].ToString() || Uni.Comment != Dt.Rows[0]["COMMENT"].ToString())
                {
                    string ErrorMsg = string.Empty;
                    string UpdateSql = string.Format(@"
MERGE INTO SYS_B_UNIVERSITY U
USING (SELECT UNIVERSITY_ID FROM SYS_B_UNIVERSITY WHERE UNIVERSITY_ID='{0}') S
ON (U.UNIVERSITY_ID=S.UNIVERSITY_ID)
WHEN MATCHED THEN
UPDATE SET U.UNIVERSITY_SERIAL_KEY=U.UNIVERSITY_SERIAL_KEY+1,U.WEB_ADDRESS='{1}',U.COMMENT=N'{2}'", Uni.Univerty_ID, Uni.WebAddress, Uni.Comment);
                    Agent_Conn.ActiveucClient.SQLExec(UpdateSql, 1, out ErrorMsg);
                }
            }
            else
            {
                string Key = Agent_Conn.ActiveucClient.GetHexKey(Agent_Conn.ActiveucClient.GetSysKey("SEQ_RPT"));
                string ErrorMsg = string.Empty;
                string InsertSql = string.Format(@"

 INSERT INTO SYS_B_UNIVERSITY
 (UNIVERSITY_KEY,UNIVERSITY_SERIAL_KEY
 ,CUSTOMIEZ_UNIVERSITY_ID,UNIVERSITY_ID,UNIVERSITY_NAME,ENGLISH_NAME
 ,UNIVERSITY_TYPE,UNIVERSITY_KIND
 ,WEB_ADDRESS,COMMENT
 ,ACTIVE,TRX_DATE,TRX_USER_KEY,TRX_USER_SERIAL_KEY)
 VALUES
 ('{0}','{1}'
 ,'{2}','{3}'
 ,'{4}','{5}'
 ,'{6}','{7}'
 ,'{8}',N'{9}'
 ,'{10}','{11}','{12}','{13}')", Key, 1, Uni.CUSTOMIEZ_UNIVERSITY_ID, Uni.Univerty_ID, Uni.Univerty_Name, Uni.Eng_Univerty_Name
                     , Uni.Uuniverty_Type, Uni.BuildType
                     , Uni.WebAddress, Uni.Comment, 'Y', DateTime.Now.ToString("yyyy/MM/dd HH:mm:ss"), "Robot", 1);

                Agent_Conn.ActiveucClient.SQLExec(InsertSql, 1, out ErrorMsg);
            }
            return UNIVERSITY_KEY;
        }

        private void CheckDetail(Detail Det)
        {
            string UNIVERSITY_KEY = string.Empty;
            string Sql = string.Format(@"SELECT * FROM SYS_B_UNIVERSITY_DETAIL WHERE UNIVERSITY_ID='{0}' AND MODFIY_TYPE='{1}' AND DATE='{2}'"
                , Det.UNIVERSITY_ID, Det.MODFIY_TYPE, Det.DATE);
            DataTable Dt = Agent_Conn.ActiveucClient.GetDataReader(Sql, "SYS_B_UNIVERSITY_DETAIL");
            if (Dt.Rows.Count > 0)
            {
                if (Det.DATE != Dt.Rows[0]["DATE"].ToString())
                {
                    string ErrorMsg = string.Empty;
                    string UpdateSql = string.Format(@"
MERGE INTO SYS_B_UNIVERSITY U
USING (SELECT UNIVERSITY_ID FROM SYS_B_UNIVERSITY_DETAIL WHERE DETAIL_KEY='{0}') S
ON (U.UNIVERSITY_ID=S.UNIVERSITY_ID)
WHEN MATCHED THEN
UPDATE SET U.DETAIL_SERIAL_KEY=U.DETAIL_SERIAL_KEY+1,U.DATE='{1}'", Dt.Rows[0]["DETAIL_KEY"].ToString(), Det.DATE);
                    Agent_Conn.ActiveucClient.SQLExec(UpdateSql, 1, out ErrorMsg);
                }
            }
            else
            {
                string Key = Agent_Conn.ActiveucClient.GetHexKey(Agent_Conn.ActiveucClient.GetSysKey("SEQ_RPT"));
                string ErrorMsg = string.Empty;
                string InsertSql = string.Format(@"  INSERT INTO SYS_B_UNIVERSITY_DETAIL
  (DETAIL_KEY,DETAIL_SERIAL_KEY,UNIVERSITY_ID,MODFIY_TYPE
  ,DATE,COMMENT
  ,ACTIVE,TRX_DATE,TRX_USER_KEY,TRX_USER_SERIAL_KEY)
  VALUES
  ('{0}','{1}','{2}','{3}'
,'{4}','{5}','{6}'
,'{7}','{8}','{9}')", Key, 1, Det.UNIVERSITY_ID.PadLeft(4, '0'), Det.MODFIY_TYPE, Det.DATE, Det.COMMENT
                               , 'Y', DateTime.Now.ToString("yyyy/MM/dd HH:mm:ss"), "Robot", 1);

                Agent_Conn.ActiveucClient.SQLExec(InsertSql, 1, out ErrorMsg);
            }
        }

        private void CheckArea(Univerty_Area Area)
        {
            string UNIVERSITY_KEY = Public.GetUniversityKeybyCustomiezUniversityId(Area.CUSTOMIEZ_UNIVERSITY_ID);
            string Sql = string.Format(@"SELECT * FROM SYS_B_UNIVERSITY_AREA WHERE UNIVERSITY_KEY='{0}' AND AREA_NAME='{1}' AND ADDRESS='{2}'"
                , UNIVERSITY_KEY, Area.Name, Area.Address);
            DataTable Dt = Agent_Conn.ActiveucClient.GetDataReader(Sql, "SYS_B_UNIVERSITY_AREA");
            if (Dt.Rows.Count > 0)
            {
                if (Area.Area_Phone != Dt.Rows[0]["AREA_PHONE_NUMBER"].ToString() || Area.Phone != Dt.Rows[0]["PHONE"].ToString()
                    || Area.Area_Fax != Dt.Rows[0]["AREA_FAX_NUMBER"].ToString() || Area.Fax != Dt.Rows[0]["FAX"].ToString()
                    || Area.EXTENSION != Dt.Rows[0]["EXTENSION"].ToString())
                {
                }
            }
            else
            {
                string Key = Agent_Conn.ActiveucClient.GetHexKey(Agent_Conn.ActiveucClient.GetSysKey("SEQ_RPT"));
                string ErrorMsg = string.Empty;
                string InsertSql = string.Format(@"
   INSERT INTO SYS_B_UNIVERSITY_AREA
  (UNIVERSITY_AREA_KEY,UNIVERSITY_AREA_SERIAL_KEY
  ,UNIVERSITY_KEY,AREA_NAME,UNIVERSITY_TYPE
  ,ADDRESS_NUMBER,[ADDRESS],PHONE,WEB_ADDRESS,COUNTY_ID,FAX
  ,ACTIVE,TRX_DATE,TRX_USER_KEY,TRX_USER_SERIAL_KEY,AREA_PHONE_NUMBER,AREA_FAX_NUMBER,EXTENSION)
  VALUES
  ('{0}','{1}'
  ,'{2}','{3}','{4}'
  ,'{5}',N'{6}','{7}','{8}'
  ,'{9}','{10}','{11}','{12}','{13}','{14}','{15}','{16}','{17}')", Key, 1, UNIVERSITY_KEY, Area.Name, Area.Type
                             , Area.Area_id, Area.Address, Area.Phone, Area.WebAddress, Area.County, Area.Fax
                             , 'Y', DateTime.Now.ToString("yyyy/MM/dd HH:mm:ss"), "Robot", 1, Area.Area_Phone, Area.Area_Fax, Area.EXTENSION);

                Agent_Conn.ActiveucClient.SQLExec(InsertSql, 1, out ErrorMsg);
            }
        }

        private void CheckCol(College Col)
        {
            string UNIVERSITY_KEY = Public.GetUniversityKeybyCustomiezUniversityId(Col.CUSTOMIEZ_UNIVERSITY_ID);
            string Sql = string.Format(@"SELECT * FROM SYS_B_COLLEGE C WHERE C.UNIVERSITY_KEY='{0}' AND C.CUSTOMIEZ_COLLEGE_ID='{1}'"
                , UNIVERSITY_KEY, Col.CUSTOMIEZ_COLLEGE_ID);
            DataTable Dt = Agent_Conn.ActiveucClient.GetDataReader(Sql, "SYS_B_UNIVERSITY_AREA");
            if (Dt.Rows.Count > 0)
            {
            }
            else
            {
                string Key = Agent_Conn.ActiveucClient.GetHexKey(Agent_Conn.ActiveucClient.GetSysKey("SEQ_RPT"));
                string ErrorMsg = string.Empty;
                string InsertSql = string.Format(@"
  INSERT INTO SYS_B_COLLEGE
  (COLLEGE_KEY,COLLEGE_SERIAL_KEY
  ,UNIVERSITY_KEY,CUSTOMIEZ_COLLEGE_ID
  ,COLLEGE_NAME
  ,ACTIVE,TRX_DATE,TRX_USER_KEY,TRX_USER_SERIAL_KEY)
  VALUES
  ('{0}','{1}','{2}','{3}','{4}','{5}','{6}','{7}','{8}')"
                , Key, 1, UNIVERSITY_KEY, Col.CUSTOMIEZ_COLLEGE_ID, Col.Name, 'Y', DateTime.Now.ToString("yyyy/MM/dd HH:mm:ss"), "Robot", 1);

                Agent_Conn.ActiveucClient.SQLExec(InsertSql, 1, out ErrorMsg);
            }
        }

        private void CheckDepartment(Department Dep)
        {
        }

        private void CheckSystem(Educationalsystem System)
        {
        }

        private void CheckTeacher(Teacher Tea)
        {
        }

        #endregion

        private string insertDetail(Detail objdet, string UniKey, string DataKey)
        {
            string Key = Seq.GetsysKey("SEQ_RPT");
            string sql = string.Format(@"  INSERT INTO SYS_B_UNIVERSITY_DETAIL
  (DETAIL_KEY,DETAIL_SERIAL_KEY,UNIVERSITY_KEY,MODFIY_TYPE
  ,DATE,COMMENT
  ,ACTIVE,TRX_DATE,TRX_USER_KEY,TRX_USER_SERIAL_KEY)
  VALUES
  ('{0}','{1}','{2}','{3}'
,'{4}','{5}','{6}'
,'{7}','{8}','{9}')", DataKey, 1, UniKey.PadLeft(4, '0'), objdet.MODFIY_TYPE, objdet.DATE, objdet.COMMENT
                           , 'N', DateTime.Now.ToString("yyyy/MM/dd HH:mm:ss"), "Robot", 1);
            return sql;
        }

        private string InsertArea(Univerty_Area area, string DataKey, string unikey, out string areakey)
        {
            //string Key = Seq.GetsysKey("SEQ_RPT");
            areakey = DataKey;
            string Sql = string.Format(@"
   INSERT INTO SYS_B_UNIVERSITY_AREA
  (UNIVERSITY_AREA_KEY,UNIVERSITY_AREA_SERIAL_KEY
  ,UNIVERSITY_KEY,AREA_NAME,UNIVERSITY_TYPE
  ,ADDRESS_NUMBER,[ADDRESS],PHONE,WEB_ADDRESS,COUNTY_ID,FAX
  ,ACTIVE,TRX_DATE,TRX_USER_KEY,TRX_USER_SERIAL_KEY,AREA_PHONE_NUMBER,AREA_FAX_NUMBER,EXTENSION,COL_OF_LEETER,THIRD_DISTRICT)
  VALUES
  ('{0}','{1}'
  ,'{2}',N'{3}','{4}'
  ,'{5}',N'{6}',N'{7}','{8}'
  ,'{9}','{10}','{11}','{12}','{13}','{14}','{15}','{16}','{17}','{18}','{19}')", DataKey, 1, unikey, area.Name, area.Type
                               , area.Area_id, area.Address, area.Phone, area.WebAddress, area.County, area.Fax
                               , 'N', DateTime.Now.ToString("yyyy/MM/dd HH:mm:ss"), "Robot", 1
                               , area.Area_Phone, area.Area_Fax, area.EXTENSION, area.Col_of_Leeter, area.THIRD_DISTRICT);
            return Sql;
        }

        private string InsertCol(College objcol, string DataKey, string unikey, string uniid, string areakey, out string colKey)
        {
            //string Key = Seq.GetsysKey("SEQ_RPT");
            colKey = DataKey;
            string Sql = string.Format(@"
  INSERT INTO SYS_B_COLLEGE
  (COLLEGE_KEY,COLLEGE_SERIAL_KEY
  ,UNIVERSITY_KEY,CUSTOMIEZ_COLLEGE_ID
  ,COLLEGE_NAME
  ,ACTIVE,TRX_DATE,TRX_USER_KEY,TRX_USER_SERIAL_KEY)
  VALUES
  ('{0}','{1}','{2}','{3}','{4}','{5}','{6}','{7}','{8}')"
                , DataKey, 1, unikey, objcol.CUSTOMIEZ_COLLEGE_ID, objcol.Name, 'N', DateTime.Now.ToString("yyyy/MM/dd HH:mm:ss"), "Robot", 1);
            return Sql;
        }

        private string InsertUnit(Unit objunit, string DataKey, string unikey, out string UnitKey)
        {
            UnitService Unitservice = new UnitService();
            UnitViewModel unit = new UnitViewModel();
            //UnitKey = Seq.GetsysKey("SEQ_RPT");
            UnitKey = DataKey;
            unit.UNIT_KEY = DataKey;
            unit.UNIT_SERIAL_KEY = 1;
            unit.UNIVERSITY_KEY = unikey;
            unit.CUSTOMIEZ_UNIT_ID = objunit.CUSTOMIEZ_UNIT_ID;
            unit.UNIT_NAME = objunit.Name;
            unit.UNIT_TYPE = objunit.TYPE;
            unit.E_MAIL = objunit.E_MAIL;
            unit.AREA_FAX_NUMBER = objunit.AREA_FAX;
            unit.FAX = objunit.FAX;
            unit.AREA_PHONE_NUMBER = objunit.AREA_PHONE;
            unit.PHONE = objunit.PHONE;
            unit.EXTENSION = objunit.EXTENSION;
            unit.WEB_ADDRESS = objunit.WEB_ADDRESS;
            unit.INDEPENDENT_ENGAGE = objunit.INDEPENDENT_ENGAGE;
            unit.INDEPENDENT_RESEARCH = objunit.INDEPENDENT_RESEARCH;
            unit.ACTIVE = "N";
            unit.TRX_MODE = "AddNew";
            unit.TRX_DATE = Seq.GetSysDateTime();
            unit.TRX_USER_KEY = "Robot";
            unit.TRX_USER_SERIAL_KEY = 1;
            unit.LOCAL_HOST_IP = GetLocalIPAddress();
            unit.LOCAL_HOST_NAME = Dns.GetHostName();
            Unitservice.Add(unit);
            string Key = Seq.GetsysKey("SEQ_RPT");
            string Sql = string.Format(@"
  INSERT INTO SYS_B_UNI_UNIT
  (UNI_UNIT_KEY,UNI_UNIT_SERIAL_KEY
  ,UNIVERSITY_KEY,CUSTOMIEZ_UNIT_ID
  ,UNIT_NAME,UNIT_TYPE,INDEPENDENT_ENGAGE,INDEPENDENT_RESEARCH
  ,ACTIVE,TRX_DATE,TRX_USER_KEY,TRX_USER_SERIAL_KEY)
  VALUES
  ('{0}','{1}','{2}','{3}','{4}','{5}','{6}','{7}','{8}','{9}','{10}','{11}')"
                , Key, 1, unikey, objunit.CUSTOMIEZ_UNIT_ID, objunit.Name, objunit.TYPE
                , objunit.INDEPENDENT_ENGAGE, objunit.INDEPENDENT_RESEARCH, 'N', DateTime.Now.ToString("yyyy/MM/dd HH:mm:ss"), "Robot", 1);
            return Sql;
        }

        private string InsertAreatoCol(string areakey, string colkey)
        {
            string Key = Seq.GetsysKey("SEQ_RPT");
            string Sql = string.Format(@" INSERT INTO SYS_B_AREA_GROUP
 (AREA_GROUP_KEY,AREA_GROUP_SERIAL_KEY
 ,UNIVERSITY_AREA_KEY,COLLEGE_KEY
 ,ACTIVE,TRX_DATE,TRX_USER_KEY,TRX_USER_SERIAL_KEY)
 VALUES
 ('{0}','{1}','{2}','{3}','{4}','{5}','{6}','{7}')", Key, 1, areakey, colkey, 'N', DateTime.Now.ToString("yyyy/MM/dd HH:mm:ss"), "Robot", 1);
            return Sql;
        }

        private string Insertdep(Department objdep, string DataKey, string colkey, out string depkey)
        {
            string Year = Agent_Conn.ActiveucClient.GetDataReader(string.Format(@"    SELECT PERIOD_KEY FROM SYS_B_PERIOD WHERE YEAR='{0}' AND SEMESTER=2", objdep.Year), "").Rows[0]["PERIOD_KEY"].ToString();
            //string Key = Seq.GetsysKey("SEQ_RPT");
            depkey = DataKey;
            string Sql = string.Format(@"  INSERT INTO SYS_B_DEPARTMENT
  (DEPARTMENT_KEY,DEPARTMENT_SERIAL_KEY,RPT_MST_KEY
  ,CUSTOMIEZ_DEPARTMENT_ID,DEPARTMENT_ID,DEPARTMENT_NAME,E_MAIL,FAX,PHONE,WEB_ADDRESS,EXTENSION
 ,ACTIVE,TRX_DATE,TRX_USER_KEY,TRX_USER_SERIAL_KEY,AREA_PHONE_NUMBER,AREA_FAX_NUMBER,IMPORT_TYPE,ISCED_ID)
  VALUES
  ('{0}','{1}','{2}','{3}','{4}','{5}','{6}','{7}','{8}','{9}','{10}','{11}','{12}','{13}','{14}','{15}','{16}','{17}','{18}')",
            DataKey, 1, Year, objdep.CUSTOMIEZ_DEPARTMENT_ID, objdep.Department_id, objdep.Department_Name
            , objdep.Email, objdep.Fax, objdep.Phone, objdep.Web_Address, objdep.EXTENSION
            , 'N', DateTime.Now.ToString("yyyy/MM/dd HH:mm:ss"), "Robot", 1, objdep.Area_Phone, objdep.Area_Fax, IMPORT_TYPE, objdep.ISCED_ID);
            return Sql;
        }

        private string InsertRelation(string Unikey, string DepKey, string RelDepkey, string RelDepname)
        {
            string Key = Seq.GetsysKey("SEQ_RPT");
            string Sql = string.Format(@"  INSERT INTO SYS_B_DEP_DEP
  (DEP_DEP_KEY,DEP_DEP_SERIAL_KEY,UNIVERSITY_KEY,DEPARTMENT_KEY,DEP_DEPARTMENT_KEY,DEP_NAME
,ACTIVE,TRX_DATE,TRX_USER_KEY,TRX_USER_SERIAL_KEY)
  VALUES
  ('{0}','{1}','{2}','{3}','{4}','{5}','{6}','{7}','{8}','{9}')", Key, 1
  , Unikey, DepKey, RelDepkey, RelDepname, 'N', DateTime.Now.ToString("yyyy/MM/dd HH:mm:ss"), "Robot", 1);
            return Sql;
        }

        private string InsertColtoDep(string colKey, string Depkey)
        {
            string Key = Seq.GetsysKey("SEQ_RPT");
            string Sql = string.Format(@" INSERT INTO SYS_B_COLLEGE_GROUP
 (COLLEGE_GROUP_KEY,COLLEGE_GROUP_SERIAL_KEY
 ,COLLEGE_KEY,DEPARTMENT_KEY
 ,ACTIVE,TRX_DATE,TRX_USER_KEY,TRX_USER_SERIAL_KEY)
 VALUES
 ('{0}','{1}','{2}','{3}','{4}','{5}','{6}','{7}')", Key, 1, colKey, Depkey, 'N', DateTime.Now.ToString("yyyy/MM/dd HH:mm:ss"), "Robot", 1);
            return Sql;
        }

        private string Insertedu(Educationalsystem objedu, string DataKey, string depkey, out string dep_det_key)
        {
            //string Key = Seq.GetsysKey("SEQ_RPT");
            dep_det_key = DataKey;
            string Sql = string.Format(@" INSERT INTO SYS_B_DEP_DET
 (DEP_DET_KEY,DEP_DET_SERIAL_KEY
 ,CUSTOMIEZ_SYSTEM_ID,DEPARTMENT_KEY,DEP_DET_ID,DEP_CLASS_NAME,DEP_DET_NAME,TOTAL_CLASS,REQUIRED_CREDIT,MAX_REQUIRED_YEAR,REQUIRED_YEAR,STATUS,COMMENT
 ,ACTIVE,TRX_DATE,TRX_USER_KEY,TRX_USER_SERIAL_KEY)
 VALUES
 ('{0}','{1}','{2}','{3}','{4}','{5}','{6}','{7}','{8}','{9}','{10}','{11}','{12}','{13}','{14}','{15}','{16}')", DataKey, 1
            , objedu.CUSTOMIEZ_SYSTEM_ID, depkey, objedu.System_id, objedu.Class_Name, objedu.System_Name, objedu.TotalClass
            , objedu.Required_Credit, objedu.Max_Required_Year, objedu.Required_Year, objedu.Stop
            , objedu.Comment, 'N', DateTime.Now.ToString("yyyy/MM/dd HH:mm:ss"), "Robot", 1);
            return Sql;
        }

        private string InsertTea(Teacher tea, string DataKey, out string TeacherKey)
        {
            string Sql = string.Empty;
            string key = string.Empty;
            //key = Seq.GetsysKey("SEQ_RPT");
            TeacherKey = key;
            try
            {
                string Year = Agent_Conn.ActiveucClient.GetDataReader(string.Format(@"SELECT PERIOD_KEY FROM SYS_B_PERIOD WHERE YEAR='{0}' AND SEMESTER=2", tea.YEAR), "").Rows[0]["PERIOD_KEY"].ToString();

                if (tea.Job_Title.Contains("校長"))
                    tea.Type = "President";
                if (tea.Job_Title.Contains("副校長"))
                    tea.Type = "V_President";
                Sql = string.Format(@"INSERT INTO SYS_B_TEACHER
(TEACHER_KEY
,TEACHER_SERIAL_KEY
,RPT_MST_KEY
,CUSTOMIEZ_TEACHER_ID
,TEACHER_TYPE
,TEACHER_NAME
,JOB_TITLE
,RANK,ORGAN
,EXPERTISE
,EDUCATION_SCHOOL
,EDUCATION_DEPARTMENT
,EDUCATION_RANK
,OFFICE
,PHONE
,EXTENSION
,FAX
,EMAIL
,TRANSFER
,ACTIVE
,TRX_DATE
,TRX_USER_KEY
,TRX_USER_SERIAL_KEY
,AREA_PHONE_NUMBER
,AREA_FAX_NUMBER
,IMPORT_TYPE
,GENDER
,EMPLOYED_STATE
,IS_AGENT
,AGENT_NAME)
VALUES
(N'{0}',N'{1}',N'{2}',N'{3}',N'{4}'
,N'{5}',N'{6}',N'{7}',N'{8}',N'{9}'
,N'{10}',N'{11}',N'{12}',N'{13}',N'{14}'
,N'{15}',N'{16}',N'{17}',N'{18}',N'{19}',N'{20}',N'{21}',N'{22}',N'{23}',N'{24}',N'{25}',N'{26}',N'{27}',N'{28}',N'{29}')",
                                                                        DataKey, 1, Year, tea.CUSTOMIEZ_TEACHER_ID == null ? Guid.NewGuid().ToString() : tea.CUSTOMIEZ_TEACHER_ID
                                                                        , tea.Type
                                                                        , tea.Name
                                                                        , tea.Job_Title
                                         , tea.Rank, tea.Organ, tea.Expertise, tea.EducationSchool, tea.EducationDepartment
                                         , tea.Education_Rank, tea.Office, tea.Phone, tea.Extension, tea.Fax
                                         , tea.Email, tea.TRANSFER
                                         , 'N', DateTime.Now.ToString("yyyy/MM/dd HH:mm:ss"), "Robot", 1
                                         , tea.Area_Phone, tea.Area_Fax, IMPORT_TYPE, tea.Gender, tea.Employedstate, tea.IS_AGENT, tea.AGENT_NAME);
            }
            catch (Exception ex)
            {
            }

            return Sql;
        }

        private string insertDettoTea(string TeaKey, string DataKey, string DepKey, Teacher Tea)
        {
            //string key = Seq.GetsysKey("SEQ_RPT");
            string Sql = string.Format(@"INSERT INTO SYS_B_DEP_TEA
(DEP_TEA_KEY,DEP_TEA_SERIAL_KEY,DEPARTMENT_KEY,TEACHER_KEY,REGULAR
,ACTIVE,TRX_DATE,TRX_USER_KEY,TRX_USER_SERIAL_KEY)
VALUES
('{0}','{1}','{2}','{3}','{4}'
,'{5}','{6}','{7}','{8}')", DataKey, 1, DepKey, TeaKey, Tea.IS_REGULAR, 'N', DateTime.Now.ToString("yyyy/MM/dd HH:mm:ss"), "Robot", 1);
            return Sql;
        }

        private string InsertColtoTea(string colTeakey, string DataKey, string ColKey, Teacher Tea)
        {
            //string key = Seq.GetsysKey("SEQ_RPT");
            string sql = string.Format(@"INSERT INTO SYS_B_COL_TEA
(COL_TEA_KEY,COL_TEA_SERIAL_KEY,COLLEGE_KEY,TEACHER_KEY,REGULAR
,ACTIVE,TRX_DATE,TRX_USER_KEY,TRX_USER_SERIAL_KEY)
VALUES
('{0}','{1}','{2}','{3}'
,'{4}','{5}','{6}','{7}','{8}')", DataKey, 1, ColKey, colTeakey, Tea.IS_REGULAR, 'N', DateTime.Now.ToString("yyyy/MM/dd HH:mm:ss"), "Robot", 1);
            return sql;
        }

        private string InsertUnitoTea(string uniTeakey, string DataKey, string uniKey, string REGULAR)
        {
            //string key = Seq.GetsysKey("SEQ_RPT");
            string sql = string.Format(@"INSERT INTO SYS_B_UNI_TEA
(UNI_TEA_KEY,UNI_TEA_SERIAL_KEY,UNIVERSITY_KEY,TEACHER_KEY,REGULAR
,ACTIVE,TRX_DATE,TRX_USER_KEY,TRX_USER_SERIAL_KEY)
VALUES
('{0}','{1}','{2}','{3}'
,'{4}','{5}','{6}','{7}','{8}')", DataKey, 1, uniKey, uniTeakey, REGULAR, 'N', DateTime.Now.ToString("yyyy/MM/dd HH:mm:ss"), "Robot", 1);
            return sql;
        }

        private string InsertImportError(string unikey, string datakey, string tablename, string ERROR_DATA_FORM, string ERROR_DATA_KIND, string comment)
        {
            ReportImportErrorService ErrorService = new ReportImportErrorService();
            ReportImportErrorViewModel ImportError = new ReportImportErrorViewModel
            {
                IMPORT_ERROR_KEY = Seq.GetsysKey("SEQ_RPT"),
                IMPORT_ERROR_SERIAL_KEY = 1,
                UNIVERSITY_KEY = unikey,
                TABLE_NAME = tablename,
                DATA_KEY = datakey,
                ERROR_DATA_FORM = ERROR_DATA_FORM,
                ERROR_DATA_KIND = ERROR_DATA_KIND,
                COMMENT = comment,
                ACTIVE = "N",
                TRX_MODE = "AddNew",
                TRX_DATE = Seq.GetSysDateTime(),
                TRX_USER_KEY = "Robot",
                TRX_USER_SERIAL_KEY = 1,
                LOCAL_HOST_IP = GetLocalIPAddress(),
                LOCAL_HOST_NAME = Dns.GetHostName()
            };
            ImportErrorList.Add(ImportError);
            ErrorService.Add(ImportError);

            string key = Seq.GetsysKey("SEQ_RPT");
            string sql = string.Format(@"INSERT INTO SYS_B_IMPORT_ERROR
(IMPORT_ERROR_KEY,IMPORT_ERROR_SERIAL_KEY
,UNIVERSITY_KEY,TABLE_NAME,DATA_KEY
,ERROR_DATA_FORM,ERROR_DATA_KIND,COMMENT
,ACTIVE,TRX_DATE,TRX_USER_KEY,TRX_USER_SERIAL_KEY)
VALUES
('{0}','{1}','{2}','{3}'
,'{4}','{5}','{6}','{7}','{8}','{9}','{10}','{11}')", key, 1, unikey, tablename, datakey, ERROR_DATA_FORM, ERROR_DATA_KIND, comment
                                                    , 'Y', DateTime.Now.ToString("yyyy/MM/dd HH:mm:ss"), "auto", 1);
            return sql;
        }

        private void CheckUniversityComment(Univerty UNI, string UniversityKey)
        {
            if (UNI.Comment.Contains("#") || UNI.Comment.Contains("&") || UNI.Comment.Contains("?"))
            {
                AddErrorMessageRow(UniversityKey, string.Empty, "SYS_B_UNIVERSITY", "U_DATA", "ERROR_STRING", "含有不知名字元");
                //InsertImportError(UniversityKey, string.Empty, "SYS_B_UNIVERSITY", "U_DATA", "ERROR_STRING", "含有不知名字元");
            }

            if (UNI.Comment.Contains("<br>"))
            {
                AddErrorMessageRow(UniversityKey, string.Empty, "SYS_B_UNIVERSITY", "U_DATA", "ERROR_WEBSITE", "網址錯誤");
                //InsertImportError(UniversityKey, string.Empty, "SYS_B_UNIVERSITY", "U_DATA", "ERROR_WEBSITE", "網址錯誤");
            }

            if (UNI.Details.Count == 0)
            {
                AddErrorMessageRow(UniversityKey, string.Empty, "SYS_B_UNIVERSITY_DETAIL", "U_DATE", "ERROR_DATE", "無任何沿革");
                //InsertImportError(UniversityKey, string.Empty, "SYS_B_UNIVERSITY_DETAIL", "U_DATE", "ERROR_DATE", "無任何沿革");
            }

            if (!UNI.Details.Any(x => x.MODFIY_TYPE == "Build"))
            {
                AddErrorMessageRow(UniversityKey, string.Empty, "SYS_B_UNIVERSITY_DETAIL", "U_DATE", "ERROR_DATE", "無創校沿革");
                //InsertImportError(UniversityKey, string.Empty, "SYS_B_UNIVERSITY_DETAIL", "U_DATE", "ERROR_DATE", "無創校沿革");
            }

            if (UNI.UnivertyArea.Count == 0)
            {
                AddErrorMessageRow(UniversityKey, string.Empty, "SYS_B_UNIVERSITY_AREA", "U_AREA", "ERROR_ADDRESS", "無校區資料");
                //InsertImportError(UniversityKey, string.Empty, "SYS_B_UNIVERSITY_AREA", "U_AREA", "ERROR_ADDRESS", "無校區資料");
            }

            var Area = UNI.UnivertyArea.Values.Where(x => x.Type == "0");
            if (Area == null)
            {
                AddErrorMessageRow(UniversityKey, string.Empty, "SYS_B_UNIVERSITY_AREA", "U_AREA", "ERROR_ADDRESS", "無校本部");
                //InsertImportError(UniversityKey, string.Empty, "SYS_B_UNIVERSITY_AREA", "U_AREA", "ERROR_ADDRESS", "無校本部");
            }
        }

        #endregion 匯入資料庫

        public void SqlExecute(DataTable data)
        {
            throw new NotImplementedException();
        }

        public DataTable Data()
        {
            throw new NotImplementedException();
        }
    }
}