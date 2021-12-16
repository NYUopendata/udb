using ImportExcel.Ulist.Contracts;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ulist.FunctionalTests.Builder
{
    public static class FakeUlistFile
    {
        internal static  AddUniversityDto GetUniversityRow() 
            => new AddUniversityDto()
            {
                Year = "109"
                ,ExternalId="0001"
                ,StatId="0001"
                ,ChtName="國立政治大學"
                ,EngName= "National Chengchi University"
                ,BuildType="公立"
                ,UniversityType="一般大學"
                ,Url= "http://www.nccu.edu.tw"
                ,History="簡史"
            };

        internal static AddDetailDto GetUniversityDetailRow()
            => new AddDetailDto()
            {
                ExternalId="0001"
                ,StatId="0001"
                ,MileStone="創校"
                ,Date="1900/05"
                ,Comment="補充說明"
            };

        internal static AddAreaDto GetAreaRow()
            => new AddAreaDto()
            {
                ExternalId="0001"
                ,UniversityName= "國立政治大學"
                ,AreaId="1"
                ,AreaType="校本部"
                ,AreaName="校本部"
                ,CountyId="臺北市"
                ,ThirdDistrict="文山區"
                ,PostCode="11605"
                ,Address= "臺北市文山區指南路2段64號"
                ,AreaPhoneNumber="02"
                ,PhoneNumber= "2939-3091"
                ,PhoneExtension= "無分機號碼"
                ,AreaFaxNumber= "02"
                ,AreaFax= "2937-9611"
                ,FaxExtension= "無分機號碼"
                ,LetterDeliveredTo="Y"
            };

        internal static AddCollegeDto GetCollegeRow()
            => new AddCollegeDto()
            {
                ExternalId = "0001"
                ,StatId = "0001"
                ,UniversityName = "國立政治大學"
                ,CollegeId = "9"
                ,CollegeName = "教育學院"
            };

        internal static AddUnitDto GetUnitRow()
            => new AddUnitDto()
            {
                ExternalId="0001",
                UniversityName= "國立政治大學",
                UnitId="76",
                Name= "教務處",
                UnitType= "Admin",
                AreaPhone= "02",
                Phone= "2939-3091",
                PhoneExtension= "62162",
                AreaFax= "02",
                Fax= "2939-4044",
                FaxExtension= "無分機號碼",
                Email= "mainshow@nccu.edu.tw",
                Url= "https://aca.nccu.edu.tw/zh/",
                IsInDependentEngage="N",
                IsIndependentResearch="Y"
            };

        internal static AddDepartmentDto GetDepartmentRow()
            => new AddDepartmentDto()
            {
                Year="110",
                ExternalId="0001",
                StatId="0001",
                UniversityName= "國立政治大學",
                CollegeId="9",
                CollegeName= "教育學院",
                ExternalDepartmentId="71",
                ISCEDId= "01111001",
                DepartmentName= "教育學系",
                Email= "nccuedu@nccu.edu.tw",
                AreaPhoneNumber= "02",
                PhoneNumber= "2939-3091",
                PhoneExtension= "62331",
                AreFax="02",
                Fax= "2938-7717",
                FaxExtension= "無分機號碼",
                Url= "https://edu.nccu.edu.tw/"
            };

        internal static AddEduSystemDto GetEduSystemRow()
            => new AddEduSystemDto()
            {
                Year="110",
                ExternalId="0001",
                UniversityName= "國立政治大學",
                CollegeId="9",
                CollegeName= "教育學院",
                ExternalDepartmentId="71",
                ISCEDId= "01111001",
                DepartmentName= "教育學系",
                ClassName="",
                EduSystemId="RB1",
                EduSystemName="學士班",
                RequiredCredit="128",
                RequiredYear="4",
                MaxRequiredYear="8",
                Status="Y",
                Comment="說明"
            };
    }
}
