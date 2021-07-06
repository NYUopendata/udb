using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ImportExcel.OpenDataInputModel.Shared
{
    public class Nation : ValueObject
    {
        public string  Id { get;  private set;  }
        public string Name { get; private set; }

        protected Nation() { }
        internal Nation(string id,string name)
        {
            Id = id;
            Name = name;
        }

        public static Nation NoNation() => new Nation();

        public static Nation FromString(string id, string name) => new Nation(id, name);

        public static Nation FromId(string id)
        {
            return new Nation(id, "");
        }

        public static Nation FromName(string name)
        {
            return new Nation("", name);
        }

        public override IEnumerable<object> GetAtomicValues()
        {
            yield return Id;
            yield return Name;
        }
    }
}
