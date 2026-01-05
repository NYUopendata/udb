using ImportExcel.Kernal;
using ImportExcel.OpenDataInputModel.Shared;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ImportExcel.OpenDataInputModel.Student.SirdStudentIntershipInstitution.Entity
{
    public sealed class StudentInternshipEquity : ValueObject
    {
        public string Id { get; }
        public string Item { get; set; }
        public string Value { get; }
        public Count Count { get; set; }

        private Dictionary<string, string> _items => new Dictionary<string, string>()
        {
            {"勞保","i1" },
            {"校外實習保險","i2" },
            {"兩者皆有","i3" },
            {"兩者皆無","i4" },
            {"工資","s1" },
            {"獎學金","s2" },
            {"津貼","s3" },
             {"無","s4" },
        };

        private static Func<string,string, string> GetItemId => (header,key) =>
               header.Contains(key) ? key : string.Empty;

        private StudentInternshipEquity(string value, Count count)
        {
            Value = value;
            if (value.Contains("投保"))
                Id = "insurance";
            if (value.Contains("待遇"))
                Id = "salary";
            var selectedItem = _items.Keys
                .Select(x => GetItemId(value, x))
                .Where(x=>string.IsNullOrEmpty(x)==false)
                .FirstOrDefault();
            if(selectedItem != null)
                 Item = _items[selectedItem];
            Count = count;
        }

        public static StudentInternshipEquity FromString(string header, string value)
            => new StudentInternshipEquity(header, Count.FromString(value));
        public override IEnumerable<object> GetAtomicValues()
        {
            throw new NotImplementedException();
        }
    }
}
