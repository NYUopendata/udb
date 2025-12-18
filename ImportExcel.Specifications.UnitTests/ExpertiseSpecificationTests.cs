using ImportExcel.Specifications;
using ImportExcel.UlistInputModel;
using ImportExcel.UlistInputModel.Domain.Entities;
using Xunit;

namespace ImportExcel.Specifications.UnitTests
{
    public class ExpertiseSpecificationTests
    {
        [Fact]
        public void EvaluateNoiseAndLength()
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
    }
}
