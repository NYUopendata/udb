using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using Infrastructure.Helper.PageParameter;

namespace IP_Web.Domain.Student.ServiceLayer.PageParameter
{
    public class StatDropOutStudent_NewParameterRequest : ParameterRequest
    {
        public string[] Year { get; set; }
        public string[] Semester { get; set; }
        public string[] BuildType { get; set; }
        public string[] UniversityType { get; set; }
        public string[] UniversityList { get; set; }
        public string UniversityKey { get; set; }

        /// <summary>
        /// 國際標準學科分類
        /// </summary>
        public string IscedId { get; set; }

        public string EduSystemId { get; set; }
        public string DepartmentName { get; set; }
        public string[] EduSystem { get; set; }

        public string[] Gender { get; set; }
        public string UniversityId { get; set; }
    }
}