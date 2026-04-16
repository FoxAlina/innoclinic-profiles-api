using InnoclinicProfiles.Application.UseCases.DoctorProfiles.Commands.ChangeStatus;
using InnoclinicProfiles.Application.UseCases.DoctorProfiles.Commands.CreateDoctorProfile;
using InnoclinicProfiles.Application.UseCases.DoctorProfiles.Commands.DeleteDoctorProfile;
using InnoclinicProfiles.Application.UseCases.DoctorProfiles.Commands.EditDoctorProfile;
using InnoclinicProfiles.Application.UseCases.DoctorProfiles.Queries.GetDoctorProfile;
using InnoclinicProfiles.Application.UseCases.DoctorProfiles.Queries.GetDoctorProfilesList;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace InnoclinicProfiles.WebApi.Controllers;

[Route("api/[controller]")]
[ApiController]
public class DoctorProfilesController : ControllerBase
{
    private readonly IMediator _mediator;

    public DoctorProfilesController(IMediator mediator)
    {
        _mediator = mediator;
    }

    [HttpGet("doctor-profiles-list")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> GetDoctorProfilesList([FromQuery] GetDoctorProfilesListQuery query)
    {
        var response = await _mediator.Send(query);

        if (response.Succcess)
        {
            return Ok(response);
        }

        return BadRequest(response);
    }

    [HttpGet("get-doctor-profile")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> GetDoctorProfile([FromQuery] GetDoctorProfileQuery query)
    {
        if (query is null) return BadRequest();

        var response = await _mediator.Send(query);

        if (response.Succcess)
        {
            return Ok(response);
        }

        return BadRequest(response);
    }

    [HttpPost("create-doctor-profile")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> CreateDoctorProfile([FromBody] CreateDoctorProfileCommand command)
    {
        if (command is null) return BadRequest();

        var response = await _mediator.Send(command);

        if (response.Succcess)
        {
            return Ok(response);
        }

        return BadRequest(response);
    }

    [HttpPost("edit-doctor-profile/{id}")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> EditDoctorProfile(EditDoctorProfileCommand command)
    {
        if (command is null) return BadRequest();

        var response = await _mediator.Send(command);

        if (response.Succcess)
        {
            return Ok(response);
        }

        return BadRequest(response);
    }

    [HttpPost("change-doctor-profile-status/{id}")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> ChangeStatus(ChangeDoctorProfileStatusCommand command)
    {
        if (command is null) return BadRequest();

        var response = await _mediator.Send(command);

        if (response.Succcess)
        {
            return Ok(response);
        }

        return BadRequest(response);
    }

    [HttpDelete("delete-doctor-profile/{id}")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> DeleteDoctorProfile(DeleteDoctorProfileCommand command)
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
