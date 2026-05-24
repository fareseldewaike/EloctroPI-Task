using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TaskFlow.Application.Common.Results;
using TaskFlow.Domain.Enums;

namespace TaskFlow.Application.Features.Task.Commands.Create
{
    public class CreateProjectTaskCommand : IRequest<Result<Guid>>
    {
        public string Title { get; set; } = string.Empty;

        public string Description { get; set; } = string.Empty;

        public DateTime DueDate { get; set; }

        public PriorityLevel Priority { get; set; }

        public Guid ProjectId { get; set; }
    }
}
