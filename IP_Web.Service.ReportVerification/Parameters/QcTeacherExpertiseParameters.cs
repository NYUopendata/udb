using Infrastructure.Helper.PageParameter;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IP_Web.Service.ReportVerification.Parameters
{
    public class QcTeacherExpertiseParameters: ParameterRequest
    {
        public string Token { get; set; }
        public string Status { get; set; }
    }
}
