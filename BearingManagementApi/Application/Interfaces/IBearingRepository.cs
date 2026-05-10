using BearingManagementApi.Domain.Entities;

namespace BearingManagementApi.Application.Interfaces;

public interface IBearingRepository : IRepository<Bearing>
{
    Task<List<Bearing>> GetAllAsync();
}