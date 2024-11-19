using ImportExcel.Kernal;
using ImportExcel.OpenDataInputModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ImportExcel.UlistInputModel
{
    public class Expertise:ValueObject
    {
        public string Value { get; private set; }

        protected Expertise()
        {

        }

        internal Expertise(string expertise)
        {
            Value = expertise;
        }

        public static Expertise FromString(string expertise) => new Expertise(expertise);

        public bool Validate() => string.IsNullOrEmpty(Value) | Value.Contains("?");

        public static implicit operator string(Expertise expertise) => expertise.Value;

        public override IEnumerable<object> GetAtomicValues()
        {
            yield return Value;
        }

        
    }
}
