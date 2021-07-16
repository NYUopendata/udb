using System;
using IP.Universities.Domain.AggregateModels.Shared;
using IP.Universities.Domain.AggregateModels.UlistAggregate;
using Xunit;

namespace IP.Universities.Unittests.EntityTests
{
    public class TelephoneNumberTests
    {

        [Theory]
        [Trait("telephone","new")]
        [InlineData("05","5342601","5375")]
        public void test_create_phone(string area,string number,string extension)
        {
            //Given
            
            //When
            var phone = TelephoneNumber.FromString(area, number, extension);
            //Then
            Assert.Equal(area, phone.Area);
            Assert.Equal(number, phone.Number);
            Assert.Equal(extension, phone.Extension);
        }

        [Theory]
        [Trait("telephone","no_phone")]
        [InlineData("無")]
        public void test_no_phone(string message)
        {
            //Given
            
            //When
            var phone = Phone.NoPhone();
            //Then
            Assert.Equal(message, phone.Area);
            Assert.Equal(message, phone.Number);
            Assert.Equal(message, phone.Extension);
        }

        [Theory]
        [Trait("telephone","no_fax")]
        [InlineData("無")]
        public void test_no_fax(string message)
        {
            //Given

            //When
            var fax = Fax.NoFax();
            //Then
            Assert.Equal(message, fax.Area);
            Assert.Equal(message, fax.Number);
            Assert.Equal(message, fax.Extension);
        }

        [Fact]
        [Trait("telephone","area_null_value")]
        public void test_throw_when_area_number_was_null()
        {
            //Given
            Action nullArea = () => TelephoneNumber.FromString("", "123123", "1234");
            //When
            var exception = Assert.Throws<ArgumentNullException>(nullArea);
            //Then
            Assert.Contains("Area number cannot be null", exception.Message);
        }

        [Fact]
        [Trait("telephone","number_null_value")]
        public void test_throw_when_number_was_null()
        {
            //Given
            Action nullNumber = ()=> TelephoneNumber.FromString("05", "", "123");
            //When
            var error = Assert.Throws<ArgumentNullException>(nullNumber);
            //Then
            Assert.Contains("Phone number cannot be null", error.Message);
        }

        [Fact]
        [Trait("telephone","extension_null_value")]
        public void test_throw_when_extension_was_null()
        {
            //Given
            Action nullExtension = () => TelephoneNumber.FromString("05", "22232", "");
            //When
            var error = Assert.Throws<ArgumentNullException>(nullExtension);
            //Then
            Assert.Contains("Extension number cannot be null", error.Message);
        }

        [Theory]
        [Trait("telephone","error")]
        [InlineData("021","2232211","111")]
        [InlineData("024","2232211","111")]
        [InlineData("029","2232211","111")]
        [InlineData("022","223321","111")]
        public void test_throw_when_phone_was_invalid(string area,string number,string extension)
        {
            //Given
            Action wrong_format =()=> TelephoneNumber.FromString(area, number,extension);
            //When
            var ex = Assert.Throws<ArgumentException>(wrong_format);
            //Then
            Assert.NotNull(ex);
            Assert.Contains("Phone number cannot match NCC number format", ex.Message);
        }
    }
}