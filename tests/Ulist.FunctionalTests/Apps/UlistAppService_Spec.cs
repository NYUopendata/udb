using ImportExcel.Ulist.Contracts;
using ImportExcel.UlistInputModel.AppService;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Ulist.FunctionalTests.Builder;
using Xunit;

namespace Ulist.FunctionalTests.Apps
{
    public class UlistAppService_Spec
    {
        private IUlistAppService _app = new UlistAppService();
        public UlistAppService_Spec()
        {

        }

        [Fact]
        public void test_initial_when_new_UlistAppService()
        {
            Assert.NotNull(_app.UniversityList);
        }

        [Fact]
        public void  test_AddUniversity_when_get_data_from_file_should_be_added()
        {
            
            var data = FakeUlistFile.GetUniversityRow();

            _app.AddUniversity(data);

            Assert.True(_app.UniversityList.Count == 1);
            Assert.Collection(_app.UniversityList, x => x.Key.Equals(data.ExternalId));
        }

        [Fact]
        public void test_AddUniversity_when_get_data_from_file_should_be_equal()
        {
            var data = FakeUlistFile.GetUniversityRow();

            _app.AddUniversity(data);
            var un = _app.UniversityList.FirstOrDefault().Value;

            Assert.Equal(data.Year, un.Year);
            Assert.Equal(data.ExternalId, un.CUSTOMIEZ_UNIVERSITY_ID);
            Assert.Equal(data.StatId, un.Univerty_ID);
            Assert.Equal(data.ChtName, un.Univerty_Name);
            Assert.Equal(data.EngName, un.Eng_Univerty_Name);
            Assert.Equal(data.BuildType, un.BuildType.Value);
            Assert.Equal(data.UniversityType, un.Uuniverty_Type);
            Assert.Equal(data.Url, un.WebAddress);
            Assert.Equal(data.History, un.Comment);
        }

        [Fact]
        public void test_AddDetail_when_get_data_from_file_should_be_added()
        {
            _app.AddUniversity(FakeUlistFile.GetUniversityRow());
            var detail = FakeUlistFile.GetUniversityDetailRow();
            var un = _app.UniversityList.Where(x => x.Key == detail.ExternalId).FirstOrDefault().Value;

            _app.AddDetail(detail);

            Assert.True(un.Details.Count > 0);
        }

        [Fact]
        public void test_AddDetail_when_get_data_from_file_should_be_equal()
        {
            _app.AddUniversity(FakeUlistFile.GetUniversityRow());
            var fakeDetail = FakeUlistFile.GetUniversityDetailRow();
            var actualDetails = _app.UniversityList
                .Where(x => x.Key == fakeDetail.ExternalId)
                .FirstOrDefault()
                .Value
                .Details;

            _app.AddDetail(fakeDetail);
            var det = actualDetails.FirstOrDefault();

            Assert.Equal(fakeDetail.StatId, det.UNIVERSITY_ID);
            Assert.Equal(fakeDetail.MileStone, det.MODFIY_TYPE.Value);
            Assert.Equal(fakeDetail.Date, det.DATE);
            Assert.Equal(fakeDetail.Comment, det.COMMENT);
        }

        [Fact]
        public void test_AddArea_when_get_data_from_file_should_be_added()
        {
            _app.AddUniversity(FakeUlistFile.GetUniversityRow());
            var fakeArea = FakeUlistFile.GetAreaRow();
            var areas = _app.UniversityList
                .Where(x => x.Key == fakeArea.ExternalId)
                .FirstOrDefault()
                .Value
                .Locations;

            _app.AddArea(fakeArea);

            Assert.True(areas.Count() > 0);

        }

        [Fact]
        public void test_AddArea_when_get_data_from_file_should_be_equal()
        {
            _app.AddUniversity(FakeUlistFile.GetUniversityRow());
            var fakeArea = FakeUlistFile.GetAreaRow();
            var areas = _app.UniversityList
               .Where(x => x.Key == fakeArea.ExternalId)
               .FirstOrDefault()
               .Value
               .Locations;

            _app.AddArea(fakeArea);
            var area = areas.FirstOrDefault();

            Assert.Equal(fakeArea.ExternalId, area.ExternalId);
            Assert.Equal(fakeArea.AreaId, area.ID);
            Assert.Equal(fakeArea.AreaName, area.Name);
            Assert.Equal(fakeArea.AreaType, area.Type.Value);
            Assert.Equal(fakeArea.ThirdDistrict, area.THIRD_DISTRICT);
            Assert.Equal(fakeArea.PostCode, area.Area_id);
            Assert.Equal(fakeArea.CountyId, area.County);
            Assert.Equal(fakeArea.Address, area.Address);
            Assert.Equal(fakeArea.AreaPhoneNumber, area.Phone.AreaNumber);
            Assert.Equal(fakeArea.PhoneNumber, area.Phone.Number);
            Assert.Equal(fakeArea.PhoneExtension, area.Phone.Extension);
            Assert.Equal(fakeArea.AreaFaxNumber, area.Area_Fax);
            Assert.Equal(fakeArea.AreaFax, area.Fax);
            Assert.Equal(fakeArea.LetterDeliveredTo, area.Col_of_Leeter);
        }

        [Fact]
        public void test_AddCollege_when_get_data_from_file_should_be_added()
        {
            _app.AddUniversity(FakeUlistFile.GetUniversityRow());
            var fakeCollege = FakeUlistFile.GetCollegeRow();
            var colleges = _app.UniversityList
               .Where(x => x.Key == fakeCollege.ExternalId)
               .FirstOrDefault()
               .Value
               .CollegeList;

            _app.AddCollege(fakeCollege);

            Assert.True(colleges.Count > 0);
        }

        [Fact]
        public void test_AddCollege_when_get_data_from_file_should_be_equal()
        {
            _app.AddUniversity(FakeUlistFile.GetUniversityRow());
            var fakeCollege = FakeUlistFile.GetCollegeRow();
            var colleges = _app.UniversityList
               .Where(x => x.Key == fakeCollege.ExternalId)
               .FirstOrDefault()
               .Value
               .CollegeList;

            _app.AddCollege(fakeCollege);
            var college = colleges.FirstOrDefault().Value;

            Assert.Equal(fakeCollege.ExternalId, college.CUSTOMIEZ_UNIVERSITY_ID);
            Assert.Equal(fakeCollege.CollegeId, college.CUSTOMIEZ_COLLEGE_ID);
            Assert.Equal(fakeCollege.CollegeName, college.Name);
        }

        [Fact]
        public void tset_AddUnit_when_get_data_from_file_should_be_added()
        {
            _app.AddUniversity(FakeUlistFile.GetUniversityRow());
            var fakeUnit = FakeUlistFile.GetUnitRow();
            var units = _app.UniversityList
               .Where(x => x.Key == fakeUnit.ExternalId)
               .FirstOrDefault()
               .Value
               .UnitList;

            _app.AddUnit(fakeUnit);

            Assert.True(units.Count > 0);
        }

        [Fact]
        public void test_AddUnit_when_get_data_from_file_should_be_equal()
        {
            _app.AddUniversity(FakeUlistFile.GetUniversityRow());
            var fakeUnit = FakeUlistFile.GetUnitRow();
            var units = _app.UniversityList
               .Where(x => x.Key == fakeUnit.ExternalId)
               .FirstOrDefault()
               .Value
               .UnitList;

            _app.AddUnit(fakeUnit);
            var unit = units.FirstOrDefault().Value;

            Assert.Equal(fakeUnit.ExternalId, unit.CUSTOMIEZ_UNIVERSITY_ID);
            Assert.Equal(fakeUnit.UnitId, unit.CUSTOMIEZ_UNIT_ID);
            Assert.Equal(fakeUnit.Name, unit.Name);
            Assert.Equal(fakeUnit.UnitType, unit.TYPE.Value);
            Assert.Equal(fakeUnit.Url, unit.WEB_ADDRESS);
            Assert.Equal(fakeUnit.AreaPhone, unit.AREA_PHONE);
            Assert.Equal(fakeUnit.Phone, unit.PHONE);
            Assert.Equal(fakeUnit.PhoneExtension, unit.EXTENSION);
            Assert.Equal(fakeUnit.AreaFax, unit.AREA_FAX);
            Assert.Equal(fakeUnit.Fax, unit.FAX);
            Assert.Equal(fakeUnit.Email, unit.E_MAIL);
            Assert.Equal(fakeUnit.IsInDependentEngage, unit.INDEPENDENT_ENGAGE.Value);
            Assert.Equal(fakeUnit.IsIndependentResearch, unit.INDEPENDENT_RESEARCH.Value);
        }

        [Fact]
        public void test_AddDepartment_when_get_data_from_file_should_be_added()
        {
            _app.AddUniversity(FakeUlistFile.GetUniversityRow());
            _app.AddCollege(FakeUlistFile.GetCollegeRow());
            var fakeDepartment = FakeUlistFile.GetDepartmentRow();
            var departments = _app.UniversityList
               .Where(x => x.Key == fakeDepartment.ExternalId)
               .FirstOrDefault()
               .Value
               .CollegeList
               .Where(x=>x.Key==fakeDepartment.CollegeId)
               .FirstOrDefault()
               .Value
               .DepartmentList;

            _app.AddDepartment(fakeDepartment);

            Assert.True(departments.Count > 0);
        }

        [Fact]
        public void test_AddDepartment_when_get_data_from_file_should_be_equal()
        {
            _app.AddUniversity(FakeUlistFile.GetUniversityRow());
            _app.AddCollege(FakeUlistFile.GetCollegeRow());
            var fakeDepartment = FakeUlistFile.GetDepartmentRow();
            var departments = _app.UniversityList
               .Where(x => x.Key == fakeDepartment.ExternalId)
               .FirstOrDefault()
               .Value
               .CollegeList
               .Where(x => x.Key == fakeDepartment.CollegeId)
               .FirstOrDefault()
               .Value
               .DepartmentList;

            _app.AddDepartment(fakeDepartment);
            var depment = departments.FirstOrDefault().Value;

            Assert.Equal(fakeDepartment.ExternalId, depment.CUSTOMIEZ_UNIVERSITY_ID);
            Assert.Equal(fakeDepartment.CollegeId, depment.CUSTOMIEZ_COLLEGE_ID);
            Assert.Equal(fakeDepartment.ExternalDepartmentId, depment.CUSTOMIEZ_DEPARTMENT_ID);
            Assert.Equal(fakeDepartment.ISCEDId, depment.Department_id);
            Assert.Equal(fakeDepartment.DepartmentName, depment.Department_Name);
            Assert.Equal(fakeDepartment.Email, depment.Email);
            Assert.Equal(fakeDepartment.AreaPhoneNumber, depment.Area_Phone);
            Assert.Equal(fakeDepartment.PhoneNumber, depment.Phone);
            Assert.Equal(fakeDepartment.PhoneExtension, depment.EXTENSION);
            Assert.Equal(fakeDepartment.AreFax, depment.Area_Fax);
            Assert.Equal(fakeDepartment.Fax, depment.Fax);
            Assert.Equal(fakeDepartment.Url, depment.Web_Address);
        }

        [Fact]
        public void test_AddEduSystem_when_get_data_from_file_should_be_added()
        {
            _app.AddUniversity(FakeUlistFile.GetUniversityRow());
            _app.AddCollege(FakeUlistFile.GetCollegeRow());
            _app.AddDepartment(FakeUlistFile.GetDepartmentRow());
            var fakeEdusystem = FakeUlistFile.GetEduSystemRow();
            var eduSystems = _app.UniversityList
               .Where(x => x.Key == fakeEdusystem.ExternalId)
               .FirstOrDefault()
               .Value
               .CollegeList
               .Where(x => x.Key == fakeEdusystem.CollegeId)
               .FirstOrDefault()
               .Value
               .DepartmentList.Where(x=>x.Key==fakeEdusystem.ExternalDepartmentId)
               .FirstOrDefault().Value.SystemList;

            _app.AddEduSystem(fakeEdusystem);

            Assert.True(eduSystems.Count > 0);
        }

        [Fact]
        public void test_AddEduSystem_when_get_data_from_file_should_be_equal()
        {
            _app.AddUniversity(FakeUlistFile.GetUniversityRow());
            _app.AddCollege(FakeUlistFile.GetCollegeRow());
            _app.AddDepartment(FakeUlistFile.GetDepartmentRow());
            var fakeEdusystem = FakeUlistFile.GetEduSystemRow();
            var eduSystems = _app.UniversityList
               .Where(x => x.Key == fakeEdusystem.ExternalId)
               .FirstOrDefault()
               .Value
               .CollegeList
               .Where(x => x.Key == fakeEdusystem.CollegeId)
               .FirstOrDefault()
               .Value
               .DepartmentList.Where(x => x.Key == fakeEdusystem.ExternalDepartmentId)
               .FirstOrDefault().Value.SystemList;

            _app.AddEduSystem(fakeEdusystem);
            var system = eduSystems.FirstOrDefault();

            Assert.Equal(fakeEdusystem.ExternalId, system.CUSTOMIEZ_UNIVERSITY_ID);
            Assert.Equal(fakeEdusystem.UniversityName, system.UniversityName);
            Assert.Equal(fakeEdusystem.CollegeId, system.CUSTOMIEZ_COLLEGE_ID);
            Assert.Equal(fakeEdusystem.CollegeName, system.CollegeName);
            Assert.Equal(fakeEdusystem.ExternalDepartmentId, system.CUSTOMIEZ_DEPARTMENT_ID);
            Assert.Equal(fakeEdusystem.DepartmentName, system.DepartmentName);
            Assert.Equal(fakeEdusystem.ClassName, system.Class_Name);
            Assert.Equal(fakeEdusystem.EduSystemId, system.System_id);
            Assert.Equal(fakeEdusystem.EduSystemName, system.System_Name);
            Assert.Equal(fakeEdusystem.RequiredYear, system.Required_Year.ToString());
            Assert.Equal(fakeEdusystem.MaxRequiredYear, system.Max_Required_Year.ToString());
            Assert.Equal(fakeEdusystem.Status, system.Stop);
            Assert.Equal(fakeEdusystem.Comment, system.Comment);
        }

        [Fact]
        public void test_AddAdminManager_when_get_data_from_file_should_be_added()
        {
            _app.AddUniversity(FakeUlistFile.GetUniversityRow());
            var fakeAdminManager = FakeUlistFile.GetAdminManagerRow();
            var managers = _app.UniversityList
               .Where(x => x.Key == fakeAdminManager.ExternalId)
               .FirstOrDefault()
               .Value
               .TeacherList;
               

            _app.AddManager(fakeAdminManager);

            Assert.True(managers.Count > 0);
        }

        [Fact]
        public void test_AddAdminManager_when_get_data_from_file_should_be_equal()
        {
            _app.AddUniversity(FakeUlistFile.GetUniversityRow());
            var fakeAdminManager = FakeUlistFile.GetAdminManagerRow();
            var managers = _app.UniversityList
               .Where(x => x.Key == fakeAdminManager.ExternalId)
               .FirstOrDefault()
               .Value
               .TeacherList;


            _app.AddManager(fakeAdminManager);
            var teacher = managers.FirstOrDefault();

            Assert.Equal("Manager", teacher.Type);
            Assert.Equal(fakeAdminManager.ExternalId, teacher.ExternalId);
            Assert.Equal(fakeAdminManager.UnitId, teacher.UnitId);
            Assert.Equal(fakeAdminManager.UnitName, teacher.UnitName);
            Assert.Equal(fakeAdminManager.TeacherId, teacher.Information.TeacherId);
            Assert.Equal(fakeAdminManager.Name, teacher.Information.Name);
            Assert.Equal(fakeAdminManager.Gender, teacher.Information.Gender.Value);
            Assert.Equal(fakeAdminManager.JobTitle, teacher.Information.JobTitle);
            Assert.Equal(fakeAdminManager.ContractRank, teacher.ContractRank.Value);
            Assert.Equal(fakeAdminManager.AreaPhone, teacher.Contact.Phone.AreaNumber);
            Assert.Equal(fakeAdminManager.Phone, teacher.Contact.Phone.Number);
            Assert.Equal(fakeAdminManager.PhoneExtension, teacher.Contact.Phone.Extension);
            Assert.Equal(fakeAdminManager.AreaFax, teacher.Contact.Fax.AreaNumber);
            Assert.Equal(fakeAdminManager.Fax, teacher.Contact.Fax.Number);
            Assert.Equal(fakeAdminManager.Email, teacher.Contact.Email);
            Assert.Equal(fakeAdminManager.IsAgency, teacher.Agent.IsAgency.Value);
        }

        [Fact]
        public void test_AddAdminTeacher_when_get_data_from_file_should_be_added()
        {
            _app.AddUniversity(FakeUlistFile.GetUniversityRow());
            var fakeAdminTeacher = FakeUlistFile.GetAdminTeacherRow();
            var teachers = _app.UniversityList
               .Where(x => x.Key == fakeAdminTeacher.ExternalId)
               .FirstOrDefault()
               .Value
               .TeacherList;


            _app.AddTeacher(fakeAdminTeacher);

            Assert.True(teachers.Count > 0);
        }

        [Fact]
        public void test_AddAdminTeacher_when_get_data_from_file_should_be_equal()
        {
            _app.AddUniversity(FakeUlistFile.GetUniversityRow());
            var fakeAdminTeacher = FakeUlistFile.GetAdminTeacherRow();
            var teachers = _app.UniversityList
               .Where(x => x.Key == fakeAdminTeacher.ExternalId)
               .FirstOrDefault()
               .Value
               .TeacherList;

            _app.AddTeacher(fakeAdminTeacher);
            var teacher = teachers.FirstOrDefault();

            Assert.Equal(fakeAdminTeacher.ExternalId, teacher.ExternalId);
            Assert.Equal(fakeAdminTeacher.UnitId, teacher.UnitId);
            Assert.Equal(fakeAdminTeacher.UnitName, teacher.UnitName);
            Assert.Equal(fakeAdminTeacher.TeacherId, teacher.Information.TeacherId);
            Assert.Equal(fakeAdminTeacher.Name, teacher.Information.Name);
            Assert.Equal(fakeAdminTeacher.Gender, teacher.Information.Gender.Value);
            Assert.Equal(fakeAdminTeacher.ContractRank, teacher.ContractRank.Value);
            Assert.Equal(fakeAdminTeacher.EmploymentType, teacher.EmploymentType.Value);
            Assert.Equal(fakeAdminTeacher.Secondment, teacher.Secondment);
            Assert.Equal(fakeAdminTeacher.Status, teacher.EmployedState);
            Assert.Equal(fakeAdminTeacher.HighestEducationOrganization, teacher.HighestEducation.Organization);
            Assert.Equal(fakeAdminTeacher.HighestEducationDepartment, teacher.HighestEducation.Department);
            Assert.Equal(fakeAdminTeacher.HighestEducationLevel, teacher.HighestEducation.Level) ;
            Assert.Equal(fakeAdminTeacher.Expertise, teacher.Information.Expertise);
        }
    }
}
