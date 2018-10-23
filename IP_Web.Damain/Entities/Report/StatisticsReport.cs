using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IP_Web.Damain.Entities.Report
{
    public class StatisticsReport
    {
        public string ReportID { get; set; }
        public string ReportGroup { get; set; }
        public string ReportName { get; set; }
        public string OrganId { get; set; }
        public string OrganName { get; set; }
        public int ReportSeq { get; set; }
        public bool IsPublished { get; set; }
        private int _columnCount { get; set; }

        private readonly ReportColumnSetting _ColumnSetting = new ReportColumnSetting();
        public ReportColumnSetting ColumnSetting => _ColumnSetting;

        private List<ReportSource> source = new List<ReportSource>();
    }
}