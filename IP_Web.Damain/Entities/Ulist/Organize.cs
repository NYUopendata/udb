using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IP_Web.Damain.Entities.Ulist
{
    public abstract class Organize : BaseEntity
    {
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
        public string Category { get; set; }

        /// <summary>
        /// 單位型態
        /// </summary>
        public string OrganType { get; set; }

        /// <summary>
        /// 單位層級
        /// </summary>
        public string OrganLevel { get; set; }

        /// <summary>
        /// 電話區碼
        /// </summary>
        public string AreaPhoneNumber { get; set; }

        /// <summary>
        /// 電話號碼
        /// </summary>
        public string Phone { get; set; }

        /// <summary>
        /// 分機
        /// </summary>
        public string PhoneExtension { get; set; }

        /// <summary>
        /// 傳真區碼
        /// </summary>
        public string AreaFaxNumber { get; set; }

        /// <summary>
        /// 傳真
        /// </summary>
        public string Fax { get; set; }

        /// <summary>
        /// 電子郵件
        /// </summary>
        public string Email { get; set; }

        /// <summary>
        /// 網址
        /// </summary>
        public string WebAddress { get; set; }
    }
}