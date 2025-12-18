using ImportExcel.Specifications;
using ImportExcel.UlistInputModel.Domain.Entities;
using Xunit;

namespace ImportExcel.Specifications.UnitTests
{
    public class UnitWebsiteIsValidSpecificationTests
    {
        [Fact]
        public void ValidatesUrls()
        {
            var spec = new UnitWebsiteIsValidSpecification();

            Assert.True(spec.IsSatisfiedBy(new Unit { WEB_ADDRESS = "https://example.com" }));
            Assert.True(spec.IsSatisfiedBy(new Unit { WEB_ADDRESS = "無" }));
            Assert.False(spec.IsSatisfiedBy(new Unit { WEB_ADDRESS = "" }));
        }
    }
}
