using ImportExcel.Specifications;
using ImportExcel.UlistInputModel.Domain;
using ImportExcel.UlistInputModel.Domain.Entities;
using Xunit;

namespace ImportExcel.Specifications.UnitTests
{
    public class SchoolSystemRequiredCreditIsValidSpecificationTests
    {
        [Fact]
        public void ValidatesRequiredCredits()
        {
            var activeSystem = new SchoolSystem { Stop = "Y", Required_Credit = 128, Comment = string.Empty };

            Assert.True(new SchoolSystemRequiredCreditIsValidSpecification().IsSatisfiedBy(activeSystem));
            Assert.False(new SchoolSystemRequiredCreditIsValidSpecification().IsSatisfiedBy(new SchoolSystem { Stop = "Y", Required_Credit = 0, Comment = "" }));
            Assert.True(new SchoolSystemRequiredCreditIsValidSpecification().IsSatisfiedBy(new SchoolSystem { Stop = "Y", Required_Credit = 0, Comment = "包含不分" }));
        }
    }
}
