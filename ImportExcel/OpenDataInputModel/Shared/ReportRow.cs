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

        protected ReportRow()
        {

        }
        protected ReportRow(int index)
        {
            RowIndex = index;
            _errors = new List<ValidationResult>();
        }
        public void AddError(ValidationResult error)
            => _errors.Add(error);
        public void AddError(IEnumerable<ValidationResult> errors)
            => _errors.AddRange(errors);
        public abstract void Validate();
    }
}
