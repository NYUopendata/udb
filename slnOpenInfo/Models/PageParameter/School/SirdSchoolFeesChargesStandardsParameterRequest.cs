using IP_Web.ReportBase.DataRequest;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace OpenData.Models.PageParameter.School
{
    public class SirdSchoolFeesChargesStandardsParameterRequest : ParameterRequest
    {
        public string[] Year { get; set; }
        //public string[] Semester { get; set; }
        public string[] BuildType { get; set; }
        public string[] UniversityType { get; set; }
        public string[] UniversityList { get; set; }
     
        public string UniversityKey { get; set; }

        //public string IscedId { get; set; }
        //public string EduSystemId { get; set; }
        //public string DepartmentName { get; set; }
        //public string[] EduSystem { get; set; }
    }
}