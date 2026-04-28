using InnoclinicProfiles.Application.UseCases.PatientProfiles.Commands.CreatePatientProfile;
using InnoclinicProfiles.Application.UseCases.PatientProfiles.Commands.DeletePatientProfile;
using InnoclinicProfiles.Application.UseCases.PatientProfiles.Commands.EditPatientProfile;
using InnoclinicProfiles.Application.UseCases.PatientProfiles.Queries.GetPatientProfile;
using InnoclinicProfiles.Application.UseCases.PatientProfiles.Queries.GetPatientProfilesList;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace InnoclinicProfiles.WebApi.Controllers;

[Route("api/[controller]")]
[ApiController]
public class PatientProfilesController : ControllerBase
{
    private readonly IMediator _mediator;

    public PatientProfilesController(IMediator mediator)
    {
        _mediator = mediator;
    }

    [HttpGet("patient-profiles-list")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> GetPatientProfilesList([FromQuery] GetPatientProfilesListQuery query)
    {
        var response = await _mediator.Send(query);

        if (response.Succcess)
        {
            return Ok(response);
        }

        return BadRequest(response);
    }

    [HttpGet("get-patient-profile")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> GetPatientProfile([FromQuery] GetPatientProfileQuery query)
    {
        if (query is null) return BadRequest();

        var response = await _mediator.Send(query);

        if (response.Succcess)
        {
            return Ok(response);
        }

        return BadRequest(response);
    }

    [HttpPost("create-patient-profile")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> CreatePatientProfile([FromBody] CreatePatientProfileCommand command)
    {
        if (command is null) return BadRequest();

        var response = await _mediator.Send(command);

        if (response.Succcess)
        {
            return Ok(response);
        }

        return BadRequest(response);
    }

    [HttpPost("edit-patient-profile/{id}")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> EditPatientProfile(EditPatientProfileCommand command)
    {
        if (command is null) return BadRequest();

        var response = await _mediator.Send(command);

        if (response.Succcess)
        {
            return Ok(response);
        }

        return BadRequest(response);
    }

    [HttpDelete("delete-patient-profile/{id}")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> DeletePatientProfile(DeletePatientProfileCommand command)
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
