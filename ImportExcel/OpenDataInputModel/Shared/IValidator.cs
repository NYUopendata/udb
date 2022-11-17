using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ImportExcel.OpenDataInputModel.Shared
{
    public interface IValidator
    {
        IEnumerable<ValidationResult> Errors { get; }
        bool IsValid();
    }
}
