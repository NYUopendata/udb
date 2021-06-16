using System.Data.SqlTypes;
using System;
using IP.Universities.Domain.AggregateModels.UniversityAggregate.DomainPrimitives;
using Xunit;

namespace IP.Universities.Unittests.EntityTests
{
    public class StatIdTests
    {
        [Theory]
        [Trait("statid","new")]
        [InlineData("0001")]
        [InlineData("1R01")]
        [InlineData("0A01")]
        public void test_create_university_stat_id(string id)
        {
            //Given

            //When
            var statid = StatId.University(id);
            //Then
            Assert.Equal(id, statid);
        }

        [Theory]
        [Trait("statid","null_or_empty")]
        [InlineData("")]
        [InlineData(null)]
        public void test_throw_when_university_statid_was_null_or_empty(string id)
        {
            //Given
            Action statid = () => StatId.University(id);
            //When
            var exception = Assert.Throws<ArgumentNullException>(statid);
            //Then
            Assert.NotNull(statid);
            Assert.Contains("Stat id must be has value", exception.Message);
        }

        [Theory]
        [Trait("statid","format")]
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
            Action statid = ()=>StatId.University(id);
            //When
            var exception = Assert.Throws<ArgumentException>(statid);
            //Then
            Assert.NotNull(exception);
            Assert.Contains("StatId has wrong format", exception.Message);
        }
    }
}