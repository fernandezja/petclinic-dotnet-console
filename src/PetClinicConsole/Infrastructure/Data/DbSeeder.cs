namespace PetClinicConsole.Infrastructure.Data;

using Microsoft.EntityFrameworkCore;
using PetClinicConsole.Domain.Entities;

/// <summary>Seeds the database with initial data if empty.</summary>
public static class DbSeeder
{
    public static async Task SeedAsync(PetClinicDbContext db)
    {
        if (await db.PetTypes.AnyAsync()) return;

        var cat = new PetType { Name = "cat" };
        var dog = new PetType { Name = "dog" };
        var lizard = new PetType { Name = "lizard" };
        var snake = new PetType { Name = "snake" };
        var bird = new PetType { Name = "bird" };
        var hamster = new PetType { Name = "hamster" };
        await db.PetTypes.AddRangeAsync(cat, dog, lizard, snake, bird, hamster);
        await db.SaveChangesAsync();

        var radiology = new Specialty { Name = "radiology" };
        var surgery = new Specialty { Name = "surgery" };
        var dentistry = new Specialty { Name = "dentistry" };
        var internalMed = new Specialty { Name = "internal medicine" };
        var cardiology = new Specialty { Name = "cardiology" };
        await db.Specialties.AddRangeAsync(radiology, surgery, dentistry, internalMed, cardiology);
        await db.SaveChangesAsync();

        var vets = new List<Vet>
        {
            new() { FirstName = "James", LastName = "Carter", Specialties = [] },
            new() { FirstName = "Helen", LastName = "Leary", Specialties = [radiology] },
            new() { FirstName = "Linda", LastName = "Douglas", Specialties = [surgery, dentistry] },
            new() { FirstName = "Rafael", LastName = "Ortega", Specialties = [surgery] },
            new() { FirstName = "Henry", LastName = "Stevens", Specialties = [radiology] },
            new() { FirstName = "Sharon", LastName = "Jenkins", Specialties = [] },
        };
        await db.Vets.AddRangeAsync(vets);
        await db.SaveChangesAsync();

        var owners = new List<Owner>
        {
            new()
            {
                FirstName = "George", LastName = "Franklin",
                Address = "110 W. Liberty St.", City = "Madison", Telephone = "6085551023",
                Pets = [new Pet { Name = "Leo", BirthDate = new DateOnly(2010, 9, 7), Type = cat,
                    Visits = [
                        new Visit { VisitDate = new DateOnly(2023, 1, 3), Description = "Rabies shots" },
                        new Visit { VisitDate = new DateOnly(2023, 6, 4), Description = "Neutered" }
                    ]}]
            },
            new()
            {
                FirstName = "Betty", LastName = "Davis",
                Address = "638 Cardinal Ave.", City = "Sun Prairie", Telephone = "6085551749",
                Pets = [new Pet { Name = "Basil", BirthDate = new DateOnly(2012, 8, 6), Type = hamster,
                    Visits = [new Visit { VisitDate = new DateOnly(2023, 8, 28), Description = "Stomach ache" }]}]
            },
            new()
            {
                FirstName = "Eduardo", LastName = "Rodriquez",
                Address = "2693 Commerce St.", City = "McFarland", Telephone = "6085558763",
                Pets = [
                    new Pet { Name = "Rosy", BirthDate = new DateOnly(2011, 4, 17), Type = dog },
                    new Pet { Name = "Jewel", BirthDate = new DateOnly(2010, 3, 7), Type = dog }
                ]
            },
            new()
            {
                FirstName = "Harold", LastName = "Davis",
                Address = "563 Friendly St.", City = "Windsor", Telephone = "6085553198",
                Pets = [new Pet { Name = "Iggy", BirthDate = new DateOnly(2010, 11, 30), Type = lizard }]
            },
            new()
            {
                FirstName = "Peter", LastName = "McTavish",
                Address = "2387 S. Fair Way", City = "Madison", Telephone = "6085552765",
                Pets = [new Pet { Name = "George", BirthDate = new DateOnly(2010, 1, 20), Type = snake }]
            },
            new()
            {
                FirstName = "Jean", LastName = "Coleman",
                Address = "105 N. Lake St.", City = "Monona", Telephone = "6085552654",
                Pets = [
                    new Pet { Name = "Samantha", BirthDate = new DateOnly(2012, 9, 4), Type = cat,
                        Visits = [new Visit { VisitDate = new DateOnly(2023, 3, 4), Description = "Spayed" }]},
                    new Pet { Name = "Max", BirthDate = new DateOnly(2012, 9, 4), Type = cat }
                ]
            },
            new()
            {
                FirstName = "Jeff", LastName = "Black",
                Address = "1450 Oak Blvd.", City = "Monona", Telephone = "6085555387",
                Pets = [new Pet { Name = "Lucky", BirthDate = new DateOnly(2011, 8, 6), Type = bird }]
            },
            new()
            {
                FirstName = "Maria", LastName = "Escobito",
                Address = "345 Maple St.", City = "Madison", Telephone = "6085557683",
                Pets = [new Pet { Name = "Mulligan", BirthDate = new DateOnly(2007, 2, 24), Type = dog }]
            },
            new()
            {
                FirstName = "David", LastName = "Schroeder",
                Address = "2749 Blackhawk Trail", City = "Madison", Telephone = "6085559435",
                Pets = [new Pet { Name = "Freddy", BirthDate = new DateOnly(2010, 3, 9), Type = bird }]
            },
            new()
            {
                FirstName = "Carlos", LastName = "Estaban",
                Address = "2335 Independence La.", City = "Waunakee", Telephone = "6085555487",
                Pets = [
                    new Pet { Name = "Lucky", BirthDate = new DateOnly(2010, 6, 24), Type = dog },
                    new Pet { Name = "Sly", BirthDate = new DateOnly(2012, 6, 8), Type = cat }
                ]
            },
        };

        await db.Owners.AddRangeAsync(owners);
        await db.SaveChangesAsync();
    }
}
