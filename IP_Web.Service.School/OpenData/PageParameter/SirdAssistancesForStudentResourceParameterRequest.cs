using IP_Web.Damain.Helper.PageParameter;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace IP_Web.Service.School.OpenDataPageParameter
{ 

	public class SirdAssistancesForStudentResourceParameterRequest : ParameterRequest
    {
        public string[] Year { get; set; }
        public string[] BuildType { get; set; }
        public string[] UniversityType { get; set; }
        public string[] UniversityList { get; set; }

        public string UniversityKey { get; set; }
		public string UniversityId { get;  set; }
	}
}