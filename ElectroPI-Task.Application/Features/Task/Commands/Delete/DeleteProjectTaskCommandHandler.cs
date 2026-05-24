using MediatR;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TaskFlow.Application.Common.Interfaces;
using TaskFlow.Application.Common.Results;

namespace TaskFlow.Application.Features.Task.Commands.Delete
{
    public class DeleteProjectTaskCommandHandler
    : IRequestHandler<DeleteProjectTaskCommand, Result<bool>>
    {
        private readonly IApplicationDbContext _context;

        public DeleteProjectTaskCommandHandler(IApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<Result<bool>> Handle(
            DeleteProjectTaskCommand request,
            CancellationToken cancellationToken)
        {
            var task = await _context.ProjectTasks
                .FirstOrDefaultAsync(x => x.Id == request.Id, cancellationToken);

            if (task == null)
                return Result<bool>.Failure("Task not found");

            _context.ProjectTasks.Remove(task);

            await _context.SaveChangesAsync(cancellationToken);

            return Result<bool>.Success(true);
        }
    }
}
