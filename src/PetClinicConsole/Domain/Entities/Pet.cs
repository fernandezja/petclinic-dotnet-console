namespace PetClinicConsole.Domain.Entities;

/// <summary>Represents a pet belonging to an owner.</summary>
public class Pet
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public DateOnly BirthDate { get; set; }
    public int TypeId { get; set; }
    public PetType Type { get; set; } = null!;
    public int OwnerId { get; set; }
    public Owner Owner { get; set; } = null!;
    public ICollection<Visit> Visits { get; set; } = new List<Visit>();
}
