using IP.Universities.Domain.AggregateModels.Shared;
using Xunit;

namespace IP.Universities.Unittests.EntityTests
{
    public class ExternalIdTests
    {
        [Theory]
        [Trait("external_id","new")]
        [InlineData("1235")]
        [InlineData("de34121")]
        public void test_new_ExternalId(string id)
        {
            //Given
            var externalId = ExternalId.FromString(id);
            //When
            externalId.Validate();
            //Then
            Assert.Equal(id, externalId);
        }

        [Theory]
        [Trait("external_id","null")]
        [InlineData("")]
        [InlineData(null)]
        public void test_default_value_when_external_id_is_null(string id)
        {
            //Given
            var noId = ExternalId.FromString(id);
            //When
            noId.Validate();
            //Then
            Assert.Equal("-", noId);
        }

        [Fact]
        [Trait("external_id","default")]
        public void test_default_value_when_no_id()
        {
            //Given
            var defaultId = ExternalId.NoId();
            //When
            defaultId.Validate();
            //Then
            Assert.Equal("-", defaultId);
        }
    }
}