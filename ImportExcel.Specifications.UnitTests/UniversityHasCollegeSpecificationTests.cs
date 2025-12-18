using ImportExcel.Specifications;
using ImportExcel.UlistInputModel;
using ImportExcel.UlistInputModel.Domain.Entities;
using Xunit;

namespace ImportExcel.Specifications.UnitTests
{
    public class UniversityHasCollegeSpecificationTests
    {
        [Fact]
        public void DetectsCollegePresence()
        {
            var organization = new Organization();
            var spec = new UniversityHasCollegeSpecification();

            Assert.False(spec.IsSatisfiedBy(organization));

            organization.AddCollege(new College());
            Assert.True(spec.IsSatisfiedBy(organization));
        }
    }
}
