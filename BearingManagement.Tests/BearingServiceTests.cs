using BearingManagementApi.Application.Contracts;
using BearingManagementApi.Application.Interfaces;
using BearingManagementApi.Application.Services;
using BearingManagementApi.Domain.Entities;

namespace BearingManagement.Tests;

[TestFixture]
public class BearingServiceTests
{
    private BearingService _bearingService = null!;
    private InMemoryBearingRepository _repository = null!;
   
    [SetUp]
    public void SetUp()
    {
        _repository = new InMemoryBearingRepository();
        _bearingService = new BearingService(_repository);
    }

    [Test]
    public async Task CreateAsync_ShouldCreateBearing()
    {
        // Arrange
        var request = new CreateBearingRequest
        {
            Name = "6204",
            Type = "Ball Bearing",
            Manufacturer = "SKF",
            Size = "20x47x14"
        };
        
        // Act
        var created = await _bearingService.CreateAsync(request);
        var allBearings = await _bearingService.GetAllAsync();

        // Assert
        Assert.That(created.Id, Is.GreaterThan(0));
        Assert.That(created.Name, Is.EqualTo("6204"));
        Assert.That(created.Type, Is.EqualTo("Ball Bearing"));
        Assert.That(allBearings.Count, Is.EqualTo(1));
    }

    [Test]
    public async Task UpdateAndDeleteAsync_ShouldUpdateThenDeleteBearing()
    {
        // Arrange
        var created = await _bearingService.CreateAsync(new CreateBearingRequest
        {
            Name = "6205",
            Type = "Ball Bearing",
            Manufacturer = "FAG",
            Size = "25x52x15"
        });

        // Act
        var updateResult = await _bearingService.UpdateAsync(created.Id, new UpdateBearingRequest
        {
            Name = "30205",
            Type = "Tapered Roller Bearing",
            Manufacturer = "SKF",
            Size = "25x52x16"
        });

        // Act
        var updated = await _bearingService.GetByIdAsync(created.Id);
        var deleteResult = await _bearingService.DeleteAsync(created.Id);
        var afterDelete = await _bearingService.GetByIdAsync(created.Id);

        // Assert
        Assert.That(updateResult, Is.True);
        Assert.That(updated, Is.Not.Null);
        Assert.That(updated!.Name, Is.EqualTo("30205"));
        Assert.That(updated.Type, Is.EqualTo("Tapered Roller Bearing"));
        Assert.That(deleteResult, Is.True);
        Assert.That(afterDelete, Is.Null);
    }
    
    private sealed class InMemoryBearingRepository : IBearingRepository
    {
        private readonly List<Bearing> _items = [];
        private int _nextId = 1;

        public Task<List<Bearing>> GetAllAsync()
        {
            return Task.FromResult(_items
                .OrderByDescending(x => x.CreatedAt)
                .ToList());
        }
        
        public Task<Bearing?> GetByIdAsync(int id, CancellationToken cancellationToken = default)
        {
            return Task.FromResult(_items.FirstOrDefault(x => x.Id == id));
        }

        public Task AddAsync(Bearing entity, CancellationToken cancellationToken = default)
        {
            entity.Id = _nextId++;
            _items.Add(entity);
            return Task.CompletedTask;
            
        }

        public void Update(Bearing entity)
        {
        }

        public void Delete(Bearing entity)
        {
            _items.Remove(entity);
        }

        public Task SaveChangesAsync(CancellationToken cancellationToken = default)
        {
            return Task.CompletedTask;
        }
        
    }
    
}