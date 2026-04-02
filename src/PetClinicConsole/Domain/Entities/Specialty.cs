namespace PetClinicConsole.Domain.Entities;

/// <summary>Represents a veterinary specialty.</summary>
public class Specialty
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public ICollection<Vet> Vets { get; set; } = new List<Vet>();
}
