using ImportExcel.Specifications;
using ImportExcel.UlistInputModel.Domain;
using ImportExcel.UlistInputModel.Domain.Entities;
using Xunit;

namespace ImportExcel.Specifications.UnitTests
{
    public class SchoolSystemMaxRequiredYearIsValidSpecificationTests
    {
        [Fact]
        public void ValidatesMaxRequiredYear()
        {
            var activeSystem = new SchoolSystem { Stop = "Y", Max_Required_Year = 5, Comment = string.Empty };

            Assert.True(new SchoolSystemMaxRequiredYearIsValidSpecification().IsSatisfiedBy(activeSystem));
            Assert.False(new SchoolSystemMaxRequiredYearIsValidSpecification().IsSatisfiedBy(new SchoolSystem { Stop = "Y", Max_Required_Year = 0, Comment = "" }));
            Assert.True(new SchoolSystemMaxRequiredYearIsValidSpecification().IsSatisfiedBy(new SchoolSystem { Stop = "N" }));
        }
    }
}
