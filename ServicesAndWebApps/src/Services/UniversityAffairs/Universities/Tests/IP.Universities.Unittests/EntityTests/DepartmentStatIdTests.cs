using System;
using IP.Universities.Domain.AggregateModels.Shared;
using Xunit;

namespace IP.Universities.Unittests.EntityTests
{
    public class DepartmentStatIdTest
    {
        [Theory]
        [Trait("department_id","new")]
        [Trait("Priority","1")]
        [InlineData("11111111")]
        [InlineData("140203")]
        public void test_create_department_stat_id(string id)
        {
            //Given
             var departmentId = StatId.Department(id);
            //When
            departmentId.Validate();
            //Then
            Assert.Equal(id, departmentId);
        }

        [Theory]
        [Trait("department_id","null_or_empty")]
        [InlineData("")]
        [InlineData(null)]
        public void test_throw_when_department_statid_was_null_or_empty(string id)
        {
            //Given
            var noId=StatId.Department(id);
            Action validate = () => noId.Validate();
            //When
            var exception = Assert.Throws<ArgumentNullException>(validate);
            //Then
            Assert.NotNull(validate);
            Assert.Contains("Stat id must be has value", exception.Message);
        }

        [Theory]
        [Trait("department_id","format")]
        [InlineData("B12333434")]
        [InlineData("123453333")]
        [InlineData("1A2B")]
        [InlineData("1234")]
        [InlineData("12")]
        [InlineData("1")]
        [InlineData("測試")]
        [InlineData("a")]
        public void test_throw_when_department_stat_id_was_wrong_format(string id)
        {
            //Given
            var wrongFormat=StatId.Department(id);
            Action validate = () => wrongFormat.Validate();
            //When
            var exception = Assert.Throws<ArgumentException>(validate);
            //Then
            Assert.NotNull(exception);
            Assert.Contains("StatId has wrong format", exception.Message);
        }
    }
}