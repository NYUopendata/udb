using IP_Web.ReportBase.Interface;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IP_Web.ReportBase.DataRequest
{
    public class FormDataRequest : IFormDataRequest
    {
        public FormDataRequest()
        {
            ValueList = new Dictionary<string, object>();
        }

        public string PrimaryKey { get; set; }

        public string MasterPrimaryKey { get; set; }

        public string DetialPrimaryKey { get; set; }

        public int PageNumber { get; set; }

        public int PageSize { get; set; }

        public Dictionary<string, object> ValueList { get; set; }

        public string FilterParameters { get; set; }
    }
}