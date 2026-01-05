using System;

namespace ImportExcel.ReportProcessing
{
    /// <summary>
    /// Represents the result of an operation, encapsulating success/failure state and error information.
    /// </summary>
    public class Result
    {
        /// <summary>
        /// Gets a value indicating whether the operation was successful.
        /// </summary>
        public bool Success { get; protected set; }

        /// <summary>
        /// Gets the error message if the operation failed.
        /// </summary>
        public string ErrorMessage { get; protected set; }

        /// <summary>
        /// Gets the exception that caused the failure, if any.
        /// </summary>
        public Exception Exception { get; protected set; }

        protected Result(bool success, string errorMessage = null, Exception exception = null)
        {
            Success = success;
            ErrorMessage = errorMessage;
            Exception = exception;
        }

        /// <summary>
        /// Creates a successful result.
        /// </summary>
        public static Result Ok()
        {
            return new Result(true);
        }

        /// <summary>
        /// Creates a failed result with an error message.
        /// </summary>
        public static Result Fail(string errorMessage)
        {
            if (string.IsNullOrWhiteSpace(errorMessage))
                throw new ArgumentException("Error message cannot be null or empty", nameof(errorMessage));

            return new Result(false, errorMessage);
        }

        /// <summary>
        /// Creates a failed result from an exception.
        /// </summary>
        public static Result Fail(Exception exception)
        {
            if (exception == null)
                throw new ArgumentNullException(nameof(exception));

            return new Result(false, exception.Message, exception);
        }

        /// <summary>
        /// Creates a failed result with both message and exception.
        /// </summary>
        public static Result Fail(string errorMessage, Exception exception)
        {
            return new Result(false, errorMessage, exception);
        }
    }

    /// <summary>
    /// Represents the result of an operation that returns a value.
    /// </summary>
    /// <typeparam name="T">The type of the value returned on success.</typeparam>
    public class Result<T> : Result
    {
        /// <summary>
        /// Gets the value returned by the operation, if successful.
        /// </summary>
        public T Value { get; private set; }

        private Result(bool success, T value, string errorMessage = null, Exception exception = null)
            : base(success, errorMessage, exception)
        {
            Value = value;
        }

        /// <summary>
        /// Creates a successful result with a value.
        /// </summary>
        public static Result<T> Ok(T value)
        {
            return new Result<T>(true, value);
        }

        /// <summary>
        /// Creates a failed result with an error message.
        /// </summary>
        public new static Result<T> Fail(string errorMessage)
        {
            if (string.IsNullOrWhiteSpace(errorMessage))
                throw new ArgumentException("Error message cannot be null or empty", nameof(errorMessage));

            return new Result<T>(false, default(T), errorMessage);
        }

        /// <summary>
        /// Creates a failed result from an exception.
        /// </summary>
        public new static Result<T> Fail(Exception exception)
        {
            if (exception == null)
                throw new ArgumentNullException(nameof(exception));

            return new Result<T>(false, default(T), exception.Message, exception);
        }

        /// <summary>
        /// Creates a failed result with both message and exception.
        /// </summary>
        public new static Result<T> Fail(string errorMessage, Exception exception)
        {
            return new Result<T>(false, default(T), errorMessage, exception);
        }
    }
}
