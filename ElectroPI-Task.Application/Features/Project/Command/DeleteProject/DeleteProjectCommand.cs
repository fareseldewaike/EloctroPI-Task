using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TaskFlow.Application.Common.Results;

namespace TaskFlow.Application.Features.Project.Command.DeleteProject
{
    public class DeleteProjectCommand : IRequest<Result<bool>>
    {
        public Guid Id { get; set; }
    }
}
