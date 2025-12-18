using ImportExcel.Specifications;
using ImportExcel.UlistInputModel;
using ImportExcel.UlistInputModel.Domain;
using ImportExcel.UlistInputModel.Domain.Entities;
using Xunit;

namespace ImportExcel.Specifications.UnitTests
{
    public class UniversityHasAreaSpecificationTests
    {
        [Fact]
        public void TrueWhenLocationsExist()
        {
            var organization = new Organization();
            organization.AddLocation(Location.Create("id", "Main", "", Address.FromString("City", "100", "Distinct", "Road"), Telecom.FromString("02", "12345678", string.Empty), Telecom.FromString("02", "12345678", string.Empty), "Y"));

            Assert.True(new UniversityHasAreaSpecification().IsSatisfiedBy(organization));
        }

        [Fact]
        public void FalseWhenNoLocations()
        {
            Assert.False(new UniversityHasAreaSpecification().IsSatisfiedBy(new Organization()));
        }
    }
}
