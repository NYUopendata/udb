using Infrastructure.Entity;
using IP_Web.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IP_Web.Domain.UniversityMaterial
{
    public class SchoolSystem : BaseEntity
    {
        public string OrganizeKey { get; set; }

        /// <summary>
        /// 外部資料庫學制代碼
        /// </summary>
        public string ExtenalSchoolSystemId { get; set; }

        /// <summary>
        /// 學制代碼
        /// </summary>
        public string SchoolSystemId { get; set; }

        /// <summary>
        /// 學制名稱
        /// </summary>
        public string SchoolSystemName { get; set; }

        /// <summary>
        /// 班別名稱
        /// </summary>
        public string ClassName { get; set; }

        /// <summary>
        /// 停招狀態
        /// </summary>
        public string Status { get; set; }

        //public string Degree { get; set; }
        /// <summary>
        /// 最高畢業學分
        /// </summary>
        public decimal MaxRequiredCredit { get; set; }

        /// <summary>
        /// 畢業學分
        /// </summary>
        public decimal RequiredCredit { get; set; }

        /// <summary>
        /// 最高修業年限
        /// </summary>
        public decimal MaxRequiredYear { get; set; }

        /// <summary>
        /// 修業年限
        /// </summary>
        public decimal RequiredYear { get; set; }

        /// <summary>
        /// 備註
        /// </summary>
        public string Remark { get; set; }
    }
}