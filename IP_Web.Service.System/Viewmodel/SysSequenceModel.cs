using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IP_Web.Service.System.ViewModel
{
    public class SysSequenceModel
    {
        public string ID { get; set; }
        public string DESCRIPTION { get; set; }
        public Nullable<long> NOW_VALUE { get; set; }
        public Nullable<int> START_VAL { get; set; }
        public Nullable<long> MAX_VAL { get; set; }
        public Nullable<int> ID_LEN { get; set; }
    }
}
