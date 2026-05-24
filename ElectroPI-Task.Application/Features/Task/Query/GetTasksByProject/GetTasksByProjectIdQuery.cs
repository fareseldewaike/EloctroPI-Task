using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TaskFlow.Application.Common.Results;
using TaskFlow.Domain.Dtos;
using TaskFlow.Domain.Entities;

namespace TaskFlow.Application.Features.Task.Query.GetTasksByProject
{
    public class GetTasksByProjectIdQuery
    : IRequest<Result<List<TaskDto>>>
    {
        public Guid ProjectId { get; set; }
    }
}
