using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IP_Web.Damain.Entities.Report
{
    public class ReportSource
    {
        public string ReportID { get; set; }
        public string SourceID { get; set; }

        private List<Contact> contacts = new List<Contact>();

        private readonly List<StatisticsReport> _SourceItems = new List<StatisticsReport>();
    }
}