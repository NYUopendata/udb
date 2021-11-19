using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ImportExcel.Queries.ErrorExport
{
    public interface IErrorExport<TViewModel>
    {
        string[] Headers { get; }
        IEnumerable<TViewModel> Rows { get; }

        void AddError(TViewModel model);
    }
}
