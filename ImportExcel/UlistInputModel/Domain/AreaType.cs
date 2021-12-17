using ImportExcel.OpenDataInputModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ImportExcel.UlistInputModel
{
    public class AreaType : ValueObject
    {
        public string Id { get;private set; }
        public string Value { get; private set; }

        protected AreaType()
        {

        }

        internal AreaType(string value)
        {
            Id = SwitchValueToId(value);
            Value = value;
        }

        public static AreaType FromString(string value)
            => new AreaType(value);

        private string SwitchValueToId(string value)
        {
            if (value == "本部")
                return "0";
            if (value == "校本部")
                return "0";
            if (value == "分部")
                return "1";
            if (value == "分校")
                return "1";
            if (value == "分部/分校")
                return "1";
            if (value == "校外教學")
                return "2";
            if (value == "校區")
                return "3";
            return string.Empty;
        }


        public override IEnumerable<object> GetAtomicValues()
        {
            yield return Id;
            yield return Value;
        }
    }
}
