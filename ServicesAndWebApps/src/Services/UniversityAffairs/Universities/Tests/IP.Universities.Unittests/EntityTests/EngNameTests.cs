using System;
using IP.Universities.Domain.AggregateModels.UniversityAggregate.DomainPrimitives;
using Xunit;

namespace IP.Universities.Unittests.EntityTests
{
    public class EngNameTests
    {
        [Fact]
        [Trait("english_name","new")]
        public void test_create_english_name()
        {
            //Given
            string fakeName = "National Chengchi University";
            //When
            var engName = EngName.FromString(fakeName);
            //Then
            Assert.Equal(fakeName,engName);
        }

        [Theory]
        [Trait("english_name","null_or_empty")]
        [InlineData("")]
        [InlineData(null)]
        public void test_throw_when_name_is_null_or_empty(string name)
        {
            //Given
            Action createEngName = ()=>EngName.FromString(name);
            //When
            var exception = Assert.Throws<ArgumentNullException>(createEngName);
            //Then
            Assert.Contains("English name cannot be null", exception.Message);
        }

        [Theory]
        [Trait("english_name","english")]
        [InlineData("University @dda")]
        [InlineData("私立test's university")]
        public void test_throw_when_name_contain_non_english_charaters(string name)
        {
            //Given
            Action createEngName = () => EngName.FromString(name);
            //When
            var exception = Assert.Throws<ArgumentException>(createEngName);
            //Then
            Assert.Contains("English Name cannot be have anther characters", exception.Message);
        }
    }
}