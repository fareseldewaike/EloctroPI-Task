using MediatR;
using Microsoft.EntityFrameworkCore;
using TaskFlow.Application.Common.Interfaces;
using TaskFlow.Application.Common.Results;
using TaskFlow.Application.Interfaces;
using TaskFlow.Domain.Dtos;

namespace TaskFlow.Application.Features.Task.Query.GetTasksByProject
{
    public class GetTasksByProjectIdQueryHandler
        : IRequestHandler<GetTasksByProjectIdQuery,
            Result<List<TaskDto>>>
    {
        private readonly IApplicationDbContext _context;
        private readonly IRedisService _redisService;

        public GetTasksByProjectIdQueryHandler(
            IApplicationDbContext context,
            IRedisService redisService)
        {
            _context = context;
            _redisService = redisService;
        }

        public async Task<Result<List<TaskDto>>> Handle(
            GetTasksByProjectIdQuery request,
            CancellationToken cancellationToken)
        {
            var cacheKey = $"tasks_project_{request.ProjectId}";

            var cachedTasks =
                await _redisService
                    .GetDataAsync<List<TaskDto>>(cacheKey);

            if (cachedTasks is not null)
            {
                return Result<List<TaskDto>>
                    .Success(cachedTasks);
            }

            var tasks = await _context.ProjectTasks
                .AsNoTracking()
                .Where(x => x.ProjectId == request.ProjectId)
                .Select(x => new TaskDto
                {
                    Id = x.Id,
                    Title = x.Title,
                    Description = x.Description,
                    Status = x.Status,
                    DueDate = x.DueDate,
                    Priority = x.Priority,
                    ProjectId = x.ProjectId,
                    ProjectName = x.Project.Name
                })
                .ToListAsync(cancellationToken);

            await _redisService.SetDataAsync(
                cacheKey,
                tasks);

            return Result<List<TaskDto>>
                .Success(tasks);
        }
    }
}