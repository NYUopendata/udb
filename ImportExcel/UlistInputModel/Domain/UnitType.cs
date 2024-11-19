using ImportExcel.Kernal;
using ImportExcel.OpenDataInputModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ImportExcel.UlistInputModel
{
    public class UnitType:ValueObject
    {
        public string Id { get; private set; }
        public string Value { get; private set; }

        protected UnitType()
        {

        }

        internal UnitType(string value)
        {
            Id = SwitchValueToId(value);
            Value = value;
        }

        public static UnitType FromString(string value) => new UnitType(value);

        private string SwitchValueToId(string value)
        {
            if (value == "一級學術單位")
                return "Science";
            if (value == "一級行政單位")
                return "Admin";
            if (value == "其他單位")
                return "Other";
            return value;
        }

        public override IEnumerable<object> GetAtomicValues()
        {
            yield return Id;
            yield return Value;
        }
    }
}
