using System.Collections.Generic;

namespace Slacks.Domain.Common
{
    public class Result
    {
        public bool IsSuccess { get; }
        public bool IsFailure => !IsSuccess;
        public string Error { get; }
        public List<string> Errors { get; }

        protected Result(bool isSuccess, string error)
        {
            IsSuccess = isSuccess;
            Error = error ?? string.Empty;
            Errors = string.IsNullOrWhiteSpace(error) ? new List<string>() : new List<string> { error };
        }

        protected Result(bool isSuccess, List<string> errors)
        {
            IsSuccess = isSuccess;
            Errors = errors ?? new List<string>();
            Error = Errors.Count > 0 ? Errors[0] : string.Empty;
        }

        public static Result Success() => new Result(true, string.Empty);
        public static Result Failure(string error) => new Result(false, error);
        public static Result Failure(List<string> errors) => new Result(false, errors);
    }

    public class Result<T> : Result
    {
        public T Value { get; }

        private Result(T value, bool isSuccess, string error) : base(isSuccess, error)
        {
            Value = value;
        }

        private Result(T value, bool isSuccess, List<string> errors) : base(isSuccess, errors)
        {
            Value = value;
        }

        public static Result<T> Success(T value) => new Result<T>(value, true, string.Empty);
        public static new Result<T> Failure(string error) => new Result<T>(default!, false, error);
        public static new Result<T> Failure(List<string> errors) => new Result<T>(default!, false, errors);
    }
}
