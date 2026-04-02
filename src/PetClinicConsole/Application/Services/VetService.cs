namespace PetClinicConsole.Application.Services;

using PetClinicConsole.Domain.Entities;
using PetClinicConsole.Domain.Interfaces;

/// <summary>Business logic for veterinarian management.</summary>
public class VetService(IVetRepository vetRepo)
{
    public async Task<IEnumerable<Vet>> GetAllVetsAsync() => await vetRepo.GetAllWithSpecialtiesAsync();

    public async Task<IEnumerable<Specialty>> GetAllSpecialtiesAsync() => await vetRepo.GetAllSpecialtiesAsync();

    public async Task<Result> AddVetAsync(Vet vet)
    {
        if (string.IsNullOrWhiteSpace(vet.FirstName) || string.IsNullOrWhiteSpace(vet.LastName))
            return Result.Failure("First name and last name are required.");

        await vetRepo.AddAsync(vet);
        return Result.Success();
    }

    public async Task<Result> UpdateVetAsync(Vet vet)
    {
        if (string.IsNullOrWhiteSpace(vet.FirstName) || string.IsNullOrWhiteSpace(vet.LastName))
            return Result.Failure("First name and last name are required.");

        await vetRepo.UpdateAsync(vet);
        return Result.Success();
    }

    public async Task<Result> DeleteVetAsync(int id)
    {
        await vetRepo.DeleteAsync(id);
        return Result.Success();
    }
}
