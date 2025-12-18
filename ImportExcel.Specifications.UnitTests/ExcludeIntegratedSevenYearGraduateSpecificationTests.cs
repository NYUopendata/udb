using System.Collections.Generic;
using ImportExcel.OpenDataInputModel;
using ImportExcel.Specifications;
using Xunit;

namespace ImportExcel.Specifications.UnitTests
{
    public class ExcludeIntegratedSevenYearGraduateSpecificationTests
    {
        [Fact]
        public void ScreensStudents()
        {
            var spec = new ExcludeIntegratedSevenYearGraduateSpecification();
            var nonSevenYear = new STAT_STUDENT_STATISTICS { LEVEL = "4", DetialStudentList = new List<StatStudent> { new StatStudent { STUDENT_STATUS = "Graduate" } } };
            var excluded = new STAT_STUDENT_STATISTICS
            {
                LEVEL = "7",
                DetialStudentList = new List<StatStudent> { new StatStudent { STUDENT_STATUS = "MinorGraduate" } }
            };

            Assert.True(spec.IsSatisfiedBy(nonSevenYear));
            Assert.False(spec.IsSatisfiedBy(excluded));
            Assert.True(spec.IsSatisfiedBy(new STAT_STUDENT_STATISTICS()));
        }
    }
}
