using ImportExcel.Specifications;
using ImportExcel.UlistInputModel.Domain;
using ImportExcel.UlistInputModel.Domain.Entities;
using Xunit;

namespace ImportExcel.Specifications.UnitTests
{
    public class LocationHasPostCodeSpecificationTests
    {
        [Fact]
        public void ChecksMissingValues()
        {
            var spec = new LocationHasPostCodeSpecification();
            var location = Location.Create("1", "Campus", "", Address.FromString("City", "100", "Area", "Detail"), Telecom.FromString("02", "12345678", string.Empty), Telecom.FromString("02", "12345678", string.Empty), "Y");

            Assert.True(spec.IsSatisfiedBy(location));
            Assert.False(spec.IsSatisfiedBy(Location.Create("2", "NoZip", "", Address.FromString("City", string.Empty, "Area", "Detail"), Telecom.FromString("02", "12345678", string.Empty), Telecom.FromString("02", "12345678", string.Empty), "Y")));
            Assert.False(spec.IsSatisfiedBy(Location.Create("3", "NullZip", "", Address.FromString("City", "NULL", "Area", "Detail"), Telecom.FromString("02", "12345678", string.Empty), Telecom.FromString("02", "12345678", string.Empty), "Y")));
        }
    }
}
