using MediatR;
using Microsoft.EntityFrameworkCore;
using TaskFlow.Application.Common.Interfaces;
using TaskFlow.Application.Common.Results;
using TaskFlow.Application.Interfaces;
using TaskFlow.Domain.Dtos;

namespace TaskFlow.Application.Features.Task.Query.GetAllTasks
{
    public class GetAllProjectTasksQueryHandler
        : IRequestHandler<GetAllProjectTasksQuery,
            Result<List<TaskDto>>>
    {
        private readonly IApplicationDbContext _context;
        private readonly IRedisService _redisService;

        public GetAllProjectTasksQueryHandler(
            IApplicationDbContext context,
            IRedisService redisService)
        {
            _context = context;
            _redisService = redisService;
        }

        public async Task<Result<List<TaskDto>>> Handle(
            GetAllProjectTasksQuery request,
            CancellationToken cancellationToken)
        {
            const string cacheKey = "tasks_all";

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
                .Select(x => new TaskDto
                {
                    Id = x.Id,
                    Title = x.Title,
                    Description = x.Description,
                    Status = x.Status,
                    DueDate = x.DueDate,
                    Priority = x.Priority,
                    ProjectId = x.ProjectId,
                    ProjectName = x.Project.Name,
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