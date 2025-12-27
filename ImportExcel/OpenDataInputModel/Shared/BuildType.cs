using ImportExcel.Kernal;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ImportExcel.OpenDataInputModel.Shared
{
    public class BuildType : ValueObject
    {
        public string Id { get; private set; }
        public string Value { get;private set; }
        protected BuildType()
        {

        }

        internal BuildType(string id ,string value)
        {
            Id = id;
            Value = value;
        }

        public static BuildType FromString(string value)
            => new BuildType(SwitchValueToId(value), value);

        private static string SwitchValueToId(string value)
        {
            if (value.ToLower() == "public")
                return "Public";
            if (value.ToLower() == "private")
                return "Private";
            if (value.ToLower() == "公立")
                return "Public";
            if (value.ToLower() == "私立")
                return "Private";
            return string.Empty;
        }



        public override IEnumerable<object> GetAtomicValues()
        {
            yield return Id;
            yield return Value;
        }
    }
}
