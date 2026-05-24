using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TaskFlow.Application.Common.Results
{
    public class Result<T>
    {
        public bool IsSuccess { get; private set; }

        public T? Data { get; private set; }
        public List<string>? ErrorMessages { get; private set; }
        public static Result<T> Success(T data)
        {
            return new Result<T> { IsSuccess = true, Data = data };
        }
        public static Result<T> Failure(string errorMessage )
        {
            return new Result<T> { IsSuccess = false, ErrorMessages = new List<string> { errorMessage } };
        }

        public static Result<T> Failure(List<string> errorMessages)
        {
            return new Result<T> { IsSuccess = false, ErrorMessages = errorMessages };
        }
    }
}
