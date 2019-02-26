using IP_Web.Domain.Helper.Validation;
using IP_Web.Domain.Helper.Validation.Interface;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IP_Web.Domain.UniversityMaterial
{
    /// <summary>
    /// ValueObject
    /// </summary>
    public class UniversityHistory
    {
        /// <summary>
        /// 統計處學校代碼
        /// </summary>
        public string UniversityKey { get; set; }

        /// <summary>
        /// 沿革類型
        /// </summary>
        public string MileStone { get; set; }

        /// <summary>
        /// 日期
        /// </summary>
        public string Date { get; set; }

        /// <summary>
        /// 備註
        /// </summary>
        public string Remark { get; set; }
    }
}