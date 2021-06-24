using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ImportExcel.OpenDataInputModel.Shared
{
    public class Male:Count
    {
        public static Male Create(int count) => new Male(count);
        public static Male NoNumber() => new Male(-1);
        protected Male() { }
        protected Male(int value) : base(value)
        {
        }

        public IEnumerable<ValidationResult>
    }
}
