using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IP_Web.Domain.Research.Kernal
{
    public class ResearchReportContext:DbContext
    {
        public const string DEFAULT_SCHEMA = "ResearchReport";

        public DbSet<SIRD_INTELLECTUAL_PROPERTY_STATISTICS> IntellectualPropertyStatics { get; set; }

    }
    public  class SIRD_INTELLECTUAL_PROPERTY_STATISTICS
    {
        public int RPT_SEQ { get; set; }
        public string INTELLECTUAL_KEY { get; set; }
        public int INTELLECTUAL_SERIAL_KEY { get; set; }
        public string DATA_SOURCE { get; set; }
        public int YEAR { get; set; }
        public string UNIVERSITY_KEY { get; set; }
        public string ORGANIZE { get; set; }
        public decimal DOLLAR { get; set; }
        public string HAVE_DATA { get; set; }
        public string ACTIVE { get; set; }
        public string TRX_DATE { get; set; }
        public string TRX_USER_KEY { get; set; }
        public int TRX_USER_SERIAL_KEY { get; set; }
        public string KIND { get; set; }
        public string COMMENT { get; set; }
    }
}
