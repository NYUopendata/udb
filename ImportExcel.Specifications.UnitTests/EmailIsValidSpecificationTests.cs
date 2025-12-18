using ImportExcel.Specifications;
using Xunit;

namespace ImportExcel.Specifications.UnitTests
{
    public class EmailIsValidSpecificationTests
    {
        [Fact]
        public void HandlesFormats()
        {
            var spec = new EmailIsValidSpecification();

            Assert.True(spec.IsSatisfiedBy("user@example.com"));
            Assert.True(spec.IsSatisfiedBy("無"));
            Assert.False(spec.IsSatisfiedBy(null));
            Assert.False(spec.IsSatisfiedBy("invalid-email"));
        }
    }
}
