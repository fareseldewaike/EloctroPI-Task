using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TaskFlow.Application.Common.Errors
{
    public class ValidationExceptionBody : Exception
    {
        public List<string> Errors { get; }

        public ValidationExceptionBody(IEnumerable<ValidationErrorBody> failures)
            : base("Validation failed") 
        {
            Errors = failures
                .Select(x => $"{x.PropertyName}: {x.ErrorDescription}")
                .ToList();
        }
    }
}
