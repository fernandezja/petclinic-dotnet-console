namespace PetClinicConsole.Domain.Interfaces;

using PetClinicConsole.Domain.Entities;

public interface IVisitRepository
{
    Task<Visit> AddAsync(Visit visit);
    Task<IEnumerable<Visit>> GetVisitsByPetIdAsync(int petId);
    Task DeleteAsync(int id);
}
