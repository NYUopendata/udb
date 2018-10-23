using System.Collections.Generic;

namespace IP_Web.Models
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
        /// 學校名稱
        /// </summary>
        private string _Univerty_Name;

        public string Univerty_Name
        {
            get { return _Univerty_Name; }
            set { _Univerty_Name = value; }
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

        private Dictionary<string, College> _CollegeList;

        public Dictionary<string, College> CollegeList
        {
            get { return _CollegeList; }
        }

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
    }

    public class Detail
    {
        public string UNIVERSITY_ID;
        public string MODFIY_TYPE;
        public string DATE;
        public string COMMENT;
    }

    public class Univerty_Area
    {
        #region 校區欄位資料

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
        /// 電話
        /// </summary>
        private string _Phone;

        public string Phone
        {
            get { return _Phone; }
            set { _Phone = value; }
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

        private string _WebAddress;

        public string WebAddress
        {
            get { return _WebAddress; }
            set { _WebAddress = value; }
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
        private string _College_key;

        public string College_key
        {
            get { return _College_key; }
            set { _College_key = value; }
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

        private Dictionary<string, Department> _DepartmentList;

        public Dictionary<string, Department> DepartmentList
        {
            get { return _DepartmentList; }
        }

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

    /// <summary>
    /// 學系
    /// </summary>
    public class Department
    {
        public Department()
        {
            _SystemList = new List<Educationalsystem>();
            _TeacherList = new List<Teacher>();
            Realation = new List<string>();
        }

        #region 學系欄位

        private string _Department_key;

        public string Department_key
        {
            get { return _Department_key; }
            set { _Department_key = value; }
        }

        private string _Department_id;

        public string Department_id
        {
            get { return _Department_id; }
            set { _Department_id = value; }
        }

        private string _Department_Name;

        public string Department_Name
        {
            get { return _Department_Name; }
            set { _Department_Name = value; }
        }

        private string _Email;

        public string Email
        {
            get { return _Email; }
            set { _Email = value; }
        }

        private string _Phone;

        public string Phone
        {
            get { return _Phone; }
            set { _Phone = value; }
        }

        private string _Fax;

        public string Fax
        {
            get { return _Fax; }
            set { _Fax = value; }
        }

        private string _Web_Address;

        public string Web_Address
        {
            get { return _Web_Address; }
            set { _Web_Address = value; }
        }

        #endregion 學系欄位

        public List<string> Realation;
        private List<Educationalsystem> _SystemList;

        public List<Educationalsystem> SystemList
        {
            get { return _SystemList; }
        }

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
            Educationalsystem objSystem = new Educationalsystem();
            objSystem.System_id = _System_id;
            objSystem.System_Name = _System_Name;
            objSystem.Required_Credit = _Required_Credit;
            objSystem.Required_Year = _Required_Year;
            objSystem.TotalClass = _TotalClass;
            objSystem.Level = _Level;
            _SystemList.Add(objSystem);
        }
    }

    /// <summary>
    /// 學制
    /// </summary>
    public class Educationalsystem
    {
        #region 學制欄位

        private string _System_id;

        public string System_id
        {
            get { return _System_id; }
            set { _System_id = value; }
        }

        private string _System_Name;

        public string System_Name
        {
            get { return _System_Name; }
            set { _System_Name = value; }
        }

        private decimal _Required_Credit;

        public decimal Required_Credit
        {
            get { return _Required_Credit; }
            set { _Required_Credit = value; }
        }

        private decimal _Required_Year;

        public decimal Required_Year
        {
            get { return _Required_Year; }
            set { _Required_Year = value; }
        }

        private int _TotalClass;

        public int TotalClass
        {
            get { return _TotalClass; }
            set { _TotalClass = value; }
        }

        private Degree _Level;

        public Degree Level
        {
            get { return _Level; }
            set { _Level = value; }
        }

        #endregion 學制欄位
    }

    /// <summary>
    /// 教師
    /// </summary>
    public class Teacher
    {
        private string _Type;

        public string Type
        {
            get { return _Type; }
            set { _Type = value; }
        }

        private string _Name;

        public string Name
        {
            get { return _Name; }
            set { _Name = value; }
        }

        private string _Job_Title;

        public string Job_Title
        {
            get { return _Job_Title; }
            set { _Job_Title = value; }
        }

        private string _Rank;

        public string Rank
        {
            get { return _Rank; }
            set { _Rank = value; }
        }

        private string _IS_REGULAR;
        public string IS_REGULAR { get { return _IS_REGULAR; } set { _IS_REGULAR = value; } }
        private string _Organ;

        public string Organ
        {
            get { return _Organ; }
            set { _Organ = value; }
        }

        private string _Expertise;

        public string Expertise
        {
            get { return _Expertise; }
            set { _Expertise = value; }
        }

        private string _Education;

        public string Education
        {
            get { return _Education; }
            set { _Education = value; }
        }

        private string _Education_Rank;

        public string Education_Rank
        {
            get { return _Education_Rank; }
            set { _Education_Rank = value; }
        }

        private string _Office;

        public string Office
        {
            get { return _Office; }
            set { _Office = value; }
        }

        private string _Phone;

        public string Phone
        {
            get { return _Phone; }
            set { _Phone = value; }
        }

        private string _Extension;

        public string Extension
        {
            get { return _Extension; }
            set { _Extension = value; }
        }

        private string _Fax;

        public string Fax
        {
            get { return _Fax; }
            set { _Fax = value; }
        }

        private string _Email;

        public string Email
        {
            get { return _Email; }
            set { _Email = value; }
        }
    }
}