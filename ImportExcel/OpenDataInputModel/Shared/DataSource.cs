using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ImportExcel.OpenDataInputModel.Shared
{
    public class DataSource:ValueObject
    {
        public string Id { get; private set; }
        public string Value { get; private set; }

        internal DataSource(string value)
        {
            Value = value;
            if (value.Contains("高教"))
                Id = "HEDB";
            if (value.Contains("技專"))
                Id = "TVEDB";
            if (value.Contains("統計處"))
                Id = "STAT";
            if (value.Contains("會計處"))
                Id = "ACCOUNTING";
            if (value.Contains("教育部"))
                Id = "MOE";
        }

        public static DataSource FromValue(string value) => new DataSource(value);

        public override IEnumerable<object> GetAtomicValues()
        {
            yield return Id;
            yield return Value;
        }
    }
}
