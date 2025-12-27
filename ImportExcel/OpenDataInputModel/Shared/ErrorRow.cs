using ImportExcel.Kernal.Error;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ImportExcel.OpenDataInputModel.Shared
{
    public class ErrorRow<T>
    {
        public bool Success { get; private set; }
        public T Data { get; private set; }

        public IEnumerable<IErrorResult> Errors => _errors.AsReadOnly();

        private readonly List<IErrorResult> _errors;
        internal ErrorRow(T entity)
        {
            Success = false;
            Data = entity;
            _errors = new List<IErrorResult>();
        }

        internal ErrorRow(bool success, T entity)
        {
            Success = success;
            Data = entity;
            _errors = new List<IErrorResult>();
        }

        public static ErrorRow<T> CreateError(T data) => new ErrorRow<T>(false, data);
        public static ErrorRow<T> Done(T data) => new ErrorRow<T>(true, data);

        public static ErrorRow<T> FromEntity(T entity)
            => new ErrorRow<T>(entity);
        public ErrorRow<T> AddErrors(IEnumerable<IErrorResult> errors)
        {
            if(errors.Count()>0)
                _errors.AddRange(errors);
            return this;
        }
        public ErrorRow<T> AddError(IErrorResult error)
        {
            _errors.Add(error);
            return this;
        }
    }
}
