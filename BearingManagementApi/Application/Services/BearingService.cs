using BearingManagementApi.Application.Contracts;
using BearingManagementApi.Application.Interfaces;
using BearingManagementApi.Domain.Entities;

namespace BearingManagementApi.Application.Services;

public class BearingService(IBearingRepository bearingRepository) : IBearingService
{
    public async Task<IReadOnlyCollection<BearingDto>> GetAllAsync()
    {
        var bearing = await bearingRepository.GetAllAsync();
        return bearing.Select(MapToDto).ToList();
    }

    public async Task<BearingDto?> GetByIdAsync(int id)
    {
        var bearing = await bearingRepository.GetByIdAsync(id);
        return bearing is null ? null : MapToDto(bearing);
    }

    public async Task<BearingDto> CreateAsync(CreateBearingRequest request)
    {
        var deteTimeNow = DateTime.UtcNow;

        var bearing = new Bearing
        {
            Name = request.Name,
            Type = request.Type,
            Manufacturer = request.Manufacturer,
            Size = request.Size,
            CreatedAt = deteTimeNow,
            UpdatedAt = deteTimeNow
        };
        
        await bearingRepository.AddAsync(bearing);
        await bearingRepository.SaveChangesAsync();

        return MapToDto(bearing);
    }

    public async Task<bool> UpdateAsync(int id, UpdateBearingRequest request)
    {
        var existingBearing = await bearingRepository.GetByIdAsync(id);
        if (existingBearing is null)
        {
            return false;
        }
        existingBearing.Name = request.Name;
        existingBearing.Type = request.Type;
        existingBearing.Manufacturer = request.Manufacturer;
        existingBearing.Size = request.Size;
        existingBearing.UpdatedAt = DateTime.UtcNow;
        
        await bearingRepository.SaveChangesAsync();
        return true;
    }

    public async Task<bool> DeleteAsync(int id)
    {
        var existingBearing = await bearingRepository.GetByIdAsync(id);
        if (existingBearing is null)
        {
            return false;
        }
        bearingRepository.Delete(existingBearing);
        await bearingRepository.SaveChangesAsync();
        return true;
    }

    private static BearingDto MapToDto(Bearing bearing)
    {
        return new BearingDto
        {
            Id = bearing.Id,
            Name = bearing.Name,
            Type = bearing.Type,
            Manufacturer = bearing.Manufacturer,
            Size = bearing.Size,
            CreatedAt = bearing.CreatedAt,
            UpdatedAt = bearing.UpdatedAt
        };
    }
}