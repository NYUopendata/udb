using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace ImportExcel
{
    /// <summary>
    /// 國私立
    /// </summary>
    public enum BuildType
    {
        Public = 0,
        Private = 1
    }

    /// <summary>
    /// 學位
    /// </summary>
    public enum Degree
    {
        學士 = 0,
        碩士 = 1,
        博士 = 2,
        副學士 = 3
    }

    /// <summary>
    /// 學校
    /// </summary>
    public class Univerty
    {
        /// <summary>
        /// 校區
        /// </summary>

        #region 學校相關欄位

        private string _Year;

        /// <summary>
        /// 學年
        /// </summary>
        public string Year
        {
            get { return _Year; }
            set { _Year = value; }
        }

        /// <summary>
        /// 學校代碼
        /// </summary>
        private string _Univerty_ID;

        public string Univerty_ID
        {
            get { return _Univerty_ID; }
            set { _Univerty_ID = value; }
        }

        /// <summary>
        /// 自定義學校代碼
        /// </summary>
        private string _CUSTOMIEZ_UNIVERSITY_ID;

        public string CUSTOMIEZ_UNIVERSITY_ID
        {
            get { return _CUSTOMIEZ_UNIVERSITY_ID; }
            set { _CUSTOMIEZ_UNIVERSITY_ID = value; }
        }

        /// <summary>
        /// 學校名稱
        /// </summary>
        private string _Univerty_Name;

        public string Univerty_Name
        {
            get { return _Univerty_Name; }
            set { _Univerty_Name = value; }
        }

        /// <summary>
        /// 學校英文名稱
        /// </summary>
        private string _Eng_Univerty_Name;

        public string Eng_Univerty_Name
        {
            get { return _Eng_Univerty_Name; }
            set { _Eng_Univerty_Name = value; }
        }

        /// <summary>
        /// 國私立
        /// </summary>
        private BuildType _BuildType;

        public BuildType BuildType
        {
            get { return _BuildType; }
            set { _BuildType = value; }
        }

        /// <summary>
        /// 體制
        /// </summary>
        private string _Uuniverty_Type;

        public string Uuniverty_Type
        {
            get { return _Uuniverty_Type; }
            set { _Uuniverty_Type = value; }
        }

        /// <summary>
        /// 網址
        /// </summary>
        private string _WebAddress;

        public string WebAddress
        {
            get { return _WebAddress; }
            set { _WebAddress = value; }
        }

        /// <summary>
        /// 創校日期
        /// </summary>
        private string _BuildDate;

        public string BuildDate
        {
            get { return _BuildDate; }
            set { _BuildDate = value; }
        }

        /// <summary>
        /// 改制日期
        /// </summary>
        private string _ReformDate;

        public string ReformDate
        {
            get { return _ReformDate; }
            set { _ReformDate = value; }
        }

        /// <summary>
        /// 簡史
        /// </summary>
        private string _Comment;

        public string Comment
        {
            get { return _Comment; }
            set { _Comment = value; }
        }

        private string _University_Key;

        public string University_Key
        {
            get { return _University_Key; }
            set { _University_Key = value; }
        }

        #endregion 學校相關欄位

        public List<Detail> Details;

        private Dictionary<string, Univerty_Area> _UnivertyArea;

        /// <summary>
        /// 校區
        /// </summary>
        public Dictionary<string, Univerty_Area> UnivertyArea
        {
            get { return _UnivertyArea; }
        }

        /// <summary>
        /// 行政單位及其他學術單位
        /// </summary>
        private Dictionary<string, Unit> _UnitList;

        public Dictionary<string, Unit> UnitList
        {
            get { return _UnitList; }
        }

        /// <summary>
        /// 學院
        /// </summary>
        private Dictionary<string, College> _CollegeList;

        public Dictionary<string, College> CollegeList
        {
            get { return _CollegeList; }
        }

        /// <summary>
        /// 教師
        /// </summary>
        private List<Teacher> _TeacherList;

        public List<Teacher> TeacherList
        {
            get { return _TeacherList; }
        }

        private void AddTeacher(Teacher _Teacher)
        {
            _TeacherList.Add(_Teacher);
        }

        public Univerty()
        {
            _UnivertyArea = new Dictionary<string, Univerty_Area>();
            _TeacherList = new List<Teacher>();
            Details = new List<Detail>();
            _CollegeList = new Dictionary<string, College>();
            _UnitList = new Dictionary<string, Unit>();
        }

        public void AddDetail(Detail obj)
        {
            Details.Add(obj);
        }

        public void AddUnivertyArea(string id, Univerty_Area objArea)
        {
            _UnivertyArea.Add(id, objArea);
        }

        public void AddCollege(string id, College _College)
        {
            _CollegeList.Add(id, _College);
        }

        public void AddUnit(string id, Unit _Unit)
        {
            _UnitList.Add(id, _Unit);
        }
    }

    public class Detail
    {
        public string UNIVERSITY_ID;

        /// <summary>
        /// 沿革
        /// </summary>
        public string MODFIY_TYPE;

        /// <summary>
        /// 年月
        /// </summary>
        public string DATE;

        /// <summary>
        /// 備註
        /// </summary>
        public string COMMENT;
    }

    public class Univerty_Area
    {
        #region 校區欄位資料

        private string _CUSTOMIEZ_UNIVERSITY_ID;

        public string CUSTOMIEZ_UNIVERSITY_ID
        {
            get { return _CUSTOMIEZ_UNIVERSITY_ID; }
            set { _CUSTOMIEZ_UNIVERSITY_ID = value; }
        }

        private string _Area_key;

        public string Area_key
        {
            get { return _Area_key; }
            set { _Area_key = value; }
        }

        private string _ID;

        public string ID
        {
            get { return _ID; }
            set { _ID = value; }
        }

        /// <summary>
        /// 校區名稱
        /// </summary>
        private string _Name;

        public string Name
        {
            get { return _Name; }
            set { _Name = value; }
        }

        /// <summary>
        /// 校區分類
        /// </summary>
        private string _Type;

        public string Type
        {
            get { return _Type; }
            set { _Type = value; }
        }

        private string _THIRD_DISTRICT;

        public string THIRD_DISTRICT
        {
            get { return _THIRD_DISTRICT; }
            set { _THIRD_DISTRICT = value; }
        }

        /// <summary>
        /// 郵遞區號
        /// </summary>
        private string _Area_id;

        public string Area_id
        {
            get { return _Area_id; }
            set { _Area_id = value; }
        }

        /// <summary>
        /// 縣市別
        /// </summary>
        private string _County;

        public string County
        {
            get { return _County; }
            set { _County = value; }
        }

        /// <summary>
        /// 地址
        /// </summary>
        private string _Address;

        public string Address
        {
            get { return _Address; }
            set { _Address = value; }
        }

        /// <summary>
        /// 電話區碼
        /// </summary>
        private string _Area_Phone;

        public string Area_Phone
        {
            get { return _Area_Phone; }
            set { _Area_Phone = value; }
        }

        /// <summary>
        /// 電話
        /// </summary>
        private string _Phone;

        public string Phone
        {
            get { return _Phone; }
            set { _Phone = value; }
        }

        /// <summary>
        /// 傳真區碼
        /// </summary>
        private string _Area_Fax;

        public string Area_Fax
        {
            get { return _Area_Fax; }
            set { _Area_Fax = value; }
        }

        /// <summary>
        /// 傳真
        /// </summary>
        private string _Fax;

        public string Fax
        {
            get { return _Fax; }
            set { _Fax = value; }
        }

        /// <summary>
        /// 分機
        /// </summary>
        private string _EXTENSION;

        public string EXTENSION
        {
            get { return _EXTENSION; }
            set { _EXTENSION = value; }
        }

        /// <summary>
        /// 網址
        /// </summary>
        private string _WebAddress;

        public string WebAddress
        {
            get { return _WebAddress; }
            set { _WebAddress = value; }
        }

        private string _Col_of_Leeter;

        public string Col_of_Leeter
        {
            get { return _Col_of_Leeter; }
            set { _Col_of_Leeter = value; }
        }

        #endregion 校區欄位資料

        public Univerty_Area()

        {
        }
    }

    /// <summary>
    /// 學院
    /// </summary>
    public class College
    {
        public string CollegeKey { get; set; }

        /// <summary>
        /// 自定義學校識別碼
        /// </summary>
        private string _CUSTOMIEZ_UNIVERSITY_ID;

        public string CUSTOMIEZ_UNIVERSITY_ID
        {
            get { return _CUSTOMIEZ_UNIVERSITY_ID; }
            set { _CUSTOMIEZ_UNIVERSITY_ID = value; }
        }

        /// <summary>
        /// 自定義學院識別碼
        /// </summary>
        private string _CUSTOMIEZ_COLLEGE_ID;

        public string CUSTOMIEZ_COLLEGE_ID
        {
            get { return _CUSTOMIEZ_COLLEGE_ID; }
            set { _CUSTOMIEZ_COLLEGE_ID = value; }
        }

        /// <summary>
        /// 學院名稱
        /// </summary>
        private string _Name;

        public string Name
        {
            get { return _Name; }
            set { _Name = value; }
        }

        public string ErrorMessage { get; set; }

        /// <summary>
        /// 學系名單
        /// </summary>
        private Dictionary<string, Department> _DepartmentList;

        public Dictionary<string, Department> DepartmentList
        {
            get { return _DepartmentList; }
        }

        /// <summary>
        /// 教師名單
        /// </summary>
        private List<Teacher> _TeacherList;

        public List<Teacher> TeacherList
        {
            get { return _TeacherList; }
        }

        public College()
        {
            _DepartmentList = new Dictionary<string, Department>();
            _TeacherList = new List<Teacher>();
        }

        private void AddTeacher(Teacher _Teacher)
        {
            _TeacherList.Add(_Teacher);
        }

        private void AddDepartment(string id, Department _Department)
        {
            _DepartmentList.Add(id, _Department);
        }
    }

    public class Unit
    {
        public string UnitKey { get; set; }

        /// <summary>
        /// 自定義學校識別碼
        /// </summary>
        private string _CUSTOMIEZ_UNIVERSITY_ID;

        public string CUSTOMIEZ_UNIVERSITY_ID
        {
            get { return _CUSTOMIEZ_UNIVERSITY_ID; }
            set { _CUSTOMIEZ_UNIVERSITY_ID = value; }
        }

        /// <summary>
        /// 自定義學院識別碼
        /// </summary>
        private string _CUSTOMIEZ_UNIT_ID;

        public string CUSTOMIEZ_UNIT_ID
        {
            get { return _CUSTOMIEZ_UNIT_ID; }
            set { _CUSTOMIEZ_UNIT_ID = value; }
        }

        /// <summary>
        /// 單位名稱
        /// </summary>
        private string _Name;

        public string Name
        {
            get { return _Name; }
            set { _Name = value; }
        }

        /// <summary>
        /// 單位類型
        /// </summary>
        private string _TYPE;

        public string TYPE
        {
            get { return _TYPE; }
            set { _TYPE = value; }
        }

        /// <summary>
        /// 獨立聘任
        /// </summary>
        private string _INDEPENDENT_ENGAGE;

        public string INDEPENDENT_ENGAGE
        {
            get { return _INDEPENDENT_ENGAGE; }
            set { _INDEPENDENT_ENGAGE = value; }
        }

        /// <summary>
        /// 獨立研究
        /// </summary>
        private string _INDEPENDENT_RESEARCH;

        public string INDEPENDENT_RESEARCH
        {
            get { return _INDEPENDENT_RESEARCH; }
            set { _INDEPENDENT_RESEARCH = value; }
        }

        /// <summary>
        /// 電話區碼
        /// </summary>
        private string _AREA_PHONE;

        public string AREA_PHONE
        {
            get { return _AREA_PHONE; }
            set { _AREA_PHONE = value; }
        }

        /// <summary>
        /// 電話號碼
        /// </summary>
        private string _PHONE;

        public string PHONE
        {
            get { return _PHONE; }
            set { _PHONE = value; }
        }

        /// <summary>
        /// 傳真區碼
        /// </summary>
        private string _AREA_FAX;

        public string AREA_FAX
        {
            get { return _AREA_FAX; }
            set { _AREA_FAX = value; }
        }

        /// <summary>
        /// 傳真號碼
        /// </summary>
        private string _FAX;

        public string FAX
        {
            get { return _FAX; }
            set { _FAX = value; }
        }

        /// <summary>
        /// 分機號碼
        /// </summary>
        private string _EXTENSION;

        public string EXTENSION
        {
            get { return _EXTENSION; }
            set { _EXTENSION = value; }
        }

        /// <summary>
        /// 網址
        /// </summary>
        private string _WEB_ADDRESS;

        public string WEB_ADDRESS
        {
            get { return _WEB_ADDRESS; }
            set { _WEB_ADDRESS = value; }
        }

        /// <summary>
        /// 電子郵件
        /// </summary>
        private string _E_MAIL;

        public string E_MAIL
        {
            get { return _E_MAIL; }
            set { _E_MAIL = value; }
        }

        /// <summary>
        /// 教師名單
        /// </summary>
        private List<Teacher> _TeacherList;

        public List<Teacher> TeacherList
        {
            get { return _TeacherList; }
        }

        public Unit()
        {
            _TeacherList = new List<Teacher>();
        }

        private void AddTeacher(Teacher _Teacher)
        {
            _TeacherList.Add(_Teacher);
        }
    }

    /// <summary>
    /// 學系
    /// </summary>
    public class Department
    {
        public Department()
        {
            _SystemList = new List<Educationalsystem>();
            _TeacherList = new List<Teacher>();
            Realation = new Dictionary<string, string>();
        }

        #region 學系欄位

        public string DepartmentKey { get; set; }

        /// <summary>
        /// 學年
        /// </summary>
        private string _Year;

        public string Year
        {
            get { return _Year; }
            set { _Year = value; }
        }

        /// <summary>
        /// 自定義學系PK
        /// </summary>
        private string _CUSTOMIEZ_UNIVERSITY_ID;

        public string CUSTOMIEZ_UNIVERSITY_ID
        {
            get { return _CUSTOMIEZ_UNIVERSITY_ID; }
            set { _CUSTOMIEZ_UNIVERSITY_ID = value; }
        }

        /// <summary>
        /// 自定義學院識別碼
        /// </summary>
        private string _CUSTOMIEZ_COLLEGE_ID;

        public string CUSTOMIEZ_COLLEGE_ID
        {
            get { return _CUSTOMIEZ_COLLEGE_ID; }
            set { _CUSTOMIEZ_COLLEGE_ID = value; }
        }

        /// <summary>
        /// 自定義學系識別碼
        /// </summary>
        private string _CUSTOMIEZ_DEPARTMENT_ID;

        public string CUSTOMIEZ_DEPARTMENT_ID
        {
            get { return _CUSTOMIEZ_DEPARTMENT_ID; }
            set { _CUSTOMIEZ_DEPARTMENT_ID = value; }
        }

        private string _ISCED_ID;

        public string ISCED_ID
        {
            get { return _ISCED_ID; }
            set { _ISCED_ID = value; }
        }

        /// <summary>
        /// 學系代碼
        /// </summary>
        private string _Department_id;

        public string Department_id
        {
            get { return _Department_id; }
            set { _Department_id = value; }
        }

        /// <summary>
        /// 學系名稱
        /// </summary>
        private string _Department_Name;

        public string Department_Name
        {
            get { return _Department_Name; }
            set { _Department_Name = value; }
        }

        /// <summary>
        /// 電子郵件
        /// </summary>
        private string _Email;

        public string Email
        {
            get { return _Email; }
            set { _Email = value; }
        }

        /// <summary>
        /// 電話區碼
        /// </summary>
        private string _Area_Phone;

        public string Area_Phone
        {
            get { return _Area_Phone; }
            set { _Area_Phone = value; }
        }

        /// <summary>
        /// 電話號碼
        /// </summary>
        private string _Phone;

        public string Phone
        {
            get { return _Phone; }
            set { _Phone = value; }
        }

        /// <summary>
        /// 傳真區碼
        /// </summary>
        private string _Area_Fax;

        public string Area_Fax
        {
            get { return _Area_Fax; }
            set { _Area_Fax = value; }
        }

        /// <summary>
        /// 傳真號碼
        /// </summary>
        private string _Fax;

        public string Fax
        {
            get { return _Fax; }
            set { _Fax = value; }
        }

        /// <summary>
        /// 網址
        /// </summary>
        private string _Web_Address;

        public string Web_Address
        {
            get { return _Web_Address; }
            set { _Web_Address = value; }
        }

        /// <summary>
        /// 分機
        /// </summary>
        private string _EXTENSION;

        public string EXTENSION
        {
            get { return _EXTENSION; }
            set { _EXTENSION = value; }
        }

        public string ErrorMessage { get; set; }

        #endregion 學系欄位

        /// <summary>
        /// 一系多所
        /// </summary>
        public Dictionary<string, string> Realation;

        /// <summary>
        /// 學制
        /// </summary>
        private List<Educationalsystem> _SystemList;

        public List<Educationalsystem> SystemList
        {
            get { return _SystemList; }
        }

        /// <summary>
        /// 教師
        /// </summary>
        private List<Teacher> _TeacherList;

        public List<Teacher> TeacherList
        {
            get { return _TeacherList; }
        }

        private void AddTeacher(Teacher _Teacher)
        {
            _TeacherList.Add(_Teacher);
        }

        private void AddSystem(Educationalsystem _System)
        {
            _SystemList.Add(_System);
        }

        private void AddSystem(string _System_id, string _System_Name, int _Required_Credit, int _Required_Year, int _TotalClass, Degree _Level)
        {
            Educationalsystem objSystem = new Educationalsystem
            {
                System_id = _System_id,
                System_Name = _System_Name,
                Required_Credit = _Required_Credit,
                Required_Year = _Required_Year,
                TotalClass = _TotalClass,
                Level = _Level
            };
            _SystemList.Add(objSystem);
        }
    }

    /// <summary>
    /// 學制
    /// </summary>
    public class Educationalsystem
    {
        public string SchoolSystemKey { get; set; }

        /// <summary>
        /// 自定義學校PK
        /// </summary>
        private string _CUSTOMIEZ_UNIVERSITY_ID;

        public string CUSTOMIEZ_UNIVERSITY_ID
        {
            get { return _CUSTOMIEZ_UNIVERSITY_ID; }
            set { _CUSTOMIEZ_UNIVERSITY_ID = value; }
        }

        public string UniversityName { get; set; }

        /// <summary>
        /// 自定義學院識別碼
        /// </summary>
        private string _CUSTOMIEZ_COLLEGE_ID;

        public string CUSTOMIEZ_COLLEGE_ID
        {
            get { return _CUSTOMIEZ_COLLEGE_ID; }
            set { _CUSTOMIEZ_COLLEGE_ID = value; }
        }

        public string CollegeName { get; set; }

        /// <summary>
        /// 自定義學系識別碼
        /// </summary>
        private string _CUSTOMIEZ_DEPARTMENT_ID;

        public string CUSTOMIEZ_DEPARTMENT_ID
        {
            get { return _CUSTOMIEZ_DEPARTMENT_ID; }
            set { _CUSTOMIEZ_DEPARTMENT_ID = value; }
        }

        public string DepartmentName { get; set; }

        #region 學制欄位

        /// <summary>
        /// 自定義學制PK
        /// </summary>
        private string _CUSTOMIEZ_SYSTEM_ID;

        public string CUSTOMIEZ_SYSTEM_ID
        {
            get { return _CUSTOMIEZ_SYSTEM_ID; }
            set { _CUSTOMIEZ_SYSTEM_ID = value; }
        }

        /// <summary>
        /// 學制代碼
        /// </summary>
        private string _System_id;

        public string System_id
        {
            get { return _System_id; }
            set { _System_id = value; }
        }

        /// <summary>
        /// 班別名稱
        /// </summary>
        private string _Class_Name;

        public string Class_Name
        {
            get { return _Class_Name; }
            set { _Class_Name = value; }
        }

        /// <summary>
        /// 學制名稱
        /// </summary>
        private string _System_Name;

        public string System_Name
        {
            get { return _System_Name; }
            set { _System_Name = value; }
        }

        /// <summary>
        /// 畢業學分
        /// </summary>
        private decimal _Required_Credit;

        public decimal Required_Credit
        {
            get { return _Required_Credit; }
            set { _Required_Credit = value; }
        }

        /// <summary>
        /// 修業年限
        /// </summary>
        private decimal _Required_Year;

        public decimal Required_Year
        {
            get { return _Required_Year; }
            set { _Required_Year = value; }
        }

        /// <summary>
        /// 最高修業年限
        /// </summary>
        private decimal _Max_Required_Year;

        public decimal Max_Required_Year
        {
            get { return _Max_Required_Year; }
            set { _Max_Required_Year = value; }
        }

        /// <summary>
        /// 總班級數
        /// </summary>
        private int _TotalClass;

        public int TotalClass
        {
            get { return _TotalClass; }
            set { _TotalClass = value; }
        }

        /// <summary>
        /// 學位
        /// </summary>
        private Degree _Level;

        public Degree Level
        {
            get { return _Level; }
            set { _Level = value; }
        }

        /// <summary>
        /// 是否停招
        /// </summary>
        private string _Stop;

        public string Stop
        {
            get { return _Stop; }
            set { _Stop = value; }
        }

        private string _Comment;

        public string Comment
        {
            get { return _Comment; }
            set { _Comment = value; }
        }

        public string ErrorMessage { get; set; }

        #endregion 學制欄位
    }

    /// <summary>
    /// 教師
    /// </summary>
    public class Teacher
    {
        public string TeacherKey { get; set; }

        /// <summary>
        /// 學年度
        /// </summary>
        private string _YEAR;

        public string YEAR
        {
            get { return _YEAR; }
            set { _YEAR = value; }
        }

        /// <summary>
        /// 自定義學校PK
        /// </summary>
        private string _CUSTOMIEZ_UNIVERSITY_ID;

        public string CUSTOMIEZ_UNIVERSITY_ID
        {
            get { return _CUSTOMIEZ_UNIVERSITY_ID; }
            set { _CUSTOMIEZ_UNIVERSITY_ID = value; }
        }

        /// <summary>
        /// 自定義單位識別碼
        /// </summary>
        private string _CUSTOMIEZ_UNIT_ID;

        public string CUSTOMIEZ_UNIT_ID
        {
            get { return _CUSTOMIEZ_UNIT_ID; }
            set { _CUSTOMIEZ_UNIT_ID = value; }
        }

        /// <summary>
        /// 自定義單位名稱
        /// </summary>
        private string _CUSTOMIEZ_UNIT_NAME;

        public string CUSTOMIEZ_UNIT_NAME
        {
            get { return _CUSTOMIEZ_UNIT_NAME; }
            set { _CUSTOMIEZ_UNIT_NAME = value; }
        }

        /// <summary>
        /// 自定義學院識別碼
        /// </summary>
        private string _CUSTOMIEZ_COLLEGE_ID;

        public string CUSTOMIEZ_COLLEGE_ID
        {
            get { return _CUSTOMIEZ_COLLEGE_ID; }
            set { _CUSTOMIEZ_COLLEGE_ID = value; }
        }

        /// <summary>
        /// 自定義學院名稱
        /// </summary>
        private string _CUSTOMIEZ_COLLEGE_NAME;

        public string CUSTOMIEZ_COLLEGE_NAME
        {
            get { return _CUSTOMIEZ_COLLEGE_NAME; }
            set { _CUSTOMIEZ_COLLEGE_NAME = value; }
        }

        /// <summary>
        /// 自定義學系識別碼
        /// </summary>
        private string _CUSTOMIEZ_DEPARTMENT_ID;

        public string CUSTOMIEZ_DEPARTMENT_ID
        {
            get { return _CUSTOMIEZ_DEPARTMENT_ID; }
            set { _CUSTOMIEZ_DEPARTMENT_ID = value; }
        }

        /// <summary>
        /// 自定義學系識別碼
        /// </summary>
        private string _CUSTOMIEZ_DEPARTMENT_NAME;

        public string CUSTOMIEZ_DEPARTMENT_NAME
        {
            get { return _CUSTOMIEZ_DEPARTMENT_NAME; }
            set { _CUSTOMIEZ_DEPARTMENT_NAME = value; }
        }

        /// <summary>
        /// 自定義教師識別碼
        /// </summary>
        private string _CUSTOMIEZ_TEACHER_ID;

        public string CUSTOMIEZ_TEACHER_ID
        {
            get { return _CUSTOMIEZ_TEACHER_ID; }
            set { _CUSTOMIEZ_TEACHER_ID = value; }
        }

        /// <summary>
        /// 教師分類
        /// </summary>
        private string _Type;

        public string Type
        {
            get { return _Type; }
            set { _Type = value; }
        }

        /// <summary>
        /// 教師姓名
        /// </summary>
        private string _Name;

        public string Name
        {
            get { return _Name; }
            set { _Name = value; }
        }

        /// <summary>
        /// 性別
        /// </summary>
        private string _Gender;

        public string Gender
        {
            get { return _Gender; }
            set { _Gender = value; }
        }

        /// <summary>
        /// 任職狀態
        /// </summary>
        private string _Employedstate;

        public string Employedstate
        {
            get { return _Employedstate; }
            set { _Employedstate = value; }
        }

        /// <summary>
        /// 職稱
        /// </summary>
        private string _Job_Title;

        public string Job_Title
        {
            get { return _Job_Title; }
            set { _Job_Title = value; }
        }

        /// <summary>
        /// 聘書職級
        /// </summary>
        private string _Rank;

        public string Rank
        {
            get { return _Rank; }
            set { _Rank = value; }
        }

        /// <summary>
        /// 專兼任
        /// </summary>
        private string _IS_REGULAR;

        public string IS_REGULAR { get { return _IS_REGULAR; } set { _IS_REGULAR = value; } }

        /// <summary>
        /// 單位
        /// </summary>
        private string _Organ;

        public string Organ
        {
            get { return _Organ; }
            set { _Organ = value; }
        }

        /// <summary>
        /// 學術專長
        /// </summary>
        private string _Expertise;

        public string Expertise
        {
            get { return _Expertise; }
            set { _Expertise = value; }
        }

        /// <summary>
        /// 最高學歷學校
        /// </summary>
        private string _EducationSchool;

        public string EducationSchool
        {
            get { return _EducationSchool; }
            set { _EducationSchool = value; }
        }

        /// <summary>
        /// 最高學歷學系
        /// </summary>
        private string _EducationDepartment;

        public string EducationDepartment
        {
            get { return _EducationDepartment; }
            set { _EducationDepartment = value; }
        }

        /// <summary>
        /// 最高學歷
        /// </summary>
        private string _Education_Rank;

        public string Education_Rank
        {
            get { return _Education_Rank; }
            set { _Education_Rank = value; }
        }

        /// <summary>
        /// 辦公室
        /// </summary>
        private string _Office;

        public string Office
        {
            get { return _Office; }
            set { _Office = value; }
        }

        /// <summary>
        /// 電話區碼
        /// </summary>
        private string _Area_Phone;

        public string Area_Phone
        {
            get { return _Area_Phone; }
            set { _Area_Phone = value; }
        }

        /// <summary>
        /// 電話號碼
        /// </summary>
        private string _Phone;

        public string Phone
        {
            get { return _Phone; }
            set { _Phone = value; }
        }

        /// <summary>
        /// 傳真區碼
        /// </summary>
        private string _Area_Fax;

        public string Area_Fax
        {
            get { return _Area_Fax; }
            set { _Area_Fax = value; }
        }

        /// <summary>
        /// 分機
        /// </summary>
        private string _Extension;

        public string Extension
        {
            get { return _Extension; }
            set { _Extension = value; }
        }

        /// <summary>
        /// 傳真號碼
        /// </summary>
        private string _Fax;

        public string Fax
        {
            get { return _Fax; }
            set { _Fax = value; }
        }

        /// <summary>
        /// 電子信箱
        /// </summary>
        private string _Email;

        public string Email
        {
            get { return _Email; }
            set { _Email = value; }
        }

        /// <summary>
        /// 借調
        /// </summary>
        private string _TRANSFER;

        public string TRANSFER
        {
            get { return _TRANSFER; }
            set { _TRANSFER = value; }
        }

        private string _IS_AGENT;

        public string IS_AGENT
        {
            get { return _IS_AGENT; }
            set { _IS_AGENT = value; }
        }

        private string _AGENT_NAME;

        public string AGENT_NAME
        {
            get { return _AGENT_NAME; }
            set { _AGENT_NAME = value; }
        }
    }

    public class Error
    {
        /// <summary>
        /// 表格名稱
        /// </summary>
        private string _TABLE_NAME;

        public string TABLE_NAME
        {
            get { return _TABLE_NAME; }
            set { _TABLE_NAME = value; }
        }

        /// <summary>
        /// 基料庫自定義識別碼
        /// </summary>
        private string _BASE_CUSTOMIEZ_ID;

        public string BASE_CUSTOMIEZ_ID
        {
            get { return _BASE_CUSTOMIEZ_ID; }
            set { _BASE_CUSTOMIEZ_ID = value; }
        }

        /// <summary>
        /// 一覽表自定義識別碼
        /// </summary>
        private string _QUERY_CUSTOMIEZ_ID;

        public string QUERY_CUSTOMIEZ_ID
        {
            get { return _QUERY_CUSTOMIEZ_ID; }
            set { _QUERY_CUSTOMIEZ_ID = value; }
        }

        /// <summary>
        /// 錯誤代碼
        /// </summary>
        private string _ERROR_CODE;

        public string ERROR_CODE
        {
            get { return _ERROR_CODE; }
            set { _ERROR_CODE = value; }
        }

        /// <summary>
        /// 備註
        /// </summary>
        private string _COMMENT;

        public string COMMENT
        {
            get { return _COMMENT; }
            set { _COMMENT = value; }
        }

        public string ErrorMessage { get; set; }
    }
}