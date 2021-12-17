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
using ImportExcel.UlistInputModel.Domain.Entities;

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

        public bool IsExistAdminEmployee(string externalId, string teacherId)
            => IsExistUniversity(externalId) &&
                 UniversityList[externalId].EmployeeList.Any(x => x.Information.TeacherId == teacherId);

        public Univerty GetUniversity(string externalId)
            => UniversityList[externalId];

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

            var newArea = Location.Create(
                area.AreaId,
                area.AreaName,
                area.AreaType,
                Address.FromString(area.CountyId,area.PostCode,area.ThirdDistrict,area.Address),
                Telecom.FromString(area.AreaPhoneNumber,area.PhoneNumber,area.PhoneExtension),
                Telecom.FromString(area.AreaFaxNumber,area.FaxNumber,area.FaxExtension),
                area.LetterDeliveredTo
                );
            UniversityList[area.ExternalId].AddLocation(newArea);
        }

        public bool AddCollege(AddCollegeCommand college)
        {
            var newCollege = new College()
            {
                CUSTOMIEZ_UNIVERSITY_ID = college.ExternalId
                ,CUSTOMIEZ_COLLEGE_ID = college.CollegeId
                ,Name = college.CollegeName
            };
            UniversityList[college.ExternalId].AddCollege(newCollege);
            return true;
        }

        public void AddUnit(AddUnitCommand unit)
        {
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
            UniversityList[unit.ExternalId].AddUnit(newUnit);
        }

        public bool AddDepartment(AddDepartmentCommand department)
        {
            var un =UniversityList[department.ExternalId];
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
            un.AddDepartment(newDep);
            return true;
        }

        public bool AddEduSystem(AddEduSystemCommand edusystem)
        {
            var un = UniversityList[edusystem.ExternalId];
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
            un.AddEduSustem(system);
            return true;
        }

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
            return UniversityList[adminManager.ExternalId].AddTeacher(Objective.Unit,teacher);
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
            return UniversityList[adminTeacher.ExternalId].AddTeacher(Objective.Unit, teacher);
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

            return UniversityList[collegeManager.ExternalId].AddTeacher(Objective.College, teacher);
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

            return UniversityList[collegeTeacher.ExternalId].AddTeacher(Objective.College, teacher);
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

            return UniversityList[departmentManager.ExternalId].AddTeacher(Objective.Department, teacher);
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

            return UniversityList[departmentTeacher.ExternalId].AddTeacher(Objective.Department, teacher);
        }
    }
}
