using IP_Web.Domain.Helper.PageParameter;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace Media.Domain.SystemMaintainance.ServiceLayer.PageParameter
{
    public class SystemMaintainanceIdentityTypeDataParameterRequest : ParameterRequest
    {
        public string[] Year { get; set; }
        public string[] BuildType { get; set; }
        public string[] UniversityType { get; set; }
        public string[] UniversityList { get; set; }
        public string UniversityKey { get; set; }
    }
}