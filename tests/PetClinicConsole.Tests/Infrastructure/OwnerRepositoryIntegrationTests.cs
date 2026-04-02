namespace PetClinicConsole.Tests.Infrastructure;

using Microsoft.EntityFrameworkCore;
using FluentAssertions;
using PetClinicConsole.Domain.Entities;
using PetClinicConsole.Infrastructure.Data;
using PetClinicConsole.Infrastructure.Repositories;

public class OwnerRepositoryIntegrationTests : IDisposable
{
    private readonly PetClinicDbContext _db;
    private readonly OwnerRepository _repo;

    public OwnerRepositoryIntegrationTests()
    {
        var options = new DbContextOptionsBuilder<PetClinicDbContext>()
            .UseInMemoryDatabase(Guid.NewGuid().ToString())
            .Options;
        _db = new PetClinicDbContext(options);
        _repo = new OwnerRepository(_db);
    }

    [Fact]
    public async Task AddAsync_PersistsOwner()
    {
        var owner = new Owner { FirstName = "Test", LastName = "User", Telephone = "1234567890", Address = "123 St", City = "City" };

        var added = await _repo.AddAsync(owner);

        added.Id.Should().BeGreaterThan(0);
    }

    [Fact]
    public async Task GetAllAsync_ReturnsAllOwners()
    {
        _db.Owners.AddRange(
            new Owner { FirstName = "A", LastName = "B", Telephone = "1111111111", Address = "x", City = "y" },
            new Owner { FirstName = "C", LastName = "D", Telephone = "2222222222", Address = "x", City = "y" });
        await _db.SaveChangesAsync();

        var owners = await _repo.GetAllAsync();

        owners.Should().HaveCount(2);
    }

    [Fact]
    public async Task FindByLastNameAsync_ReturnsMatches()
    {
        _db.Owners.AddRange(
            new Owner { FirstName = "John", LastName = "Smith", Telephone = "1111111111", Address = "x", City = "y" },
            new Owner { FirstName = "Jane", LastName = "Doe", Telephone = "2222222222", Address = "x", City = "y" });
        await _db.SaveChangesAsync();

        var result = await _repo.FindByLastNameAsync("Smith");

        result.Should().HaveCount(1);
        result.First().LastName.Should().Be("Smith");
    }

    [Fact]
    public async Task DeleteAsync_RemovesOwner()
    {
        var owner = new Owner { FirstName = "Del", LastName = "Me", Telephone = "9999999999", Address = "x", City = "y" };
        _db.Owners.Add(owner);
        await _db.SaveChangesAsync();

        await _repo.DeleteAsync(owner.Id);

        _db.Owners.Should().BeEmpty();
    }

    public void Dispose() => _db.Dispose();
}
