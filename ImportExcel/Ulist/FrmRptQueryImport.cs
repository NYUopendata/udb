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

        public FrmRptQueryImport()
        {
            InitializeComponent();
        }

        public FrmRptQueryImport(string strGet)
        {
            InitializeComponent();
            this.strAuto = strGet;
        }

        public bool TestMthod(ISheet ISheet)
        {
            DataFormatter dataFormatter = new DataFormatter(CultureInfo.CurrentCulture);
            IRow iheaderRow = ISheet.GetRow(0);
            IEnumerator rows = ISheet.GetRowEnumerator();
            List<Teacher> teacherList = new List<ImportExcel.Teacher>();
            while (rows.MoveNext())
            {
                IRow row = (IRow)rows.Current;
                if (row.RowNum.Equals(0))
                    continue;
                if (row.Cells.All(d => d.CellType == CellType.Blank)) break;
                Teacher objTeacher = new Teacher();
                foreach (ICell cell in row.Cells)
                {
                    if (cell.CellType.Equals(CellType.Blank))
                        break;
                    string value = dataFormatter.FormatCellValue(cell);
                    string HeaderValue = iheaderRow.GetCell(cell.ColumnIndex).ToString().Trim();
                    string CellValue = value;
                    if (HeaderValue == "學年度")
                        objTeacher.YEAR = CellValue.Trim();
                    if (HeaderValue == "系統定義學校PK")
                        objTeacher.CUSTOMIEZ_UNIVERSITY_ID = CellValue.Trim();
                    if (HeaderValue == "系統定義學院PK")
                        objTeacher.CUSTOMIEZ_COLLEGE_ID = CellValue.Trim();
                    if (HeaderValue == "學院名稱")
                        objTeacher.CUSTOMIEZ_COLLEGE_NAME = CellValue.Trim();
                    if (HeaderValue == "系統定義學系PK")
                        objTeacher.CUSTOMIEZ_DEPARTMENT_ID = CellValue.Trim();
                    if (HeaderValue == "學系名稱")
                        objTeacher.CUSTOMIEZ_DEPARTMENT_NAME = CellValue.Trim();
                    objTeacher.Type = "Teacher";
                    if (HeaderValue == "系統定義教師PK")
                        objTeacher.CUSTOMIEZ_TEACHER_ID = CellValue.Trim();
                    if (HeaderValue == "教師姓名")
                    {
                        if (isChinese(CellValue.Trim()))
                        {
                            if (CellValue.Trim().Contains("&#"))
                                objTeacher.Name = HtmlDecodeString.GenerateCorrect(CellValue.Trim().Replace("'", "''"));
                            else
                                objTeacher.Name = CellValue.Trim().Replace("'", "''");
                        }
                        else
                            objTeacher.Name = CellValue.Trim().Replace("'", "''");
                    }
                    if (HeaderValue == "性別")
                    {
                        switch (CellValue.Trim().Replace("'", "''"))
                        {
                            case "男":
                                objTeacher.Gender = "Male";
                                break;

                            case "女":
                                objTeacher.Gender = "Fmale";
                                break;

                            default:
                                objTeacher.Gender = CellValue.Trim().Replace("'", "''");
                                break;
                        }
                    }

                    if (HeaderValue == "任職狀態")
                        objTeacher.Employedstate = CellValue.Trim();
                    if (HeaderValue == "單位名稱")
                        objTeacher.Organ = CellValue.Trim();
                    if (HeaderValue == "職稱")
                        objTeacher.Job_Title = CellValue.Trim();
                    if (HeaderValue == "專兼任")
                        objTeacher.IS_REGULAR = IsRegular(CellValue.Trim());

                    if (HeaderValue == "學術專長及研究")
                    {
                        char[] TrimChar = { '；', '、', ',', '.' };
                        string Expertise = string.Empty;
                        Expertise = CellValue.Trim().TrimEnd(TrimChar);
                        objTeacher.Expertise = Expertise.Replace("'", "''");
                    }
                    if (HeaderValue == "最高學歷學校")
                        objTeacher.EducationSchool = CellValue.Trim().Replace("'", "''");
                    if (HeaderValue == "最高學歷學系")
                        objTeacher.EducationDepartment = CellValue.Trim().Replace("'", "''");

                    if (HeaderValue == "最高學歷")
                        objTeacher.Education_Rank = CellValue.Trim().Replace("'", "''");
                    if (HeaderValue == "辦公室")
                        objTeacher.Office = CellValue.Trim();
                    if (HeaderValue == "電話區碼")
                        objTeacher.Area_Phone = CellValue.Trim();

                    if (HeaderValue == "電話號碼")
                    {
                        if (!string.IsNullOrEmpty(CellValue.Trim()))
                            objTeacher.Phone = TransferPhoneAddDash(CellValue.Trim());
                    }
                    if (HeaderValue == "分機號碼")
                        objTeacher.Extension = CellValue.Trim();
                    if (HeaderValue == "傳真區碼")
                        objTeacher.Area_Fax = CellValue.Trim();
                    if (HeaderValue == "傳真號碼")
                    {
                        if (!string.IsNullOrEmpty(CellValue.Trim()))
                            objTeacher.Fax = TransferPhoneAddDash(CellValue.Trim());
                    }
                    if (HeaderValue == "電子郵件信箱")
                        objTeacher.Email = CellValue.Trim().Replace("'", "''");
                    if (HeaderValue == "聘書職級")
                    {
                        switch (CellValue.Trim().Replace("'", "''"))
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
                                objTeacher.Rank = CellValue.Trim().Replace("'", "''");
                                break;
                        }
                    }
                    if (HeaderValue == "借調")
                        objTeacher.TRANSFER = CellValue.Trim();
                    if (HeaderValue == "是否代理")
                    {
                        switch (CellValue.Trim())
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
                                objTeacher.IS_AGENT = CellValue.Trim();
                                break;
                        }
                    }
                    if (HeaderValue == "代理人姓名")
                    {
                        objTeacher.AGENT_NAME = CellValue.Trim() == string.Empty ? "無" : CellValue.Trim();
                    }
                }
                teacherList.Add(objTeacher);
            }
            List<Teacher> ImportTeacherList;
            List<Teacher> ImportWrongTeacherList;
            using (IPEntities db = (IPEntities)ContextManager.GetObjectContext("TestMthod"))
            {
                var query = (from university in db.SYS_B_UNIVERSITY
                             join college in db.SYS_B_COLLEGE on university.UNIVERSITY_KEY equals college.UNIVERSITY_KEY
                             join collegeGroup in db.SYS_B_COLLEGE_GROUP on college.COLLEGE_KEY equals collegeGroup.COLLEGE_KEY
                             join department in db.SYS_B_DEPARTMENT on collegeGroup.DEPARTMENT_KEY equals department.DEPARTMENT_KEY
                             join departmentTea in db.SYS_B_DEP_TEA on department.DEPARTMENT_KEY equals departmentTea.DEPARTMENT_KEY
                             join teacher in db.SYS_B_TEACHER on departmentTea.TEACHER_KEY equals teacher.TEACHER_KEY
                             where university.ACTIVE.Equals("N") && university.UNIVERSITY_TYPE.Equals("Tech")
                             select new Teacher()
                             {
                                 //UNIVERSITY_ID = university.UNIVERSITY_ID,
                                 CUSTOMIEZ_UNIVERSITY_ID = university.CUSTOMIEZ_UNIVERSITY_ID,
                                 //UNIVERSITY_NAME = university.UNIVERSITY_NAME,
                                 CUSTOMIEZ_COLLEGE_ID = college.CUSTOMIEZ_COLLEGE_ID,
                                 //COLLEGE_NAME = college.COLLEGE_NAME,
                                 CUSTOMIEZ_DEPARTMENT_ID = department.CUSTOMIEZ_DEPARTMENT_ID,
                                 //DEPARTMENT_ID = department.DEPARTMENT_ID,
                                 //DEPARTMENT_NAME = department.DEPARTMENT_NAME,
                                 CUSTOMIEZ_TEACHER_ID = teacher.TEACHER_KEY,
                                 Name = teacher.TEACHER_NAME,
                                 Expertise = teacher.EXPERTISE,
                             }).AsNoTracking();
                var query1 = (from WrongTeacher in db.SYS_B_TEACHER_WRONG
                              where WrongTeacher.RPT_MST_KEY.Equals("000012837214") && WrongTeacher.DATA_SOURCE.Equals("TVEDB")
                              select new Teacher()
                              {
                                  CUSTOMIEZ_UNIVERSITY_ID = WrongTeacher.CUSTOMIEZ_UNIVERSITY_ID,
                                  CUSTOMIEZ_COLLEGE_ID = WrongTeacher.CUSTOMIEZ_COLLEGE_ID,
                                  CUSTOMIEZ_DEPARTMENT_ID = WrongTeacher.CUSTOMIEZ_DEPARTMENT_ID,
                                  CUSTOMIEZ_TEACHER_ID = WrongTeacher.CUSTOMIEZ_TEACHER_ID,
                                  Name = WrongTeacher.TEACHER_NAME,
                                  Expertise = WrongTeacher.EXPERTISE,
                              }
                            ).AsNoTracking();
                ImportTeacherList = query.ToList();
                ImportWrongTeacherList = query1.ToList();
            }
            List<string> lstsql = new List<string>();
            string Error = string.Empty;
            foreach (Teacher wrong in ImportWrongTeacherList)
            {
                if (wrong.Name.Contains("?"))
                {
                    Teacher newTeacher = teacherList.Where(i => i.CUSTOMIEZ_UNIVERSITY_ID.Equals(wrong.CUSTOMIEZ_UNIVERSITY_ID)
                && i.CUSTOMIEZ_COLLEGE_ID.Equals(wrong.CUSTOMIEZ_COLLEGE_ID)
                && i.CUSTOMIEZ_DEPARTMENT_ID.Equals(wrong.CUSTOMIEZ_DEPARTMENT_ID)
                && i.Expertise.Equals(wrong.Expertise)).FirstOrDefault();

                    string sql = string.Format(@"UPDATE SYS_B_TEACHER_WRONG
            SET TEACHER_NAME=N'{0}'
            WHERE CUSTOMIEZ_UNIVERSITY_ID='{1}' AND CUSTOMIEZ_COLLEGE_ID='{2}' AND CUSTOMIEZ_DEPARTMENT_ID='{3}' AND EXPERTISE='{4}'", newTeacher.Name, newTeacher.CUSTOMIEZ_UNIVERSITY_ID, newTeacher.CUSTOMIEZ_COLLEGE_ID, newTeacher.CUSTOMIEZ_DEPARTMENT_ID, newTeacher.Expertise);
                    Agent_Conn.ActiveucClient.SQLExec(sql, 1, out Error);
                }
            }
            Agent_Conn.ActiveucClient.SQLExec(lstsql.ToArray(), out Error);
            return true;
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

        public class HtmlDecodeString
        {
            private bool _EncodeErrorStringSuccess { get; set; }

            private string _CorrectString { get; set; }

            internal string HtmlDecodeError(string param)
            {
                if (string.IsNullOrEmpty(param))
                    return param;
                Regex regex = new Regex(@"[,'.‧，。？~！：‘“”’【】（）]");
                IEnumerator paramchar = param.GetEnumerator();
                string tempString = string.Empty;
                string DecodeString = string.Empty;
                string newErrorparam = string.Empty;

                while (paramchar.MoveNext())
                {
                    if (paramchar.Current == null)
                        break;
                    if (_EncodeErrorStringSuccess)
                        break;
                    if (regex.IsMatch(paramchar.Current.ToString()))
                    {
                        _CorrectString += paramchar.Current.ToString();
                        int startIndex = param.IndexOf(paramchar.Current.ToString());
                        newErrorparam = param.Remove(startIndex, paramchar.Current.ToString().Length);
                        if (newErrorparam.Length > 0)
                            HtmlDecodeError(newErrorparam);
                        else
                        {
                            _EncodeErrorStringSuccess = true;
                            continue;
                        }
                    }
                    if (isChinese(paramchar.Current.ToString()))
                    {
                        DecodeString = paramchar.Current.ToString();
                        _CorrectString += DecodeString;
                        int startIndex = param.IndexOf(paramchar.Current.ToString());
                        newErrorparam = param.Remove(startIndex, DecodeString.Length);
                        if (newErrorparam.Length > 0)
                            HtmlDecodeError(newErrorparam);
                        else
                        {
                            _EncodeErrorStringSuccess = true;
                            continue;
                        }
                    }
                    else
                    {
                        int StartError = param.IndexOf(paramchar.Current.ToString());
                        int EndError = param.IndexOf(";");
                        DecodeString = HttpUtility.HtmlDecode(string.Join("", param.Skip(StartError).Take(EndError - StartError + 1).ToArray()));
                        _CorrectString += DecodeString;
                        newErrorparam = param.Remove(StartError, EndError - StartError + 1);
                        if (newErrorparam.Length > 0)
                            HtmlDecodeError(newErrorparam);
                        else
                        {
                            _EncodeErrorStringSuccess = true;
                            continue;
                        }
                    }
                }
                return _CorrectString;
            }

            public static string GenerateCorrect(string param)
            {
                HtmlDecodeString decode = new HtmlDecodeString
                {
                    _EncodeErrorStringSuccess = false
                };
                return decode.HtmlDecodeError(param);
            }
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
            return true;
        }

        public bool StudentImport(ISheet ISheet, ref DataTable dt)
        {
            int startRowCnt = 1;
            //if (!GetFirstRowData(ref ISheet))
            //{
            //    return false;
            //}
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

                    //case "一系多所":
                    //    AddDepartment_Dep(crow, headerRow);
                    //    break;

                    case "學制":
                        AddDeppartment_Det(crow, headerRow);
                        break;

                    case "系聘教師":
                        AddDepTeacher(crow, headerRow, "Teacher");
                        break;

                    case "系所主管":
                        AddDepTeacher(crow, headerRow, "Manager");
                        break;

                    case "院聘教師":
                        AddColTeacher(crow, headerRow, "Teacher");
                        break;

                    case "院聘主管":
                        AddColTeacher(crow, headerRow, "Manager");
                        break;

                    case "行政主管":
                        AddUniTeacher(crow, headerRow, "Manager");
                        break;

                    case "行政教師":
                        AddUniTeacher(crow, headerRow, "Teacher");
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
            for (int j = datarow.FirstCellNum; j < datarow.LastCellNum; j++)
            {
                string HeaderValue = headerRow.GetCell(j).ToString().Trim();
                string CellValue = datarow.GetCell(j).ToString();
                if (datarow != null && datarow.GetCell(j) != null && CellValue != "")
                {
                    switch (HeaderValue)
                    {
                        case "學年度":
                            un.Year = CellValue;
                            uni.YEAR = int.Parse(CellValue);
                            break;

                        case "系統定義學校PK":
                            un.CUSTOMIEZ_UNIVERSITY_ID = CellValue;
                            uni.CUSTOMIEZ_UNIVERSITY_ID = CellValue;
                            break;

                        case "學校代碼":
                            un.Univerty_ID = CellValue.Trim().PadLeft(4, '0');
                            uni.UNIVERSITY_ID = CellValue.Trim().PadLeft(4, '0');
                            break;

                        case "學校中文名稱":
                            un.Univerty_Name = CellValue.Trim();
                            uni.UNIVERSITY_NAME = CellValue.Trim();
                            break;

                        case "學校英文名稱":
                            un.Eng_Univerty_Name = CellValue.Trim().Replace("'", "''");
                            uni.ENGLISH_NAME = CellValue.Trim();
                            break;

                        case "國私立":
                            switch (CellValue.Trim())
                            {
                                case "Public":
                                    un.BuildType = BuildType.Public;
                                    uni.UNIVERSITY_KIND = BuildType.Public.ToString();
                                    break;

                                case "Private":
                                    un.BuildType = BuildType.Private;
                                    uni.UNIVERSITY_KIND = BuildType.Private.ToString();
                                    break;

                                case "國立":
                                    un.BuildType = BuildType.Public;
                                    uni.UNIVERSITY_KIND = BuildType.Public.ToString();
                                    break;

                                case "私立":
                                    un.BuildType = BuildType.Private;
                                    uni.UNIVERSITY_KIND = BuildType.Private.ToString();
                                    break;
                            }
                            break;

                        case "學校類別":
                            un.Uuniverty_Type = CellValue.Trim();
                            uni.UNIVERSITY_TYPE = CellValue.Trim();
                            break;

                        case "學校網址":
                            if (CellValue.Trim().Contains("http://") || CellValue.Trim().Contains("https://"))
                            {
                                un.WebAddress = CellValue.Trim();
                                uni.WEB_ADDRESS = CellValue.Trim();
                            }
                            else
                            {
                                un.WebAddress = string.Format(@"http://{0}", CellValue.Trim());
                                uni.WEB_ADDRESS = string.Format(@"http://{0}", CellValue.Trim());
                            }

                            break;

                        case "學校簡史":
                            un.Comment = CellValue.Trim().Replace("'", "''");
                            uni.COMMENT = CellValue.Trim().Replace("'", "''");
                            break;

                        default:
                            break;
                    }
                }
            }
            //CheckUniversity(un);
            try
            {
                if (un.Univerty_ID != string.Empty)
                    UniversityList.Add(un.CUSTOMIEZ_UNIVERSITY_ID, un);
            }
            catch (Exception ex)
            {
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
            for (int j = datarow.FirstCellNum; j < datarow.LastCellNum; j++)
            {
                if (datarow != null && datarow.GetCell(j) != null && datarow.GetCell(j).ToString() != "")
                {
                    if (headerRow.GetCell(j).ToString().Trim() == "系統定義學校PK")
                        UniversityKey = datarow.GetCell(j).ToString().Trim().Replace("'", "''");
                    if (headerRow.GetCell(j).ToString() == "學校代碼")
                        obj.UNIVERSITY_ID = datarow.GetCell(j).ToString().Trim().PadLeft(4, '0').Replace("'", "''");
                    if (headerRow.GetCell(j).ToString() == "學校沿革")
                    {
                        switch (datarow.GetCell(j).ToString().Trim().Replace("'", "''"))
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
                                obj.MODFIY_TYPE = datarow.GetCell(j).ToString().Trim().Replace("'", "''");
                                break;
                        }
                    }

                    if (headerRow.GetCell(j).ToString() == "年月")
                    {
                        if (!string.IsNullOrEmpty(datarow.GetCell(j).ToString().Trim()))
                            obj.DATE = datarow.GetCell(j).ToString().Trim().Replace("'", "''");
                    }
                    if (headerRow.GetCell(j).ToString().Trim() == "備註")
                    {
                        if (string.IsNullOrEmpty(obj.COMMENT))
                            obj.COMMENT = datarow.GetCell(j).ToString().Trim().Replace("'", "''");
                    }
                    if (headerRow.GetCell(j).ToString().Trim() == "學校名稱")
                    {
                        if (string.IsNullOrEmpty(obj.COMMENT))
                            datarow.GetCell(j).ToString().Trim().Replace("'", "''");
                    }
                }
            }
            //CheckDetail(obj);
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
            DataTable dt = new DataTable();
            for (int j = datarow.FirstCellNum; j < datarow.LastCellNum; j++)
            {
                if (datarow != null && datarow.GetCell(j) != null && datarow.GetCell(j).ToString() != "")
                {
                    if (headerRow.GetCell(j).ToString().Trim() == "系統定義學校PK")
                        Area.CUSTOMIEZ_UNIVERSITY_ID = datarow.GetCell(j).ToString().Trim().Replace("'", "''");
                    if (headerRow.GetCell(j).ToString().Trim() == "系統定義校區PK")
                        Area.ID = datarow.GetCell(j).ToString().Trim().Replace("'", "''");
                    if (headerRow.GetCell(j).ToString().Trim() == "校區名稱")
                        Area.Name = datarow.GetCell(j).ToString().Trim().Replace("'", "''");
                    if (headerRow.GetCell(j).ToString().Trim() == "校區分類")
                    {
                        switch (datarow.GetCell(j).ToString().Trim())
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
                    }
                    if (headerRow.GetCell(j).ToString().Trim() == "第三級行政區")
                        Area.THIRD_DISTRICT = datarow.GetCell(j).ToString().Trim().Replace("'", "''");
                    if (headerRow.GetCell(j).ToString().Trim() == "郵遞區號")
                        Area.Area_id = datarow.GetCell(j).ToString().Trim().Replace("'", "''");
                    if (headerRow.GetCell(j).ToString().Trim() == "縣市別代碼")
                        Area.County = datarow.GetCell(j).ToString().Trim().Replace("'", "''");
                    if (headerRow.GetCell(j).ToString().Trim() == "地址")
                        Area.Address = datarow.GetCell(j).ToString().Trim().Replace("'", "''");
                    if (headerRow.GetCell(j).ToString().Trim() == "網址")
                        Area.WebAddress = datarow.GetCell(j).ToString().Trim().Replace("'", "''");
                    if (headerRow.GetCell(j).ToString().Trim() == "電話區碼")
                        Area.Area_Phone = datarow.GetCell(j).ToString().Trim().Replace("'", "''");
                    if (headerRow.GetCell(j).ToString().Trim() == "電話號碼")
                    {
                        if (!string.IsNullOrEmpty(datarow.GetCell(j).ToString().Trim()))
                            Area.Phone = TransferPhoneAddDash(datarow.GetCell(j).ToString().Trim()).Replace("'", "''");
                    }
                    if (headerRow.GetCell(j).ToString().Trim() == "分機號碼")
                    {
                        if (string.IsNullOrEmpty(datarow.GetCell(j).ToString().Trim().Replace("'", "''")))
                            Area.EXTENSION = "無";
                        else
                            Area.EXTENSION = datarow.GetCell(j).ToString().Trim().Replace("'", "''");
                    }
                    if (headerRow.GetCell(j).ToString().Trim() == "傳真區碼")
                        Area.Area_Fax = datarow.GetCell(j).ToString().Trim().Replace("'", "''");
                    if (headerRow.GetCell(j).ToString().Trim() == "傳真號碼")
                    {
                        if (!string.IsNullOrEmpty(datarow.GetCell(j).ToString().Trim()))
                            Area.Fax = TransferPhoneAddDash(datarow.GetCell(j).ToString().Trim()).Replace("'", "''");
                    }
                    if (headerRow.GetCell(j).ToString().Trim() == "公函發送地")
                        Area.Col_of_Leeter = datarow.GetCell(j).ToString().Trim().Replace("'", "''");
                }
            }
            //CheckArea(Area);

            if (string.IsNullOrEmpty(Area.ID))
                Area.ID = Guid.NewGuid().ToString();
            if (UniversityList.Any(u => u.Value.CUSTOMIEZ_UNIVERSITY_ID.Equals("Area.CUSTOMIEZ_UNIVERSITY_ID")))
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
            string School = string.Empty;
            string Area = string.Empty;
            string Collegeid = string.Empty;
            for (int j = datarow.FirstCellNum; j < datarow.LastCellNum; j++)
            {
                if (datarow != null && datarow.GetCell(j) != null && datarow.GetCell(j).ToString() != "")
                {
                    if (headerRow.GetCell(j).ToString().Trim() == "系統定義學校PK")
                        objcollege.CUSTOMIEZ_UNIVERSITY_ID = datarow.GetCell(j).ToString().Trim().Replace("'", "''");
                    if (headerRow.GetCell(j).ToString().Trim() == "系統定義學院PK")
                        objcollege.CUSTOMIEZ_COLLEGE_ID = datarow.GetCell(j).ToString().Trim().Replace("'", "''");
                    if (headerRow.GetCell(j).ToString().Trim() == "學院名稱")
                        objcollege.Name = datarow.GetCell(j).ToString().Trim().Replace("'", "''");
                }
            }
            if (UniversityList.Any(x => x.Key.Equals(objcollege.CUSTOMIEZ_UNIVERSITY_ID)))
                UniversityList[objcollege.CUSTOMIEZ_UNIVERSITY_ID].CollegeList.Add(objcollege.CUSTOMIEZ_COLLEGE_ID, objcollege);
            else
                ErrorListSql.Add(AddWrongCollege(objcollege));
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
            string School = string.Empty;
            string Area = string.Empty;
            string Collegeid = string.Empty;
            for (int j = datarow.FirstCellNum; j < datarow.LastCellNum; j++)
            {
                if (datarow != null && datarow.GetCell(j) != null && datarow.GetCell(j).ToString() != "")
                {
                    if (headerRow.GetCell(j).ToString().Trim() == "系統定義學校PK")
                        objUnit.CUSTOMIEZ_UNIVERSITY_ID = datarow.GetCell(j).ToString().Trim().Replace("'", "''");
                    if (headerRow.GetCell(j).ToString().Trim() == "系統定義單位PK")
                        objUnit.CUSTOMIEZ_UNIT_ID = datarow.GetCell(j).ToString().Trim().Replace("'", "''");
                    if (headerRow.GetCell(j).ToString().Trim() == "單位名稱")
                        objUnit.Name = datarow.GetCell(j).ToString().Trim().Replace("'", "''");
                    if (headerRow.GetCell(j).ToString().Trim() == "單位類型")
                    {
                        switch (datarow.GetCell(j).ToString().Trim().Replace("'", "''"))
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
                                objUnit.TYPE = datarow.GetCell(j).ToString().Trim().Replace("'", "''");
                                break;
                        }
                    }

                    if (headerRow.GetCell(j).ToString().Trim() == "網址")
                        objUnit.WEB_ADDRESS = datarow.GetCell(j).ToString().Trim().Replace("'", "''");
                    if (headerRow.GetCell(j).ToString().Trim() == "電話區碼")
                        objUnit.AREA_PHONE = datarow.GetCell(j).ToString().Trim().Replace("'", "''");
                    if (headerRow.GetCell(j).ToString().Trim() == "電話號碼")
                    {
                        if (!string.IsNullOrEmpty(datarow.GetCell(j).ToString().Trim()))
                            objUnit.PHONE = TransferPhoneAddDash(datarow.GetCell(j).ToString().Trim()).Replace("'", "''");
                    }
                    if (headerRow.GetCell(j).ToString().Trim() == "分機號碼")
                    {
                        if (string.IsNullOrEmpty(datarow.GetCell(j).ToString().Trim().Replace("'", "''")))
                            objUnit.EXTENSION = "無";
                        else
                            objUnit.EXTENSION = datarow.GetCell(j).ToString().Trim().Replace("'", "''");
                    }

                    if (headerRow.GetCell(j).ToString().Trim() == "傳真區碼")
                        objUnit.AREA_FAX = datarow.GetCell(j).ToString().Trim().Replace("'", "''");
                    if (headerRow.GetCell(j).ToString().Trim() == "傳真號碼")
                    {
                        if (!string.IsNullOrEmpty(datarow.GetCell(j).ToString().Trim()))
                            objUnit.FAX = TransferPhoneAddDash(datarow.GetCell(j).ToString().Trim()).Replace("'", "''");
                    }
                    if (headerRow.GetCell(j).ToString().Trim() == "電子郵件")
                        objUnit.E_MAIL = datarow.GetCell(j).ToString().Trim().Replace("'", "''");
                    if (headerRow.GetCell(j).ToString().Trim() == "是否獨立聘任教師")
                    {
                        switch (datarow.GetCell(j).ToString().Trim().Replace("'", "''"))
                        {
                            case "是":
                                objUnit.INDEPENDENT_ENGAGE = "Y";
                                break;

                            case "否":
                                objUnit.INDEPENDENT_ENGAGE = "N";
                                break;

                            default:
                                if (string.IsNullOrEmpty(datarow.GetCell(j).ToString().Trim().Replace("'", "''")))
                                    objUnit.INDEPENDENT_ENGAGE = "無";
                                else
                                    objUnit.INDEPENDENT_ENGAGE = datarow.GetCell(j).ToString().Trim().Replace("'", "''").ToUpper();
                                break;
                        }
                    }

                    if (headerRow.GetCell(j).ToString().Trim() == "是否有獨立研究成效者")
                    {
                        switch (datarow.GetCell(j).ToString().Trim().Replace("'", "''"))
                        {
                            case "是":
                                objUnit.INDEPENDENT_RESEARCH = "Y";
                                break;

                            case "否":
                                objUnit.INDEPENDENT_RESEARCH = "N";
                                break;

                            default:
                                if (string.IsNullOrEmpty(datarow.GetCell(j).ToString().Trim().Replace("'", "''")))
                                    objUnit.INDEPENDENT_RESEARCH = "無";
                                else
                                    objUnit.INDEPENDENT_RESEARCH = datarow.GetCell(j).ToString().Trim().Replace("'", "''").ToUpper();
                                break;
                        }
                    }
                }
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
            for (int j = datarow.FirstCellNum; j < datarow.LastCellNum; j++)
            {
                if (datarow != null && datarow.GetCell(j) != null && datarow.GetCell(j).ToString() != "")
                {
                    if (headerRow.GetCell(j).ToString().Trim() == "學年度")
                        objDep.Year = datarow.GetCell(j).ToString().Trim();
                    if (headerRow.GetCell(j).ToString().Trim() == "系統定義學校PK")
                        objDep.CUSTOMIEZ_UNIVERSITY_ID = datarow.GetCell(j).ToString().Trim();
                    if (headerRow.GetCell(j).ToString().Trim() == "系統定義學院PK")
                        objDep.CUSTOMIEZ_COLLEGE_ID = datarow.GetCell(j).ToString().Trim();
                    if (headerRow.GetCell(j).ToString().Trim() == "系統定義學系PK")
                        objDep.CUSTOMIEZ_DEPARTMENT_ID = datarow.GetCell(j).ToString().Trim();
                    if (headerRow.GetCell(j).ToString().Trim() == "學系代碼")
                        objDep.ISCED_ID = datarow.GetCell(j).ToString().Trim();
                    if (headerRow.GetCell(j).ToString().Trim() == "舊制學系代碼")
                        objDep.Department_id = datarow.GetCell(j).ToString().Trim().PadLeft(6, '0');
                    if (headerRow.GetCell(j).ToString().Trim() == "學系名稱")
                        objDep.Department_Name = datarow.GetCell(j).ToString().Trim();
                    if (headerRow.GetCell(j).ToString().Trim() == "學系網址")
                        objDep.Web_Address = datarow.GetCell(j).ToString().Trim().Replace("'", "''");
                    if (headerRow.GetCell(j).ToString().Trim() == "電子郵件")
                        objDep.Email = datarow.GetCell(j).ToString().Trim().Replace("'", "''");
                    if (headerRow.GetCell(j).ToString().Trim() == "傳真區碼")
                        objDep.Area_Fax = datarow.GetCell(j).ToString().Trim();
                    if (headerRow.GetCell(j).ToString().Trim() == "傳真號碼")
                    {
                        if (!string.IsNullOrEmpty(datarow.GetCell(j).ToString().Trim()))
                            objDep.Fax = TransferPhoneAddDash(datarow.GetCell(j).ToString().Trim());
                    }
                    if (headerRow.GetCell(j).ToString().Trim() == "電話區碼")
                        objDep.Area_Phone = datarow.GetCell(j).ToString().Trim();
                    if (headerRow.GetCell(j).ToString().Trim() == "電話號碼")
                    {
                        if (!string.IsNullOrEmpty(datarow.GetCell(j).ToString().Trim()))
                            objDep.Phone = TransferPhoneAddDash(datarow.GetCell(j).ToString().Trim());
                    }

                    if (headerRow.GetCell(j).ToString().Trim() == "分機號碼")
                    {
                        if (string.IsNullOrEmpty(datarow.GetCell(j).ToString().Trim().Replace("'", "''")))
                            objDep.EXTENSION = "無";
                        else
                            objDep.EXTENSION = datarow.GetCell(j).ToString().Trim().Replace("'", "''");
                    }
                }
            }
            if (UniversityList.Any(x => x.Key.Equals(objDep.CUSTOMIEZ_UNIVERSITY_ID)))
                if (UniversityList[objDep.CUSTOMIEZ_UNIVERSITY_ID].CollegeList.Any(c => c.Key.Equals(objDep.CUSTOMIEZ_COLLEGE_ID)))
                    UniversityList[objDep.CUSTOMIEZ_UNIVERSITY_ID].CollegeList[objDep.CUSTOMIEZ_COLLEGE_ID].DepartmentList.Add(objDep.CUSTOMIEZ_DEPARTMENT_ID, objDep);
                else
                    ErrorListSql.Add(AddWrongDepartment(objDep));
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

        private void AddDepartment_Dep(IRow datarow, IRow headerRow)
        {
            string School = string.Empty;
            string Area = string.Empty;
            string Collegeid = string.Empty;
            string Departmentid = string.Empty;
            string Department_Name = string.Empty;
            string MasterDepartment_Name = string.Empty;
            string DetDepartment_id = string.Empty;
            string DetDepartment_Name = string.Empty;
            for (int j = datarow.FirstCellNum; j < datarow.LastCellNum; j++)
            {
                if (datarow != null && datarow.GetCell(j) != null && datarow.GetCell(j).ToString() != "")
                {
                    if (headerRow.GetCell(j).ToString().Trim() == "系統定義學校PK")
                        School = datarow.GetCell(j).ToString().Trim();
                    if (headerRow.GetCell(j).ToString().Trim() == "系統定義校區PK")
                        Area = datarow.GetCell(j).ToString().Trim();
                    if (headerRow.GetCell(j).ToString().Trim() == "系統定義學院PK")
                        Collegeid = datarow.GetCell(j).ToString().Trim();
                    if (headerRow.GetCell(j).ToString().Trim() == "主學系PK")
                        Departmentid = datarow.GetCell(j).ToString().Trim();
                    if (headerRow.GetCell(j).ToString().Trim() == "主要學系所名稱")
                        MasterDepartment_Name = datarow.GetCell(j).ToString().Trim();
                    if (headerRow.GetCell(j).ToString().Trim() == "系統定義學系PK")
                        DetDepartment_id = datarow.GetCell(j).ToString().Trim();
                    if (headerRow.GetCell(j).ToString().Trim() == "學系所名稱")
                        DetDepartment_Name = datarow.GetCell(j).ToString().Trim();
                }
            }
            //if(UniversityList.Any(u=>u.Key.Equals(School)))
            //{
            //    if(UniversityList.Where(u => u.Key.Equals(School)).FirstOrDefault().Value.CollegeList.Any(c=>c.Key.Equals(Collegeid)))
            //    {
            //        UniversityList.Where(u => u.Key.Equals(School)).FirstOrDefault().Value.CollegeList.Where(c => c.Key.Equals(Collegeid)).FirstOrDefault().Value.DepartmentList.Where(d=>d.Value.CUSTOMIEZ_DEPARTMENT_ID.Equals (Departmentid) && d.Value.Department_Name.Equals(MasterDepartment_Name)).FirstOrDefault().Value
            //    }
            //}

            if (UniversityList.ContainsKey(School)
             && UniversityList[School].CollegeList.ContainsKey(Collegeid))
            {
                foreach (Department D in UniversityList[School].CollegeList[Collegeid].DepartmentList.Values)
                {
                    if (D.CUSTOMIEZ_DEPARTMENT_ID == Departmentid && D.Department_Name == MasterDepartment_Name)
                    {
                        if (!D.Realation.ContainsKey(DetDepartment_id))
                            D.Realation.Add(DetDepartment_id, DetDepartment_Name);
                    }
                }
            }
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
            for (int j = datarow.FirstCellNum; j < datarow.LastCellNum; j++)
            {
                if (datarow != null && datarow.GetCell(j) != null && datarow.GetCell(j).ToString() != "")
                {
                    if (headerRow.GetCell(j).ToString().Trim() == "系統定義學校PK")
                        objedu.CUSTOMIEZ_UNIVERSITY_ID = datarow.GetCell(j).ToString().Trim().Replace("'", "''");
                    if (headerRow.GetCell(j).ToString().Trim() == "系統定義校區PK")
                        Area = datarow.GetCell(j).ToString().Trim().Replace("'", "''");
                    if (headerRow.GetCell(j).ToString().Trim() == "系統定義學院PK")
                        objedu.CUSTOMIEZ_COLLEGE_ID = datarow.GetCell(j).ToString().Trim().Replace("'", "''");
                    if (headerRow.GetCell(j).ToString().Trim() == "系統定義學系PK")
                        objedu.CUSTOMIEZ_DEPARTMENT_ID = datarow.GetCell(j).ToString().Trim().Replace("'", "''");
                    if (headerRow.GetCell(j).ToString().Trim() == "學制代碼")
                        objedu.System_id = Public.GetSchoolSystembyID(datarow.GetCell(j).ToString().Trim());
                    if (headerRow.GetCell(j).ToString().Trim() == "班別名稱")
                        objedu.Class_Name = datarow.GetCell(j).ToString().Trim().Replace("'", "''");
                    if (headerRow.GetCell(j).ToString().Trim() == "學制名稱")
                        objedu.System_Name = datarow.GetCell(j).ToString().Trim().Replace("'", "''");
                    if (headerRow.GetCell(j).ToString().Trim() == "總班級數")
                        objedu.TotalClass = int.Parse(datarow.GetCell(j).ToString().Trim());
                    if (headerRow.GetCell(j).ToString().Trim() == "畢業學分")
                    {
                        try
                        {
                            objedu.Required_Credit = decimal.Parse(datarow.GetCell(j).ToString().Trim());
                        }
                        catch (Exception ex)
                        {
                        }
                    }

                    if (headerRow.GetCell(j).ToString().Trim() == "一般修業年限")
                        objedu.Required_Year = decimal.Parse(datarow.GetCell(j).ToString().Trim());
                    if (headerRow.GetCell(j).ToString().Trim() == "最高修業年限")
                        objedu.Max_Required_Year = decimal.Parse(datarow.GetCell(j).ToString().Trim());
                    if (headerRow.GetCell(j).ToString().Trim() == "學制狀態")
                    {
                        switch (datarow.GetCell(j).ToString().Trim())
                        {
                            case "正常":
                                objedu.Stop = "Y";
                                break;

                            case "停招":
                                objedu.Stop = "N";
                                break;

                            default:
                                objedu.Stop = datarow.GetCell(j).ToString().Trim().Replace("'", "''");
                                break;
                        }
                    }

                    if (headerRow.GetCell(j).ToString().Trim() == "補充說明")
                        objedu.Comment = datarow.GetCell(j).ToString().Trim().Replace("'", "''");
                }
            }
            try
            {
                if (!string.IsNullOrEmpty(objedu.CUSTOMIEZ_UNIVERSITY_ID) || UniversityList.ContainsKey(objedu.CUSTOMIEZ_UNIVERSITY_ID)
                   && UniversityList[objedu.CUSTOMIEZ_UNIVERSITY_ID].CollegeList.ContainsKey(objedu.CUSTOMIEZ_COLLEGE_ID) &&
                   UniversityList[objedu.CUSTOMIEZ_UNIVERSITY_ID].CollegeList[objedu.CUSTOMIEZ_COLLEGE_ID].DepartmentList.ContainsKey(objedu.CUSTOMIEZ_DEPARTMENT_ID))
                {
                    if (UniversityList[objedu.CUSTOMIEZ_UNIVERSITY_ID].CollegeList[objedu.CUSTOMIEZ_COLLEGE_ID].DepartmentList[objedu.CUSTOMIEZ_DEPARTMENT_ID]
                        .SystemList.Any(system => system.System_id.Equals(objedu.System_id) && system.Class_Name.Equals(objedu.Class_Name)))
                    {
                        AddWrongSystem(objedu, "重複資料列");
                    }
                    else
                    {
                        UniversityList[objedu.CUSTOMIEZ_UNIVERSITY_ID].CollegeList[objedu.CUSTOMIEZ_COLLEGE_ID].DepartmentList[objedu.CUSTOMIEZ_DEPARTMENT_ID].SystemList.Add(objedu);
                    }
                }
                else
                {
                    try
                    {
                        ErrorListSql.Add(AddWrongSystem(objedu, "無法匯入資料列"));
                    }
                    catch (Exception ex)
                    {
                    }
                }
            }
            catch (Exception ex)
            {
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
        /// 行政聘任教師
        /// </summary>
        /// <param name="datarow"></param>
        /// <param name="headerRow"></param>
        /// <param name="TeacherType"></param>
        private void AddUniTeacher(IRow datarow, IRow headerRow, string TeacherType)
        {
            Teacher objTeacher = new Teacher();
            string School = string.Empty;
            string Area = string.Empty;
            string Collegeid = string.Empty;
            string Departmentid = string.Empty;
            for (int j = datarow.FirstCellNum; j < datarow.LastCellNum; j++)
            {
                if (datarow != null && datarow.GetCell(j) != null && datarow.GetCell(j).ToString() != "")
                {
                    if (headerRow.GetCell(j).ToString().Trim() == "學年度")
                        objTeacher.YEAR = datarow.GetCell(j).ToString().Trim().Replace("'", "''");
                    if (headerRow.GetCell(j).ToString().Trim() == "系統定義學校PK")
                        objTeacher.CUSTOMIEZ_UNIVERSITY_ID = datarow.GetCell(j).ToString().Trim().Replace("'", "''");
                    if (headerRow.GetCell(j).ToString().Trim() == "系統定義學院PK")
                        objTeacher.CUSTOMIEZ_COLLEGE_ID = datarow.GetCell(j).ToString().Trim().Replace("'", "''");
                    if (headerRow.GetCell(j).ToString().Trim() == "系統定義學系PK")
                        objTeacher.CUSTOMIEZ_DEPARTMENT_ID = datarow.GetCell(j).ToString().Trim().Replace("'", "''");
                    if (headerRow.GetCell(j).ToString().Trim() == "系統定義行政單位PK")
                    {
                        objTeacher.Office = datarow.GetCell(j).ToString().Trim().Replace("'", "''");
                        objTeacher.CUSTOMIEZ_UNIT_ID = datarow.GetCell(j).ToString().Trim().Replace("'", "''");
                    }

                    if (headerRow.GetCell(j).ToString().Trim() == "單位名稱")
                        objTeacher.CUSTOMIEZ_UNIT_NAME = datarow.GetCell(j).ToString().Trim().Replace("'", "''");
                    if (headerRow.GetCell(j).ToString().Trim() == "系統定義教師PK")
                        objTeacher.CUSTOMIEZ_TEACHER_ID = datarow.GetCell(j).ToString().Trim().Replace("'", "''");
                    if (headerRow.GetCell(j).ToString().Trim() == "姓名")
                    {
                        if (isChinese(datarow.GetCell(j).ToString().Trim()))
                        {
                            if (datarow.GetCell(j).ToString().Trim().Contains("&#"))
                                HtmlDecodeString.GenerateCorrect(datarow.GetCell(j).ToString().Trim().Replace("'", "''"));
                            else
                                objTeacher.Name = datarow.GetCell(j).ToString().Trim().Replace("'", "''");
                        }
                        else
                            objTeacher.Name = datarow.GetCell(j).ToString().Trim().Replace("'", "''");
                    }
                    if (headerRow.GetCell(j).ToString().Trim() == "教師姓名")
                    {
                        if (isChinese(datarow.GetCell(j).ToString().Trim()))
                        {
                            if (datarow.GetCell(j).ToString().Trim().Contains("&#"))
                                HtmlDecodeString.GenerateCorrect(datarow.GetCell(j).ToString().Trim().Replace("'", "''"));
                            else
                                objTeacher.Name = datarow.GetCell(j).ToString().Trim().Replace("'", "''");
                        }
                        else
                            objTeacher.Name = datarow.GetCell(j).ToString().Trim().Replace("'", "''");
                    }
                    if (headerRow.GetCell(j).ToString().Trim() == "性別")
                    {
                        switch (datarow.GetCell(j).ToString().Trim().Replace("'", "''"))
                        {
                            case "男":
                                objTeacher.Gender = "Male";
                                break;

                            case "女":
                                objTeacher.Gender = "Fmale";
                                break;

                            default:
                                objTeacher.Gender = datarow.GetCell(j).ToString().Trim().Replace("'", "''");
                                break;
                        }
                    }

                    if (headerRow.GetCell(j).ToString().Trim() == "任職狀態")
                        objTeacher.Employedstate = datarow.GetCell(j).ToString().Trim().Replace("'", "''");
                    if (headerRow.GetCell(j).ToString().Trim() == "主管分類")
                        objTeacher.Type = datarow.GetCell(j).ToString().Trim().Replace("'", "''");
                    if (string.IsNullOrEmpty(objTeacher.Type))
                        objTeacher.Type = TeacherType;
                    if (headerRow.GetCell(j).ToString().Trim() == "單位名稱")
                        objTeacher.Organ = datarow.GetCell(j).ToString().Trim().Replace("'", "''");
                    if (headerRow.GetCell(j).ToString().Trim() == "職稱")
                        objTeacher.Job_Title = datarow.GetCell(j).ToString().Trim().Replace("'", "''");
                    if (headerRow.GetCell(j).ToString().Trim() == "專兼任")
                        objTeacher.IS_REGULAR = IsRegular(datarow.GetCell(j).ToString().Trim()).Replace("'", "''");
                    if (headerRow.GetCell(j).ToString().Trim() == "學術專長及研究")
                    {
                        char[] TrimChar = { '；', '、', ',', '.' };
                        string Expertise = string.Empty;
                        Expertise = datarow.GetCell(j).ToString().Trim().TrimEnd(TrimChar);
                        objTeacher.Expertise = Expertise.Replace("'", "''");
                    }
                    if (headerRow.GetCell(j).ToString().Trim() == "最高學歷學校")
                        objTeacher.EducationSchool = datarow.GetCell(j).ToString().Trim().Replace("'", "''");
                    if (headerRow.GetCell(j).ToString().Trim() == "最高學歷學系")
                        objTeacher.EducationDepartment = datarow.GetCell(j).ToString().Trim().Replace("'", "''");

                    if (headerRow.GetCell(j).ToString().Trim() == "最高學歷")
                        objTeacher.Education_Rank = datarow.GetCell(j).ToString().Trim().Replace("'", "''");
                    if (headerRow.GetCell(j).ToString().Trim() == "辦公室")
                        objTeacher.Office = datarow.GetCell(j).ToString().Trim().Replace("'", "''");

                    if (headerRow.GetCell(j).ToString().Trim() == "電話區碼")
                        objTeacher.Area_Phone = datarow.GetCell(j).ToString().Trim().Replace("'", "''");
                    if (headerRow.GetCell(j).ToString().Trim() == "傳真區碼")
                        objTeacher.Area_Fax = datarow.GetCell(j).ToString().Trim().Replace("'", "''");

                    if (headerRow.GetCell(j).ToString().Trim() == "電話號碼")
                    {
                        if (!string.IsNullOrEmpty(datarow.GetCell(j).ToString().Trim()))
                            objTeacher.Phone = TransferPhoneAddDash(datarow.GetCell(j).ToString().Trim()).Replace("'", "''");
                    }

                    if (headerRow.GetCell(j).ToString().Trim() == "分機號碼")
                        objTeacher.Extension = datarow.GetCell(j).ToString().Trim().Replace("'", "''");
                    if (headerRow.GetCell(j).ToString().Trim() == "傳真號碼")
                    {
                        if (!string.IsNullOrEmpty(datarow.GetCell(j).ToString().Trim()))
                            objTeacher.Fax = TransferPhoneAddDash(datarow.GetCell(j).ToString().Trim()).Replace("'", "''");
                    }
                    if (headerRow.GetCell(j).ToString().Trim() == "電子郵件信箱")
                        objTeacher.Email = datarow.GetCell(j).ToString().Trim().Replace("'", "''");
                    if (headerRow.GetCell(j).ToString().Trim() == "聘書職級")
                    {
                        switch (datarow.GetCell(j).ToString().Trim().Replace("'", "''"))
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
                                objTeacher.Rank = datarow.GetCell(j).ToString().Trim().Replace("'", "''");
                                break;
                        }
                    }

                    if (headerRow.GetCell(j).ToString().Trim() == "借調")
                        objTeacher.TRANSFER = datarow.GetCell(j).ToString().Trim().Replace("'", "''");
                    if (headerRow.GetCell(j).ToString().Trim() == "是否代理")
                    {
                        switch (datarow.GetCell(j).ToString().Trim())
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
                                objTeacher.IS_AGENT = datarow.GetCell(j).ToString().Trim();
                                break;
                        }
                    }

                    if (headerRow.GetCell(j).ToString().Trim() == "代理人姓名")
                    {
                        objTeacher.AGENT_NAME = datarow.GetCell(j).ToString().Trim().Replace("'", "''") == string.Empty ? "無" : datarow.GetCell(j).ToString().Trim().Replace("'", "''");
                    }
                }
            }
            try
            {
                if (string.IsNullOrEmpty(objTeacher.CUSTOMIEZ_TEACHER_ID))
                    objTeacher.CUSTOMIEZ_TEACHER_ID = Seq.GetsysKey("SEQ_RPT");
                if (UniversityList.ContainsKey(objTeacher.CUSTOMIEZ_UNIVERSITY_ID))
                {
                    UniversityList[objTeacher.CUSTOMIEZ_UNIVERSITY_ID].TeacherList.Add(objTeacher);
                }
                else
                    ErrorListSql.Add(AddWrongTeacher(objTeacher));
            }
            catch (Exception ex)
            {
            }
        }

        /// <summary>
        /// 學院聘任教師
        /// </summary>
        /// <param name="datarow"></param>
        /// <param name="headerRow"></param>
        /// <param name="TeacherType"></param>
        private void AddColTeacher(IRow datarow, IRow headerRow, string TeacherType)
        {
            Teacher objTeacher = new Teacher();
            string School = string.Empty;
            string Area = string.Empty;
            string Collegeid = string.Empty;
            string Departmentid = string.Empty;
            for (int j = datarow.FirstCellNum; j < datarow.LastCellNum; j++)
            {
                if (datarow != null && datarow.GetCell(j) != null && datarow.GetCell(j).ToString() != "")
                {
                    if (headerRow.GetCell(j).ToString().Trim() == "學年度")
                        objTeacher.YEAR = datarow.GetCell(j).ToString().Trim().Replace("'", "''");
                    if (headerRow.GetCell(j).ToString().Trim() == "系統定義學校PK")
                        objTeacher.CUSTOMIEZ_UNIVERSITY_ID = datarow.GetCell(j).ToString().Trim().Replace("'", "''");
                    if (headerRow.GetCell(j).ToString().Trim() == "系統定義學院PK")
                        objTeacher.CUSTOMIEZ_COLLEGE_ID = datarow.GetCell(j).ToString().Trim().Replace("'", "''");
                    if (headerRow.GetCell(j).ToString().Trim() == "學院名稱")
                        objTeacher.CUSTOMIEZ_COLLEGE_NAME = datarow.GetCell(j).ToString().Trim().Replace("'", "''");
                    if (headerRow.GetCell(j).ToString().Trim() == "系統定義學系PK")
                        objTeacher.CUSTOMIEZ_DEPARTMENT_ID = datarow.GetCell(j).ToString().Trim().Replace("'", "''");

                    objTeacher.Type = TeacherType;
                    if (headerRow.GetCell(j).ToString().Trim() == "系統定義教師PK")
                        objTeacher.CUSTOMIEZ_TEACHER_ID = datarow.GetCell(j).ToString().Trim().Replace("'", "''");
                    if (headerRow.GetCell(j).ToString().Trim() == "教師姓名")
                    {
                        if (isChinese(datarow.GetCell(j).ToString().Trim()))
                        {
                            if (datarow.GetCell(j).ToString().Trim().Contains("&#"))
                                HtmlDecodeString.GenerateCorrect(datarow.GetCell(j).ToString().Trim().Replace("'", "''"));
                            else
                                objTeacher.Name = datarow.GetCell(j).ToString().Trim().Replace("'", "''");
                        }
                        else
                            objTeacher.Name = datarow.GetCell(j).ToString().Trim().Replace("'", "''");
                    }
                    if (headerRow.GetCell(j).ToString().Trim() == "性別")
                    {
                        switch (datarow.GetCell(j).ToString().Trim().Replace("'", "''"))
                        {
                            case "男":
                                objTeacher.Gender = "Male";
                                break;

                            case "女":
                                objTeacher.Gender = "Fmale";
                                break;

                            default:
                                objTeacher.Gender = datarow.GetCell(j).ToString().Trim().Replace("'", "''");
                                break;
                        }
                    }
                    if (headerRow.GetCell(j).ToString().Trim() == "任職狀態")
                        objTeacher.Employedstate = datarow.GetCell(j).ToString().Trim().Replace("'", "''");
                    if (headerRow.GetCell(j).ToString().Trim() == "單位名稱")
                        objTeacher.Organ = datarow.GetCell(j).ToString().Trim().Replace("'", "''");
                    if (headerRow.GetCell(j).ToString().Trim() == "職稱")
                        objTeacher.Job_Title = datarow.GetCell(j).ToString().Trim().Replace("'", "''");
                    if (headerRow.GetCell(j).ToString().Trim() == "專兼任")
                        objTeacher.IS_REGULAR = IsRegular(datarow.GetCell(j).ToString().Trim()).Replace("'", "''");
                    if (headerRow.GetCell(j).ToString().Trim() == "學術專長及研究")
                    {
                        char[] TrimChar = { '；', '、', ',', '.' };
                        string Expertise = string.Empty;
                        Expertise = datarow.GetCell(j).ToString().Trim().TrimEnd(TrimChar);
                        objTeacher.Expertise = Expertise.Replace("'", "''");
                    }
                    if (headerRow.GetCell(j).ToString().Trim() == "最高學歷學校")
                        objTeacher.EducationSchool = datarow.GetCell(j).ToString().Trim().Replace("'", "''");
                    if (headerRow.GetCell(j).ToString().Trim() == "最高學歷學系")
                        objTeacher.EducationDepartment = datarow.GetCell(j).ToString().Trim().Replace("'", "''");

                    if (headerRow.GetCell(j).ToString().Trim() == "最高學歷")
                        objTeacher.Education_Rank = datarow.GetCell(j).ToString().Trim().Replace("'", "''");
                    if (headerRow.GetCell(j).ToString().Trim() == "辦公室")
                        objTeacher.Office = datarow.GetCell(j).ToString().Trim().Replace("'", "''");
                    if (headerRow.GetCell(j).ToString().Trim() == "電話區碼")
                        objTeacher.Area_Phone = datarow.GetCell(j).ToString().Trim().Replace("'", "''");

                    if (headerRow.GetCell(j).ToString().Trim() == "電話號碼")
                    {
                        if (!string.IsNullOrEmpty(datarow.GetCell(j).ToString().Trim()))
                            objTeacher.Phone = TransferPhoneAddDash(datarow.GetCell(j).ToString().Trim()).Replace("'", "''");
                    }
                    if (headerRow.GetCell(j).ToString().Trim() == "分機號碼")
                        objTeacher.Extension = datarow.GetCell(j).ToString().Trim().Replace("'", "''");
                    if (headerRow.GetCell(j).ToString().Trim() == "傳真區碼")
                        objTeacher.Area_Fax = datarow.GetCell(j).ToString().Trim().Replace("'", "''");
                    if (headerRow.GetCell(j).ToString().Trim() == "傳真號碼")
                    {
                        if (!string.IsNullOrEmpty(datarow.GetCell(j).ToString().Trim()))
                            objTeacher.Fax = TransferPhoneAddDash(datarow.GetCell(j).ToString().Trim()).Replace("'", "''");
                    }
                    if (headerRow.GetCell(j).ToString().Trim() == "電子郵件信箱")
                        objTeacher.Email = datarow.GetCell(j).ToString().Trim().Replace("'", "''");
                    if (headerRow.GetCell(j).ToString().Trim() == "聘書職級")
                    {
                        switch (datarow.GetCell(j).ToString().Trim().Replace("'", "''"))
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
                                objTeacher.Rank = datarow.GetCell(j).ToString().Trim().Replace("'", "''");
                                break;
                        }
                    }
                    if (headerRow.GetCell(j).ToString().Trim() == "借調")
                        objTeacher.TRANSFER = datarow.GetCell(j).ToString().Trim().Replace("'", "''");
                    if (headerRow.GetCell(j).ToString().Trim() == "是否代理")
                    {
                        switch (datarow.GetCell(j).ToString().Trim())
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
                                objTeacher.IS_AGENT = datarow.GetCell(j).ToString().Trim().Replace("'", "''");
                                break;
                        }
                    }
                    if (headerRow.GetCell(j).ToString().Trim() == "代理人姓名")
                    {
                        objTeacher.AGENT_NAME = datarow.GetCell(j).ToString().Trim().Replace("'", "''") == string.Empty ? "無" : datarow.GetCell(j).ToString().Trim().Replace("'", "''");
                    }
                }
            }
            if (string.IsNullOrEmpty(objTeacher.CUSTOMIEZ_TEACHER_ID))
                objTeacher.CUSTOMIEZ_TEACHER_ID = Seq.GetsysKey("SEQ_RPT");
            bool Teacher_Not_Find = false;
            if (UniversityList.ContainsKey(objTeacher.CUSTOMIEZ_UNIVERSITY_ID))
            {
                if (UniversityList[objTeacher.CUSTOMIEZ_UNIVERSITY_ID].CollegeList.Values.Any(c => c.CUSTOMIEZ_COLLEGE_ID.Equals(objTeacher.CUSTOMIEZ_COLLEGE_ID)))
                {
                    UniversityList[objTeacher.CUSTOMIEZ_UNIVERSITY_ID].CollegeList.Values
                        .Where(c => c.CUSTOMIEZ_COLLEGE_ID.Equals(objTeacher.CUSTOMIEZ_COLLEGE_ID)).FirstOrDefault().TeacherList.Add(objTeacher);
                    Teacher_Not_Find = true;
                }
            }
            if (!Teacher_Not_Find)
                ErrorListSql.Add(AddWrongTeacher(objTeacher));
        }

        /// <summary>
        /// 學系聘任教師
        /// </summary>
        /// <param name="datarow"></param>
        /// <param name="headerRow"></param>
        /// <param name="TeacherType"></param>
        private void AddDepTeacher(IRow datarow, IRow headerRow, string TeacherType)
        {
            Teacher objTeacher = new Teacher();
            string School = string.Empty;
            string Area = string.Empty;
            string Collegeid = string.Empty;
            string Departmentid = string.Empty;

            for (int j = datarow.FirstCellNum; j < datarow.LastCellNum; j++)
            {
                string HeaderValue = headerRow.GetCell(j).ToString().Trim();
                if (datarow.GetCell(j) == null)
                    continue;
                string CellValue = datarow.GetCell(j).ToString();
                if (datarow != null && datarow.GetCell(j) != null && datarow.GetCell(j).ToString() != "")
                {
                    if (HeaderValue == "學年度")
                        objTeacher.YEAR = CellValue.Trim();
                    if (HeaderValue == "系統定義學校PK")
                        objTeacher.CUSTOMIEZ_UNIVERSITY_ID = CellValue.Trim();
                    if (HeaderValue == "系統定義學院PK")
                        objTeacher.CUSTOMIEZ_COLLEGE_ID = CellValue.Trim();
                    if (HeaderValue == "學院名稱")
                        objTeacher.CUSTOMIEZ_COLLEGE_NAME = CellValue.Trim();
                    if (HeaderValue == "系統定義學系PK")
                        objTeacher.CUSTOMIEZ_DEPARTMENT_ID = CellValue.Trim();
                    if (HeaderValue == "學系名稱")
                        objTeacher.CUSTOMIEZ_DEPARTMENT_NAME = CellValue.Trim();
                    objTeacher.Type = TeacherType;
                    if (HeaderValue == "系統定義教師PK")
                        objTeacher.CUSTOMIEZ_TEACHER_ID = CellValue.Trim();
                    if (HeaderValue == "教師姓名")
                    {
                        if (isChinese(CellValue.Trim()))
                        {
                            if (CellValue.Trim().Contains("&#"))
                                HtmlDecodeString.GenerateCorrect(CellValue.Trim().Trim().Replace("'", "''"));
                            else
                                objTeacher.Name = CellValue.Trim().Trim().Replace("'", "''");
                        }
                        else
                            objTeacher.Name = CellValue.Trim().Trim().Replace("'", "''");
                    }
                    if (HeaderValue == "性別")
                    {
                        switch (CellValue.Trim().Replace("'", "''"))
                        {
                            case "男":
                                objTeacher.Gender = "Male";
                                break;

                            case "女":
                                objTeacher.Gender = "Fmale";
                                break;

                            default:
                                objTeacher.Gender = CellValue.Trim().Replace("'", "''");
                                break;
                        }
                    }

                    if (HeaderValue == "任職狀態")
                        objTeacher.Employedstate = CellValue.Trim();
                    if (HeaderValue == "單位名稱")
                        objTeacher.Organ = CellValue.Trim();
                    if (HeaderValue == "職稱")
                        objTeacher.Job_Title = CellValue.Trim();
                    if (HeaderValue == "專兼任")
                        objTeacher.IS_REGULAR = IsRegular(CellValue.Trim());

                    if (HeaderValue == "學術專長及研究")
                    {
                        char[] TrimChar = { '；', '、', ',', '.' };
                        string Expertise = string.Empty;
                        Expertise = CellValue.Trim().TrimEnd(TrimChar);
                        objTeacher.Expertise = Expertise.Replace("'", "''");
                    }
                    if (HeaderValue == "最高學歷學校")
                        objTeacher.EducationSchool = CellValue.Trim().Replace("'", "''");
                    if (HeaderValue == "最高學歷學系")
                        objTeacher.EducationDepartment = CellValue.Trim().Replace("'", "''");

                    if (HeaderValue == "最高學歷")
                        objTeacher.Education_Rank = CellValue.Trim().Replace("'", "''");
                    if (HeaderValue == "辦公室")
                        objTeacher.Office = CellValue.Trim();
                    if (HeaderValue == "電話區碼")
                        objTeacher.Area_Phone = CellValue.Trim();

                    if (HeaderValue == "電話號碼")
                    {
                        if (!string.IsNullOrEmpty(CellValue.Trim()))
                            objTeacher.Phone = TransferPhoneAddDash(CellValue.Trim());
                    }
                    if (HeaderValue == "分機號碼")
                        objTeacher.Extension = CellValue.Trim();
                    if (HeaderValue == "傳真區碼")
                        objTeacher.Area_Fax = CellValue.Trim();
                    if (HeaderValue == "傳真號碼")
                    {
                        if (!string.IsNullOrEmpty(CellValue.Trim()))
                            objTeacher.Fax = TransferPhoneAddDash(CellValue.Trim());
                    }
                    if (HeaderValue == "電子郵件信箱")
                        objTeacher.Email = CellValue.Trim().Replace("'", "''");
                    if (HeaderValue == "聘書職級")
                    {
                        switch (CellValue.Trim().Replace("'", "''"))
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
                                objTeacher.Rank = CellValue.Trim().Replace("'", "''");
                                break;
                        }
                    }
                    if (HeaderValue == "借調")
                        objTeacher.TRANSFER = CellValue.Trim();
                    if (HeaderValue == "是否代理")
                    {
                        switch (datarow.GetCell(j).ToString().Trim())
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
                                objTeacher.IS_AGENT = CellValue.Trim();
                                break;
                        }
                    }
                    if (HeaderValue == "代理人姓名")
                    {
                        objTeacher.AGENT_NAME = CellValue.Trim() == string.Empty ? "無" : CellValue.Trim();
                    }
                }
            }
            try
            {
                bool Teacher_Not_Find = false;
                if (string.IsNullOrEmpty(objTeacher.CUSTOMIEZ_TEACHER_ID))
                    objTeacher.CUSTOMIEZ_TEACHER_ID = Seq.GetsysKey("SEQ_RPT");
                if (UniversityList.ContainsKey(objTeacher.CUSTOMIEZ_UNIVERSITY_ID))
                {
                    if (UniversityList[objTeacher.CUSTOMIEZ_UNIVERSITY_ID].CollegeList.Values.Any(c => c.DepartmentList.Keys.Equals(objTeacher.CUSTOMIEZ_DEPARTMENT_ID)))
                    {
                        UniversityList[objTeacher.CUSTOMIEZ_UNIVERSITY_ID].CollegeList.Values.Where(c => c.DepartmentList.Keys.Equals(objTeacher.CUSTOMIEZ_DEPARTMENT_ID)).FirstOrDefault().TeacherList.Add(objTeacher);
                        Teacher_Not_Find = true;
                    }
                    //foreach (College a in UniversityList[objTeacher.CUSTOMIEZ_UNIVERSITY_ID].CollegeList.Values)
                    //{
                    //    if (a.DepartmentList.ContainsKey(objTeacher.CUSTOMIEZ_DEPARTMENT_ID))
                    //    {
                    //        a.DepartmentList[objTeacher.CUSTOMIEZ_DEPARTMENT_ID].TeacherList.Add(objTeacher);
                    //        Teacher_Not_Find = true;
                    //    }
                    //}
                }
                if (!Teacher_Not_Find)
                    ErrorListSql.Add(AddWrongTeacher(objTeacher));
            }
            catch (Exception ex)
            {
            }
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

        public static bool isChinese(string strChinese)
        {
            bool bresult = true;
            int dRange = 0;
            int dstringmax = Convert.ToInt32("9fff", 16);
            int dstringmin = Convert.ToInt32("4e00", 16);
            for (int i = 0; i < strChinese.Length; i++)
            {
                dRange = Convert.ToInt32(Convert.ToChar(strChinese.Substring(i, 1)));
                if (dRange >= dstringmin && dRange < dstringmax)
                {
                    bresult = true;
                    break;
                }
                else
                {
                    bresult = false;
                }
            }
            return bresult;
        }

        private string TransferPhoneAddDash(string Number)
        {
            string strNumber = string.Empty;
            strNumber = Number;
            if (!string.IsNullOrEmpty(Number))
            {
                Number = Number.Replace("-", "");
                if (Number.Contains("-"))
                    strNumber = Number;
                {
                    if (Number.Contains("轉"))
                    {
                        string[] _N = Number.Split('轉');
                        switch (_N[0].Length.ToString())
                        {
                            case "7":
                                _N[0] = _N[0].Insert(3, "-");
                                break;

                            case "8":
                                _N[0] = _N[0].Insert(4, "-");
                                break;
                        }
                        strNumber = string.Join("轉", _N);
                    }
                    else
                    {
                        switch (Number.Length.ToString())
                        {
                            case "6":
                                Number = Number.Insert(3, "-");
                                strNumber = Number;
                                break;

                            case "7":
                                Number = Number.Insert(3, "-");
                                strNumber = Number;
                                break;

                            case "8":
                                Number = Number.Insert(4, "-");
                                strNumber = Number;
                                break;
                        }
                    }
                }
            }
            return strNumber;
        }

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

        private bool ImportUniversity(Dictionary<string, Univerty> objList)
        {
            try
            {
                #region

                string Error = string.Empty;

                #region 匯入檢查

                foreach (Univerty objuni in objList.Values)
                {
                    lstsql.Clear();
                    string UniKey = string.Empty;
                    ///新增學校
                    IResult Result = InsertUniversity(objuni, out UniKey);
                    if (!Result.Success)
                        break;
                    CheckUniversityComment(objuni, UniKey);
                    ///網址格式錯誤
                    //if (!WebSiteIsValid(objuni.WebAddress))
                    //    lstsql.Add(InsertImportError(UniKey, "", "SYS_B_UNIVERSITY", "U_DATA", "ERROR_WEBSITE", "網址格式錯誤"));
                    bool NonDate = false;

                    #region 創校沿革

                    foreach (Detail uniDet in objuni.Details)
                    {
                        lstsql.Add(insertDetail(uniDet, UniKey));
                        if (uniDet.MODFIY_TYPE == "Build")
                            NonDate = true;
                    }
                    ///無創校沿革
                    if (!NonDate)
                        lstsql.Add(InsertImportError(UniKey, "", "SYS_B_UNIVERSITY_DETAIL", "U_DATE", "ERROR_DATE", "無創校沿革"));

                    #endregion 創校沿革

                    #region 行政主管

                    bool UniNonmanager = false;
                    foreach (Teacher uniTea in objuni.TeacherList)
                    {
                        string uniTeakey = string.Empty;
                        lstsql.Add(InsertTea(uniTea, out uniTeakey));
                        lstsql.Add(InsertUnitoTea(uniTeakey, UniKey, uniTea.IS_REGULAR));
                        if (uniTea.Type == "Manager")
                        {
                            UniNonmanager = true;
                            ///行政主管電話格式
                            if (!CheckPhoneNumber(uniTea.Area_Phone, uniTea.Phone))
                                lstsql.Add(InsertImportError(UniKey, uniTeakey, "SYS_B_UNI_TEA", "U_MANAGER", "ERROR_PHONE", "行政主管電話格式"));
                            ///行政主管傳真格式
                            if (!CheckPhoneNumber(uniTea.Area_Fax, uniTea.Fax))
                                lstsql.Add(InsertImportError(UniKey, uniTeakey, "SYS_B_UNI_TEA", "U_MANAGER", "ERROR_FAX", "行政主管傳真格式"));
                            ///行政主管電子郵件格式
                            if (!IsValid(uniTea.Email))
                                lstsql.Add(InsertImportError(UniKey, uniTeakey, "SYS_B_UNI_TEA", "U_MANAGER", "ERROR_MAIL", "行政主管電子郵件格式"));
                            ///行政主管姓名亂碼
                            if (uniTea.Name.Contains("?") || uniTea.Name.Contains("&#"))
                                lstsql.Add(InsertImportError(UniKey, uniTeakey, "SYS_B_UNI_TEA", "U_MANAGER", "ERROR_STRING", "行政主管姓名亂碼"));
                        }
                        if (uniTea.Type == "Teacher")
                        {
                            ///校聘教師姓名亂碼
                            if (uniTea.Name.Contains("?") || uniTea.Name.Contains("&#"))
                                lstsql.Add(InsertImportError(UniKey, uniTeakey, "SYS_B_UNI_TEA", "U_TEACHER", "ERROR_STRING", "校聘教師姓名亂碼"));
                            ///校聘教師學術專長亂碼
                            if (!string.IsNullOrEmpty(uniTea.Expertise) && uniTea.Expertise.Contains("?"))
                                lstsql.Add(InsertImportError(UniKey, uniTeakey, "SYS_B_UNI_TEA", "U_TEACHER", "ERROR_STRING", "校聘教師學術專長亂碼"));
                        }
                    }
                    ///學校無任何行政主管
                    if (!UniNonmanager)
                        lstsql.Add(InsertImportError(UniKey, "", "SYS_B_UNI_TEA", "U_MANAGER", "ERROR_UNI_M", "學校無任何行政主管"));

                    #endregion 行政主管

                    #region 校區

                    ///學校無任何校區
                    if (objuni.UnivertyArea.Count == 0)
                        lstsql.Add(InsertImportError(UniKey, "", "SYS_B_UNIVERSITY_AREA", "U_AREA", "ERROR_ADDRESS", "學校無任何校區"));
                    foreach (Univerty_Area objArea in objuni.UnivertyArea.Values)
                    {
                        string AreaKey = string.Empty;
                        lstsql.Add(InsertArea(objArea, UniKey, out AreaKey));
                        ///郵遞區號錯誤
                        if (string.IsNullOrEmpty(objArea.Area_id) || objArea.Area_id == "NULL")
                            lstsql.Add(InsertImportError(UniKey, AreaKey, "SYS_B_UNIVERSITY_AREA", "U_AREA", "ERROR_AREA_ID", "郵遞區號錯誤"));
                        ///校區電話格式錯誤
                        if (!CheckPhoneNumber(objArea.Area_Phone, objArea.Phone))
                            lstsql.Add(InsertImportError(UniKey, AreaKey, "SYS_B_UNIVERSITY_AREA", "U_AREA", "ERROR_PHONE", "校區電話格式錯誤"));
                        ///校區傳真格式錯誤
                        if (!CheckPhoneNumber(objArea.Area_Fax, objArea.Fax))
                            lstsql.Add(InsertImportError(UniKey, AreaKey, "SYS_B_UNIVERSITY_AREA", "U_AREA", "ERROR_FAX", "校區傳真格式錯誤"));
                        ///校區地址亂碼
                        if (objArea.Address.Contains("?") || objArea.Name.Contains("&#"))
                            lstsql.Add(InsertImportError(UniKey, AreaKey, "SYS_B_UNIVERSITY_AREA", "U_AREA", "ERROR_STRING", "校區地址亂碼"));
                    }

                    #endregion 校區

                    #region 一級行政單位、一級學術單位及各類中心

                    foreach (Unit objunit in objuni.UnitList.Values)
                    {
                        string UnitKey = string.Empty;
                        lstsql.Add(InsertUnit(objunit, UniKey, out UnitKey));
                        ///單位電話格式
                        if (!CheckPhoneNumber(objunit.AREA_PHONE, objunit.PHONE))
                            lstsql.Add(InsertImportError(UniKey, UnitKey, "SYS_B_UNIT", "U_UNIT", "ERROR_PHONE", "單位電話格式"));
                        ///單位傳真格式
                        if (!CheckPhoneNumber(objunit.AREA_FAX, objunit.FAX))
                            lstsql.Add(InsertImportError(UniKey, UnitKey, "SYS_B_UNIT", "U_UNIT", "ERROR_FAX", "單位傳真格式"));
                        ///單位電子郵件格式
                        if (!IsValid(objunit.E_MAIL))
                            lstsql.Add(InsertImportError(UniKey, UnitKey, "SYS_B_UNIT", "U_UNIT", "ERROR_MAIL", "單位電子郵件格式"));
                        ///網址格式
                        if (!WebSiteIsValid(objunit.WEB_ADDRESS))
                            lstsql.Add(InsertImportError(UniKey, UnitKey, "SYS_B_UNIT", "U_UNIT", "ERROR_WEBSITE", "網址格式錯誤"));
                    }

                    #endregion 一級行政單位、一級學術單位及各類中心

                    #region 學院與學系單位

                    ///學校無任何學院
                    if (objuni.CollegeList.Count == 0)
                        lstsql.Add(InsertImportError(UniKey, "", "SYS_B_COLLEGE", "U_COLLEGE", "ERROR_COL", "學校無任何學院"));
                    foreach (College objcol in objuni.CollegeList.Values)
                    {
                        string colkey = string.Empty;
                        lstsql.Add(InsertCol(objcol, UniKey, objuni.Univerty_ID, "", out colkey));
                        //lstsql.Add(InsertAreatoCol(AreaKey, colkey));
                        bool ColNonmanager = false;

                        #region 學院主管與學院聘任教師

                        foreach (Teacher colTea in objcol.TeacherList)
                        {
                            string colTeakey = string.Empty;
                            lstsql.Add(InsertTea(colTea, out colTeakey));
                            lstsql.Add(InsertColtoTea(colTeakey, colkey, colTea));
                            if (colTea.Type == "Manager")
                            {
                                ColNonmanager = true;
                                ///學院主管電話格式
                                if (!CheckPhoneNumber(colTea.Area_Phone, colTea.Phone))
                                    lstsql.Add(InsertImportError(UniKey, colTeakey, "SYS_B_COL_TEA", "C_MANAGER", "ERROR_PHONE", "學院主管電話格式"));
                                ///學院主管傳真格式
                                if (!CheckPhoneNumber(colTea.Area_Fax, colTea.Fax))
                                    lstsql.Add(InsertImportError(UniKey, colTeakey, "SYS_B_COL_TEA", "C_MANAGER", "ERROR_FAX", "學院主管傳真格式"));
                                ///學院主管電子郵件格式
                                if (!IsValid(colTea.Email))
                                    lstsql.Add(InsertImportError(UniKey, colTeakey, "SYS_B_COL_TEA", "C_MANAGER", "ERROR_MAIL", "學院主管電子郵件格式"));
                                ///學院主管姓名亂碼
                                if (colTea.Name.Contains("?") || colTea.Name.Contains("&#"))
                                    lstsql.Add(InsertImportError(UniKey, colTeakey, "SYS_B_COL_TEA", "C_MANAGER", "ERROR_STRING", "學院主管姓名亂碼"));
                            }
                            if (colTea.Type == "Teacher")
                            {
                                ///學院聘教師姓名亂碼
                                if (colTea.Name.Contains("?") || colTea.Name.Contains("&#"))
                                    lstsql.Add(InsertImportError(UniKey, colTeakey, "SYS_B_COL_TEA", "C_TEACHER", "ERROR_STRING", "學院聘教師姓名亂碼"));
                                //學院聘教師學術專長亂碼
                                if (!string.IsNullOrEmpty(colTea.Expertise) && colTea.Expertise.Contains("?"))
                                    lstsql.Add(InsertImportError(UniKey, colkey, "SYS_B_COL_TEA", "C_TEACHER", "ERROR_STRING", "學院聘教師學術專長亂碼"));
                            }
                        }
                        ///學院無任何學院主管
                        if (!ColNonmanager)
                            lstsql.Add(InsertImportError(UniKey, colkey, "SYS_B_COL_TEA", "C_MANAGER", "ERROR_COL_M", "學院無任何學院主管"));

                        #endregion 學院主管與學院聘任教師

                        ///學院無任何學系
                        if (objcol.DepartmentList.Count == 0)
                            lstsql.Add(InsertImportError(UniKey, colkey, "SYS_B_COLLEGE_GROUP", "U_DEPARTMENT", "ERROR_COL_D", "學院無任何學系"));

                        #region 學系

                        foreach (Department dep in objcol.DepartmentList.Values)
                        {
                            #region 學系基本資料

                            string depkey = string.Empty;
                            lstsql.Add(Insertdep(dep, colkey, out depkey));
                            ///網址格式錯誤
                            if (!WebSiteIsValid(dep.Web_Address))
                                lstsql.Add(InsertImportError(UniKey, depkey, "SYS_B_DEPARTMENT", "U_DEPARTMENT", "ERROR_WEBSITE", "網址格式錯誤"));
                            ///學系電話格式
                            if (!CheckPhoneNumber(dep.Area_Phone, dep.Phone))
                                lstsql.Add(InsertImportError(UniKey, depkey, "SYS_B_DEPARTMENT", "U_DEPARTMENT", "ERROR_PHONE", "學系電話格式"));
                            ///學系傳真格式
                            if (!CheckPhoneNumber(dep.Area_Fax, dep.Fax))
                                lstsql.Add(InsertImportError(UniKey, depkey, "SYS_B_DEPARTMENT", "U_DEPARTMENT", "ERROR_FAX", "學系傳真格式"));
                            ///學系電子郵件格式
                            if (!IsValid(dep.Email))
                                lstsql.Add(InsertImportError(UniKey, depkey, "SYS_B_DEPARTMENT", "U_DEPARTMENT", "ERROR_MAIL", "學系電子郵件格式"));
                            lstsql.Add(InsertColtoDep(colkey, depkey));
                            foreach (string RelDep in dep.Realation.Keys)
                            {
                                string RelDepname = dep.Realation[RelDep];
                                lstsql.Add(InsertRelation(UniKey, depkey, RelDep, RelDepname));
                            }

                            #endregion 學系基本資料

                            #region 學系主管及教師

                            bool DepNonmanager = false;
                            foreach (Teacher tea in dep.TeacherList)
                            {
                                string TeaKey = string.Empty;
                                lstsql.Add(InsertTea(tea, out TeaKey));
                                lstsql.Add(insertDettoTea(TeaKey, depkey, tea));
                                if (tea.Type == "Manager")
                                {
                                    DepNonmanager = true;
                                    ///學系主管電話格式
                                    if (!CheckPhoneNumber(tea.Area_Phone, tea.Phone))
                                        lstsql.Add(InsertImportError(UniKey, TeaKey, "SYS_B_DEP_TEA", "D_MANAGER", "ERROR_PHONE", "學系主管電話格式"));
                                    ///學系主管傳真格式
                                    if (!CheckPhoneNumber(tea.Area_Fax, tea.Fax))
                                        lstsql.Add(InsertImportError(UniKey, TeaKey, "SYS_B_DEP_TEA", "D_MANAGER", "ERROR_FAX", "學系主管傳真格式"));
                                    ///學系主管電子郵件格式
                                    if (!IsValid(tea.Email))
                                        lstsql.Add(InsertImportError(UniKey, TeaKey, "SYS_B_DEP_TEA", "D_MANAGER", "ERROR_MAIL", "學系主管電子郵件格式"));
                                    ///學系主管姓名亂碼
                                    if (tea.Name.Contains("?") || tea.Name.Contains("&#"))
                                        lstsql.Add(InsertImportError(UniKey, TeaKey, "SYS_B_DEP_TEA", "D_MANAGER", "ERROR_STRING", "學系主管姓名亂碼"));
                                }
                                if (tea.Type == "Teacher")
                                {
                                    ///學系聘教師姓名亂碼
                                    if (tea.Name.Contains("?") || tea.Name.Contains("&#"))
                                        lstsql.Add(InsertImportError(UniKey, TeaKey, "SYS_B_DEP_TEA", "D_TEACHER", "ERROR_STRING", "學系聘教師姓名亂碼"));
                                    ///學系聘教師學術專長亂碼
                                    if (!string.IsNullOrEmpty(tea.Expertise) && tea.Expertise.Contains("?"))
                                        lstsql.Add(InsertImportError(UniKey, TeaKey, "SYS_B_DEP_TEA", "D_TEACHER", "ERROR_STRING", "學系聘教師學術專長亂碼"));

                                    //if ( !string.IsNullOrEmpty(tea.Expertise)|| tea.Expertise.Contains("?"))
                                    //    lstsql.Add(InsertImportError(UniKey, TeaKey, "SYS_B_DEP_TEA", "D_TEACHER", "ERROR_EMPTY", ""));
                                }
                            }
                            ///學系無任何主管
                            if (!DepNonmanager && dep.SystemList.Any(x => x.Stop.Equals("Y")))
                                lstsql.Add(InsertImportError(UniKey, depkey, "SYS_B_DEPARTMENT", "D_MANAGER", "ERROR_DEP_M", "學系無任何主管"));

                            #endregion 學系主管及教師

                            #region 學制

                            foreach (Educationalsystem edu in dep.SystemList)
                            {
                                string dep_det_key = string.Empty;
                                lstsql.Add(Insertedu(edu, depkey, out dep_det_key));
                                if (edu.Stop == "Y")
                                {
                                    ///畢業學分或修業年限為0
                                    if (edu.Required_Year.Equals(decimal.Zero))
                                        lstsql.Add(InsertImportError(UniKey, dep_det_key, "SYS_B_DEP_DET", "U_DEP_DET", "ERROR_DEP_DET", "畢業學分或修業年限為0"));
                                    if (edu.Max_Required_Year.Equals(decimal.Zero))
                                        lstsql.Add(InsertImportError(UniKey, dep_det_key, "SYS_B_DEP_DET", "U_DEP_DET", "ERROR_DEP_DET", "畢業學分或修業年限為0"));
                                    if (edu.Required_Credit.Equals(decimal.Zero))
                                        lstsql.Add(InsertImportError(UniKey, dep_det_key, "SYS_B_DEP_DET", "U_DEP_DET", "ERROR_DEP_DET", "畢業學分或修業年限為0"));
                                    if (edu.Required_Year == 0)
                                        lstsql.Add(InsertImportError(UniKey, dep_det_key, "SYS_B_DEP_DET", "U_DEP_DET", "ERROR_DEP_DET", "畢業學分或修業年限為0"));
                                    if (edu.Max_Required_Year == 0)
                                        lstsql.Add(InsertImportError(UniKey, dep_det_key, "SYS_B_DEP_DET", "U_DEP_DET", "ERROR_DEP_DET", "畢業學分或修業年限為0"));
                                    if (edu.Required_Credit == 0)
                                        lstsql.Add(InsertImportError(UniKey, dep_det_key, "SYS_B_DEP_DET", "U_DEP_DET", "ERROR_DEP_DET", "畢業學分或修業年限為0"));
                                }
                            }
                            ///學系無任何學制
                            if (dep.SystemList.Count == 0)
                                lstsql.Add(InsertImportError(UniKey, depkey, "SYS_B_DEP_DET", "U_DEP_DET", "ERROR_DEP", "學系無任何學制"));

                            #endregion 學制
                        }

                        #endregion 學系
                    }

                    #endregion 學院與學系單位

                    Agent_Conn.ActiveucClient.SQLExec(lstsql.ToArray(), out Error);

                    //if (string.IsNullOrEmpty(Error))
                    //    return true;
                    //else
                    //    return false;
                }

                #endregion 匯入檢查

                Agent_Conn.ActiveucClient.SQLExec(ErrorListSql.ToArray(), out Error);

                #endregion
            }
            catch (Exception ex)
            {
            }

            return true;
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

        private IResult InsertUniversity(Univerty objuni, out string uniKey)
        {
            string Year = Agent_Conn.ActiveucClient.GetDataReader(string.Format(@"    SELECT PERIOD_KEY FROM SYS_B_PERIOD WHERE YEAR='{0}' AND SEMESTER=2", objuni.Year), "").Rows[0]["PERIOD_KEY"].ToString();
            UniversityViewModel university = new UniversityViewModel();
            UniversityService universityService = new UniversityService();
            uniKey = Seq.GetsysKey("SEQ_RPT");
            university.RPT_MST_KEY = Year;
            university.UNIVERSITY_KEY = uniKey;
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

        private string insertDetail(Detail objdet, string UniKey)
        {
            string Key = Seq.GetsysKey("SEQ_RPT");
            string sql = string.Format(@"  INSERT INTO SYS_B_UNIVERSITY_DETAIL
  (DETAIL_KEY,DETAIL_SERIAL_KEY,UNIVERSITY_KEY,MODFIY_TYPE
  ,DATE,COMMENT
  ,ACTIVE,TRX_DATE,TRX_USER_KEY,TRX_USER_SERIAL_KEY)
  VALUES
  ('{0}','{1}','{2}','{3}'
,'{4}','{5}','{6}'
,'{7}','{8}','{9}')", Key, 1, UniKey.PadLeft(4, '0'), objdet.MODFIY_TYPE, objdet.DATE, objdet.COMMENT
                           , 'N', DateTime.Now.ToString("yyyy/MM/dd HH:mm:ss"), "Robot", 1);
            return sql;
        }

        private string InsertArea(Univerty_Area area, string unikey, out string areakey)
        {
            string Key = Seq.GetsysKey("SEQ_RPT");
            areakey = Key;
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
  ,'{9}','{10}','{11}','{12}','{13}','{14}','{15}','{16}','{17}','{18}','{19}')", Key, 1, unikey, area.Name, area.Type
                               , area.Area_id, area.Address, area.Phone, area.WebAddress, area.County, area.Fax
                               , 'N', DateTime.Now.ToString("yyyy/MM/dd HH:mm:ss"), "Robot", 1
                               , area.Area_Phone, area.Area_Fax, area.EXTENSION, area.Col_of_Leeter, area.THIRD_DISTRICT);
            return Sql;
        }

        private string InsertCol(College objcol, string unikey, string uniid, string areakey, out string colKey)
        {
            string Key = Seq.GetsysKey("SEQ_RPT");
            colKey = Key;
            string Sql = string.Format(@"
  INSERT INTO SYS_B_COLLEGE
  (COLLEGE_KEY,COLLEGE_SERIAL_KEY
  ,UNIVERSITY_KEY,CUSTOMIEZ_COLLEGE_ID
  ,COLLEGE_NAME
  ,ACTIVE,TRX_DATE,TRX_USER_KEY,TRX_USER_SERIAL_KEY)
  VALUES
  ('{0}','{1}','{2}','{3}','{4}','{5}','{6}','{7}','{8}')"
                , Key, 1, unikey, objcol.CUSTOMIEZ_COLLEGE_ID, objcol.Name, 'N', DateTime.Now.ToString("yyyy/MM/dd HH:mm:ss"), "Robot", 1);
            return Sql;
        }

        private string InsertUnit(Unit objunit, string unikey, out string UnitKey)
        {
            UnitService Unitservice = new UnitService();
            UnitViewModel unit = new UnitViewModel();
            UnitKey = Seq.GetsysKey("SEQ_RPT");
            unit.UNIT_KEY = UnitKey;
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

        private string Insertdep(Department objdep, string colkey, out string depkey)
        {
            string Year = Agent_Conn.ActiveucClient.GetDataReader(string.Format(@"    SELECT PERIOD_KEY FROM SYS_B_PERIOD WHERE YEAR='{0}' AND SEMESTER=2", objdep.Year), "").Rows[0]["PERIOD_KEY"].ToString();
            string Key = Seq.GetsysKey("SEQ_RPT");
            depkey = Key;
            string Sql = string.Format(@"  INSERT INTO SYS_B_DEPARTMENT
  (DEPARTMENT_KEY,DEPARTMENT_SERIAL_KEY,RPT_MST_KEY
  ,CUSTOMIEZ_DEPARTMENT_ID,DEPARTMENT_ID,DEPARTMENT_NAME,E_MAIL,FAX,PHONE,WEB_ADDRESS,EXTENSION
 ,ACTIVE,TRX_DATE,TRX_USER_KEY,TRX_USER_SERIAL_KEY,AREA_PHONE_NUMBER,AREA_FAX_NUMBER,IMPORT_TYPE,ISCED_ID)
  VALUES
  ('{0}','{1}','{2}','{3}','{4}','{5}','{6}','{7}','{8}','{9}','{10}','{11}','{12}','{13}','{14}','{15}','{16}','{17}','{18}')",
            Key, 1, Year, objdep.CUSTOMIEZ_DEPARTMENT_ID, objdep.Department_id, objdep.Department_Name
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

        private string Insertedu(Educationalsystem objedu, string depkey, out string dep_det_key)
        {
            string Key = Seq.GetsysKey("SEQ_RPT");
            dep_det_key = Key;
            string Sql = string.Format(@" INSERT INTO SYS_B_DEP_DET
 (DEP_DET_KEY,DEP_DET_SERIAL_KEY
 ,CUSTOMIEZ_SYSTEM_ID,DEPARTMENT_KEY,DEP_DET_ID,DEP_CLASS_NAME,DEP_DET_NAME,TOTAL_CLASS,REQUIRED_CREDIT,MAX_REQUIRED_YEAR,REQUIRED_YEAR,STATUS,COMMENT
 ,ACTIVE,TRX_DATE,TRX_USER_KEY,TRX_USER_SERIAL_KEY)
 VALUES
 ('{0}','{1}','{2}','{3}','{4}','{5}','{6}','{7}','{8}','{9}','{10}','{11}','{12}','{13}','{14}','{15}','{16}')", Key, 1
            , objedu.CUSTOMIEZ_SYSTEM_ID, depkey, objedu.System_id, objedu.Class_Name, objedu.System_Name, objedu.TotalClass
            , objedu.Required_Credit, objedu.Max_Required_Year, objedu.Required_Year, objedu.Stop
            , objedu.Comment, 'N', DateTime.Now.ToString("yyyy/MM/dd HH:mm:ss"), "Robot", 1);
            return Sql;
        }

        private string InsertTea(Teacher tea, out string TeacherKey)
        {
            string Sql = string.Empty;
            string key = string.Empty;
            key = Seq.GetsysKey("SEQ_RPT");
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
                                                                        key, 1, Year, tea.CUSTOMIEZ_TEACHER_ID == null ? Guid.NewGuid().ToString() : tea.CUSTOMIEZ_TEACHER_ID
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

        private string UpdateTea(Teacher tea)
        {
            string Sql = string.Empty;
            string Key = string.Empty;
            try
            {
                Sql = string.Format(@"UPDATE SYS_B_TEACHER SET TEACHER_NAME=N'{0}',EXPERTISE=N'{1}'
WHERE CUSTOMIEZ_TEACHER_ID='{2}' AND TEACHER_NAME=N'{3}' AND TEACHER_TYPE='Teacher' AND RPT_MST_KEY='{4}'"
                    , tea.Name, tea.Expertise, tea.CUSTOMIEZ_TEACHER_ID, tea.Name, "000000000133");
                //return Sql;
            }
            catch (Exception ex)
            {
            }
            return Sql;
        }

        private string insertDettoTea(string TeaKey, string DepKey, Teacher Tea)
        {
            string key = Seq.GetsysKey("SEQ_RPT");
            string Sql = string.Format(@"INSERT INTO SYS_B_DEP_TEA
(DEP_TEA_KEY,DEP_TEA_SERIAL_KEY,DEPARTMENT_KEY,TEACHER_KEY,REGULAR
,ACTIVE,TRX_DATE,TRX_USER_KEY,TRX_USER_SERIAL_KEY)
VALUES
('{0}','{1}','{2}','{3}','{4}'
,'{5}','{6}','{7}','{8}')", key, 1, DepKey, TeaKey, Tea.IS_REGULAR, 'N', DateTime.Now.ToString("yyyy/MM/dd HH:mm:ss"), "Robot", 1);
            return Sql;
        }

        private string InsertColtoTea(string colTeakey, string ColKey, Teacher Tea)
        {
            string key = Seq.GetsysKey("SEQ_RPT");
            string sql = string.Format(@"INSERT INTO SYS_B_COL_TEA
(COL_TEA_KEY,COL_TEA_SERIAL_KEY,COLLEGE_KEY,TEACHER_KEY,REGULAR
,ACTIVE,TRX_DATE,TRX_USER_KEY,TRX_USER_SERIAL_KEY)
VALUES
('{0}','{1}','{2}','{3}'
,'{4}','{5}','{6}','{7}','{8}')", key, 1, ColKey, colTeakey, Tea.IS_REGULAR, 'N', DateTime.Now.ToString("yyyy/MM/dd HH:mm:ss"), "Robot", 1);
            return sql;
        }

        private string InsertUnitoTea(string uniTeakey, string uniKey, string REGULAR)
        {
            string key = Seq.GetsysKey("SEQ_RPT");
            string sql = string.Format(@"INSERT INTO SYS_B_UNI_TEA
(UNI_TEA_KEY,UNI_TEA_SERIAL_KEY,UNIVERSITY_KEY,TEACHER_KEY,REGULAR
,ACTIVE,TRX_DATE,TRX_USER_KEY,TRX_USER_SERIAL_KEY)
VALUES
('{0}','{1}','{2}','{3}'
,'{4}','{5}','{6}','{7}','{8}')", key, 1, uniKey, uniTeakey, REGULAR, 'N', DateTime.Now.ToString("yyyy/MM/dd HH:mm:ss"), "Robot", 1);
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

        private void CheckUniversityComment(Univerty UNI, string UniKey)
        {
            if (UNI.Comment.Contains("#") || UNI.Comment.Contains("&") || UNI.Comment.Contains("?"))
                InsertImportError(UniKey, string.Empty, "SYS_B_UNIVERSITY", "U_DATA", "ERROR_STRING", "含有不知名字元");
            if (UNI.Comment.Contains("<br>"))
                InsertImportError(UniKey, string.Empty, "SYS_B_UNIVERSITY", "U_DATA", "ERROR_WEBSITE", "網址錯誤");
            if (UNI.Details.Count == 0)
                InsertImportError(UniKey, string.Empty, "SYS_B_UNIVERSITY_DETAIL", "U_DATE", "ERROR_DATE", "無任何沿革");
            if (!UNI.Details.Exists(x => x.MODFIY_TYPE == "Build"))
                InsertImportError(UniKey, string.Empty, "SYS_B_UNIVERSITY_DETAIL", "U_DATE", "ERROR_DATE", "無創校沿革");
            if (UNI.UnivertyArea.Count == 0)
                InsertImportError(UniKey, string.Empty, "SYS_B_UNIVERSITY_AREA", "U_AREA", "ERROR_ADDRESS", "無校區資料");
            var Area = UNI.UnivertyArea.Values.Where(x => x.Type == "0");
            if (Area == null)
                InsertImportError(UniKey, string.Empty, "SYS_B_UNIVERSITY_AREA", "U_AREA", "ERROR_ADDRESS", "無校本部");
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