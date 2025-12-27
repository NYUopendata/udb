using ImportExcel.Kernal.Error;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ImportExcel.OpenDataInputModel.Shared
{
    public class Female
    {
        public string Gender = nameof(Female);
        public Count Count { get; private set; }
        public static Female FromString(string count) => new Female(count);
        public static Female NoNumber() => new Female("-1");
        protected Female() { }
        protected Female(string value) 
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
