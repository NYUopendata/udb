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
        private readonly string[] _headers;

        /// <summary>Gets the alias.</summary>
        public string Header => _headers.Length > 0 ? _headers[0] : null;

        public IReadOnlyList<string> Headers => _headers;

        /// <summary>Initializes a new instance of the <see cref="AliasAttribute"/> class.</summary>
        /// <param name="alias">The alias.</param>
        public HeaderAttribute(string header)
            : this(new[] { header })
        {
        }

        public HeaderAttribute(params string[] headers)
        {
            _headers = headers ?? Array.Empty<string>();
        }
    }
}
