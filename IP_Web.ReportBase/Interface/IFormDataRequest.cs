using IP_Web.ReportBase.DataRequest;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IP_Web.ReportBase.Interface
{
    public interface IFormDataRequest
    {
        int PageNumber { get; set; }

        int PageSize { get; set; }

        string PrimaryKey { get; set; }

        string MasterPrimaryKey { get; set; }

        string DetialPrimaryKey { get; set; }

        Dictionary<string, object> ValueList { get; set; }
        string FilterParameters { get; set; }


    }
}
