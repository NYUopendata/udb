using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ImportExcel.Queries.ErrorExport
{
    public class ErrorUniversityViewModel
    {
        public string UniversityKey { get; set; }

        public string UniversityType { get; set; }
        public string UniversityId { get; set; }

        public string UniversityName { get; set; }

        internal ErrorUniversityViewModel(string key, string type, string id, string name)
        {
            UniversityKey = key;
            UniversityType = type;
            UniversityId = id;
            UniversityName = name;
        }

        public static ErrorUniversityViewModel FromValue(string key, string type, string id, string name) => new ErrorUniversityViewModel(key, type, id, name);
    }
}
