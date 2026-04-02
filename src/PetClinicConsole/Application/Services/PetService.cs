namespace PetClinicConsole.Application.Services;

using PetClinicConsole.Domain.Entities;
using PetClinicConsole.Domain.Interfaces;

/// <summary>Business logic for pet management.</summary>
public class PetService(IPetRepository petRepo, IOwnerRepository ownerRepo)
{
    public async Task<IEnumerable<PetType>> GetPetTypesAsync() => await petRepo.GetPetTypesAsync();

    public async Task<Pet?> GetPetWithVisitsAsync(int id) => await petRepo.GetByIdWithVisitsAsync(id);

    public async Task<Result> AddPetAsync(Pet pet)
    {
        if (pet.BirthDate > DateOnly.FromDateTime(DateTime.Today))
            return Result.Failure("Birth date cannot be in the future.");

        var owner = await ownerRepo.GetByIdWithPetsAsync(pet.OwnerId);
        if (owner is null) return Result.Failure("Owner not found.");

        if (owner.Pets.Any(p => p.Name.Equals(pet.Name, StringComparison.OrdinalIgnoreCase)))
            return Result.Failure($"Owner already has a pet named '{pet.Name}'.");

        await petRepo.AddAsync(pet);
        return Result.Success();
    }

    public async Task<Result> UpdatePetAsync(Pet pet)
    {
        if (pet.BirthDate > DateOnly.FromDateTime(DateTime.Today))
            return Result.Failure("Birth date cannot be in the future.");

        await petRepo.UpdateAsync(pet);
        return Result.Success();
    }

    public async Task<Result> DeletePetAsync(int id)
    {
        var pet = await petRepo.GetByIdWithVisitsAsync(id);
        if (pet is null) return Result.Failure("Pet not found.");

        await petRepo.DeleteAsync(id);
        return Result.Success();
    }
}
