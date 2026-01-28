using Asp.Versioning;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using PCComparator.Application.DTOs.Requests;
using PCComparator.Application.DTOs.Responses;
using PCComparator.Application.Features.Comparison.Commands.CompareEquipment;

namespace PCComparator.API.Controllers;

[ApiController]
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/[controller]")]
[Authorize]
public class ComparisonController : ControllerBase
{
    private readonly IMediator _mediator;

    public ComparisonController(IMediator mediator)
    {
        _mediator = mediator;
    }

    /// <summary>
    /// Compare two equipment items
    /// </summary>
    /// <param name="request">Comparison request with two equipment IDs</param>
    /// <returns>Detailed comparison with scores and recommendation</returns>
    [HttpPost("compare")]
    [ProducesResponseType(typeof(ApiResponse<ComparisonResponse>), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Compare([FromBody] ComparisonRequest request)
    {
        var command = new CompareEquipmentCommand(
            Equipment1Id: request.Equipment1Id,
            Equipment2Id: request.Equipment2Id
        );

        var result = await _mediator.Send(command);
        var response = ApiResponse<ComparisonResponse>.SuccessResponse(result);
        return Ok(response);
    }
}
