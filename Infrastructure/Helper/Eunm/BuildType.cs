using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Infrastructure.Helper.Eunm
{
    /// <summary>
    /// Enumeration for build type (Public/Private)
    /// </summary>
    public class BuildType : Enumeration
    {
        public static readonly BuildType Public = new BuildType(1, "Public");
        public static readonly BuildType Private = new BuildType(2, "Private");

        public BuildType() : base()
        {
        }

        private BuildType(int value, string displayName) : base(value, displayName)
        {
        }
    }
}
