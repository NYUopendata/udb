using ImportExcel.Specifications;
using ImportExcel.UlistInputModel.Domain.Entities;
using Xunit;

namespace ImportExcel.Specifications.UnitTests
{
    public class DepartmentWebsiteIsValidSpecificationTests
    {
        [Fact]
        public void ValidatesUrls()
        {
            var spec = new DepartmentWebsiteIsValidSpecification();

            Assert.True(spec.IsSatisfiedBy(new Department { Web_Address = "https://example.com" }));
            Assert.True(spec.IsSatisfiedBy(new Department { Web_Address = "無" }));
            Assert.False(spec.IsSatisfiedBy(new Department { Web_Address = null }));
        }
    }
}
