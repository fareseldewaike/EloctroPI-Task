using MediatR;
using Microsoft.EntityFrameworkCore;
using TaskFlow.Application.Common.Interfaces;
using TaskFlow.Application.Common.Results;
using TaskFlow.Application.Interfaces;
using TaskFlow.Domain.Dtos;

namespace TaskFlow.Application.Features.Task.Query.GetTask
{
    public class GetProjectTaskByIdQueryHandler
        : IRequestHandler<GetProjectTaskByIdQuery,
            Result<TaskDto>>
    {
        private readonly IApplicationDbContext _context;
        private readonly IRedisService _redisService;

        public GetProjectTaskByIdQueryHandler(
            IApplicationDbContext context,
            IRedisService redisService)
        {
            _context = context;
            _redisService = redisService;
        }

        public async Task<Result<TaskDto>> Handle(
            GetProjectTaskByIdQuery request,
            CancellationToken cancellationToken)
        {
            var cacheKey = $"task_{request.Id}";

            var cachedTask =
                await _redisService
                    .GetDataAsync<TaskDto>(cacheKey);

            if (cachedTask is not null)
            {
                return Result<TaskDto>
                    .Success(cachedTask);
            }

            var task = await _context.ProjectTasks
                .AsNoTracking()
                .Include(x => x.Project)
                .FirstOrDefaultAsync(
                    x => x.Id == request.Id,
                    cancellationToken);

            if (task == null)
            {
                return Result<TaskDto>
                    .Failure("Task not found");
            }

            var result = new TaskDto
            {
                Id = task.Id,
                Title = task.Title,
                Description = task.Description,
                Status = task.Status,
                DueDate = task.DueDate,
                Priority = task.Priority,
                ProjectId = task.ProjectId,
                ProjectName = task.Project.Name
            };

            await _redisService.SetDataAsync(
                cacheKey,
                result);

            return Result<TaskDto>
                .Success(result);
        }
    }
}