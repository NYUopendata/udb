using Infrastructure.Helper.Validation.Specifications;
using Infrastructure.WebExtension.Form;
using Infrastructure.WebExtension.Form.Specifications;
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
        [InlineData("true")]
        [InlineData("123")]
        [InlineData("\"text\"")]
        public void JsonParameterFormatSpecification_should_reject_invalid_json(string parameter)
        {
            var specification = new JsonParameterFormatSpecification();

            var actual = specification.IsSatisfiedBy(parameter);

            Assert.False(actual);
        }

        [Theory]
        [InlineData("{}")]
        [InlineData("{\"PageNumber\":0,\"PageSize\":0}")]
        [InlineData("{\"Filter\":{\"PageNumber\":1}}")]
        public void JsonParameterFormatSpecification_should_accept_valid_json(string parameter)
        {
            var specification = new JsonParameterFormatSpecification();

            var actual = specification.IsSatisfiedBy(parameter);

            Assert.True(actual);
        }

        /// <summary>
        /// 測試目標：確認 JSON 規則會拒絕合法 JSON 但非 object 的輸入型別。
        /// </summary>
        [Theory]
        [InlineData("[]")]
        [InlineData("[1,2,3]")]
        [InlineData("null")]
        public void JsonParameterFormatSpecification_should_reject_non_object_json(string parameter)
        {
            var specification = new JsonParameterFormatSpecification();

            var actual = specification.IsSatisfiedBy(parameter);

            Assert.False(actual);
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

        /// <summary>
        /// 測試目標：確認匯出頁碼規則允許 0 與 1..100000 的邊界值。
        /// </summary>
        [Theory]
        [InlineData(0, true)]
        [InlineData(1, true)]
        [InlineData(100000, true)]
        [InlineData(-1, false)]
        [InlineData(100001, false)]
        public void ExportPageNumberRangeSpecification_should_match_boundary_values(int pageNumber, bool expected)
        {
            var specification = new ExportPageNumberRangeSpecification();
            var request = new Infrastructure.Helper.PageParameter.ParameterRequest
            {
                PageNumber = pageNumber
            };

            var actual = specification.IsSatisfiedBy(request);

            Assert.Equal(expected, actual);
        }

        /// <summary>
        /// 測試目標：確認匯出每頁筆數規則僅允許 0、10、50、100。
        /// </summary>
        [Theory]
        [InlineData(0, true)]
        [InlineData(10, true)]
        [InlineData(50, true)]
        [InlineData(100, true)]
        [InlineData(1, false)]
        [InlineData(101, false)]
        [InlineData(-1, false)]
        public void ExportPageSizeRangeSpecification_should_match_allowlist(int pageSize, bool expected)
        {
            var specification = new ExportPageSizeRangeSpecification();
            var request = new Infrastructure.Helper.PageParameter.ParameterRequest
            {
                PageSize = pageSize
            };

            var actual = specification.IsSatisfiedBy(request);

            Assert.Equal(expected, actual);
        }

        /// <summary>
        /// 測試目標：確認 AuditStatus allowlist 僅接受空值、Y、N。
        /// </summary>
        [Theory]
        [InlineData(null, true)]
        [InlineData("", true)]
        [InlineData("Y", true)]
        [InlineData("N", true)]
        [InlineData("A", false)]
        [InlineData("y", false)]
        [InlineData(" ", false)]
        public void AuditStatusAllowedSpecification_should_match_allowlist(string auditStatus, bool expected)
        {
            var specification = new AuditStatusAllowedSpecification();
            var request = new Infrastructure.Helper.PageParameter.ParameterRequest
            {
                AuditStatus = auditStatus
            };

            var actual = specification.IsSatisfiedBy(request);

            Assert.Equal(expected, actual);
        }

        /// <summary>
        /// 測試目標：確認 FormDataRequest 分頁規則僅接受 1..100000 且 PageSize 符合 allowlist。
        /// </summary>
        [Theory]
        [InlineData(0, 0, false)]
        [InlineData(1, 0, true)]
        [InlineData(1, 10, true)]
        [InlineData(1, 50, true)]
        [InlineData(1, 100, true)]
        [InlineData(1, 1, false)]
        [InlineData(100001, 10, false)]
        public void FormDataRequestPagingRangeSpecification_should_match_paging_constraints(int pageNumber, int pageSize, bool expected)
        {
            var specification = new FormDataRequestPagingRangeSpecification();
            var request = new FormDataRequest
            {
                PageNumber = pageNumber,
                PageSize = pageSize
            };

            var actual = specification.IsSatisfiedBy(request);

            Assert.Equal(expected, actual);
        }
    }
}
