using ImportExcel.Specifications;
using ImportExcel.UlistInputModel;
using ImportExcel.UlistInputModel.Domain;
using ImportExcel.UlistInputModel.Domain.Entities;
using Xunit;

namespace ImportExcel.Specifications.UnitTests
{
    public class DepartmentHasManagerWhenRecruitingSpecificationTests
    {
        [Fact]
        public void ConsidersManagerAndSchoolSystem()
        {
            var spec = new DepartmentHasManagerWhenRecruitingSpecification();
            var department = new Department();
            department.Employees.Add(new Teacher { Type = "Manager" });
            Assert.True(spec.IsSatisfiedBy(department));

            var recruitingDepartment = new Department();
            recruitingDepartment.AddSystem(new SchoolSystem { Stop = "Y", SchoolSystemType = "一般系所" });
            Assert.False(spec.IsSatisfiedBy(recruitingDepartment));

            var exemptDepartment = new Department();
            exemptDepartment.AddSystem(new SchoolSystem { Stop = "N" });
            Assert.True(spec.IsSatisfiedBy(exemptDepartment));
        }
    }
}
