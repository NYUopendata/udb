using Infrastructure.Helper.PageParameter;
using Infrastructure.WebExtension.Form;
using OpenData.Validators;
using Xunit;

namespace OpenInfoUnitTestProject.Validators
{
    public class RequestValidators_Spec
    {
        [Fact]
        public void ReportPagingParameterValidator_should_accept_positive_paging_values()
        {
            var validator = new ReportPagingParameterValidator();
            var parameter = new ParameterRequest
            {
                PageNumber = 1,
                PageSize = 10
            };

            var result = validator.Valid(parameter);

            Assert.True(result.IsValid);
        }

        [Theory]
        [InlineData(0, 10, "頁碼無效")]
        [InlineData(-1, 10, "頁碼無效")]
        [InlineData(1, 0, "每頁筆數無效")]
        [InlineData(1, -1, "每頁筆數無效")]
        public void ReportPagingParameterValidator_should_reject_invalid_paging_values(int pageNumber, int pageSize, string expectedMessage)
        {
            var validator = new ReportPagingParameterValidator();
            var parameter = new ParameterRequest
            {
                PageNumber = pageNumber,
                PageSize = pageSize
            };

            var result = validator.Valid(parameter);

            Assert.False(result.IsValid);
            Assert.Contains(result.Errors, x => x.Message == expectedMessage);
        }

        [Fact]
        public void TourCardParameterValidator_should_accept_zero_as_unspecified_paging()
        {
            var validator = new TourCardParameterValidator();
            var parameter = new TourParameterRequest
            {
                PageNumber = 0,
                PageSize = 0,
                AuditStatus = "N"
            };

            var result = validator.Valid(parameter);

            Assert.True(result.IsValid);
        }

        [Theory]
        [InlineData(-1, 0, "N", "頁碼無效")]
        [InlineData(0, -1, "N", "每頁筆數無效")]
        [InlineData(0, 0, "Y", "檢核狀態無效")]
        [InlineData(0, 0, "A", "檢核狀態無效")]
        public void TourCardParameterValidator_should_reject_invalid_values(int pageNumber, int pageSize, string auditStatus, string expectedMessage)
        {
            var validator = new TourCardParameterValidator();
            var parameter = new TourParameterRequest
            {
                PageNumber = pageNumber,
                PageSize = pageSize,
                AuditStatus = auditStatus
            };

            var result = validator.Valid(parameter);

            Assert.False(result.IsValid);
            Assert.Contains(result.Errors, x => x.Message == expectedMessage);
        }

        [Fact]
        public void FormDataRequestPagingValidator_should_reject_zero_paging_values()
        {
            var validator = new FormDataRequestPagingValidator();
            var parameter = new FormDataRequest
            {
                PageNumber = 0,
                PageSize = 0
            };

            var result = validator.Valid(parameter);

            Assert.False(result.IsValid);
            Assert.Contains(result.Errors, x => x.Message == "頁碼無效");
            Assert.Contains(result.Errors, x => x.Message == "每頁筆數無效");
        }
    }
}
