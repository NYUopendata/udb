using ImportExcel.Specifications;
using ImportExcel.UlistInputModel;
using ImportExcel.UlistInputModel.Domain;
using ImportExcel.UlistInputModel.Domain.Entities;
using Xunit;

namespace ImportExcel.Specifications.UnitTests
{
    public class UniversityHasManagerSpecificationTests
    {
        [Fact]
        public void ReturnsTrueWhenManagerExists()
        {
            var organization = new Organization();
            var manager = new Teacher
            {
                Type = "Manager",
                Information = PersonalInformation.FromString("", "Alice", "F", "1")
            };
            organization.AddTeacher(Objective.Unit, manager);

            Assert.True(new UniversityHasManagerSpecification().IsSatisfiedBy(organization));
        }

        [Fact]
        public void ReturnsFalseWhenNoManager()
        {
            Assert.False(new UniversityHasManagerSpecification().IsSatisfiedBy(new Organization()));
        }

        [Fact]
        public void ReturnsFalseWhenOrganizationIsNull()
        {
            Assert.False(new UniversityHasManagerSpecification().IsSatisfiedBy(null));
        }
    }
}
