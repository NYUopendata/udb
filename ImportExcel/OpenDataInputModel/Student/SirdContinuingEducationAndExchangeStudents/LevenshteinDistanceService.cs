using ImportExcel.Kernal;
using ImportExcel.Tool;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ImportExcel.OpenDataInputModel.Student.SirdContinuingEducationAndExchangeStudents
{
    public class CompareString:ValueObject
    {
        public string Target { get; private set; }
        public string Compare { get; private set; }
        public decimal Value { get; private set; }
        public CompareString(string target, string compare,decimal value)
        {
            Target = target;
            Compare = compare;
            Value = value;
        }

        public override IEnumerable<object> GetAtomicValues()
        {
            yield return Target;
            yield return Compare;
            yield return Value;
        }
    }
    public class LevenshteinDistanceService
    {
        public IEnumerable<CompareString> Compares => _compares.AsReadOnly();
        
        private List<CompareString> _compares;

        public LevenshteinDistanceService()
        {
            _compares = new List<CompareString>();
        }

        public void Clear()
        {
            _compares.Clear();
        }

        public void Calculate(string target,List<string> compares)
        {
            foreach(var compare in compares)
            {
                if(target!=compare)
                {
                    LevenshteinDistance.LevenshteinDistance1(target, compare, out double value);
                    _compares.Add(new CompareString(target, compare, decimal.Parse(value.ToString())));
                }
            }
        }
    }
}
