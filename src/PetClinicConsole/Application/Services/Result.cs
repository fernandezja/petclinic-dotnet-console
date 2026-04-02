namespace PetClinicConsole.Application.Services;

/// <summary>Represents the result of a service operation.</summary>
public record Result(bool IsSuccess, string? Error = null)
{
    public static Result Success() => new(true);
    public static Result Failure(string error) => new(false, error);
}
