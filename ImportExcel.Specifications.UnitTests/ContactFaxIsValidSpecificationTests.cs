using ImportExcel.Specifications;
using ImportExcel.UlistInputModel;
using ImportExcel.UlistInputModel.Domain;
using Xunit;

namespace ImportExcel.Specifications.UnitTests
{
    public class ContactFaxIsValidSpecificationTests
    {
        [Fact]
        public void ValidatesFaxNumbers()
        {
            var validFax = Contact.FromString(string.Empty, string.Empty, string.Empty, "02", "12345678", string.Empty, string.Empty);
            var invalidFax = Contact.FromString(string.Empty, string.Empty, string.Empty, string.Empty, string.Empty, string.Empty, string.Empty);

            Assert.True(new ContactFaxIsValidSpecification().IsSatisfiedBy(validFax));
            Assert.False(new ContactFaxIsValidSpecification().IsSatisfiedBy(invalidFax));
            Assert.True(new ContactFaxIsValidSpecification().IsSatisfiedBy(null));
        }
    }
}
