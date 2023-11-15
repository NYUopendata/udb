using Infrastructure.Helper.PageParameter;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IP_Web.Service.System.PageParameter
{
    public class UserParameterRequest: ParameterRequest
    {
        public string Authority { get; set; }

        public string[] UserGroupList { get; set; }


        public string UserName { get; set; }
    }
}
