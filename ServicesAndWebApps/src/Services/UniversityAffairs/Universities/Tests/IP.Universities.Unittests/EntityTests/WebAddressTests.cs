using System;
using IP.Universities.Domain.AggregateModels.Shared;
using Xunit;

namespace IP.Universities.Unittests.EntityTests
{
    public class WebAddressTests
    {
        [Theory]
        [Trait("url","new")]
        [InlineData("https://yuntech.edu.tw")]
        [InlineData("https://udb.moe.edu.tw")]
        public void test_new_webaddress(string url)
        {
            //Given
            var webUrl = WebAddress.FromString(url);
            //When
            webUrl.Validate();
            //Then
            Assert.Equal(url, webUrl.Value);
        }

        [Fact]
        public void test_no_webaddress()
        {
            //Given
            var url = WebAddress.NoUrl();
            //When
            url.Validate();
            //Then
            Assert.Equal("無", url);
        }

        [Theory]
        [Trait("url","wrong_format")]
        [InlineData("無無")]
        [InlineData("www.udb.moe.tw")]
        [InlineData("yuntech.edu.tw")]
        public void test_throw_when_url_is_wrong_format(string url)
        {
            //Given
            var wrong = WebAddress.FromString(url);
            Action error = () => wrong.Validate();
            //When
            var ex= Assert.Throws<ArgumentException>(error);
            //Then
            Assert.Contains("", ex.Message);
        }
    }
}