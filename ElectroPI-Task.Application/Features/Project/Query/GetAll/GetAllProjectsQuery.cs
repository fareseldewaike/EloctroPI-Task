using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TaskFlow.Application.Common.Results;
using TaskFlow.Domain.Dtos;

namespace TaskFlow.Application.Features.Project.Query.GetAll
{
    public class GetAllProjectsQuery : IRequest<Result<List<ProjectDto>>>
    {
    }
}
