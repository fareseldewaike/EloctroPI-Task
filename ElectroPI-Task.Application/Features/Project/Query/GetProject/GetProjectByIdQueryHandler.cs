using MediatR;
using Microsoft.EntityFrameworkCore;
using TaskFlow.Application.Common.Interfaces;
using TaskFlow.Application.Common.Results;
using TaskFlow.Application.Interfaces;
using TaskFlow.Domain.Dtos;

namespace TaskFlow.Application.Features.Project.Query.GetProject
{
    public class GetProjectByIdQueryHandler
        : IRequestHandler<GetProjectByIdQuery,
            Result<ProjectDto>>
    {
        private readonly IApplicationDbContext _context;
        private readonly IRedisService _redisService;

        public GetProjectByIdQueryHandler(
            IApplicationDbContext context,
            IRedisService redisService)
        {
            _context = context;
            _redisService = redisService;
        }

        public async Task<Result<ProjectDto>> Handle(
    GetProjectByIdQuery request,
    CancellationToken cancellationToken)
        {
            var cacheKey = $"project_{request.Id}";

            var cachedProject =
                await _redisService.GetDataAsync<ProjectDto>(cacheKey);

            if (cachedProject is not null)
            {
                return Result<ProjectDto>.Success(cachedProject);
            }

            var project = await _context.Projects
                .Include(x => x.Tasks)
                .FirstOrDefaultAsync(
                    x => x.Id == request.Id,
                    cancellationToken);

            if (project == null)
            {
                return Result<ProjectDto>.Failure("Project not found");
            }

            var dto = new ProjectDto
            {
                Id = project.Id,
                Name = project.Name,
                Description = project.Description,
                StartDate = project.StartDate,
                EndDate = project.EndDate,
                Tasks = project.Tasks.Select(t => new TaskDto
                {
                    Id = t.Id,
                    Title = t.Title,
                    DueDate = t.DueDate,
                    Priority = t.Priority,
                    Description = t.Description,
                    Status = t.Status
                }).ToList()
            };

            await _redisService.SetDataAsync(cacheKey, dto);

            return Result<ProjectDto>.Success(dto);
        }
    }
}