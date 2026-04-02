namespace PetClinicConsole.Domain.Entities;

/// <summary>Represents the type/species of a pet.</summary>
public class PetType
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public ICollection<Pet> Pets { get; set; } = new List<Pet>();
}
