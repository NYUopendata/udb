using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IP_Web.Domain.Helper.PageParameter
{
    public abstract class ParameterRequest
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
}