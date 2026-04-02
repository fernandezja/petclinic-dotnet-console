namespace PetClinicConsole.Tests.Services;

using Moq;
using FluentAssertions;
using PetClinicConsole.Application.Services;
using PetClinicConsole.Domain.Entities;
using PetClinicConsole.Domain.Interfaces;

public class VisitServiceTests
{
    private readonly Mock<IVisitRepository> _visitRepoMock = new();
    private readonly Mock<IPetRepository> _petRepoMock = new();
    private readonly VisitService _service;

    public VisitServiceTests() => _service = new VisitService(_visitRepoMock.Object, _petRepoMock.Object);

    [Fact]
    public async Task AddVisit_ValidDate_ReturnsSuccess()
    {
        var pet = new Pet { Id = 1, BirthDate = new DateOnly(2020, 1, 1) };
        var visit = new Visit { PetId = 1, VisitDate = new DateOnly(2023, 5, 1), Description = "Checkup" };
        _petRepoMock.Setup(r => r.GetByIdWithVisitsAsync(1)).ReturnsAsync(pet);
        _visitRepoMock.Setup(r => r.AddAsync(visit)).ReturnsAsync(visit);

        var result = await _service.AddVisitAsync(visit);

        result.IsSuccess.Should().BeTrue();
    }

    [Fact]
    public async Task AddVisit_BeforeBirthDate_ReturnsFailure()
    {
        var pet = new Pet { Id = 1, BirthDate = new DateOnly(2020, 6, 1) };
        var visit = new Visit { PetId = 1, VisitDate = new DateOnly(2020, 1, 1), Description = "Early visit" };
        _petRepoMock.Setup(r => r.GetByIdWithVisitsAsync(1)).ReturnsAsync(pet);

        var result = await _service.AddVisitAsync(visit);

        result.IsSuccess.Should().BeFalse();
        result.Error.Should().Contain("birth date");
    }

    [Fact]
    public async Task AddVisit_PetNotFound_ReturnsFailure()
    {
        var visit = new Visit { PetId = 99, VisitDate = new DateOnly(2023, 1, 1), Description = "Test" };
        _petRepoMock.Setup(r => r.GetByIdWithVisitsAsync(99)).ReturnsAsync((Pet?)null);

        var result = await _service.AddVisitAsync(visit);

        result.IsSuccess.Should().BeFalse();
    }

    [Fact]
    public async Task GetVisitsByPet_ReturnsVisits()
    {
        var visits = new List<Visit>
        {
            new() { Id = 1, PetId = 1, Description = "Visit 1" },
            new() { Id = 2, PetId = 1, Description = "Visit 2" }
        };
        _visitRepoMock.Setup(r => r.GetVisitsByPetIdAsync(1)).ReturnsAsync(visits);

        var result = await _service.GetVisitsByPetAsync(1);

        result.Should().HaveCount(2);
    }
}
