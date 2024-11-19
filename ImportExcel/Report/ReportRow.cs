using ImportExcel.Kernal;
using ImportExcel.Kernal.Error;
using ImportExcel.Kernal.Seed;
using ImportExcel.OpenDataInputModel.Shared;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ImportExcel.Report
{
    public interface IValidate
    {
        IEnumerable<IErrorResult> Validate();
    }
    public interface IReportRow
    {
        int RowIndex { get; }
        IEnumerable<IErrorResult> Errors { get; }
    }

    public interface IReportRow<TRow>: IReportRow, IValidate
    {

    }

    public abstract class ReportRow : ValueObject, IReportRow
    {
        public int RowIndex { get; private set; }
        public IEnumerable<IErrorResult> Errors => _errors.AsReadOnly();
        protected readonly List<IErrorResult> _errors;

        protected ReportRow()
        {

        }
        protected ReportRow(int index)
        {
            RowIndex = index;
            _errors = new List<IErrorResult>();
        }
        public void AddError(IErrorResult error)
            => _errors.Add(error);
        public void AddErrors(IEnumerable<IErrorResult> errors)
            => _errors.AddRange(errors);
        public abstract void Validate();

        public bool IsValid()
        {
            throw new NotImplementedException();
        }
    }

    public abstract class AbstractReportRow<TRow> : AbstractEntity, IReportRow<TRow>
    {
        protected TRow _row;
        public TRow Row => _row;
        public int RowIndex { get;}
        public IEnumerable<IErrorResult> Errors => _errors.AsReadOnly();
        public bool IsValid => _row != null && _errors.Count == 0;
        protected readonly List<IErrorResult> _errors;
        protected AbstractReportRow(int index,TRow entity)
        {
            RowIndex = index;
            _row = entity;
            _errors = new List<IErrorResult>();
        }
        protected abstract IEnumerable<IErrorResult> RowValidate();

        public IEnumerable<IErrorResult> Validate()
        {
            var properties = typeof(TRow).GetProperties();
            foreach (var property in properties)
            {
                var propertyValue = property.GetValue(_row);
                if (propertyValue is IValidate validatable)
                {
                    var errors =validatable.Validate();
                    _errors.AddRange(errors);
                }
            }
            _errors.AddRange(RowValidate());
            return _errors;
        }
    }
}
