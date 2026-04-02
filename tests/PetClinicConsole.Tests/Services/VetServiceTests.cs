namespace PetClinicConsole.Tests.Services;

using Moq;
using FluentAssertions;
using PetClinicConsole.Application.Services;
using PetClinicConsole.Domain.Entities;
using PetClinicConsole.Domain.Interfaces;

public class VetServiceTests
{
    private readonly Mock<IVetRepository> _repoMock = new();
    private readonly VetService _service;

    public VetServiceTests() => _service = new VetService(_repoMock.Object);

    [Fact]
    public async Task AddVet_ValidData_ReturnsSuccess()
    {
        var vet = new Vet { FirstName = "Jane", LastName = "Smith" };
        _repoMock.Setup(r => r.AddAsync(vet)).ReturnsAsync(vet);

        var result = await _service.AddVetAsync(vet);

        result.IsSuccess.Should().BeTrue();
        _repoMock.Verify(r => r.AddAsync(vet), Times.Once);
    }

    [Theory]
    [InlineData("", "Smith")]
    [InlineData("Jane", "")]
    [InlineData("", "")]
    public async Task AddVet_MissingName_ReturnsFailure(string firstName, string lastName)
    {
        var vet = new Vet { FirstName = firstName, LastName = lastName };

        var result = await _service.AddVetAsync(vet);

        result.IsSuccess.Should().BeFalse();
        _repoMock.Verify(r => r.AddAsync(It.IsAny<Vet>()), Times.Never);
    }

    [Fact]
    public async Task GetAllVets_ReturnsList()
    {
        var vets = new List<Vet>
        {
            new() { Id = 1, FirstName = "James", LastName = "Carter" },
            new() { Id = 2, FirstName = "Helen", LastName = "Leary" }
        };
        _repoMock.Setup(r => r.GetAllWithSpecialtiesAsync()).ReturnsAsync(vets);

        var result = await _service.GetAllVetsAsync();

        result.Should().HaveCount(2);
    }

    [Fact]
    public async Task DeleteVet_CallsRepository()
    {
        var result = await _service.DeleteVetAsync(1);

        result.IsSuccess.Should().BeTrue();
        _repoMock.Verify(r => r.DeleteAsync(1), Times.Once);
    }
}
