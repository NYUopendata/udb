using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IP_Web.Domain.UniversityMaterial
{
    public class OrganizeContact
    {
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