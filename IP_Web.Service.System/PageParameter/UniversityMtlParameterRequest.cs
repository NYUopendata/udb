using Infrastructure.Helper.PageParameter;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IP_Web.Service.System.PageParameter
{
    public class  UniversityMtlParameterRequest : ParameterRequest
    {
        public string[] UniversityType { get; set; }

        public string BuildType { get; set; }

        public string UniversityState { get; set; }

        public string StatUniversityId { get; set; }
    }
}
