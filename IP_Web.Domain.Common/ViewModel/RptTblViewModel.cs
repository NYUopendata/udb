using IP_Web.DataAccess.IP;
using System.Collections.Generic;

namespace IP_Web.Domain.Common
{
    public class RptTblViewModel
    {
        //求職登記表
        public IEnumerable<SBR_REPORT_GROUP> RPTTBL { get; set; }
    }
}