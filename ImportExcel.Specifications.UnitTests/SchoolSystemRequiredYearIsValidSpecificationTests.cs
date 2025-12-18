using ImportExcel.Specifications;
using ImportExcel.UlistInputModel.Domain;
using ImportExcel.UlistInputModel.Domain.Entities;
using Xunit;

namespace ImportExcel.Specifications.UnitTests
{
    public class SchoolSystemRequiredYearIsValidSpecificationTests
    {
        [Fact]
        public void ValidatesRequiredYear()
        {
            var activeSystem = new SchoolSystem { Stop = "Y", Required_Year = 4, Comment = string.Empty };

            Assert.True(new SchoolSystemRequiredYearIsValidSpecification().IsSatisfiedBy(activeSystem));
            Assert.False(new SchoolSystemRequiredYearIsValidSpecification().IsSatisfiedBy(new SchoolSystem { Stop = "Y", Required_Year = 0, Comment = "" }));
            Assert.True(new SchoolSystemRequiredYearIsValidSpecification().IsSatisfiedBy(new SchoolSystem { Stop = "N" }));
        }
    }
}
