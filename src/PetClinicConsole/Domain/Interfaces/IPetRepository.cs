namespace PetClinicConsole.Domain.Interfaces;

using PetClinicConsole.Domain.Entities;

public interface IPetRepository
{
    Task<IEnumerable<PetType>> GetPetTypesAsync();
    Task<Pet?> GetByIdWithVisitsAsync(int id);
    Task<Pet> AddAsync(Pet pet);
    Task UpdateAsync(Pet pet);
    Task DeleteAsync(int id);
}
