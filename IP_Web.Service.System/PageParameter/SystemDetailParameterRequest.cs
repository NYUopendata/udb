using Infrastructure.Helper.PageParameter;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IP_Web.Service.System.PageParameter
{
    public class SystemDetailParameterRequest: ParameterRequest
    {
        public string UniversityType { get; set; }
        public string[] LevelList { get; set; }
    }
}
