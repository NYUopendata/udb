using System.Data.SqlTypes;
using System;
using IP.Universities.Domain.AggregateModels.Shared;
using Xunit;

namespace IP.Universities.Unittests.EntityTests
{
    public class StatIdTests
    {
        [Theory]
        [Trait("university_id","new")]
        [InlineData("0001")]
        [InlineData("1R01")]
        [InlineData("0A01")]
        public void test_create_university_stat_id(string id)
        {
            //Given
            var universityId = StatId.University(id);
            //When
            universityId.Validate();
            //Then
            Assert.Equal(id, universityId);
        }

        [Theory]
        [Trait("university_id","null_or_empty")]
        [InlineData("")]
        [InlineData(null)]
        public void test_throw_when_university_statid_was_null_or_empty(string id)
        {
            //Given
            var noId=StatId.University(id);
            Action validate = () => noId.Validate();
            //When
            var exception = Assert.Throws<ArgumentNullException>(validate);
            //Then
            Assert.NotNull(exception);
            Assert.Contains("Stat id must be has value", exception.Message);
        }

        [Theory]
        [Trait("university_id","format")]
        [InlineData("B123")]
        [InlineData("12345")]
        [InlineData("1A2B")]
        [InlineData("123")]
        [InlineData("12")]
        [InlineData("1")]
        [InlineData("測試")]
        [InlineData("a")]
        public void test_throw_when_university_stat_id_was_wrong_format(string id)
        {
            //Given
            var wrongFormat =StatId.University(id);
            Action validate = () => wrongFormat.Validate();
            //When
            var exception = Assert.Throws<ArgumentException>(validate);
            //Then
            Assert.NotNull(exception);
            Assert.Contains("StatId has wrong format", exception.Message);
        }
    }
}