using Infrastructure.Helper.Validation.Specifications;
using Xunit;

namespace OpenInfoUnitTestProject.Validators
{
    public class RequestSpecifications_Spec
    {
        [Theory]
        [InlineData(null)]
        [InlineData("")]
        [InlineData("   ")]
        public void JsonParameterFormatSpecification_should_reject_empty_input(string parameter)
        {
            var specification = new JsonParameterFormatSpecification();

            var actual = specification.IsSatisfiedBy(parameter);

            Assert.False(actual);
        }

        [Theory]
        [InlineData("{")]
        [InlineData("not-json")]
        [InlineData("[1,")]
        public void JsonParameterFormatSpecification_should_reject_invalid_json(string parameter)
        {
            var specification = new JsonParameterFormatSpecification();

            var actual = specification.IsSatisfiedBy(parameter);

            Assert.False(actual);
        }

        [Theory]
        [InlineData("{}")]
        [InlineData("[]")]
        [InlineData("{\"PageNumber\":0,\"PageSize\":0}")]
        public void JsonParameterFormatSpecification_should_accept_valid_json(string parameter)
        {
            var specification = new JsonParameterFormatSpecification();

            var actual = specification.IsSatisfiedBy(parameter);

            Assert.True(actual);
        }

        [Theory]
        [InlineData("xlsx")]
        [InlineData("XLSX")]
        [InlineData("ods")]
        [InlineData("csv")]
        public void ExportFileTypeAllowedSpecification_should_accept_supported_types(string fileType)
        {
            var specification = new ExportFileTypeAllowedSpecification();

            var actual = specification.IsSatisfiedBy(fileType);

            Assert.True(actual);
        }

        [Theory]
        [InlineData(null)]
        [InlineData("")]
        [InlineData("   ")]
        [InlineData("pdf")]
        [InlineData("txt")]
        public void ExportFileTypeAllowedSpecification_should_reject_unsupported_types(string fileType)
        {
            var specification = new ExportFileTypeAllowedSpecification();

            var actual = specification.IsSatisfiedBy(fileType);

            Assert.False(actual);
        }
    }
}
