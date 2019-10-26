using Infrastructure.Helper.PageParameter;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace IP_Web.Domain.Student.ServiceLayer.PageParameter
{
    public class SirdStudySituationInterscholasticParameterRequest : ParameterRequest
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
        public string UniversityId { get; set; }
    }
}