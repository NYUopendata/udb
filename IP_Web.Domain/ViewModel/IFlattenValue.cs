using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IP_Web.Domain.ViewModel
{
    public interface IFlattenValue
    {
        bool UseGenerateValues { get; }
        IEnumerable<object> ManualFlattenValue();
        IEnumerable<string> AutoFlattenValue(string[] columns);
    }
}
