using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ImportExcel.OpenDataInputModel.Shared
{
    public abstract class ReportRow:ValueObject
    {
        public int RowIndex { get; private set; }

        public IEnumerable<ValidationResult> Errors => _errors.AsReadOnly();

        protected readonly List<ValidationResult> _errors;

        protected ReportRow(int index)
        {
            RowIndex = index;
            _errors = new List<ValidationResult>();
        }

        public abstract void Validate();
    }
}
