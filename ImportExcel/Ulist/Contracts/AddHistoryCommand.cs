using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ImportExcel.Ulist.Contracts
{
    public class AddHistoryCommand
    {
        public string ExternalId { get; set; }
        public string StatId { get; set; }
        public string MileStone { get; set; }
        public string Date { get; set; }
        public string Comment { get; set; }
    }
}
