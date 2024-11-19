using ImportExcel.Kernal.Error;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ImportExcel.OpenDataInputModel.Shared
{
    public class Male 
    {
        public string Gender = nameof(Male);
        public Count Count { get; private set; }
        public static Male FromString(string count) => new Male(count);
        public static Male NoNumber() => new Male("-1");
        protected Male() { }
        protected Male(string value)
        {
            Count = Count.FromString(value);
        }

        public IEnumerable<IErrorResult> Validate()
        {
            var result = new List<IErrorResult>();
            if (Count.Value < 0)
                result.Add(ErrorResult.Validation(nameof(Male), "數字不可小於0"));
            return result;
        }
    }
}
