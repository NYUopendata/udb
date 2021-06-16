using System.Data.SqlTypes;
using System;
using IP.Universities.Domain.AggregateModels.UniversityAggregate.DomainPrimitives;
using Xunit;

namespace IP.Universities.Unittests.EntityTests
{
    public class ChtNameTests
    {

        [Theory]
        [Trait("chinese_name","chinese")]
        [InlineData("國立政治大學")]
        [InlineData("私立南臺科技大學")]
        public void test_crate_cht_name(string name)
        {
            //Given
            var chinese = ChtName.FromString(name);
            //When

            //Then
            Assert.Equal(name, chinese);
        }

        [Theory]
        [Trait("chinese_name","null_or_empty")]
        [InlineData("")]
        [InlineData(null)]
        public void test_throw_when_name_is_null_or_empty(string name)
        {
            //Given
            Action createChtName = () => ChtName.FromString(name);
            //When
            ArgumentNullException exception = Assert.Throws<ArgumentNullException>(createChtName);
            //Then
            Assert.NotNull(exception);
            Assert.Contains("chinese name cannot be null", exception.Message);
        }

        [Theory]
        [Trait("chinese_name","chinese")]
        [InlineData("國立Test大學")]
        [InlineData("National Chengchi University")]
        public void test_throw_when_name_contain_non_chinese_characters(string name)
        {
            //Given
            Action createChtName = () => ChtName.FromString(name);
            //When
            ArgumentException exception = Assert.Throws<ArgumentException>(createChtName);
            //Then
            Assert.Contains("Chinese Name cannot be have another characters", exception.Message);
        }
    }
}