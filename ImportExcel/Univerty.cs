using ImportExcel.OpenDataInputModel.Shared;
using ImportExcel.UlistInputModel;
using ImportExcel.UlistInputModel.Domain;
using ImportExcel.UlistInputModel.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace ImportExcel
{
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

    public enum Objective
    {
        None,Unit,College,Department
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
        public BuildType BuildType { get; set; }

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

       

        /// <summary>
        /// 校區
        /// </summary>
        public IEnumerable<Location> Locations=> _locations.AsReadOnly();
        private List<Location> _locations;
        /// <summary>
        /// 行政單位及其他學術單位
        /// </summary>
        private List<Unit> _unitList;

        public IEnumerable<Unit> UnitList => _unitList.AsReadOnly();

        /// <summary>
        /// 學院
        /// </summary>
        private List<College> _colleges;

        public IEnumerable<College> Colleges => _colleges.AsReadOnly();

        /// <summary>
        /// 教師
        /// </summary>
        public IEnumerable<Teacher> EmployeeList=>_employeeList.AsReadOnly();
        private List<Teacher> _employeeList;

        public Univerty()
        {
            _locations = new List<Location>();
            _employeeList = new List<Teacher>();
            Details = new List<Detail>();
            _colleges = new List<College>();
            _unitList = new List<Unit>();
        }

        public void AddDetail(Detail obj)
        {
            Details.Add(obj);
        }

        public void AddLocation(Location area)
        {
            if(_locations.Any(x=>x.ExternalId==area.ExternalId)==false)
                _locations.Add(area);
        }

        public void AddCollege(College college)
        {
            if(_colleges.Any(x=>x.CUSTOMIEZ_COLLEGE_ID==college.CUSTOMIEZ_COLLEGE_ID)==false)
                _colleges.Add(college);
        }

        public void AddDepartment(Department department)
        {
            var college = _colleges.Where(x => x.CUSTOMIEZ_COLLEGE_ID == department.CUSTOMIEZ_COLLEGE_ID).FirstOrDefault();
            if (college != null)
                college.AddDepartment(department);
        }

        public void AddEduSustem(Educationalsystem edu)
        {
            var department = _colleges.Where(x => x.CUSTOMIEZ_COLLEGE_ID == edu.CUSTOMIEZ_COLLEGE_ID)
              .FirstOrDefault()
              .Departments.Where(x => x.CUSTOMIEZ_DEPARTMENT_ID == edu.CUSTOMIEZ_DEPARTMENT_ID)
              .FirstOrDefault();
            if(department!=null)
            {
                department.AddSystem(edu);
            }
        }

        public void AddUnit(Unit unit)
        {
            if(_unitList.Any(x=>x.CUSTOMIEZ_UNIT_ID==unit.CUSTOMIEZ_UNIT_ID)==false)
            _unitList.Add(unit);
        }

        private ErrorRow<Teacher> AddAdminEmployee(Teacher teacher)
        {
            if (_employeeList.Any(x => x.Information.TeacherId == teacher.Information.TeacherId))
                return ErrorRow<Teacher>.CreateError(teacher);
            _employeeList.Add(teacher);
            return ErrorRow<Teacher>.Done(teacher);
        }

        public ErrorRow<Teacher> AddCollegeEmployee(Teacher teacher)
        {
            var college=_colleges.Where(x => x.CUSTOMIEZ_COLLEGE_ID == teacher.CollegeId).FirstOrDefault();
            return college?.AddTeacher(teacher);
        }

        public ErrorRow<Teacher> AddDepartmentEmployee(Teacher teacher)
        {
            var college = _colleges.Where(x => x.CUSTOMIEZ_COLLEGE_ID == teacher.CollegeId)
                .FirstOrDefault();
            return college.AddDepartmentTeacher(teacher);
        }

        public ErrorRow<Teacher> AddTeacher(Objective objective,Teacher teacher)
        {
            switch(objective)
            {
                case Objective.Unit:
                    return AddAdminEmployee(teacher);
                case Objective.College:
                    return AddCollegeEmployee(teacher);
                case Objective.Department:
                    return AddDepartmentEmployee(teacher);
                default:
                    return null;
            }
        }
    }

    public class Detail
    {
        public string UNIVERSITY_ID;

        /// <summary>
        /// 沿革
        /// </summary>
        public MileStone MODFIY_TYPE;

        /// <summary>
        /// 年月
        /// </summary>
        public string DATE;

        /// <summary>
        /// 備註
        /// </summary>
        public string COMMENT;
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
        private List<Department> _departments;

        public IEnumerable<Department> Departments => _departments.AsReadOnly();

        /// <summary>
        /// 教師名單
        /// </summary>
        private List<Teacher> _employees;

        public List<Teacher> Employees => _employees;

        public College()
        {
            _departments = new List<Department>();
            _employees = new List<Teacher>();
        }

        public ErrorRow<Teacher> AddTeacher(Teacher teacher)
        {
            if (_employees.Any(x => x.Information.TeacherId == teacher.Information.TeacherId))
                return ErrorRow<Teacher>.CreateError(teacher);
            _employees.Add(teacher);
            return ErrorRow<Teacher>.Done(teacher);
        }

        public ErrorRow<Teacher> AddDepartmentTeacher(Teacher teacher)
        {
            var department=_departments.Where(x => x.CUSTOMIEZ_DEPARTMENT_ID == teacher.ExternalDepartmentId).FirstOrDefault();
            return department.AddTeacher(teacher);
        }

        public void AddDepartment(Department department)
        {
            if(_departments.Any(x=>x.CUSTOMIEZ_DEPARTMENT_ID==department.CUSTOMIEZ_DEPARTMENT_ID)==false)
                _departments.Add(department);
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
        public UnitType TYPE { get; set; }

        public YesOrNo INDEPENDENT_ENGAGE { get; set; }
        

        public YesOrNo INDEPENDENT_RESEARCH { get; set; }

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
            _systemList = new List<Educationalsystem>();
            _employees = new List<Teacher>();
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
        private List<Educationalsystem> _systemList;

        public IEnumerable<Educationalsystem> SystemList=> _systemList.AsReadOnly(); 

        /// <summary>
        /// 教師
        /// </summary>
        private List<Teacher> _employees;

        public List<Teacher> Employees => _employees;

        public ErrorRow<Teacher> AddTeacher(Teacher teacher)
        {
            if (_employees.Any(x => x.Information.TeacherId == teacher.Information.TeacherId))
                return ErrorRow<Teacher>.CreateError(teacher);
            _employees.Add(teacher);
            return ErrorRow<Teacher>.Done(teacher);
        }

        public void AddSystem(Educationalsystem system)
        {
            if (_systemList.Any(x => x.CUSTOMIEZ_SYSTEM_ID == system.CUSTOMIEZ_SYSTEM_ID
             && x.Class_Name==system.Class_Name)==false)
                _systemList.Add(system);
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
            _systemList.Add(objSystem);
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
}