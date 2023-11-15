using Infrastructure.Helper.PageParameter;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace IP_Web.Domain.Student.ServiceLayer.PageParameter
{
    public class StatSuspendStudent_NewParameterRequest : ParameterRequest
    {
        /// <summary>
        /// 學年度
        /// </summary>
        public string[] Year { get; set; }

        /// <summary>
        /// 學期
        /// </summary>
        public string[] Semester { get; set; }

        /// <summary>
        /// 設立別
        /// </summary>
        public string[] BuildType { get; set; }

        /// <summary>
        /// 學校類別
        /// </summary>
        public string[] UniversityType { get; set; }

        /// <summary>
        /// 學校清單
        /// </summary>
        public string[] UniversityList { get; set; }

        public string UniversityKey { get; set; }

        /// <summary>
        /// 國際標準學科分類
        /// </summary>
        public string IscedId { get; set; }

        public string EduSystemId { get; set; }

        /// <summary>
        /// 學系名稱
        /// </summary>
        public string DepartmentName { get; set; }

        /// <summary>
        /// 學制
        /// </summary>
        public string[] EduSystem { get; set; }

        /// <summary>
        /// 性別
        /// </summary>
        public string[] Gender { get; set; }

        public string UniversityId { get; set; }
    }
}