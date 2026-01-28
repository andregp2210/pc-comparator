using Asp.Versioning;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using PCComparator.Application.DTOs.Requests;
using PCComparator.Application.DTOs.Responses;
using PCComparator.Application.Features.Equipment.Commands.CreateEquipment;
using PCComparator.Application.Features.Equipment.Commands.DeleteEquipment;
using PCComparator.Application.Features.Equipment.Commands.UpdateEquipment;
using PCComparator.Application.Features.Equipment.Queries.GetEquipmentById;
using PCComparator.Application.Features.Equipment.Queries.GetEquipments;

namespace PCComparator.API.Controllers;

[ApiController]
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/[controller]")]
[Authorize]
public class EquipmentController : ControllerBase
{
    private readonly IMediator _mediator;

    public EquipmentController(IMediator mediator)
    {
        _mediator = mediator;
    }

    /// <summary>
    /// Get paginated list of equipment with optional filters
    /// </summary>
    /// <param name="request">Filter parameters</param>
    /// <returns>Paginated list of equipment</returns>
    [HttpGet]
    [ProducesResponseType(typeof(PagedResponse<EquipmentResponse>), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public async Task<IActionResult> GetEquipments([FromQuery] EquipmentFilterRequest request)
    {
        var query = new GetEquipmentsQuery(
            MinRAM: request.MinRAM,
            MaxRAM: request.MaxRAM,
            StorageType: request.StorageType,
            MinWeight: request.MinWeight,
            MaxWeight: request.MaxWeight,
            SortBy: request.SortBy,
            SortOrder: request.SortOrder,
            Page: request.Page,
            PageSize: request.PageSize
        );

        var result = await _mediator.Send(query);
        return Ok(result);
    }

    /// <summary>
    /// Get equipment by ID
    /// </summary>
    /// <param name="id">Equipment ID</param>
    /// <returns>Equipment details</returns>
    [HttpGet("{id}")]
    [ProducesResponseType(typeof(ApiResponse<EquipmentResponse>), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetEquipmentById(int id)
    {
        var query = new GetEquipmentByIdQuery(id);
        var result = await _mediator.Send(query);
        var response = ApiResponse<EquipmentResponse>.SuccessResponse(result);
        return Ok(response);
    }

    /// <summary>
    /// Create new equipment (Admin only)
    /// </summary>
    /// <param name="request">Equipment data</param>
    /// <returns>Created equipment</returns>
    [HttpPost]
    [Authorize(Roles = "Admin")]
    [ProducesResponseType(typeof(ApiResponse<EquipmentResponse>), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    public async Task<IActionResult> CreateEquipment([FromBody] CreateEquipmentRequest request)
    {
        var command = new CreateEquipmentCommand(
            RAMValue: request.RAMValue,
            RAMUnit: request.RAMUnit,
            StorageValue: request.StorageValue,
            StorageUnit: request.StorageUnit,
            StorageType: request.StorageType,
            USB2Count: request.USB2Count,
            USB3Count: request.USB3Count,
            USBCCount: request.USBCCount,
            WeightValue: request.WeightValue,
            WeightUnit: request.WeightUnit,
            PSUWatts: request.PSUWatts,
            ProcessorName: request.ProcessorName,
            GraphicsCardName: request.GraphicsCardName
        );

        var result = await _mediator.Send(command);
        var response = ApiResponse<EquipmentResponse>.SuccessResponse(result);
        return CreatedAtAction(nameof(GetEquipmentById), new { id = result.Id }, response);
    }

    /// <summary>
    /// Update equipment (Admin only)
    /// </summary>
    /// <param name="id">Equipment ID</param>
    /// <param name="request">Updated equipment data</param>
    /// <returns>Updated equipment</returns>
    [HttpPut("{id}")]
    [Authorize(Roles = "Admin")]
    [ProducesResponseType(typeof(ApiResponse<EquipmentResponse>), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> UpdateEquipment(int id, [FromBody] UpdateEquipmentRequest request)
    {
        var command = new UpdateEquipmentCommand(
            Id: id,
            RAMValue: request.RAMValue,
            RAMUnit: request.RAMUnit,
            StorageValue: request.StorageValue,
            StorageUnit: request.StorageUnit,
            StorageType: request.StorageType,
            USB2Count: request.USB2Count,
            USB3Count: request.USB3Count,
            USBCCount: request.USBCCount,
            WeightValue: request.WeightValue,
            WeightUnit: request.WeightUnit,
            PSUWatts: request.PSUWatts,
            ProcessorName: request.ProcessorName,
            GraphicsCardName: request.GraphicsCardName
        );

        var result = await _mediator.Send(command);
        var response = ApiResponse<EquipmentResponse>.SuccessResponse(result);
        return Ok(response);
    }

    /// <summary>
    /// Delete equipment (Admin only)
    /// </summary>
    /// <param name="id">Equipment ID</param>
    /// <returns>No content</returns>
    [HttpDelete("{id}")]
    [Authorize(Roles = "Admin")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> DeleteEquipment(int id)
    {
        var command = new DeleteEquipmentCommand(id);
        await _mediator.Send(command);
        return NoContent();
    }
}
