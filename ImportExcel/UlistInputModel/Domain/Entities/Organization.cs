using ImportExcel.OpenDataInputModel.Shared;
using ImportExcel.UlistInputModel.Domain;
using ImportExcel.UlistInputModel.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ImportExcel.UlistInputModel
{
    public enum Objective
    {
        None, Unit, College, Department
    }
    /// <summary>
    /// 學校
    /// </summary>
    public class Organization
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

        public IEnumerable<History> Histories => _histories.AsReadOnly();
        private List<History> _histories;

        /// <summary>
        /// 校區
        /// </summary>
        public IEnumerable<Location> Locations => _locations.AsReadOnly();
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
        public IEnumerable<Teacher> EmployeeList => _employeeList.AsReadOnly();
        private List<Teacher> _employeeList;

        public Organization()
        {
            _locations = new List<Location>();
            _employeeList = new List<Teacher>();
            _histories = new List<History>();
            _colleges = new List<College>();
            _unitList = new List<Unit>();
        }

        internal Organization (string externalId,string name):this()
        {
            CUSTOMIEZ_UNIVERSITY_ID = externalId;
            Univerty_Name = name;
        }

        public static Organization CreateNew(string externalId, string name)
            => new Organization(externalId,name);

        public void AddHistory(History history)
        {
            _histories.Add(history);
        }

        public void AddLocation(Location area)
        {
            if (_locations.Any(x => x.ExternalId == area.ExternalId) == false)
                _locations.Add(area);
        }

        public void AddCollege(College college)
        {
            if (_colleges.Any(x => x.CUSTOMIEZ_COLLEGE_ID == college.CUSTOMIEZ_COLLEGE_ID) == false)
                _colleges.Add(college);
        }

        public void AddDepartment(Department department)
        {
            var college = _colleges.Where(x => x.CUSTOMIEZ_COLLEGE_ID == department.CUSTOMIEZ_COLLEGE_ID).FirstOrDefault();
            if (college != null)
                college.AddDepartment(department);
        }

        public bool AddEduSustem(SchoolSystem edu)
        {
            if (_colleges.Any(x => x.CUSTOMIEZ_COLLEGE_ID == edu.CUSTOMIEZ_COLLEGE_ID) == false)
                return false;
            var collage = _colleges.Where(x => x.CUSTOMIEZ_COLLEGE_ID == edu.CUSTOMIEZ_COLLEGE_ID).FirstOrDefault();
            var department = collage
              .Departments.Where(x => x.CUSTOMIEZ_DEPARTMENT_ID == edu.CUSTOMIEZ_DEPARTMENT_ID)
              .FirstOrDefault();
            if (department == null) 
                return false;
            department.AddSystem(edu);
            return true;
        }

        public void AddUnit(Unit unit)
        {
            if (_unitList.Any(x => x.CUSTOMIEZ_UNIT_ID == unit.CUSTOMIEZ_UNIT_ID) == false)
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
            var college = _colleges.Where(x => x.CUSTOMIEZ_COLLEGE_ID == teacher.CollegeId).FirstOrDefault();
            if (college == null)
                return ErrorRow<Teacher>.CreateError(teacher);
            return college.AddTeacher(teacher);
        }

        public ErrorRow<Teacher> AddDepartmentEmployee(Teacher teacher)
        {
            var college = _colleges.Where(x => x.CUSTOMIEZ_COLLEGE_ID == teacher.CollegeId)
                .FirstOrDefault();
            if (college == null)
                return ErrorRow<Teacher>.CreateError(teacher);
             return college.AddDepartmentTeacher(teacher);
        }

        public ErrorRow<Teacher> AddTeacher(Objective objective, Teacher teacher)
        {
            switch (objective)
            {
                case Objective.Unit:
                    return AddAdminEmployee(teacher);
                case Objective.College:
                    return AddCollegeEmployee(teacher);
                case Objective.Department:
                    return AddDepartmentEmployee(teacher);
                default:
                    return ErrorRow<Teacher>.CreateError(teacher);
            }
        }

        
    }
}
