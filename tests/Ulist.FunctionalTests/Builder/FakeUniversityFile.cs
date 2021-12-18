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
        internal static  AddUniversityCommand GetUniversityRow() 
            => new AddUniversityCommand()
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

        internal static AddHistoryCommand GetUniversityDetailRow()
            => new AddHistoryCommand()
            {
                ExternalId="0001"
                ,StatId="0001"
                ,MileStone="創校"
                ,Date="1900/05"
                ,Comment="補充說明"
            };

        internal static AddAreaCommand GetAreaRow()
            => new AddAreaCommand()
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
                ,FaxNumber= "2937-9611"
                ,FaxExtension= "無分機號碼"
                ,LetterDeliveredTo="Y"
            };

        internal static AddCollegeCommand GetCollegeRow()
            => new AddCollegeCommand()
            {
                ExternalId = "0001"
                ,StatId = "0001"
                ,UniversityName = "國立政治大學"
                ,CollegeId = "9"
                ,CollegeName = "教育學院"
            };

        internal static AddUnitCommand GetUnitRow()
            => new AddUnitCommand()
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

        internal static AddDepartmentCommand GetDepartmentRow()
            => new AddDepartmentCommand()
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

        internal static AddEduSystemCommand GetEduSystemRow()
            => new AddEduSystemCommand()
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

        internal static AddAdminManagerCommand GetAdminManagerRow()
            => new AddAdminManagerCommand()
            {
                Year="110",
                ExternalId="0001",
                UniversityName= "國立政治大學",
                TeacherId= "2575",
                Name= "呂潔如",
                Gender= "女",
                UnitId= "92",
                UnitName= "體育室",
                JobTitle= "主任",
                ContractRank= "副教授",
                AreaPhone="02",
                Phone= "2939-3091",
                PhoneExtension= "67087",
                AreaFax="02",
                Fax= "2938-7207",
                FaxExtension= "無分機號碼",
                Email= "jeylu@nccu.edu.tw",
                IsAgency="N",
                Agent=""
            };

        internal static AddAdminTeacherCommand GetAdminTeacherRow()
            => new AddAdminTeacherCommand()
            {
                Year="110",
                ExternalId="0001",
                UniversityName="國立政治大學",
                UnitId="010",
                UnitName="華語文教學中心",
                TeacherId= "df451f35-8eab-4a1b-90b7-48e2125bdefd",
                Name="吳宜敏",
                Gender="女",
                ContractRank= "86年03月21日前之助教",
                EmploymentType= "專任",
                Secondment="無",
                Status= "任教中",
                HighestEducationOrganization= "國立政治大學",
                HighestEducationDepartment="(中)國文學系",
                HighestEducationLevel="學士",
                Expertise= "課程、總務、出納、簽證、教師薪資及勞健保等"
            };
    }
}
