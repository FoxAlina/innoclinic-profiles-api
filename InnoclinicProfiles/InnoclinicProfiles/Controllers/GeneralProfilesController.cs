using InnoclinicProfiles.Application.UseCases.GeneralProfiles.Commands.CreateGeneralProfile;
using InnoclinicProfiles.Application.UseCases.GeneralProfiles.Commands.DeleteGeneralProfile;
using InnoclinicProfiles.Application.UseCases.GeneralProfiles.Commands.EditGeneralProfile;
using InnoclinicProfiles.Application.UseCases.GeneralProfiles.Queries.GetGeneralProfile;
using InnoclinicProfiles.Application.UseCases.GeneralProfiles.Queries.GetGeneralProfilesList;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace InnoclinicProfiles.WebApi.Controllers;

[Route("api/[controller]")]
[ApiController]
public class GeneralProfilesController : ControllerBase
{
    private readonly IMediator _mediator;

    public GeneralProfilesController(IMediator mediator)
    {
        _mediator = mediator;
    }

    [HttpGet("general-profiles-list")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> GetGeneralProfilesList([FromQuery] GetGeneralProfilesListQuery query)
    {
        var response = await _mediator.Send(query);

        if (response.Succcess)
        {
            return Ok(response);
        }

        return BadRequest(response);
    }

    [HttpGet("get-general-profile")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> GetGeneralProfile([FromQuery] GetGeneralProfileQuery query)
    {
        if (query is null) return BadRequest();

        var response = await _mediator.Send(query);

        if (response.Succcess)
        {
            return Ok(response);
        }

        return BadRequest(response);
    }

    [HttpPost("create-general-profile")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> CreateGeneralProfile([FromBody] CreateGeneralProfileCommand command)
    {
        if (command is null) return BadRequest();

        var response = await _mediator.Send(command);

        if (response.Succcess)
        {
            return Ok(response);
        }

        return BadRequest(response);
    }

    [HttpPost("edit-general-profile/{id}")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> EditGeneralProfile(EditGeneralProfileCommand command)
    {
        if (command is null) return BadRequest();

        var response = await _mediator.Send(command);

        if (response.Succcess)
        {
            return Ok(response);
        }

        return BadRequest(response);
    }

    [HttpDelete("delete-general-profile/{id}")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> DeleteGeneralProfile(DeleteGeneralProfileCommand command)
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
