using System.Collections.Generic;
using ImportExcel.OpenDataInputModel;
using ImportExcel.Specifications;
using ImportExcel.UlistInputModel.Domain.Entities;
using Xunit;

namespace ImportExcel.Specifications.UnitTests
{
    public class NoCenterSpecificationTests
    {
        [Fact]
        public void FiltersCenterAndUndivided()
        {
            var spec = new NoCenterSpecification();
            var center = new CreateGraduateCreditStructureCommand { DEPARTMENT_NAME = "資訊中心" };
            var undivided = new CreateGraduateCreditStructureCommand
            {
                DEPARTMENT_NAME = "不分系",
                SubjectTypeList = new List<SubjectType> { new SubjectType { CLASS = "Total", CREDITS = 0 } }
            };
            var normal = new CreateGraduateCreditStructureCommand { DEPARTMENT_NAME = "資訊系" };

            Assert.False(spec.IsSatisfiedBy(center));
            Assert.False(spec.IsSatisfiedBy(undivided));
            Assert.True(spec.IsSatisfiedBy(normal));
        }
    }
}
