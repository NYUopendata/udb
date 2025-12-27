using Microsoft.Extensions.Options;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ImportExcel.Kernal.Error
{
    public interface IErrorCollection
    {
        bool Succeeded { get; }
        bool Failed { get; }
        IEnumerable<IErrorResult> Errors { get; }
        IErrorResult FirstError { get; }
    }


    public class ErrorCollection<TValue> : IErrorCollection
    {
        public bool Succeeded { get; }
        public bool Failed => !Succeeded;
        public IEnumerable<IErrorResult> Errors => _errors.AsReadOnly();

        public TValue Value =>
            Failed ?
                throw new InvalidOperationException("Value can be retrieved only when the result is not an error.") :
                _value;

        public IErrorResult FirstError => _errors.Count > 0 ?
            _errors[0] :
            throw new InvalidOperationException("FirstError can be retrieved only when the result is an error.");
        private readonly TValue _value = default;
        private readonly List<IErrorResult> _errors;

        public ErrorCollection(IErrorResult error)
        {
            if (error is null)
                throw new ArgumentNullException(nameof(error), "Error cannot be null.");
            _errors = new List<IErrorResult>() { error };
            Succeeded = error.Type is ResultType.Information;
        }

        public ErrorCollection(List<IErrorResult> errors)
        {
            if (errors is null)
                throw new ArgumentNullException(nameof(errors), "Error list cannot be null.");
            _errors = errors;
            // If the ResultType of any item in errors not Information ,then the result is an error
            Succeeded = errors.All(e => e.Type is ResultType.Information);
        }

        public ErrorCollection(TValue value)
        {
            if (value == null)
                throw new ArgumentNullException(nameof(value), "Value cannot be null.");
            _value = value;
            Succeeded = true;
            _errors = new List<IErrorResult>();
        }


        public static implicit operator ErrorCollection<TValue>(TValue value)
        {
            return new ErrorCollection<TValue>(value);
        }

        public static implicit operator ErrorCollection<TValue>(ErrorResult error)
        {
            return new ErrorCollection<TValue>(error);
        }

        public static implicit operator ErrorCollection<TValue>(List<IErrorResult> errors)
        {
            return new ErrorCollection<TValue>(errors);
        }

        public TResult Match<TResult>(Func<TValue, TResult> onValue, Func<IEnumerable<IErrorResult>, TResult> onError)
            => Succeeded ? onValue(Value) : onError(Errors);
    }
}
