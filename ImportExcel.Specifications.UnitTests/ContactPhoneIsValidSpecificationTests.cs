using ImportExcel.Specifications;
using ImportExcel.UlistInputModel;
using ImportExcel.UlistInputModel.Domain;
using Xunit;

namespace ImportExcel.Specifications.UnitTests
{
    public class ContactPhoneIsValidSpecificationTests
    {
        [Fact]
        public void TrueForValidPhone()
        {
            var contact = Contact.FromString("02", "12345678", string.Empty, string.Empty, string.Empty, string.Empty, string.Empty);

            Assert.True(new ContactPhoneIsValidSpecification().IsSatisfiedBy(contact));
        }

        [Fact]
        public void FalseForInvalidPhone()
        {
            var contact = Contact.FromString(string.Empty, string.Empty, string.Empty, string.Empty, string.Empty, string.Empty, string.Empty);

            Assert.False(new ContactPhoneIsValidSpecification().IsSatisfiedBy(contact));
        }

        [Fact]
        public void TrueForNullContact()
        {
            Assert.True(new ContactPhoneIsValidSpecification().IsSatisfiedBy(null));
        }
    }
}
