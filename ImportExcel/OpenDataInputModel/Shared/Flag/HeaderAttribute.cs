using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ImportExcel.OpenDataInputModel.Shared.Flag
{
    [AttributeUsage(AttributeTargets.All, Inherited = true, AllowMultiple = true)]
    public class HeaderAttribute : Attribute
    {
        private readonly string _header;

        /// <summary>Gets the alias.</summary>
        public string Header => _header;

        /// <summary>Initializes a new instance of the <see cref="AliasAttribute"/> class.</summary>
        /// <param name="alias">The alias.</param>
        public HeaderAttribute(string header)
        {
            _header = header;
        }
    }
}
