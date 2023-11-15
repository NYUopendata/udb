using Infrastructure.Helper.PageParameter;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace IP_Web.Domain.School.ServiceLayer.PageParameter
{
    public class SirdRegularAdjunctTeacherRatioParameterRequest : ParameterRequest
    {
        public string[] Year { get; set; }

        public string[] Semester { get; set; }

        public string[] BuildType { get; set; }
        public string[] UniversityType { get; set; }
        public string[] UniversityList { get; set; }

        public string UniversityKey { get; set; }

        public string IscedId { get; set; }
        public string EduSystemId { get; set; }
        public string DepartmentName { get; set; }
        public string[] EduSystem { get; set; }

        public string[] SubjectCategory { get; set; }
        public string[] CourseCategory { get; set; }
    }
}