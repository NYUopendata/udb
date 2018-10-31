using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IP_Web.Damain.Entities.Ulist
{
    public class Department : Organize
    {
        /// <summary>
        /// 國際標準學科代碼
        /// </summary>
        public string IscedId { get; set; }

        /// <summary>
        /// 統計處代碼
        /// </summary>
        public string StatDepartmentId { get; set; }

        private readonly List<SchoolSystem> _SchoolSystem = new List<SchoolSystem>();

        /// <summary>
        /// 學制清單
        /// </summary>
        public List<SchoolSystem> SchoolSystemList => _SchoolSystem;
    }
}