using IP_Web.Domain.Form.Interface;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IP_Web.Domain.Form.FormInfo
{
    public class ReadOnlyFormInfo : IReadOnlyFormInfo
    {
        public string ControllerName { get; set; }

        public string RptType { get; set; }

        public string FormName { get; set; }

        public string DisplayForm { get; set; }

        public string FilterForm { get; set; }
    }
}