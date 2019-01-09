using IP_Web.Damain.Helper.Domain.Interface;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IP_Web.Damain.Entities.Ulist
{
    public class UniversityProfile
    {
        public string ProfileKey { get; set; }

        /// <summary>
        /// 期數
        /// </summary>
        public string Period { get; set; }

        public string UniversityKey { get; set; }

        /// <summary>
        /// 學校網址
        /// </summary>
        public string WebAddress { get; set; }

        /// <summary>
        /// 學校簡史
        /// </summary>
        public string Introduction { get; set; }
    }
}