using ImportExcel.OpenDataInputModel.Shared;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ImportExcel.OpenDataInputModel.Student.SirdContinuingEducationAndExchangeStudents
{
    public abstract class ReportRow
    {
        public int RowIndex { get; private set; }

        public IEnumerable<ValidationResult> Errors => _errors.AsReadOnly();

        private readonly List<ValidationResult> _errors;

        protected ReportRow(int index)
        {
            RowIndex = index;
            _errors = new List<ValidationResult>();
        }

        public abstract void Validate();
    }
    public class ContinuingEducationAndExchangeStudents : ReportRow
    {
        public ContinuingEducationAndExchangeStudents(int index) : base(index)
        {
        }

        public override void Validate()
        {
            throw new NotImplementedException();
        }
    }
}
