using ImportExcel.OpenDataInputModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ImportExcel.UlistInputModel
{
    public class MileStone : ValueObject
    {
        public string Id { get; private set; }
        public string Value { get; private set; }

        protected MileStone()
        {

        }

        internal MileStone(string id,string value)
        {
            Id = id;
            Value = value;
        }

        public static MileStone FromString(string value)
            => new MileStone(SwitchValueToId(value), value);

        private static string SwitchValueToId(string value)
        {
            if (value == "創校")
                return "Build";
            if (value == "改名")
                return "Modify";
            if (value == "改制")
                return "Reform";
            if(value== "改制科大")
                return "Reform";
            if (value == "校名變更")
                return "Modify";
            if(value== "改名科大")
                return "Reform";
            return string.Empty;
        }
        public override IEnumerable<object> GetAtomicValues()
        {
            yield return Id;
            yield return Value;
        }
    }
}
