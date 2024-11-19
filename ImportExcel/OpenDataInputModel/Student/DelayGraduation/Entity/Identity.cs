using ImportExcel.Kernal;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ImportExcel.OpenDataInputModel.Student.DelayGraduation.Entity
{
    public class Identity : ValueObject
    {
        public string Id { get; private set; }
        public string Value { get; private set; }

        internal Identity(string value)
        {
            switch (value)
            {
                case "原住民族學生":
                    Id = "Y";
                    break;

                case "非原住民族學生":
                    Id = "N";
                    break;
                default:
                    Id = value;
                    break;
            }
            Value = value;
        }

        public static Identity FromValue(string value) => new Identity(value);

        public override IEnumerable<object> GetAtomicValues()
        {
            yield return Id;
            yield return Value;
        }
    }
}
