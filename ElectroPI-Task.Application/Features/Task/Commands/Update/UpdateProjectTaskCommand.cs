using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TaskFlow.Application.Common.Results;
using TaskFlow.Domain.Enums;

namespace TaskFlow.Application.Features.Task.Commands.Update
{
    public class UpdateProjectTaskCommand : IRequest<Result<bool>>
    {
        public Guid Id { get; set; }

        public string Title { get; set; } = string.Empty;

        public string Description { get; set; } = string.Empty;

        public DateTime DueDate { get; set; }

        public PriorityLevel Priority { get; set; }

        public ProjectTaskStatus Status { get; set; }
    }
}
