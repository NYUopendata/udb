using ImportExcel.Specifications;
using ImportExcel.UlistInputModel.Domain;
using ImportExcel.UlistInputModel.Domain.Entities;
using Xunit;

namespace ImportExcel.Specifications.UnitTests
{
    public class LocationAddressIsCleanSpecificationTests
    {
        [Fact]
        public void ValidatesCharacters()
        {
            var cleanLocation = Location.Create("1", "Campus", "", Address.FromString("City", "100", "Area", "Road"), Telecom.FromString("02", "12345678", string.Empty), Telecom.FromString("02", "12345678", string.Empty), "Y");
            var dirtyLocation = Location.Create("2", "Name&#", "", Address.FromString("City", "100", "Area", "Road?"), Telecom.FromString("02", "12345678", string.Empty), Telecom.FromString("02", "12345678", string.Empty), "Y");

            Assert.True(new LocationAddressIsCleanSpecification().IsSatisfiedBy(cleanLocation));
            Assert.False(new LocationAddressIsCleanSpecification().IsSatisfiedBy(dirtyLocation));
            Assert.True(new LocationAddressIsCleanSpecification().IsSatisfiedBy(null));
        }
    }
}
