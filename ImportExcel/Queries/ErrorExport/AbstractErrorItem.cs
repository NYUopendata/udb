using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ImportExcel.Queries.ErrorExport
{
    public abstract class AbstractErrorItem<TViewModel> : IErrorExport<TViewModel>
    {
        public abstract string[] Headers { get; }

        public IEnumerable<TViewModel> Rows => _rows.AsReadOnly();

        private List<TViewModel> _rows;

        protected AbstractErrorItem() => _rows = new List<TViewModel>();

        public void AddError(TViewModel model) => _rows.Add(model);

        public void AddErrors(IEnumerable<TViewModel> models) => _rows.AddRange(models);
    }
}
