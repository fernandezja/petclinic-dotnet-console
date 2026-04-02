namespace PetClinicConsole.Tests.Services;

using Moq;
using FluentAssertions;
using PetClinicConsole.Application.Services;
using PetClinicConsole.Domain.Entities;
using PetClinicConsole.Domain.Interfaces;

public class PetServiceTests
{
    private readonly Mock<IPetRepository> _petRepoMock = new();
    private readonly Mock<IOwnerRepository> _ownerRepoMock = new();
    private readonly PetService _service;

    public PetServiceTests() => _service = new PetService(_petRepoMock.Object, _ownerRepoMock.Object);

    [Fact]
    public async Task AddPet_ValidData_ReturnsSuccess()
    {
        var owner = new Owner { Id = 1, Pets = new List<Pet>() };
        var pet = new Pet { Name = "Rex", BirthDate = new DateOnly(2020, 1, 1), OwnerId = 1 };
        _ownerRepoMock.Setup(r => r.GetByIdWithPetsAsync(1)).ReturnsAsync(owner);
        _petRepoMock.Setup(r => r.AddAsync(pet)).ReturnsAsync(pet);

        var result = await _service.AddPetAsync(pet);

        result.IsSuccess.Should().BeTrue();
    }

    [Fact]
    public async Task AddPet_FutureBirthDate_ReturnsFailure()
    {
        var pet = new Pet { Name = "Rex", BirthDate = DateOnly.FromDateTime(DateTime.Today.AddDays(1)), OwnerId = 1 };

        var result = await _service.AddPetAsync(pet);

        result.IsSuccess.Should().BeFalse();
        result.Error.Should().Contain("future");
    }

    [Fact]
    public async Task AddPet_DuplicateName_ReturnsFailure()
    {
        var existingPet = new Pet { Name = "Rex" };
        var owner = new Owner { Id = 1, Pets = new List<Pet> { existingPet } };
        var pet = new Pet { Name = "rex", BirthDate = new DateOnly(2021, 5, 1), OwnerId = 1 };
        _ownerRepoMock.Setup(r => r.GetByIdWithPetsAsync(1)).ReturnsAsync(owner);

        var result = await _service.AddPetAsync(pet);

        result.IsSuccess.Should().BeFalse();
        result.Error.Should().Contain("already has a pet");
    }

    [Fact]
    public async Task AddPet_OwnerNotFound_ReturnsFailure()
    {
        var pet = new Pet { Name = "Rex", BirthDate = new DateOnly(2020, 1, 1), OwnerId = 99 };
        _ownerRepoMock.Setup(r => r.GetByIdWithPetsAsync(99)).ReturnsAsync((Owner?)null);

        var result = await _service.AddPetAsync(pet);

        result.IsSuccess.Should().BeFalse();
    }

    [Fact]
    public async Task UpdatePet_FutureBirthDate_ReturnsFailure()
    {
        var pet = new Pet { Id = 1, Name = "Rex", BirthDate = DateOnly.FromDateTime(DateTime.Today.AddDays(5)) };

        var result = await _service.UpdatePetAsync(pet);

        result.IsSuccess.Should().BeFalse();
    }
}
