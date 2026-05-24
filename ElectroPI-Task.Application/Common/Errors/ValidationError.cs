using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TaskFlow.Application.Common.Errors
{
    public class ValidationErrorBody
    {
        public string PropertyName { get; set; }
        public string ErrorDescription { get; set; }
    }
}
