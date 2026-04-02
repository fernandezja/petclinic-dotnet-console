namespace PetClinicConsole.Tests.Services;

using Moq;
using FluentAssertions;
using PetClinicConsole.Application.Services;
using PetClinicConsole.Domain.Entities;
using PetClinicConsole.Domain.Interfaces;

public class OwnerServiceTests
{
    private readonly Mock<IOwnerRepository> _repoMock = new();
    private readonly OwnerService _service;

    public OwnerServiceTests() => _service = new OwnerService(_repoMock.Object);

    [Fact]
    public async Task AddOwner_ValidTelephone_ReturnsSuccess()
    {
        var owner = new Owner { FirstName = "John", LastName = "Doe", Telephone = "1234567890" };
        _repoMock.Setup(r => r.AddAsync(It.IsAny<Owner>())).ReturnsAsync(owner);

        var result = await _service.AddOwnerAsync(owner);

        result.IsSuccess.Should().BeTrue();
        _repoMock.Verify(r => r.AddAsync(owner), Times.Once);
    }

    [Theory]
    [InlineData("123")]
    [InlineData("12345678901")]
    [InlineData("abcdefghij")]
    [InlineData("")]
    public async Task AddOwner_InvalidTelephone_ReturnsFailure(string telephone)
    {
        var owner = new Owner { FirstName = "John", LastName = "Doe", Telephone = telephone };

        var result = await _service.AddOwnerAsync(owner);

        result.IsSuccess.Should().BeFalse();
        result.Error.Should().Contain("10 digits");
        _repoMock.Verify(r => r.AddAsync(It.IsAny<Owner>()), Times.Never);
    }

    [Fact]
    public async Task GetAllOwners_ReturnsAllOwners()
    {
        var owners = new List<Owner>
        {
            new() { Id = 1, FirstName = "Alice", LastName = "Smith", Telephone = "1111111111" },
            new() { Id = 2, FirstName = "Bob", LastName = "Jones", Telephone = "2222222222" }
        };
        _repoMock.Setup(r => r.GetAllAsync()).ReturnsAsync(owners);

        var result = await _service.GetAllOwnersAsync();

        result.Should().HaveCount(2);
    }

    [Fact]
    public async Task FindByLastName_ReturnsMatchingOwners()
    {
        var owners = new List<Owner> { new() { LastName = "Smith", Telephone = "1234567890" } };
        _repoMock.Setup(r => r.FindByLastNameAsync("Smith")).ReturnsAsync(owners);

        var result = await _service.FindOwnersByLastNameAsync("Smith");

        result.Should().HaveCount(1);
    }

    [Fact]
    public async Task DeleteOwner_ExistingOwner_ReturnsSuccess()
    {
        var owner = new Owner { Id = 1, FirstName = "John", LastName = "Doe", Telephone = "1234567890" };
        _repoMock.Setup(r => r.GetByIdWithPetsAsync(1)).ReturnsAsync(owner);

        var result = await _service.DeleteOwnerAsync(1);

        result.IsSuccess.Should().BeTrue();
        _repoMock.Verify(r => r.DeleteAsync(1), Times.Once);
    }

    [Fact]
    public async Task DeleteOwner_NotFound_ReturnsFailure()
    {
        _repoMock.Setup(r => r.GetByIdWithPetsAsync(99)).ReturnsAsync((Owner?)null);

        var result = await _service.DeleteOwnerAsync(99);

        result.IsSuccess.Should().BeFalse();
        _repoMock.Verify(r => r.DeleteAsync(It.IsAny<int>()), Times.Never);
    }
}
