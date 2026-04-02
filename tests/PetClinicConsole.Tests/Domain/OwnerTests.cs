namespace PetClinicConsole.Tests.Domain;

using FluentAssertions;
using PetClinicConsole.Domain.Entities;

public class OwnerTests
{
    [Fact]
    public void FullName_ConcatenatesFirstAndLastName()
    {
        var owner = new Owner { FirstName = "George", LastName = "Franklin" };
        owner.FullName.Should().Be("George Franklin");
    }

    [Fact]
    public void Pets_DefaultsToEmptyList()
    {
        var owner = new Owner();
        owner.Pets.Should().NotBeNull().And.BeEmpty();
    }
}
