using MediatR;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TaskFlow.Application.Common.Interfaces;
using TaskFlow.Application.Common.Results;
using TaskFlow.Domain.Entities;

namespace TaskFlow.Application.Features.Task.Commands.Create
{
    public class CreateProjectTaskCommandHandler
    : IRequestHandler<CreateProjectTaskCommand, Result<Guid>>
    {
        private readonly IApplicationDbContext _context;

        public CreateProjectTaskCommandHandler(IApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<Result<Guid>> Handle(
            CreateProjectTaskCommand request,
            CancellationToken cancellationToken)
        {
            var projectExists = await _context.Projects
                .AnyAsync(x => x.Id == request.ProjectId, cancellationToken);

            if (!projectExists)
                return Result<Guid>.Failure("Project not found");

            var task = new ProjectTask
            {
                Id = Guid.NewGuid(),
                Title = request.Title,
                Description = request.Description,
                DueDate = request.DueDate,
                Priority = request.Priority,
                ProjectId = request.ProjectId,
                CreatedAt = DateTime.UtcNow,
            };

            await _context.ProjectTasks.AddAsync(task, cancellationToken);

            await _context.SaveChangesAsync(cancellationToken);

            return Result<Guid>.Success(task.Id);
        }
    }
}
