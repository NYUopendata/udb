using System;
using System.Collections.Generic;
using System.Linq;
using ImportExcel;
using ImportExcel.OpenDataInputModel;
using ImportExcel.Queries;
using ImportExcel.Specifications;
using ImportExcel.UlistInputModel;
using ImportExcel.UlistInputModel.Domain;
using ImportExcel.UlistInputModel.Domain.Entities;
using NSubstitute;
using Xunit;

namespace ImportExcel.Specifications.UnitTests
{
    public class UniversityImportSpecificationsTests
    {
        [Fact]
        public void UniversityHasManagerSpecification_ReturnsTrue_WhenManagerExists()
        {
            var organization = new Organization();
            var manager = new Teacher
            {
                Type = "Manager",
                Information = PersonalInformation.FromString("", "Alice", "F", "1")
            };
            organization.AddTeacher(Objective.Unit, manager);
            var spec = new UniversityHasManagerSpecification();

            Assert.True(spec.IsSatisfiedBy(organization));
        }

        [Fact]
        public void UniversityHasManagerSpecification_ReturnsFalse_WhenNoManager()
        {
            var organization = new Organization();
            var spec = new UniversityHasManagerSpecification();

            Assert.False(spec.IsSatisfiedBy(organization));
        }

        [Fact]
        public void UniversityHasManagerSpecification_ReturnsFalse_WhenOrganizationIsNull()
        {
            var spec = new UniversityHasManagerSpecification();

            Assert.False(spec.IsSatisfiedBy(null));
        }

        [Fact]
        public void UniversityHasAreaSpecification_True_WhenLocationsExist()
        {
            var organization = new Organization();
            organization.AddLocation(Location.Create("id", "Main", "", Address.FromString("City", "100", "Distinct", "Road"), Telecom.FromString("02", "12345678", string.Empty), Telecom.FromString("02", "12345678", string.Empty), "Y"));
            var spec = new UniversityHasAreaSpecification();

            Assert.True(spec.IsSatisfiedBy(organization));
        }

        [Fact]
        public void UniversityHasAreaSpecification_False_WhenNoLocations()
        {
            var spec = new UniversityHasAreaSpecification();

            Assert.False(spec.IsSatisfiedBy(new Organization()));
        }

        [Fact]
        public void UniversityHasCollegeSpecification_Behavior()
        {
            var organization = new Organization();
            var spec = new UniversityHasCollegeSpecification();

            Assert.False(spec.IsSatisfiedBy(organization));

            organization.AddCollege(new College());
            Assert.True(spec.IsSatisfiedBy(organization));
        }

        [Fact]
        public void ContactPhoneIsValidSpecification_True_ForValidPhone()
        {
            var contact = Contact.FromString("02", "12345678", string.Empty, string.Empty, string.Empty, string.Empty, string.Empty);
            var spec = new ContactPhoneIsValidSpecification();

            Assert.True(spec.IsSatisfiedBy(contact));
        }

        [Fact]
        public void ContactPhoneIsValidSpecification_False_ForInvalidPhone()
        {
            var contact = Contact.FromString(string.Empty, string.Empty, string.Empty, string.Empty, string.Empty, string.Empty, string.Empty);
            var spec = new ContactPhoneIsValidSpecification();

            Assert.False(spec.IsSatisfiedBy(contact));
        }

        [Fact]
        public void ContactPhoneIsValidSpecification_True_ForNullContact()
        {
            var spec = new ContactPhoneIsValidSpecification();

            Assert.True(spec.IsSatisfiedBy(null));
        }

        [Fact]
        public void ContactFaxIsValidSpecification_Works()
        {
            var validFax = Contact.FromString(string.Empty, string.Empty, string.Empty, "02", "12345678", string.Empty, string.Empty);
            var invalidFax = Contact.FromString(string.Empty, string.Empty, string.Empty, string.Empty, string.Empty, string.Empty, string.Empty);
            var spec = new ContactFaxIsValidSpecification();

            Assert.True(spec.IsSatisfiedBy(validFax));
            Assert.False(spec.IsSatisfiedBy(invalidFax));
            Assert.True(spec.IsSatisfiedBy(null));
        }

        [Fact]
        public void EmailIsValidSpecification_HandlesFormats()
        {
            var spec = new EmailIsValidSpecification();

            Assert.True(spec.IsSatisfiedBy("user@example.com"));
            Assert.True(spec.IsSatisfiedBy("無"));
            Assert.False(spec.IsSatisfiedBy(null));
            Assert.False(spec.IsSatisfiedBy("invalid-email"));
        }

        [Fact]
        public void PersonalNameIsValidSpecification_EvaluatesCharacters()
        {
            var clean = PersonalInformation.FromString("Professor", "Alice", "F", "1");
            var messy = PersonalInformation.FromString("Professor", "?Alice", "F", "1");
            var spec = new PersonalNameIsValidSpecification();

            Assert.True(spec.IsSatisfiedBy(clean));
            Assert.False(spec.IsSatisfiedBy(messy));
            Assert.True(spec.IsSatisfiedBy(null));
        }

        [Fact]
        public void ExpertiseSpecifications_EvaluateNoiseAndLength()
        {
            var clean = Expertise.FromString("Math");
            var noisy = Expertise.FromString("?Noise");
            var lengthSpec = new ExpertiseLengthIsValidSpecification();
            var cleanSpec = new ExpertiseIsCleanSpecification();

            Assert.True(cleanSpec.IsSatisfiedBy(clean));
            Assert.True(lengthSpec.IsSatisfiedBy(clean));
            Assert.False(cleanSpec.IsSatisfiedBy(noisy));
            Assert.False(lengthSpec.IsSatisfiedBy(noisy));
            Assert.True(cleanSpec.IsSatisfiedBy(null));
        }

        [Fact]
        public void LocationHasPostCodeSpecification_ChecksMissingValues()
        {
            var location = Location.Create("1", "Campus", "", Address.FromString("City", "100", "Area", "Detail"), Telecom.FromString("02", "12345678", string.Empty), Telecom.FromString("02", "12345678", string.Empty), "Y");
            var spec = new LocationHasPostCodeSpecification();

            Assert.True(spec.IsSatisfiedBy(location));
            Assert.False(spec.IsSatisfiedBy(Location.Create("2", "NoZip", "", Address.FromString("City", string.Empty, "Area", "Detail"), Telecom.FromString("02", "12345678", string.Empty), Telecom.FromString("02", "12345678", string.Empty), "Y")));
            Assert.False(spec.IsSatisfiedBy(Location.Create("3", "NullZip", "", Address.FromString("City", "NULL", "Area", "Detail"), Telecom.FromString("02", "12345678", string.Empty), Telecom.FromString("02", "12345678", string.Empty), "Y")));
        }

        [Fact]
        public void LocationAddressIsCleanSpecification_ValidatesCharacters()
        {
            var cleanLocation = Location.Create("1", "Campus", "", Address.FromString("City", "100", "Area", "Road"), Telecom.FromString("02", "12345678", string.Empty), Telecom.FromString("02", "12345678", string.Empty), "Y");
            var dirtyLocation = Location.Create("2", "Name&#", "", Address.FromString("City", "100", "Area", "Road?"), Telecom.FromString("02", "12345678", string.Empty), Telecom.FromString("02", "12345678", string.Empty), "Y");
            var spec = new LocationAddressIsCleanSpecification();

            Assert.True(spec.IsSatisfiedBy(cleanLocation));
            Assert.False(spec.IsSatisfiedBy(dirtyLocation));
            Assert.True(spec.IsSatisfiedBy(null));
        }

        [Fact]
        public void UnitWebsiteIsValidSpecification_ValidatesUrls()
        {
            var spec = new UnitWebsiteIsValidSpecification();
            var unit = new Unit { WEB_ADDRESS = "https://example.com" };

            Assert.True(spec.IsSatisfiedBy(unit));
            Assert.True(spec.IsSatisfiedBy(new Unit { WEB_ADDRESS = "無" }));
            Assert.False(spec.IsSatisfiedBy(new Unit { WEB_ADDRESS = "" }));
        }

        [Fact]
        public void DepartmentWebsiteIsValidSpecification_ValidatesUrls()
        {
            var spec = new DepartmentWebsiteIsValidSpecification();
            var department = new Department { Web_Address = "https://example.com" };

            Assert.True(spec.IsSatisfiedBy(department));
            Assert.True(spec.IsSatisfiedBy(new Department { Web_Address = "無" }));
            Assert.False(spec.IsSatisfiedBy(new Department { Web_Address = null }));
        }

        [Fact]
        public void DepartmentHasManagerWhenRecruitingSpecification_ConsidersManagerAndSchoolSystem()
        {
            var spec = new DepartmentHasManagerWhenRecruitingSpecification();
            var department = new Department();
            department.Employees.Add(new Teacher { Type = "Manager" });
            Assert.True(spec.IsSatisfiedBy(department));

            var recruitingDepartment = new Department();
            recruitingDepartment.AddSystem(new SchoolSystem { Stop = "Y", SchoolSystemType = "一般系所" });
            Assert.False(spec.IsSatisfiedBy(recruitingDepartment));

            var exemptDepartment = new Department();
            exemptDepartment.AddSystem(new SchoolSystem { Stop = "N" });
            Assert.True(spec.IsSatisfiedBy(exemptDepartment));
        }

        [Fact]
        public void DepartmentHasSchoolSystemSpecification_DetectsPresence()
        {
            var spec = new DepartmentHasSchoolSystemSpecification();
            var department = new Department();
            Assert.False(spec.IsSatisfiedBy(department));

            department.AddSystem(new SchoolSystem());
            Assert.True(spec.IsSatisfiedBy(department));
        }

        [Fact]
        public void SchoolSystemSpecifications_ValidateValues()
        {
            var requiredYearSpec = new SchoolSystemRequiredYearIsValidSpecification();
            var maxYearSpec = new SchoolSystemMaxRequiredYearIsValidSpecification();
            var creditSpec = new SchoolSystemRequiredCreditIsValidSpecification();

            var activeSystem = new SchoolSystem { Stop = "Y", Required_Year = 4, Max_Required_Year = 5, Required_Credit = 128, Comment = string.Empty };
            Assert.True(requiredYearSpec.IsSatisfiedBy(activeSystem));
            Assert.True(maxYearSpec.IsSatisfiedBy(activeSystem));
            Assert.True(creditSpec.IsSatisfiedBy(activeSystem));

            var invalidYear = new SchoolSystem { Stop = "Y", Required_Year = 0, Max_Required_Year = 0, Required_Credit = 0, Comment = "" };
            Assert.False(requiredYearSpec.IsSatisfiedBy(invalidYear));
            Assert.False(maxYearSpec.IsSatisfiedBy(invalidYear));
            Assert.False(creditSpec.IsSatisfiedBy(invalidYear));

            var ignoredSystem = new SchoolSystem { Stop = "N" };
            Assert.True(requiredYearSpec.IsSatisfiedBy(ignoredSystem));
            Assert.True(maxYearSpec.IsSatisfiedBy(ignoredSystem));
            Assert.True(creditSpec.IsSatisfiedBy(new SchoolSystem { Stop = "Y", Required_Credit = 0, Comment = "包含不分" }));
        }
    }

    public class AdditionalSpecificationTests
    {
        [Fact]
        public void NoCenterSpecification_FiltersCenterAndUndivided()
        {
            var spec = new NoCenterSpecification();
            var center = new CreateGraduateCreditStructureCommand { DEPARTMENT_NAME = "資訊中心" };
            var undivided = new CreateGraduateCreditStructureCommand
            {
                DEPARTMENT_NAME = "不分系",
                SubjectTypeList = new List<SubjectType> { new SubjectType { CLASS = "Total", CREDITS = 0 } }
            };
            var normal = new CreateGraduateCreditStructureCommand { DEPARTMENT_NAME = "資訊系" };

            Assert.False(spec.IsSatisfiedBy(center));
            Assert.False(spec.IsSatisfiedBy(undivided));
            Assert.True(spec.IsSatisfiedBy(normal));
        }

        [Fact]
        public void ExcludeIntegratedSevenYearGraduateSpecification_ScreensStudents()
        {
            var spec = new ExcludeIntegratedSevenYearGraduateSpecification();
            var nonSevenYear = new STAT_STUDENT_STATISTICS { LEVEL = "4", DetialStudentList = new List<StatStudent> { new StatStudent { STUDENT_STATUS = "Graduate" } } };
            var excluded = new STAT_STUDENT_STATISTICS
            {
                LEVEL = "7",
                DetialStudentList = new List<StatStudent> { new StatStudent { STUDENT_STATUS = "MinorGraduate" } }
            };

            Assert.True(spec.IsSatisfiedBy(nonSevenYear));
            Assert.False(spec.IsSatisfiedBy(excluded));
            Assert.True(spec.IsSatisfiedBy(new STAT_STUDENT_STATISTICS()));
        }

        [Fact]
        public void InactiveSchoolSpecification_UsesQueryService()
        {
            var queryService = Substitute.For<IUniversityQueryService>();
            var spec = new InactiveSchoolSpecification<DummyUniversity>(queryService, x => x.Id);

            var entity = new DummyUniversity { Id = "001" };
            queryService.Find("001", true).Returns(new UniversityViewModel("", "", "key", "001", "Test", "N", "CURRENT"));

            Assert.True(spec.IsSatisfiedBy(entity));

            queryService.Find("002", true).Returns((UniversityViewModel)null);
            Assert.False(spec.IsSatisfiedBy(new DummyUniversity { Id = "002" }));
            Assert.False(spec.IsSatisfiedBy(new DummyUniversity { Id = string.Empty }));
            Assert.False(spec.IsSatisfiedBy((DummyUniversity)null));
        }

        private class DummyUniversity
        {
            public string Id { get; set; }
        }
    }
}
