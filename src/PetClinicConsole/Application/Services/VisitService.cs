namespace PetClinicConsole.Application.Services;

using PetClinicConsole.Domain.Entities;
using PetClinicConsole.Domain.Interfaces;

/// <summary>Business logic for visit management.</summary>
public class VisitService(IVisitRepository visitRepo, IPetRepository petRepo)
{
    public async Task<IEnumerable<Visit>> GetVisitsByPetAsync(int petId) =>
        await visitRepo.GetVisitsByPetIdAsync(petId);

    public async Task<Result> AddVisitAsync(Visit visit)
    {
        var pet = await petRepo.GetByIdWithVisitsAsync(visit.PetId);
        if (pet is null) return Result.Failure("Pet not found.");

        if (visit.VisitDate < pet.BirthDate)
            return Result.Failure("Visit date cannot be before the pet's birth date.");

        await visitRepo.AddAsync(visit);
        return Result.Success();
    }

    public async Task<Result> DeleteVisitAsync(int id)
    {
        await visitRepo.DeleteAsync(id);
        return Result.Success();
    }
}
