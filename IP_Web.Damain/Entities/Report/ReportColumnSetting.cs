using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IP_Web.Domain.Entities.Report
{
    public class ReportColumnSetting
    {
        public string ReportID { get; set; }
        public string Version { get; set; }

        private List<ReportColumn> definitions = new List<ReportColumn>();
    }
}