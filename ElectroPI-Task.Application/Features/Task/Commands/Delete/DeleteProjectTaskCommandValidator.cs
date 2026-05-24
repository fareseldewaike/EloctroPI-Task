using FluentValidation;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TaskFlow.Application.Features.Task.Commands.Delete
{
    public class DeleteProjectTaskCommandValidator
    : AbstractValidator<DeleteProjectTaskCommand>
    {
        public DeleteProjectTaskCommandValidator()
        {
            RuleFor(x => x.Id)
                .NotEmpty()
                .WithMessage("Task Id is required");
        }
    }
}
