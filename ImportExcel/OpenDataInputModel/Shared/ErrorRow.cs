using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ImportExcel.OpenDataInputModel.Shared
{
    public class ErrorRow<T>
    {
        public T Data { get; private set; }

        public IEnumerable<ValidationResult> Errors => _errors.AsReadOnly();

        private readonly List<ValidationResult> _errors;
        internal ErrorRow(T entity)
        {
            Data = entity;
            _errors = new List<ValidationResult>();
        }

        public static ErrorRow<T> FromEntity(T entity)
            => new ErrorRow<T>(entity);
        public ErrorRow<T> AddErrors(IEnumerable<ValidationResult> errors)
        {
            if(errors.Count()>0)
                _errors.AddRange(errors);
            return this;
        }
        public ErrorRow<T> AddError(ValidationResult error)
        {
            _errors.Add(error);
            return this;
        }
    }
}
