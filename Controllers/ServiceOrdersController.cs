using Microsoft.AspNetCore.Mvc;
using VehicleServiceManagement.Api.DTOs;
using VehicleServiceManagement.Api.Exceptions;
using VehicleServiceManagement.Api.Models;
using VehicleServiceManagement.Api.Services;

namespace VehicleServiceManagement.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ServiceOrdersController : ControllerBase
{
    private readonly IVehicleServiceOrderService _serviceOrderService;

    public ServiceOrdersController(IVehicleServiceOrderService serviceOrderService)
    {
        _serviceOrderService = serviceOrderService;
    }

    [HttpGet]
    [ProducesResponseType(typeof(IReadOnlyList<ServiceOrderResponseDto>), StatusCodes.Status200OK)]
    public async Task<ActionResult<IReadOnlyList<ServiceOrderResponseDto>>> GetAll(
        [FromQuery] ServiceStatus? status,
        [FromQuery] string? registrationNumber)
    {
        var orders = await _serviceOrderService.GetAllAsync(status, registrationNumber);
        return Ok(orders);
    }

    [HttpGet("{id:int}")]
    [ProducesResponseType(typeof(ServiceOrderResponseDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<ServiceOrderResponseDto>> GetById(int id)
    {
        try
        {
            var order = await _serviceOrderService.GetByIdAsync(id);
            return Ok(order);
        }
        catch (ServiceOrderNotFoundException ex)
        {
            return NotFound(new { message = ex.Message });
        }
    }

    [HttpPost]
    [ProducesResponseType(typeof(ServiceOrderResponseDto), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<ServiceOrderResponseDto>> Create([FromBody] CreateServiceOrderDto dto)
    {
        var created = await _serviceOrderService.CreateAsync(dto);
        return CreatedAtAction(nameof(GetById), new { id = created.Id }, created);
    }

    [HttpPut("{id:int}")]
    [ProducesResponseType(typeof(ServiceOrderResponseDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<ServiceOrderResponseDto>> Update(int id, [FromBody] UpdateServiceOrderDto dto)
    {
        try
        {
            var updated = await _serviceOrderService.UpdateAsync(id, dto);
            return Ok(updated);
        }
        catch (ServiceOrderNotFoundException ex)
        {
            return NotFound(new { message = ex.Message });
        }
    }

    [HttpPatch("{id:int}/status")]
    [ProducesResponseType(typeof(ServiceOrderResponseDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<ServiceOrderResponseDto>> UpdateStatus(int id, [FromQuery] ServiceStatus status)
    {
        try
        {
            var updated = await _serviceOrderService.UpdateStatusAsync(id, status);
            return Ok(updated);
        }
        catch (ServiceOrderNotFoundException ex)
        {
            return NotFound(new { message = ex.Message });
        }
    }

    [HttpDelete("{id:int}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Delete(int id)
    {
        try
        {
            await _serviceOrderService.DeleteAsync(id);
            return NoContent();
        }
        catch (ServiceOrderNotFoundException ex)
        {
            return NotFound(new { message = ex.Message });
        }
    }
}
