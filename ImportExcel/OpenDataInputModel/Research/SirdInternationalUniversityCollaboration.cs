using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ImportExcel.OpenDataInputModel.Research
{
    public class SirdInternationalUniversityCollaboration
    {
        public SirdInternationalUniversityCollaboration()
        {
            CollaborationItemList = new List<CollaborationItem>();
        }

        public string DataSource { get; set; }

        public string Year { get; set; }

        public string UniversityId { get; set; }

        public string UniversityName { get; set; }

        public string UniversityKey { get; set; }

        public string NationId { get; set; }

        public List<CollaborationItem> CollaborationItemList { get; set; }
    }

    public class CollaborationItem
    {
        public string Item { get; set; }

        public int Count { get; set; }

        public string NT { get; set; }
    }
}