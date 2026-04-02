namespace PetClinicConsole.Domain.Entities;

/// <summary>Represents a veterinarian at the clinic.</summary>
public class Vet
{
    public int Id { get; set; }
    public string FirstName { get; set; } = string.Empty;
    public string LastName { get; set; } = string.Empty;
    public ICollection<Specialty> Specialties { get; set; } = new List<Specialty>();

    public string FullName => $"{FirstName} {LastName}";
    public string SpecialtiesDisplay =>
        Specialties.Any() ? string.Join(", ", Specialties.Select(s => s.Name)) : "none";
}
