using System;
using IP.Universities.Domain.AggregateModels.UlistAggregate;
using Xunit;

namespace IP.Universities.Unittests.EntityTests
{
    public class AcademicYearTests
    {
        [Theory]
        [Trait("year","new")]
        [InlineData("100")]
        [InlineData("99")]
        public void test_create_academic_year(string year)
        {
            //Given

            //When
            var academicYear = AcademicYear.FromString(year);
            //Then
            Assert.Equal(year, academicYear.Value.ToString());
        }

        [Theory]
        [Trait("year","null_value")]
        [InlineData("")]
        [InlineData(null)]
        public void test_throw_when_parameter_is_null(string value)
        {
            //Given
            Action nullValue = () => AcademicYear.FromString(value);
            //When
            var error = Assert.Throws<ArgumentNullException>(nullValue);
            //Then
            Assert.NotNull(error);
            Assert.Contains("Academic year cannot be null", error.Message);
        }

        [Theory]
        [Trait("year","format")]
        [InlineData("1000")]
        [InlineData("1")]
        [InlineData("11.1")]
        [InlineData("100.1")]
        [InlineData("ten")]
        [InlineData("一佰")]
        public void test_throw_when_parameter_is_invalid(string value)
        {
            //Given
            Action format = () => AcademicYear.FromString(value);
            //When
            var error = Assert.Throws<ArgumentException>(format);
            //Then
            Assert.NotNull(error);
            Assert.Contains("Academic year must be 2~3 digits integer", error.Message);
        }
    }
}