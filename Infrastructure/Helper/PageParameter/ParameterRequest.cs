using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Infrastructure.Helper.PageParameter
{
    public class ParameterRequest : IParameterRequest
    {
        /// <summary>
        /// 頁數
        /// </summary>
        public int PageSize { get; set; }

        /// <summary>
        /// 頁碼
        /// </summary>
        public int PageNumber { get; set; }

        /// <summary>
        /// 匯出格式
        /// </summary>
        public string ExportType { get; set; }

        /// <summary>
        /// 檢核狀態
        /// </summary>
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