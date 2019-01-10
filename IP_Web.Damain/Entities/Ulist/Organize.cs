using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IP_Web.Domain.Entities.Ulist
{
    public abstract class Organize : BaseEntity
    {
        public string OrganizeKey { get; set; }

        /// <summary>
        /// 父階單位代碼
        /// </summary>
        public string FatherOrganId { get; set; }

        /// <summary>
        /// 單位代碼
        /// </summary>
        public string OrganId { get; set; }

        /// <summary>
        /// 外部資料庫單位代碼
        /// </summary>
        public string ExternalOrganId { get; set; }

        /// <summary>
        /// 單位名稱
        /// </summary>
        public string OrganName { get; set; }

        /// <summary>
        /// 單位種類
        /// </summary>
        public string OrganCategory { get; set; }

        /// <summary>
        /// 單位型態
        /// </summary>
        public string OrganType { get; set; }

        /// <summary>
        /// 單位層級
        /// </summary>
        public string OrganLevel { get; set; }

        private readonly List<SchoolSystem> _SchoolSystem = new List<SchoolSystem>();

        /// <summary>
        /// 學制清單
        /// </summary>
        public List<SchoolSystem> SchoolSystemList => _SchoolSystem;
    }

    public enum OrganizeCategory
    {
        Administrations, Centres, Colleges, Departments
    }

    public enum OrganType
    {
        Admin, Science, Other
    }
}