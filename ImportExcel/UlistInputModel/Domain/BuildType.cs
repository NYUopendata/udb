using ImportExcel.Kernal;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ImportExcel.UlistInputModel.Domain
{
    public class BuildType : Enumeration
    {
        public static BuildType Public = new BuildType(1, nameof(Public).ToLowerInvariant());
        public static BuildType Private = new BuildType(2, nameof(Private).ToLowerInvariant());
        public BuildType(int id, string name) : base(id, name)
        {

        }
    }
}
