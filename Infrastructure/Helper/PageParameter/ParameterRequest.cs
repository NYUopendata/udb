using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Infrastructure.Helper.PageParameter
{
    public class ParameterRequest : IParameterRequest
    {
        private int _pageSize;
        private int _pageNumber;

        /// <summary>
        /// 頁數 (1-10000)
        /// </summary>
        [Range(1, 10000, ErrorMessage = "PageSize 必須在 1 到 10000 之間")]
        public int PageSize
        {
            get => _pageSize;
            set
            {
                if (value < 1 || value > 10000)
                    throw new ArgumentOutOfRangeException(nameof(PageSize), "PageSize 必須在 1 到 10000 之間");
                _pageSize = value;
            }
        }

        /// <summary>
        /// 頁碼 (1-100000)
        /// </summary>
        [Range(1, 100000, ErrorMessage = "PageNumber 必須在 1 到 100000 之間")]
        public int PageNumber
        {
            get => _pageNumber;
            set
            {
                if (value < 1 || value > 100000)
                    throw new ArgumentOutOfRangeException(nameof(PageNumber), "PageNumber 必須在 1 到 100000 之間");
                _pageNumber = value;
            }
        }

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