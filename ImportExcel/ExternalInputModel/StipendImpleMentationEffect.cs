using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ImportExcel.ExternalInputModel
{
    public class StipendImpleMentationEffect
    {
        public string IMPLEMENTATION_EFFECT_KEY { get; set; }
        public int IMPLEMENTATION_EFFECT_SERIAL_KEY { get; set; }
        public string YEAR { get; set; }
        public string SEMESTER { get; set; }
        public string RPT_MST_KEY { get; set; }
        public string UNIVERSITY_ID { get; set; }
        public string UNIVERSITY_NAME { get; set; }
        public string UNIVERSITY_KEY { get; set; }
        public string SUPPORT { get; set; }
        public string CONTRACT { get; set; }
        public int ATTENDANCES { get; set; }
        public int MONEY { get; set; }
        public decimal HOUR { get; set; }
    }
}
