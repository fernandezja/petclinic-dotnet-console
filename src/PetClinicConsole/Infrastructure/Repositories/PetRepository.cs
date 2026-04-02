namespace PetClinicConsole.Infrastructure.Repositories;

using Microsoft.EntityFrameworkCore;
using PetClinicConsole.Domain.Entities;
using PetClinicConsole.Domain.Interfaces;
using PetClinicConsole.Infrastructure.Data;

public class PetRepository(PetClinicDbContext db) : IPetRepository
{
    public async Task<IEnumerable<PetType>> GetPetTypesAsync() =>
        await db.PetTypes.OrderBy(t => t.Name).ToListAsync();

    public async Task<Pet?> GetByIdWithVisitsAsync(int id) =>
        await db.Pets
            .Include(p => p.Type)
            .Include(p => p.Owner)
            .Include(p => p.Visits)
            .FirstOrDefaultAsync(p => p.Id == id);

    public async Task<Pet> AddAsync(Pet pet)
    {
        db.Pets.Add(pet);
        await db.SaveChangesAsync();
        return pet;
    }

    public async Task UpdateAsync(Pet pet)
    {
        db.Pets.Update(pet);
        await db.SaveChangesAsync();
    }

    public async Task DeleteAsync(int id)
    {
        var pet = await db.Pets.Include(p => p.Visits).FirstOrDefaultAsync(p => p.Id == id);
        if (pet is not null)
        {
            db.Pets.Remove(pet);
            await db.SaveChangesAsync();
        }
    }
}
