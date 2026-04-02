namespace PetClinicConsole.Infrastructure.Repositories;

using Microsoft.EntityFrameworkCore;
using PetClinicConsole.Domain.Entities;
using PetClinicConsole.Domain.Interfaces;
using PetClinicConsole.Infrastructure.Data;

public class VisitRepository(PetClinicDbContext db) : IVisitRepository
{
    public async Task<Visit> AddAsync(Visit visit)
    {
        db.Visits.Add(visit);
        await db.SaveChangesAsync();
        return visit;
    }

    public async Task<IEnumerable<Visit>> GetVisitsByPetIdAsync(int petId) =>
        await db.Visits
            .Where(v => v.PetId == petId)
            .OrderByDescending(v => v.VisitDate)
            .ToListAsync();

    public async Task DeleteAsync(int id)
    {
        var visit = await db.Visits.FindAsync(id);
        if (visit is not null)
        {
            db.Visits.Remove(visit);
            await db.SaveChangesAsync();
        }
    }
}
