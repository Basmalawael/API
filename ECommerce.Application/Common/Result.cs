using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace ECommerce.Application.Common
{
    public class Result //Void
    {
        public bool IsSuccess { get; }
        public IReadOnlyList<Error> Erorrs { get; }

        public Result(bool isSuccess , IReadOnlyList<Error> errors)
        {
            IsSuccess = isSuccess;
            Erorrs  = errors;
        }

        //1 Method == ok 
        //في حاله ال Ok النتيجه ب True و الايرور ليستا فاضيه 

        public static Result Ok()
            => new Result(true, Array.Empty<Error>());

        // 2 Method == Fail == 1 error

        public static Result Fail(Error error)
            => new Result(false, new[] { error });

        // 3 Method == List errors

        public static Result Fail(IReadOnlyList<Error> errors)
            => new Result(false, errors);


    }



    public class Result<TValue> : Result  // Generic
    {
        // 1 Generic 
        // 2 الوراثه 
        // 3 Value == data 
        // 4 ctor == true
        // 5 ctor == false 

        private readonly TValue _value;

        public TValue data => IsSuccess ? _value : throw new InvalidOperationException("Failed To Get Data");

        // True 
        public Result(TValue value ): base(true , Array.Empty<Error>())
        {
            _value = value; 
        }


        public Result(Error error): base (false , new[]{error})
        {
            _value = default!;
        }

        public Result(IReadOnlyList<Error> errors ) : base(false , errors)
        {
            _value = default!;
        }



        //1 Method == ok 
        //في حاله ال Ok النتيجه ب True و الايرور ليستا فاضيه 

        public static Result<TValue> Ok(TValue value)
            => new Result<TValue>(value);


        // 2 Method == Fail == 1 error

        public static Result<TValue> Fail(Error error )

            => new Result<TValue>(error);

        // 3 Method == List errors

        public static Result<TValue> Fail(IReadOnlyList<Error> errors )
            => new Result <TValue>(errors);


    }

}
