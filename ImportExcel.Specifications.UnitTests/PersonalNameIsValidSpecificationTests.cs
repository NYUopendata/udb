using ImportExcel.Specifications;
using ImportExcel.UlistInputModel;
using ImportExcel.UlistInputModel.Domain.Entities;
using Xunit;

namespace ImportExcel.Specifications.UnitTests
{
    public class PersonalNameIsValidSpecificationTests
    {
        [Fact]
        public void EvaluatesCharacters()
        {
            var clean = PersonalInformation.FromString("Professor", "Alice", "F", "1");
            var messy = PersonalInformation.FromString("Professor", "?Alice", "F", "1");

            Assert.True(new PersonalNameIsValidSpecification().IsSatisfiedBy(clean));
            Assert.False(new PersonalNameIsValidSpecification().IsSatisfiedBy(messy));
            Assert.True(new PersonalNameIsValidSpecification().IsSatisfiedBy(null));
        }
    }
}
