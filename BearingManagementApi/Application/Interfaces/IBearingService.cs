using BearingManagementApi.Application.Contracts;

namespace BearingManagementApi.Application.Interfaces;

public interface IBearingService
{
    Task<IReadOnlyCollection<BearingDto>> GetAllAsync();
    Task<BearingDto?> GetByIdAsync(int id);
    Task<BearingDto> CreateAsync(CreateBearingRequest request);
    Task<bool> UpdateAsync(int id, UpdateBearingRequest request);
    Task<bool> DeleteAsync(int id);
    
}