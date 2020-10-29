using Infrastructure.Helper.PageParameter;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IP_Web.Service.Report.PageParameter
{
    public class ReportDisplayParameters : ParameterRequest
    {
        public string ReportGroup;
        public string CollectPeriod;
        public string Status;
    }
}