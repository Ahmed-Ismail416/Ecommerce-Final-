using System;
using System.Collections.Generic;
using System.Text;

namespace Application.Common
{
    public class Result
    {
        public bool IsSuccess { get;  }
        public IReadOnlyList<Error> Errors { get; } = [];

        protected Result(bool isSuccess , IReadOnlyList<Error> errors)
        {
            IsSuccess = isSuccess;
            Errors = errors;
        }

        public static Result Ok() =>new Result(true, Array.Empty<Error>());
        public static Result Fail(Error error) => new Result(false, new[] {error});
        public static Result Fail(IReadOnlyList<Error> errors) => new Result(false, errors);

    }
    public class Result<TValue> : Result
    {

        public readonly TValue _value;
        public TValue data => IsSuccess ? _value : throw new InvalidOperationException();
        private  Result(TValue value) : base(true, Array.Empty<Error>())
        {
           
            _value = value;

        }
        private Result(Error error) :base(false, new[] {error})
        {
            _value = default!;
        }
        private Result(IReadOnlyList<Error> errors):base(false,errors)
        {
            _value = default!;
        }
        public static Result<TValue> Ok(TValue vata) => new (vata);
        public new static Result<TValue> Fail(Error error) => new (error);
        public new static Result<TValue> Fail(IReadOnlyList<Error> errors) => new ( errors);

        //implicit operator
        public static implicit operator Result<TValue>(TValue value) => Ok(value);
        public static implicit operator Result<TValue>(Error error) => Fail(error);
    } 
}
