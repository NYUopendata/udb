using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ImportExcel.Kernal.Error
{
    public interface IErrorResult
    {
        string Code { get; }
        string Description { get; }
        ResultType Type { get; }
    }

    public enum ResultType
    {
        Information,
        Validation,
        NotFound,
        Conflict,
        Failure,
        Unexpected
    }

    public class ErrorResult : IErrorResult
    {
        public string Code { get; }
        public string Description { get; }
        public ResultType Type { get; }

        private ErrorResult(string code, string description, ResultType type)
        {
            Code = code;
            Description = description;
            Type = type;
        }

        public static ErrorResult Information(string code, string description)
            => new ErrorResult(code, description, ResultType.Information);

        public static ErrorResult Validation(string code, string description)
        => new ErrorResult(code, description, ResultType.Validation);

        /// <summary>
        ///
        /// </summary>
        /// <param name="code">"General.NotFound"</param>
        /// <param name="description">"A 'Not Found' error has occurred"</param>
        /// <returns></returns>
        public static ErrorResult NotFound(string code, string description)
            => new ErrorResult(code, description, ResultType.NotFound);

        public static ErrorResult Conflict(string code, string description)
            => new ErrorResult(code, description, ResultType.Conflict);

        public static ErrorResult Failure(string code, string description)
            => new ErrorResult(code, description, ResultType.Failure);

        public static ErrorResult Unexpected(string code, string description)
            => new ErrorResult(code, description, ResultType.Unexpected);
    }
}
