using ImportExcel.Specifications;
using ImportExcel.UlistInputModel;
using ImportExcel.UlistInputModel.Domain;
using Infrastructure.Helper.Result;
using Xunit;

namespace ImportExcel.Specifications.UnitTests
{
    public class ContactFaxIsValidSpecificationTests
    {
		[Fact]
		public void IsSatisfiedBy_ValidFax_ReturnsTrue()
        {
            var validFax = Contact.FromString(string.Empty, string.Empty, string.Empty, "02", "12345678", string.Empty, string.Empty);

            var result = new ContactFaxIsValidSpecification().IsSatisfiedBy(validFax);

            Assert.True(result);
        }

		[Fact]
		public void IsSatisfiedBy_MissingFax_ReturnsFalse()
        {
            var invalidFax = Contact.FromString(string.Empty, string.Empty, string.Empty, string.Empty, string.Empty, string.Empty, string.Empty);

            Assert.False(new ContactFaxIsValidSpecification().IsSatisfiedBy(invalidFax));
        }

		[Fact]
		public void IsSatisfiedBy_NullContact_ReturnsTrue()
        {
            Assert.True(new ContactFaxIsValidSpecification().IsSatisfiedBy(null));
        }
    }
}
