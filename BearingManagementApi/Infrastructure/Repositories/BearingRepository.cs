using BearingManagementApi.Application.Interfaces;
using BearingManagementApi.Domain.Entities;
using BearingManagementApi.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace BearingManagementApi.Infrastructure.Repositories;

public class BearingRepository(BearingDbContext dbContext): Repository<Bearing>(dbContext), IBearingRepository
{
    public async  Task<List<Bearing>> GetAllAsync()
    {
        return await DbContext.Bearings
            .AsNoTracking()
            .OrderByDescending(x => x.CreatedAt)
            .ToListAsync();    
    }
}