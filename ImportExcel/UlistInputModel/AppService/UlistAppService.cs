using ImportExcel.Kernal.FileMapping;
using ImportExcel.Ulist.Contracts;
using ImportExcel.UlistInputModel.Commands;
using ImportExcel.UlistInputModel.Mapping;
using ImportExcel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ImportExcel.UlistInputModel.Domain;
using System.Collections.Immutable;
using ImportExcel.OpenDataInputModel.Shared;

namespace ImportExcel.UlistInputModel.AppService
{
    
    public class UlistAppService: IUlistAppService
    {
        public ImmutableList<string> SHEET_NAMES => new[] { "表1、學校基本資料(1)", "表2、學校基本資料(2)", "表3、學校校區資料", "表4、學院 學群資料", "表5、學系所資料", "表6、一系多所資料", "表7、學制資料", "表8、校長、一級行政主管、一級學術主管及各類中心主管明細資料表", "表9、學院(學群)主管明細資料表"
                , "表10、學系所主管明細資料表", "表11、一級行政單位及一級學術單位及各類中心聘任教師", "表12、學院 學群聘任教師", "表13、學系所聘教師", "表14、一級行政單位、一級學術單位及各類中心基本資料表" }.ToImmutableList();
        public  IFileMapping<UniversityInfoCommand> UniversityInfoCommandList { get; private set; }

        public Dictionary<string, Univerty> UniversityList { get; set; }
        //public IReadOnlyDictionary<string, Univerty> UniversityList => _universityList;

        //private Dictionary<string, Univerty> _universityList;

        public UlistAppService()
        {
            UniversityList = new Dictionary<string, Univerty>();
            UniversityInfoCommandList = new UniversityInfoMapping();
        }

        public bool IsExistUniversity(string externalId)
            => UniversityList.ContainsKey(externalId);

        public bool IsExistUnit(string externalId, string unitId)
            => IsExistUniversity(externalId) && UniversityList[externalId].UnitList.ContainsKey(unitId);

        public bool IsExistCollege(string externalId, string collegeId)
            => IsExistUniversity(externalId) &&
            UniversityList[externalId].CollegeList.ContainsKey(collegeId);

        public bool IsExistDepartment(string externalId, string collegeId, string departmentId)
            => IsExistCollege(externalId, collegeId) &&
            UniversityList[externalId]
                .CollegeList[collegeId]
                .DepartmentList.ContainsKey(departmentId);

        public bool IsExistEduSystem(string externalId, string collegeId, string departmentId, string systemId, string className)
            => IsExistDepartment(externalId, collegeId, departmentId) &&
            UniversityList[externalId]
            .CollegeList[collegeId]
            .DepartmentList[departmentId]
            .SystemList
            .Any(x => x.System_id == systemId && x.Class_Name == className);

        public bool IsExistAdminEmployee(string externalId, string teacherId)
            => IsExistUniversity(externalId) &&
                 UniversityList[externalId].TeacherList.Any(x => x.Information.TeacherId == teacherId);

        public bool IsExistCollegeEmployee(string externalId, string collegeId, string teacherId)
            => IsExistCollege(externalId, collegeId) &&
            UniversityList[externalId].CollegeList[collegeId].TeacherList.Any(x => x.Information.TeacherId == teacherId);

        public bool IsExistDepartmentEmployee(string externalId, string collegeId,string departmentId, string teacherId)
            => IsExistDepartment(externalId, collegeId,departmentId) &&
            UniversityList[externalId].CollegeList[collegeId].DepartmentList[departmentId].TeacherList.Any(x => x.Information.TeacherId == teacherId);

        public Univerty GetUniversity(string externalId)
            => UniversityList[externalId];

        public College GetCollege(string externalId, string colllegeId) 
            => GetUniversity(externalId)?.CollegeList[colllegeId];

        public Department GetDepartment(string externalId, string collegeId, string departmentId)
            => GetCollege(externalId, collegeId)?.DepartmentList[departmentId];

        public void AddUniversity(AddUniversityCommand university)
        {
            if (IsExistUniversity(university.ExternalId))
                return;
            var un = new Univerty
            {
                Year = university.Year,
                CUSTOMIEZ_UNIVERSITY_ID = university.ExternalId,
                Univerty_ID = university.StatId,
                Univerty_Name = university.ChtName,
                Eng_Univerty_Name = university.EngName,
                BuildType = OpenDataInputModel.Shared.BuildType.FromString(university.BuildType),
                Uuniverty_Type = university.UniversityType
            };

            if (university.Url.Contains("http://") || university.Url.Contains("https://"))
                un.WebAddress = university.Url;
            else
                un.WebAddress = string.Format(@"http://{0}", university.Url);
            un.Comment = university.History;
            UniversityList.Add(university.ExternalId, un);
        }

        public void AddDetail(AddDetailCommand detail)
        {
            if (!IsExistUniversity(detail.ExternalId))
                return;
            var det = new Detail()
            {
                UNIVERSITY_ID = detail.StatId
                ,MODFIY_TYPE=MileStone.FromString(detail.MileStone)
                ,COMMENT = detail.Comment
            };
            if (!string.IsNullOrEmpty(detail.Date))
            {
                DateTime HistoryDate;
                if (DateTime.TryParse(detail.Date, out HistoryDate))
                    det.DATE = HistoryDate.ToString("yyyy/MM");
                else
                    det.DATE = detail.Date;
            }
            UniversityList[detail.ExternalId]
                .Details
                .Add(det);
        }

        public void AddArea(AddAreaCommand area)
        {
            if (!IsExistUniversity(area.ExternalId))
                return;
            var newArea = new Univerty_Area()
            {
                ExternalId = area.ExternalId
                , ID = string.IsNullOrEmpty(area.AreaId)? Guid.NewGuid().ToString() : area.AreaId
                , Name = area.AreaName
                , Type = AreaType.FromString(area.AreaType)
                , THIRD_DISTRICT = area.ThirdDistrict
                , Area_id = area.PostCode
                ,County=area.CountyId
                ,Address=area.Address
                ,Phone=Telecom.FromString(area.AreaPhoneNumber,area.PhoneNumber,area.PhoneExtension)
                ,Area_Fax=area.AreaFaxNumber
                ,Fax=area.AreaFax
                ,Col_of_Leeter=area.LetterDeliveredTo
            };
            UniversityList[area.ExternalId].AddLocation(area.AreaId, newArea);
        }

        public bool AddCollege(AddCollegeCommand college)
        {
            if (IsExistCollege(college.ExternalId, college.CollegeId))
                return false;
            var newCollege = new College()
            {
                CUSTOMIEZ_UNIVERSITY_ID = college.ExternalId
                ,CUSTOMIEZ_COLLEGE_ID = college.CollegeId
                ,Name = college.CollegeName
            };
            UniversityList[college.ExternalId].AddCollege(college.CollegeId, newCollege);
            return true;
        }

        public void AddUnit(AddUnitCommand unit)
        {
            if (IsExistUnit(unit.ExternalId, unit.UnitId))
                return;
            var newUnit = new Unit()
            {
                CUSTOMIEZ_UNIVERSITY_ID = unit.ExternalId,
                CUSTOMIEZ_UNIT_ID = unit.UnitId,
                Name=unit.Name,
                TYPE=UnitType.FromString( unit.UnitType),
                WEB_ADDRESS=unit.Url,
                AREA_PHONE=unit.AreaPhone,
                PHONE=unit.Phone,
                EXTENSION=unit.PhoneExtension,
                AREA_FAX=unit.AreaFax,
                FAX=unit.Fax,
                E_MAIL=unit.Email,
                INDEPENDENT_ENGAGE=YesOrNo.FromString( unit.IsInDependentEngage),
                INDEPENDENT_RESEARCH=YesOrNo.FromString( unit.IsIndependentResearch)
            };
            UniversityList[unit.ExternalId].UnitList.Add(unit.UnitId, newUnit);
        }

        public bool AddDepartment(AddDepartmentCommand department)
        {
            if (IsExistDepartment(department.ExternalId, department.CollegeId, department.ExternalDepartmentId))
                return false;
            var un =UniversityList[department.ExternalId];
            var dep = un.CollegeList[department.CollegeId].DepartmentList;
            var newDep = new Department()
                        {
                            CUSTOMIEZ_UNIVERSITY_ID = department.ExternalId,
                            CUSTOMIEZ_COLLEGE_ID = department.CollegeId,
                            CUSTOMIEZ_DEPARTMENT_ID = department.ExternalDepartmentId,
                            Department_id = department.ISCEDId,
                            Department_Name = department.DepartmentName,
                            Email = department.Email,
                            Area_Phone = department.AreaPhoneNumber,
                            Phone = department.PhoneNumber,
                            EXTENSION = department.PhoneExtension,
                            Area_Fax = department.AreFax,
                            Fax = department.Fax,
                            Web_Address = department.Url
                        };
            dep.Add(department.ExternalDepartmentId, newDep);
            return true;
        }

        public bool AddEduSystem(AddEduSystemCommand edusystem)
        {
            if (IsExistEduSystem(edusystem.ExternalId, edusystem.CollegeId, edusystem.ExternalDepartmentId, edusystem.EduSystemId,edusystem.ClassName))
                return false;
            var un = UniversityList[edusystem.ExternalId];
            var deps = un.CollegeList[edusystem.CollegeId].DepartmentList;
            var systems = deps[edusystem.ExternalDepartmentId].SystemList;
            var system = new Educationalsystem()
                            {
                                CUSTOMIEZ_UNIVERSITY_ID=edusystem.ExternalId,
                                UniversityName=edusystem.UniversityName,
                                CUSTOMIEZ_COLLEGE_ID=edusystem.CollegeId,
                                CollegeName=edusystem.CollegeName,
                                CUSTOMIEZ_DEPARTMENT_ID=edusystem.ExternalDepartmentId,
                                DepartmentName=edusystem.DepartmentName,
                                System_id=edusystem.EduSystemId,
                                System_Name=edusystem.EduSystemName,
                                Class_Name=edusystem.ClassName,
                                Required_Credit=decimal.Parse(edusystem.RequiredCredit),
                                Required_Year=decimal.Parse(edusystem.RequiredYear),
                                Max_Required_Year=decimal.Parse(edusystem.MaxRequiredYear),
                                Stop=edusystem.Status,
                                Comment=edusystem.Comment
                            };
            systems.Add(system);
            return true;
        }
        public void AddTeacher(string externalId, Teacher teacher)
    => GetUniversity(externalId).TeacherList.Add(teacher);

        public void AddTeacher(string externalId, string collegeId, Teacher teacher)
            => GetCollege(externalId, collegeId)
            .TeacherList
            .Add(teacher);

        public void AddTeacher(string externalId, string collegeId, string departmentId, Teacher teacher) => GetDepartment(externalId, collegeId, departmentId)
            .TeacherList
            .Add(teacher);

        public ErrorRow<Teacher> AddManager(AddAdminManagerCommand adminManager)
        {
            var teacher = Teacher.CreateManager(adminManager.TeacherId,
                adminManager.Name,
                adminManager.Gender,
                adminManager.JobTitle,
                adminManager.ContractRank,
                Contact.FromString(adminManager.AreaPhone,
                adminManager.Phone,
                adminManager.PhoneExtension,
                adminManager.AreaFax,
                adminManager.Fax,
                adminManager.FaxExtension,
                adminManager.Email),
                Agent.FromString(adminManager.IsAgency, adminManager.Agent)
                );
            teacher.Type = "Manager";
            teacher.ExternalId = adminManager.ExternalId;
            teacher.UnitId = adminManager.UnitId;
            teacher.UnitName = adminManager.UnitName;
            if (IsExistAdminEmployee(adminManager.ExternalId, adminManager.TeacherId))
                return ErrorRow<Teacher>.CreateError(teacher);
            AddTeacher(adminManager.ExternalId,teacher);
            return ErrorRow<Teacher>.Done(teacher);
        }

        public ErrorRow<Teacher> AddTeacher(AddAdminTeacherCommand adminTeacher)
        {
            var teacher =Teacher.CreateTeacher(adminTeacher.TeacherId,
                adminTeacher.Name,
                adminTeacher.Gender,
                "",
                adminTeacher.ContractRank,
                adminTeacher.EmploymentType,
                adminTeacher.Secondment,
                adminTeacher.Status,
                HighestEducation.FromString(
                    adminTeacher.HighestEducationOrganization,
                    adminTeacher.HighestEducationDepartment,
                    adminTeacher.HighestEducationLevel),
                adminTeacher.Expertise
                );

            teacher.Type = "Teacher";
            teacher.ExternalId = adminTeacher.ExternalId;
            teacher.UnitId = adminTeacher.UnitId;
            teacher.UnitName = adminTeacher.UnitName;

            if (IsExistAdminEmployee(adminTeacher.ExternalId, adminTeacher.TeacherId))
                return ErrorRow<Teacher>.CreateError(teacher);

            AddTeacher(adminTeacher.ExternalId, teacher);
            return ErrorRow<Teacher>.Done(teacher);
        }

        public ErrorRow<Teacher> AddManager(AddCollegeManagerCommand collegeManager)
        {
            var teacher = Teacher.CreateManager(collegeManager.TeacherId,
                collegeManager.Name,
                collegeManager.Gender,
                collegeManager.JobTitle,
                collegeManager.ContractRank,
                Contact.FromString(collegeManager.AreaPhone,
                collegeManager.Phone,
                collegeManager.PhoneExtension,
                collegeManager.AreaFax,
                collegeManager.Fax,
                collegeManager.FaxExtension,
                collegeManager.Email),
                Agent.FromString(collegeManager.IsAgency, collegeManager.Agent)
                );
            teacher.Type = "Manager";
            teacher.ExternalId = collegeManager.ExternalId;
            teacher.CollegeId = collegeManager.CollegeId;
            teacher.CollegeName = collegeManager.CollegeName;

            teacher.UpdateAgent(collegeManager.IsAgency, collegeManager.Agent);
            if (IsExistCollegeEmployee(collegeManager.ExternalId, collegeManager.CollegeId, collegeManager.TeacherId))
                return ErrorRow<Teacher>.CreateError(teacher);

            AddTeacher(collegeManager.ExternalId, collegeManager.CollegeId,teacher);
            return ErrorRow<Teacher>.Done(teacher);
        }

        public ErrorRow<Teacher> AddTeacher(AddCollegeTeacherCommand collegeTeacher)
        {
            var teacher = Teacher.CreateTeacher(collegeTeacher.TeacherId,
                collegeTeacher.Name,
                collegeTeacher.Gender,
                "",
                collegeTeacher.ContractRank,
                collegeTeacher.EmploymentType,
                collegeTeacher.Secondment,
                collegeTeacher.Status,
                HighestEducation.FromString(
                    collegeTeacher.HighestEducationOrganization,
                    collegeTeacher.HighestEducationDepartment,
                    collegeTeacher.HighestEducationLevel),
                collegeTeacher.Expertise
                );
            teacher.Type = "Teacher";
            teacher.ExternalId = collegeTeacher.ExternalId;
            teacher.CollegeId = collegeTeacher.CollegeId;
            teacher.CollegeName = collegeTeacher.CollegeName;

            if (IsExistCollegeEmployee(collegeTeacher.ExternalId, collegeTeacher.CollegeId, collegeTeacher.TeacherId))
                return ErrorRow<Teacher>.CreateError(teacher);

            AddTeacher(collegeTeacher.ExternalId, collegeTeacher.CollegeId, teacher);
            return ErrorRow<Teacher>.Done(teacher); ;
        }

        public ErrorRow<Teacher> AddManager(AddDepartmentManagerCommand departmentManager)
        {
            var teacher = Teacher.CreateManager(departmentManager.TeacherId,
               departmentManager.Name,
               departmentManager.Gender,
               departmentManager.JobTitle,
               departmentManager.ContractRank,
               Contact.FromString(departmentManager.AreaPhone,
               departmentManager.Phone,
               departmentManager.PhoneExtension,
               departmentManager.AreaFax,
               departmentManager.Fax,
               departmentManager.FaxExtension,
               departmentManager.Email),
               Agent.FromString(departmentManager.IsAgency, departmentManager.Agent)
               );
            teacher.Type = "Manager";
            teacher.ExternalId = departmentManager.ExternalId;
            teacher.CollegeId = departmentManager.CollegeId;
            teacher.CollegeName = departmentManager.CollegeName;
            teacher.ExternalDepartmentId = departmentManager.ExternalDepartmentId;
            teacher.DepartmentName = departmentManager.DepartmentName;

            if (IsExistDepartmentEmployee(departmentManager.ExternalId, departmentManager.CollegeId, departmentManager.ExternalDepartmentId, departmentManager.TeacherId))
                return ErrorRow<Teacher>.CreateError(teacher);
            AddTeacher(departmentManager.ExternalId, departmentManager.CollegeId, departmentManager.ExternalDepartmentId, teacher);
            return ErrorRow<Teacher>.Done(teacher);
        }

        public ErrorRow<Teacher> AddTeacher(AddDepartmentTeacherCommand departmentTeacher)
        {
            var teacher = Teacher.CreateTeacher(departmentTeacher.TeacherId,
                departmentTeacher.Name,
                departmentTeacher.Gender,
                "",
                departmentTeacher.ContractRank,
                departmentTeacher.EmploymentType,
                departmentTeacher.Secondment,
                departmentTeacher.Status,
                HighestEducation.FromString(
                    departmentTeacher.HighestEducationOrganization,
                    departmentTeacher.HighestEducationDepartment,
                    departmentTeacher.HighestEducationLevel),
                departmentTeacher.Expertise
                );
            teacher.Type = "Teacher";
            teacher.ExternalId = departmentTeacher.ExternalId;
            teacher.CollegeId = departmentTeacher.CollegeId;
            teacher.CollegeName = departmentTeacher.CollegeName;
            teacher.ExternalDepartmentId = departmentTeacher.ExternalDepartmentId;
            teacher.DepartmentName = departmentTeacher.DepartmentName;
            if (IsExistDepartmentEmployee(departmentTeacher.ExternalId, departmentTeacher.CollegeId, departmentTeacher.ExternalDepartmentId, departmentTeacher.TeacherId))
                return ErrorRow<Teacher>.CreateError(teacher);
            
            AddTeacher(departmentTeacher.ExternalId, departmentTeacher.CollegeId, departmentTeacher.ExternalDepartmentId, teacher);
            return ErrorRow<Teacher>.Done(teacher);
        }
    }
}
