using ImportExcel.Kernal.Error;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ImportExcel.OpenDataInputModel.Shared
{
    public interface IValidator
    {
        IEnumerable<IErrorResult> Errors { get; }
        bool IsValid();
    }
}
