using ImportExcel.Specifications;
using ImportExcel.UlistInputModel.Domain;
using ImportExcel.UlistInputModel.Domain.Entities;
using Xunit;

namespace ImportExcel.Specifications.UnitTests
{
    public class DepartmentHasSchoolSystemSpecificationTests
    {
        [Fact]
        public void DetectsPresence()
        {
            var spec = new DepartmentHasSchoolSystemSpecification();
            var department = new Department();

            Assert.False(spec.IsSatisfiedBy(department));

            department.AddSystem(new SchoolSystem());
            Assert.True(spec.IsSatisfiedBy(department));
        }
    }
}
