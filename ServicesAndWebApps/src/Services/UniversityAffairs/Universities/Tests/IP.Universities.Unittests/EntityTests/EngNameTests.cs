using System;
using IP.Universities.Domain.AggregateModels.Shared;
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
            engName.Validate();
            //Then
            Assert.Equal(fakeName,engName);
        }

        [Theory]
        [Trait("english_name","default")]
        [InlineData("")]
        [InlineData(null)]
        public void test_default_value_when_name_is_null_or_empty(string name)
        {
            //Given
            var defaultName = EngName.NoName();
            var noName=EngName.FromString(name);
            //When
            noName.Validate();
            //Then
            Assert.Equal(defaultName.Value, noName.Value);
        }

        [Theory]
        [Trait("english_name","english")]
        [InlineData("University @dda")]
        [InlineData("私立test's university")]
        public void test_throw_when_name_contain_non_english_characters(string name)
        {
            //Given
            var wrong =EngName.FromString(name);
            Action validate = () => wrong.Validate();
            //When
            var exception = Assert.Throws<ArgumentException>(validate);
            //Then
            Assert.Contains("English Name cannot be have another characters", exception.Message);
        }
    }
}