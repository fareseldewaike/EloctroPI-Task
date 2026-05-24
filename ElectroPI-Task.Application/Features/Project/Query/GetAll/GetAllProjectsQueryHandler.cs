using MediatR;
using Microsoft.EntityFrameworkCore;
using TaskFlow.Application.Common.Interfaces;
using TaskFlow.Application.Common.Results;
using TaskFlow.Application.Interfaces;
using TaskFlow.Domain.Dtos;

namespace TaskFlow.Application.Features.Project.Query.GetAll
{
    public class GetAllProjectsQueryHandler
        : IRequestHandler<GetAllProjectsQuery,
            Result<List<ProjectDto>>>
    {
        private readonly IApplicationDbContext _context;
        private readonly IRedisService _redisService;

        public GetAllProjectsQueryHandler(IApplicationDbContext context, IRedisService redisService)
        {
            _context = context;
            _redisService = redisService;
        }

        public async Task<Result<List<ProjectDto>>> Handle(
    GetAllProjectsQuery request,
    CancellationToken cancellationToken)
        {
            const string cacheKey = "projects_all";

            var cachedProjects =
                await _redisService.GetDataAsync<List<ProjectDto>>(cacheKey);

            if (cachedProjects is not null)
            {
                return Result<List<ProjectDto>>.Success(cachedProjects);
            }

            var projects = await _context.Projects
                .Include(x => x.Tasks)
                .ToListAsync(cancellationToken);

            var dto = projects.Select(p => new ProjectDto
            {
                Id = p.Id,
                Name = p.Name,
                Description = p.Description,
                StartDate = p.StartDate,
                EndDate = p.EndDate,
                Tasks = p.Tasks.Select(t => new TaskDto
                {
                    Id = t.Id,
                    Title = t.Title,
                    Description = t.Description,
                    DueDate = t.DueDate,
                    Priority = t.Priority,
                    Status = t.Status
                }).ToList()
            }).ToList();

            await _redisService.SetDataAsync(cacheKey, dto);

            return Result<List<ProjectDto>>.Success(dto);
        }
    }
}