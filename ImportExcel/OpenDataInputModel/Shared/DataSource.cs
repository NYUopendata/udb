using ImportExcel.Kernal;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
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
            if (Regex.IsMatch(value, "教.*育.*部"))
                Id = "MOE";
            if (Regex.IsMatch(value, "高.*教"))
                Id = "HEDB";
            if (Regex.IsMatch(value, "技.*專"))
                Id = "TVEDB";
            if (Regex.IsMatch(value, "統.*計.*處"))
                Id = "STAT";
            if (Regex.IsMatch(value, "會.*計.*處"))
                Id = "ACCOUNTING";
        }

        public static DataSource FromString(string value) => new DataSource(value);

        public static explicit operator string (DataSource dataSource) => dataSource.Id;

        public override IEnumerable<object> GetAtomicValues()
        {
            yield return Id;
            yield return Value;
        }
    }
}
