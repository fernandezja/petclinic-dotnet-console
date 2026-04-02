namespace PetClinicConsole.Domain.Interfaces;

using PetClinicConsole.Domain.Entities;

public interface IVetRepository
{
    Task<IEnumerable<Vet>> GetAllWithSpecialtiesAsync();
    Task<IEnumerable<Specialty>> GetAllSpecialtiesAsync();
    Task<Vet> AddAsync(Vet vet);
    Task UpdateAsync(Vet vet);
    Task DeleteAsync(int id);
}
