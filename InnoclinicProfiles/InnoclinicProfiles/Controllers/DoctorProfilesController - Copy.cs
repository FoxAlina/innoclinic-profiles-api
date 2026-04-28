using InnoclinicProfiles.Application.UseCases.ReceptionistProfiles.Commands.CreateReceptionistProfile;
using InnoclinicProfiles.Application.UseCases.ReceptionistProfiles.Commands.DeleteReceptionistProfile;
using InnoclinicProfiles.Application.UseCases.ReceptionistProfiles.Commands.EditReceptionistProfile;
using InnoclinicProfiles.Application.UseCases.ReceptionistProfiles.Queries.GetReceptionistProfile;
using InnoclinicProfiles.Application.UseCases.ReceptionistProfiles.Queries.GetReceptionistProfilesList;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace InnoclinicProfiles.WebApi.Controllers;

[Route("api/[controller]")]
[ApiController]
public class ReceptionistProfilesController : ControllerBase
{
    private readonly IMediator _mediator;

    public ReceptionistProfilesController(IMediator mediator)
    {
        _mediator = mediator;
    }

    [HttpGet("receptionist-profiles-list")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> GetReceptionistProfilesList([FromQuery] GetReceptionistProfilesListQuery query)
    {
        var response = await _mediator.Send(query);

        if (response.Succcess)
        {
            return Ok(response);
        }

        return BadRequest(response);
    }

    [HttpGet("get-receptionist-profile")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> GetReceptionistProfile([FromQuery] GetReceptionistProfileQuery query)
    {
        if (query is null) return BadRequest();

        var response = await _mediator.Send(query);

        if (response.Succcess)
        {
            return Ok(response);
        }

        return BadRequest(response);
    }

    [HttpPost("create-receptionist-profile")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> CreateReceptionistProfile([FromBody] CreateReceptionistProfileCommand command)
    {
        if (command is null) return BadRequest();

        var response = await _mediator.Send(command);

        if (response.Succcess)
        {
            return Ok(response);
        }

        return BadRequest(response);
    }

    [HttpPost("edit-receptionist-profile/{id}")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> EditReceptionistProfile(EditReceptionistProfileCommand command)
    {
        if (command is null) return BadRequest();

        var response = await _mediator.Send(command);

        if (response.Succcess)
        {
            return Ok(response);
        }

        return BadRequest(response);
    }

    [HttpDelete("delete-receptionist-profile/{id}")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> DeleteReceptionistProfile(DeleteReceptionistProfileCommand command)
    {
        if (command is null) return BadRequest();

        var response = await _mediator.Send(command);

        if (response.Succcess)
        {
            return Ok(response);
        }

        return BadRequest(response);
    }

}
