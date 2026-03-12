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

        /// <summary>
        /// 測試目標：確認一般分頁 validator 允許邊界頁碼與 allowlist 每頁筆數。
        /// </summary>
        [Theory]
        [InlineData(1, 0)]
        [InlineData(1, 10)]
        [InlineData(1, 50)]
        [InlineData(1, 100)]
        [InlineData(100000, 10)]
        public void ReportPagingParameterValidator_should_accept_boundary_allowlist_values(int pageNumber, int pageSize)
        {
            var validator = new ReportPagingParameterValidator();
            var parameter = new ParameterRequest
            {
                PageNumber = pageNumber,
                PageSize = pageSize
            };

            var result = validator.Valid(parameter);

            Assert.True(result.IsValid);
        }

        /// <summary>
        /// 測試目標：確認一般分頁 validator 會以目前完整錯誤訊息拒絕非法頁碼與非法每頁筆數。
        /// </summary>
        [Theory]
        [InlineData(0, 10, "頁碼無效（必須為 1 到 100000 之間）")]
        [InlineData(-1, 10, "頁碼無效（必須為 1 到 100000 之間）")]
        [InlineData(1, -1, "每頁筆數無效（僅允許 0、10、50、100）")]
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

        /// <summary>
        /// 測試目標：確認 TourCard validator 允許 AuditStatus allowlist 中的合法值。
        /// </summary>
        [Theory]
        [InlineData(null)]
        [InlineData("")]
        [InlineData("Y")]
        [InlineData("N")]
        public void TourCardParameterValidator_should_accept_allowed_audit_status_values(string auditStatus)
        {
            var validator = new TourCardParameterValidator();
            var parameter = new TourParameterRequest
            {
                PageNumber = 0,
                PageSize = 0,
                AuditStatus = auditStatus
            };

            var result = validator.Valid(parameter);

            Assert.True(result.IsValid);
        }

        /// <summary>
        /// 測試目標：確認 TourCard validator 僅拒絕不在 AuditStatus allowlist 的值。
        /// </summary>
        [Theory]
        [InlineData(0, 0, "A", "AuditStatus 無效（僅允許 Y 或 N）")]
        [InlineData(0, 0, "y", "AuditStatus 無效（僅允許 Y 或 N）")]
        [InlineData(0, 0, " ", "AuditStatus 無效（僅允許 Y 或 N）")]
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
        public void FormDataRequestPagingValidator_should_accept_unspecified_page_size_when_page_number_is_valid()
        {
            var validator = new FormDataRequestPagingValidator();
            var parameter = new FormDataRequest
            {
                PageNumber = 1,
                PageSize = 0
            };

            var result = validator.Valid(parameter);

            Assert.True(result.IsValid);
        }

        /// <summary>
        /// 測試目標：確認 FormDataRequestPagingValidator 允許合法的分頁 allowlist 邊界值。
        /// </summary>
        [Theory]
        [InlineData(1, 10)]
        [InlineData(1, 50)]
        [InlineData(1, 100)]
        [InlineData(100000, 10)]
        public void FormDataRequestPagingValidator_should_accept_boundary_allowlist_values(int pageNumber, int pageSize)
        {
            var validator = new FormDataRequestPagingValidator();
            var parameter = new FormDataRequest
            {
                PageNumber = pageNumber,
                PageSize = pageSize
            };

            var result = validator.Valid(parameter);

            Assert.True(result.IsValid);
        }

        /// <summary>
        /// 測試目標：確認 FormDataRequestPagingValidator 會拒絕通過驗證但無法安全呼叫 AsPagination 的頁碼。
        /// </summary>
        [Fact]
        public void FormDataRequestPagingValidator_should_reject_zero_page_number()
        {
            var validator = new FormDataRequestPagingValidator();
            var parameter = new FormDataRequest
            {
                PageNumber = 0,
                PageSize = 0
            };

            var result = validator.Valid(parameter);

            Assert.False(result.IsValid);
            Assert.Contains(result.Errors, x => x.Message == "分頁參數無效（頁碼必須 1..100000，每頁筆數僅允許 0、10、50、100）");
        }

        /// <summary>
        /// 測試目標：確認 FormDataRequestPagingValidator 會拒絕不在 allowlist 的每頁筆數與超出範圍頁碼。
        /// </summary>
        [Theory]
        [InlineData(1, 1)]
        [InlineData(1, 101)]
        [InlineData(100001, 10)]
        public void FormDataRequestPagingValidator_should_reject_invalid_boundary_values(int pageNumber, int pageSize)
        {
            var validator = new FormDataRequestPagingValidator();
            var parameter = new FormDataRequest
            {
                PageNumber = pageNumber,
                PageSize = pageSize
            };

            var result = validator.Valid(parameter);

            Assert.False(result.IsValid);
            Assert.Contains(result.Errors, x => x.Message == "分頁參數無效（頁碼必須 1..100000，每頁筆數僅允許 0、10、50、100）");
        }

        /// <summary>
        /// 測試目標：確認匯出 validator 允許匯出專用頁碼與每頁筆數邊界值，且接受合法 AuditStatus。
        /// </summary>
        [Theory]
        [InlineData(0, 0, null)]
        [InlineData(0, 10, "Y")]
        [InlineData(1, 50, "N")]
        [InlineData(100000, 100, "")]
        public void ExportParameterValidator_should_accept_boundary_allowlist_values(int pageNumber, int pageSize, string auditStatus)
        {
            var validator = new ExportParameterValidator();
            var parameter = new ParameterRequest
            {
                PageNumber = pageNumber,
                PageSize = pageSize,
                AuditStatus = auditStatus
            };

            var result = validator.Valid(parameter);

            Assert.True(result.IsValid);
        }

        /// <summary>
        /// 測試目標：確認匯出 validator 會拒絕非法頁碼、非法每頁筆數與非法 AuditStatus。
        /// </summary>
        [Theory]
        [InlineData(-1, 0, "", "頁碼無效（必須為 0 到 100000 之間）")]
        [InlineData(0, 1, "", "每頁筆數無效（僅允許 0、10、50、100）")]
        [InlineData(0, 0, "A", "AuditStatus 無效（僅允許 Y 或 N）")]
        public void ExportParameterValidator_should_reject_invalid_boundary_values(int pageNumber, int pageSize, string auditStatus, string expectedMessage)
        {
            var validator = new ExportParameterValidator();
            var parameter = new ParameterRequest
            {
                PageNumber = pageNumber,
                PageSize = pageSize,
                AuditStatus = auditStatus
            };

            var result = validator.Valid(parameter);

            Assert.False(result.IsValid);
            Assert.Contains(result.Errors, x => x.Message == expectedMessage);
        }
    }
}
