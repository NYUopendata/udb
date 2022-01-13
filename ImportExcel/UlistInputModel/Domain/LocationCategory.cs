using ImportExcel.Kernal;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ImportExcel.UlistInputModel.Domain
{
    public class LocationCategory : Enumeration
    {
        public static LocationCategory Main = new LocationCategory(1, nameof(Main).ToLowerInvariant());
        public static LocationCategory Branch = new LocationCategory(2, nameof(Branch).ToLowerInvariant());
        public static LocationCategory Partition = new LocationCategory(3, nameof(Partition).ToLowerInvariant());
        public static LocationCategory Campus = new LocationCategory(4, nameof(Campus).ToLowerInvariant());
        public LocationCategory(int id, string name) : base(id, name)
        {
        }
    }
}
