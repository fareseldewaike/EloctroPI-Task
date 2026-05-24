using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TaskFlow.Application.Common.Results;
using TaskFlow.Domain.Dtos;
using TaskFlow.Domain.Entities;

namespace TaskFlow.Application.Features.Task.Query.GetTask
{
    public class GetProjectTaskByIdQuery : IRequest<Result<TaskDto>>
    {
        public Guid Id { get; set; }
    }
}
