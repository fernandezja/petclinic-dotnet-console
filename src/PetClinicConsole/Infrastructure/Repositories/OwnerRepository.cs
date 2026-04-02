namespace PetClinicConsole.Infrastructure.Repositories;

using Microsoft.EntityFrameworkCore;
using PetClinicConsole.Domain.Entities;
using PetClinicConsole.Domain.Interfaces;
using PetClinicConsole.Infrastructure.Data;

public class OwnerRepository(PetClinicDbContext db) : IOwnerRepository
{
    public async Task<IEnumerable<Owner>> GetAllAsync() =>
        await db.Owners.OrderBy(o => o.LastName).ToListAsync();

    public async Task<IEnumerable<Owner>> FindByLastNameAsync(string lastName) =>
        await db.Owners
            .Where(o => o.LastName.ToLower().Contains(lastName.ToLower()))
            .OrderBy(o => o.LastName)
            .ToListAsync();

    public async Task<Owner?> GetByIdWithPetsAsync(int id) =>
        await db.Owners
            .Include(o => o.Pets).ThenInclude(p => p.Type)
            .Include(o => o.Pets).ThenInclude(p => p.Visits)
            .FirstOrDefaultAsync(o => o.Id == id);

    public async Task<Owner> AddAsync(Owner owner)
    {
        db.Owners.Add(owner);
        await db.SaveChangesAsync();
        return owner;
    }

    public async Task UpdateAsync(Owner owner)
    {
        db.Owners.Update(owner);
        await db.SaveChangesAsync();
    }

    public async Task DeleteAsync(int id)
    {
        var owner = await db.Owners
            .Include(o => o.Pets).ThenInclude(p => p.Visits)
            .FirstOrDefaultAsync(o => o.Id == id);
        if (owner is not null)
        {
            db.Owners.Remove(owner);
            await db.SaveChangesAsync();
        }
    }
}
