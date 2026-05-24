using Asp.Versioning;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using TaskFlow.Application.Features.Task.Commands.Create;
using TaskFlow.Application.Features.Task.Commands.Delete;
using TaskFlow.Application.Features.Task.Commands.Update;
using TaskFlow.Application.Features.Task.Query.GetAllTasks;
using TaskFlow.Application.Features.Task.Query.GetTask;
using TaskFlow.Application.Features.Task.Query.GetTasksByProject;

namespace TaskFlow.Controllers
{
    [Route("api/v{version:apiVersion}/[controller]")]
    [ApiVersion("1.0")]
    [ApiController]
    public class ProjectTaskController : ControllerBase
    {
        private readonly IMediator _mediator;

        public ProjectTaskController(IMediator mediator)
        {
            _mediator = mediator;
        }
        [HttpPost("CreateProjectTask")]
        [Authorize(Roles ="Admin")]
        public async Task<IActionResult> Create(
            CreateProjectTaskCommand command)
        {
            var result = await _mediator.Send(command);

            if (!result.IsSuccess)
                return BadRequest(result.ErrorMessages);

            return Ok(result.Data);
        }


        [HttpPut("UpdateProjectTask")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Update(
            UpdateProjectTaskCommand command)
        {
            var result = await _mediator.Send(command);

            if (!result.IsSuccess)
                return BadRequest(result.ErrorMessages);

            return Ok(result.Data);
        }

        
        [HttpDelete("DeleteProjectTask/{id}")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Delete(Guid id)
        {
            var command = new DeleteProjectTaskCommand
            {
                Id = id
            };

            var result = await _mediator.Send(command);

            if (!result.IsSuccess)
                return BadRequest(result.ErrorMessages);

            return Ok(result.Data);
        }


        [HttpGet("GetProjectTask/{id}")]
        [Authorize(Roles = "Admin,User")]
        public async Task<IActionResult> GetById(Guid id)
        {
            var query = new GetProjectTaskByIdQuery
            {
                Id = id
            };

            var result = await _mediator.Send(query);

            if (!result.IsSuccess)
                return NotFound(result.ErrorMessages);

            return Ok(result.Data);
        }


        [HttpGet("GetAllProjectTasks")]
        [Authorize(Roles = "Admin,User")]
        public async Task<IActionResult> GetAll()
        {
            var result = await _mediator.Send(
                new GetAllProjectTasksQuery());

            return Ok(result.Data);
        }


        [HttpGet("GetTaskByProject/{projectId}")]
        [Authorize(Roles = "Admin,User")]
        public async Task<IActionResult> GetByProjectId(Guid projectId)
        {
            var query = new GetTasksByProjectIdQuery
            {
                ProjectId = projectId
            };

            var result = await _mediator.Send(query);

            return Ok(result.Data);
        }
    }
}
