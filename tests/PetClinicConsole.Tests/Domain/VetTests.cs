namespace PetClinicConsole.Tests.Domain;

using FluentAssertions;
using PetClinicConsole.Domain.Entities;

public class VetTests
{
    [Fact]
    public void FullName_ConcatenatesFirstAndLastName()
    {
        var vet = new Vet { FirstName = "Helen", LastName = "Leary" };
        vet.FullName.Should().Be("Helen Leary");
    }

    [Fact]
    public void SpecialtiesDisplay_NoSpecialties_ReturnsNone()
    {
        var vet = new Vet { Specialties = new List<Specialty>() };
        vet.SpecialtiesDisplay.Should().Be("none");
    }

    [Fact]
    public void SpecialtiesDisplay_WithSpecialties_ReturnsCommaSeparated()
    {
        var vet = new Vet
        {
            Specialties = new List<Specialty>
            {
                new() { Name = "surgery" },
                new() { Name = "dentistry" }
            }
        };
        vet.SpecialtiesDisplay.Should().Be("surgery, dentistry");
    }
}
