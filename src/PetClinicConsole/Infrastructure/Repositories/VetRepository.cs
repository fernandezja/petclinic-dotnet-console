namespace PetClinicConsole.Infrastructure.Repositories;

using Microsoft.EntityFrameworkCore;
using PetClinicConsole.Domain.Entities;
using PetClinicConsole.Domain.Interfaces;
using PetClinicConsole.Infrastructure.Data;

public class VetRepository(PetClinicDbContext db) : IVetRepository
{
    public async Task<IEnumerable<Vet>> GetAllWithSpecialtiesAsync() =>
        await db.Vets.Include(v => v.Specialties).OrderBy(v => v.LastName).ToListAsync();

    public async Task<IEnumerable<Specialty>> GetAllSpecialtiesAsync() =>
        await db.Specialties.OrderBy(s => s.Name).ToListAsync();

    public async Task<Vet> AddAsync(Vet vet)
    {
        db.Vets.Add(vet);
        await db.SaveChangesAsync();
        return vet;
    }

    public async Task UpdateAsync(Vet vet)
    {
        var existing = await db.Vets.Include(v => v.Specialties).FirstOrDefaultAsync(v => v.Id == vet.Id);
        if (existing is null) return;

        existing.FirstName = vet.FirstName;
        existing.LastName = vet.LastName;
        existing.Specialties.Clear();
        foreach (var s in vet.Specialties)
            existing.Specialties.Add(s);

        await db.SaveChangesAsync();
    }

    public async Task DeleteAsync(int id)
    {
        var vet = await db.Vets.FindAsync(id);
        if (vet is not null)
        {
            db.Vets.Remove(vet);
            await db.SaveChangesAsync();
        }
    }
}
