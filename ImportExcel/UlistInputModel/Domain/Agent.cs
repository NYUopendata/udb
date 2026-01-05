using ImportExcel.Kernal;
using ImportExcel.OpenDataInputModel;
using ImportExcel.OpenDataInputModel.Shared;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ImportExcel.UlistInputModel
{
    public class Agent:ValueObject
    {
        public YesOrNo IsAgency { get;private  set; }
        public string Name { get; set; }

        protected Agent()
        {

        }

        internal Agent(string isAgency,string name)
        {
            IsAgency = YesOrNo.FromString(isAgency);
            Name = string.IsNullOrEmpty(name)?"無":name;
        }

        public static Agent FromString(string isAgency, string name)
            => new Agent(isAgency, name);

        public override IEnumerable<object> GetAtomicValues()
        {
            yield return IsAgency.Value;
            yield return Name;
        }

        public bool Validate() => IsAgency.Value.Equals("Y")  ^  string.IsNullOrEmpty(Name);
    }
}
