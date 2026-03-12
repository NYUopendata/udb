using System;
using System.ComponentModel.DataAnnotations;

namespace Infrastructure.Helper.PageParameter
{
    public class ParameterRequest : IParameterRequest
    {
        public const int MaxPageSize = 10000;
        public const int MaxPageNumber = 100000;
        public static readonly int[] AllowedPagingPageSizes = { 10, 50, 100 };

        public static bool IsAllowedPagingPageSize(int pageSize)
        {
            return pageSize == 0 || Array.IndexOf(AllowedPagingPageSizes, pageSize) >= 0;
        }

        /// <summary>
        /// 每頁筆數（0 代表未指定）
        /// </summary>
        public int PageSize { get; set; }

        /// <summary>
        /// 頁碼（0 代表未指定）
        /// </summary>
        public int PageNumber { get; set; }

        /// <summary>
        /// 匯出格式
        /// </summary>
        [RegularExpression(@"^(xlsx|ods|csv|pdf)$", ErrorMessage = "不支援的匯出格式")]
        public string ExportType { get; set; }

        /// <summary>
        /// 檢核狀態
        /// </summary>
        [RegularExpression(@"^[YN]$", ErrorMessage = "無效的檢核狀態")]
        public string AuditStatus { get; set; }
    }

    public interface IParameterRequest
    {
        int PageSize { get; set; }
        int PageNumber { get; set; }

        string ExportType { get; set; }

        string AuditStatus { get; set; }
    }
}