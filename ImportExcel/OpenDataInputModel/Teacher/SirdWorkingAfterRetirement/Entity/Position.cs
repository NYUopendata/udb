using ImportExcel.Kernal;
using ImportExcel.OpenDataInputModel.Shared;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ImportExcel.OpenDataInputModel.Teacher.SirdWorkingAfterRetirement.Entity
{
    public class Position:ValueObject
    {

        public string Id { get;}
        public string Value { get;}
        public Count Count { get;}
        internal Position(string value, string count)
        {
            Value = value;
            if(value.Contains("專任教師"))
                Id = "regular";
            if (value.Contains("專任職技人員"))
                Id = "vocational";
            if (value.Contains("研究人員"))
                Id = "research";
            Count = Count.FromString(count);
        }

        public static Position FromString(string header, string value)
                => new Position(header, value);

        public override IEnumerable<object> GetAtomicValues()
        {
            throw new NotImplementedException();
        }
    }
}
