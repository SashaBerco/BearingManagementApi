using BearingManagementApi.Application.Contracts;
using BearingManagementApi.Application.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace BearingManagementApi.Controllers;

[ApiController]
[Route("api/[controller]")]
public class BearingsController(IBearingService bearingService) : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<IReadOnlyCollection<BearingDto>>> GetAll()
    {
        var bearings = await bearingService.GetAllAsync();
        return Ok(bearings);   
    }
    
    [HttpGet("{id}")]
    public async Task<ActionResult<BearingDto>> GetById(int id)
    {
        var bearing = await bearingService.GetByIdAsync(id);
        return bearing is null ? NotFound() : Ok(bearing);
    }
    
    [HttpPost]
    [Authorize(Roles = "Admin")]
    public async Task<ActionResult<BearingDto>> Create(CreateBearingRequest request)
    {
        var createdBearing = await bearingService.CreateAsync(request);
        return CreatedAtAction(nameof(GetById), new { id = createdBearing.Id }, createdBearing);
    }
    
    [HttpPut("{id}")]
    [Authorize(Roles = "Admin")]
    public async Task<ActionResult<bool>> Update(int id, UpdateBearingRequest request)
    {
        var updatedBearing = await bearingService.UpdateAsync(id, request);
        return updatedBearing ? Ok() : NotFound();
    }
    
    [HttpDelete("{id}")]
    [Authorize(Roles = "Admin")]
    public async Task<ActionResult<bool>> Delete(int id)
    {
        var deletedBearing = await bearingService.DeleteAsync(id);
        return deletedBearing ? Ok() : NotFound();
    }
}