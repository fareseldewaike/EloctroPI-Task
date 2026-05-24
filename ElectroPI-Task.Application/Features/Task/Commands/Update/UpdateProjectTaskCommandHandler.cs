using MediatR;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TaskFlow.Application.Common.Interfaces;
using TaskFlow.Application.Common.Results;

namespace TaskFlow.Application.Features.Task.Commands.Update
{
    public class UpdateProjectTaskCommandHandler
    : IRequestHandler<UpdateProjectTaskCommand, Result<bool>>
    {
        private readonly IApplicationDbContext _context;

        public UpdateProjectTaskCommandHandler(IApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<Result<bool>> Handle(
            UpdateProjectTaskCommand request,
            CancellationToken cancellationToken)
        {
            var task = await _context.ProjectTasks
                .FirstOrDefaultAsync(x => x.Id == request.Id, cancellationToken);

            if (task == null)
                return Result<bool>.Failure("Task not found");

            task.Title = request.Title;
            task.Description = request.Description;
            task.DueDate = request.DueDate;
            task.Priority = request.Priority;
            task.Status = request.Status;
            task.UpdatedAt = DateTime.UtcNow;

            await _context.SaveChangesAsync(cancellationToken);

            return Result<bool>.Success(true);
        }
    }
}
