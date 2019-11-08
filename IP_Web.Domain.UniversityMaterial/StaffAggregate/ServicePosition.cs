using Infrastructure.Entity;
using IP_Web.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IP_Web.Domain.UniversityMaterial
{
    public class ServicePosition : BaseEntity
    {
        public string OrganKey { get; set; }

        /// <summary>
        /// 單位代碼
        /// </summary>
        public string OrganId { get; set; }

        /// <summary>
        /// 員工代碼
        /// </summary>
        public string StaffId { get; set; }

        /// <summary>
        ///職稱
        /// </summary>
        public string JobTitle { get; set; }

        /// <summary>
        /// 是否代理
        /// </summary>
        public string IsAgent { get; set; }

        /// <summary>
        /// 代理人姓名
        /// </summary>
        public string AgentName { get; set; }

        /// <summary>
        /// 公務電話區碼
        /// </summary>
        public string AreaPhoneNumber { get; set; }

        /// <summary>
        /// 電話號碼
        /// </summary>
        public string Phone { get; set; }

        /// <summary>
        /// 公務傳真區碼
        /// </summary>
        public string AreaFaxNumber { get; set; }

        /// <summary>
        /// 傳真號碼
        /// </summary>
        public string Fax { get; set; }

        /// <summary>
        /// 公務電子郵件
        /// </summary>
        public string Email { get; set; }
    }
}