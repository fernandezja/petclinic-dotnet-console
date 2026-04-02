namespace PetClinicConsole.Domain.Entities;

/// <summary>Represents a pet owner in the clinic.</summary>
public class Owner
{
    public int Id { get; set; }
    public string FirstName { get; set; } = string.Empty;
    public string LastName { get; set; } = string.Empty;
    public string Address { get; set; } = string.Empty;
    public string City { get; set; } = string.Empty;
    public string Telephone { get; set; } = string.Empty;
    public ICollection<Pet> Pets { get; set; } = new List<Pet>();

    public string FullName => $"{FirstName} {LastName}";
}
