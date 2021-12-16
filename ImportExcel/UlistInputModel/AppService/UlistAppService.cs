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

        public void AddUniversity(string[] headers,string[] values)
            =>UniversityInfoCommandList.CreateDataFormFile(headers, values);

        public void AddUniversity(AddUniversityDto university)
        {
            var un = new Univerty();
            un.Year = university.Year;
            un.CUSTOMIEZ_UNIVERSITY_ID = university.ExternalId;
            un.Univerty_ID = university.StatId;
            un.Univerty_Name = university.ChtName;
            un.Eng_Univerty_Name = university.EngName;
            un.BuildType = OpenDataInputModel.Shared.BuildType.FromString(university.BuildType);
            un.Uuniverty_Type = university.UniversityType;

            if (university.Url.Contains("http://") || university.Url.Contains("https://"))
                un.WebAddress = university.Url;
            else
                un.WebAddress = string.Format(@"http://{0}", university.Url);
            un.Comment = university.History;
            if (university.ExternalId != string.Empty)
            {
                if (!UniversityList.Any(x => x.Key.Equals(university.ExternalId)))
                    UniversityList.Add(university.ExternalId, un);
            }
        }

        public void AddDetail(AddDetailDto detail)
        {
            if(UniversityList.ContainsKey(detail.ExternalId))
            {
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
        }

        public void AddArea(AddAreaDto area)
        {
            if (UniversityList.Any(u => u.Value.CUSTOMIEZ_UNIVERSITY_ID.Equals(area.ExternalId)))
            {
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
                UniversityList[area.ExternalId].AddUnivertyArea(area.AreaId, newArea);
            }
                
        }

        public bool InLists(string externalId)
            => UniversityList.ContainsKey(externalId);

        public bool AddCollege(AddCollegeDto college)
        {
            if(UniversityList.ContainsKey(college.ExternalId))
            {
                if (!UniversityList[college.ExternalId].CollegeList.ContainsKey(college.CollegeId))
                {
                    var newCollege = new College()
                    {
                        CUSTOMIEZ_UNIVERSITY_ID = college.ExternalId
                        ,CUSTOMIEZ_COLLEGE_ID = college.CollegeId
                        ,Name = college.CollegeName
                    };
                    UniversityList[college.ExternalId].AddCollege(college.CollegeId, newCollege);
                    return true;
                }
            }
            return false;
        }

        public void AddUnit(AddUnitDto unit)
        {
            if(InLists(unit.ExternalId))
            {
                if (!UniversityList[unit.ExternalId].UnitList.Any(x => x.Key.Equals(unit.UnitId)))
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
                    UniversityList[unit.ExternalId].UnitList.Add(unit.UnitId, newUnit);
                }
            }
        }

        public bool AddDepartment(AddDepartmentDto department)
        {
            
            if (UniversityList.ContainsKey(department.ExternalId))
            {
                var un =UniversityList[department.ExternalId];
                if(un.CollegeList.ContainsKey(department.CollegeId))
                {
                    var dep = un.CollegeList[department.CollegeId].DepartmentList;
                    if (!dep.ContainsKey(department.ExternalDepartmentId))
                    {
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
                    else
                        return false;
                }
            }
            return false;
        }

        public bool AddEduSystem(AddEduSystemDto edusystem)
        {
            if (UniversityList.ContainsKey(edusystem.ExternalId))
            {
                var un = UniversityList[edusystem.ExternalId];
                if (un.CollegeList.ContainsKey(edusystem.CollegeId))
                {
                    var deps = un.CollegeList[edusystem.CollegeId].DepartmentList;
                    if (deps.ContainsKey(edusystem.ExternalDepartmentId))
                    {
                        var systems = deps[edusystem.ExternalDepartmentId].SystemList;
                        if(!systems.Any(x=>x.System_id.Equals(edusystem.EduSystemId)&&x.Class_Name.Equals(edusystem.ClassName)))
                        {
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
                    }
                }
            }
            return false;
        }
    }
}
