using Asp.Versioning;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using TaskFlow.Application.Features.Project.Command.CreateProject;
using TaskFlow.Application.Features.Project.Command.DeleteProject;
using TaskFlow.Application.Features.Project.Command.UpdateProject;
using TaskFlow.Application.Features.Project.Query.GetAll;
using TaskFlow.Application.Features.Project.Query.GetProject;
using TaskFlow.Application.Interfaces;

namespace TaskFlow.Controllers
{
    [Route("api/v{version:apiVersion}/[controller]")]
    [ApiVersion("1.0")]
    [ApiController]
    public class ProjectController : ControllerBase
    {
        private readonly IMediator _mediator;

        public ProjectController(IMediator mediator)
        {
            _mediator = mediator;
        }

        [HttpPost("CreateProject")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Create(
            CreateProjectCommand command)
        {
            var result = await _mediator.Send(command);

            if (!result.IsSuccess)
                return BadRequest(result.ErrorMessages);

            return Ok(result.Data);
        }

        [HttpPut("UpdateProject")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Update(
            UpdateProjectCommand command)
        {
            var result = await _mediator.Send(command);

            if (!result.IsSuccess)
                return BadRequest(result.ErrorMessages);

            return Ok(result.Data);
        }

        [HttpDelete("DeleteProject/{id}")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Delete(Guid id)
        {
            var command = new DeleteProjectCommand
            {
                Id = id
            };

            var result = await _mediator.Send(command);

            if (!result.IsSuccess)
                return BadRequest(result.ErrorMessages);

            return Ok(result.Data);
        }

        [HttpGet("GetProject/{id}")]
        [Authorize(Roles = "Admin,User")]
        public async Task<IActionResult> GetById(Guid id)
        {
            var query = new GetProjectByIdQuery
            {
                Id = id
            };

            var result = await _mediator.Send(query);

            if (!result.IsSuccess)
                return NotFound(result.ErrorMessages);

            return Ok(result.Data);
        }

        [HttpGet("GetAllPorjects")]
        [Authorize(Roles = "Admin,User")]
        public async Task<IActionResult> GetAll()
        {
            var result = await _mediator.Send(
                new GetAllProjectsQuery());

            return Ok(result.Data);
        }
    }
}
