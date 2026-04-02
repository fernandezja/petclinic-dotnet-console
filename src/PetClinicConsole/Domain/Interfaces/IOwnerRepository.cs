namespace PetClinicConsole.Domain.Interfaces;

using PetClinicConsole.Domain.Entities;

public interface IOwnerRepository
{
    Task<IEnumerable<Owner>> GetAllAsync();
    Task<IEnumerable<Owner>> FindByLastNameAsync(string lastName);
    Task<Owner?> GetByIdWithPetsAsync(int id);
    Task<Owner> AddAsync(Owner owner);
    Task UpdateAsync(Owner owner);
    Task DeleteAsync(int id);
}
