namespace PetClinicConsole.Application.Services;

using PetClinicConsole.Domain.Entities;
using PetClinicConsole.Domain.Interfaces;

/// <summary>Business logic for owner management.</summary>
public class OwnerService(IOwnerRepository ownerRepo)
{
    public async Task<IEnumerable<Owner>> GetAllOwnersAsync() => await ownerRepo.GetAllAsync();

    public async Task<IEnumerable<Owner>> FindOwnersByLastNameAsync(string lastName) =>
        await ownerRepo.FindByLastNameAsync(lastName);

    public async Task<Owner?> GetOwnerWithPetsAsync(int id) =>
        await ownerRepo.GetByIdWithPetsAsync(id);

    public async Task<Result> AddOwnerAsync(Owner owner)
    {
        var validationResult = ValidateTelephone(owner.Telephone);
        if (!validationResult.IsSuccess) return validationResult;

        await ownerRepo.AddAsync(owner);
        return Result.Success();
    }

    public async Task<Result> UpdateOwnerAsync(Owner owner)
    {
        var validationResult = ValidateTelephone(owner.Telephone);
        if (!validationResult.IsSuccess) return validationResult;

        await ownerRepo.UpdateAsync(owner);
        return Result.Success();
    }

    public async Task<Result> DeleteOwnerAsync(int id)
    {
        var owner = await ownerRepo.GetByIdWithPetsAsync(id);
        if (owner is null) return Result.Failure("Owner not found.");

        await ownerRepo.DeleteAsync(id);
        return Result.Success();
    }

    private static Result ValidateTelephone(string telephone)
    {
        if (string.IsNullOrWhiteSpace(telephone) || !telephone.All(char.IsDigit) || telephone.Length != 10)
            return Result.Failure("Telephone must be exactly 10 digits.");
        return Result.Success();
    }
}
