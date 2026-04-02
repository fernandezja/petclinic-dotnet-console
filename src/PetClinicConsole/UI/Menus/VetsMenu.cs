namespace PetClinicConsole.UI.Menus;

using Spectre.Console;
using PetClinicConsole.Application.Services;
using PetClinicConsole.Domain.Entities;
using PetClinicConsole.UI.Helpers;

/// <summary>Handles all veterinarian-related UI flows.</summary>
public class VetsMenu(VetService vetService)
{
    public async Task ShowAsync()
    {
        while (true)
        {
            AnsiConsole.Clear();
            ConsoleHelpers.ShowHeader("Veterinarians");

            var vets = await ConsoleHelpers.WithSpinner("Loading vets...",
                () => vetService.GetAllVetsAsync());
            var vetList = vets.ToList();

            RenderVetsTable(vetList);
            AnsiConsole.WriteLine();

            const string addVet = "➕ Add Veterinarian";
            const string editVet = "✏️  Edit Veterinarian";
            const string deleteVet = "🗑️  Delete Veterinarian";
            const string back = "← Back";

            var action = AnsiConsole.Prompt(
                new SelectionPrompt<string>()
                    .Title("[bold]Actions:[/]")
                    .HighlightStyle(Style.Parse("bold green"))
                    .AddChoices(addVet, editVet, deleteVet, back));

            switch (action)
            {
                case addVet:
                    await AddVetAsync();
                    break;
                case editVet:
                    await EditVetAsync(vetList);
                    break;
                case deleteVet:
                    await DeleteVetAsync(vetList);
                    break;
                case back:
                    return;
            }
        }
    }

    private void RenderVetsTable(List<Vet> vets)
    {
        var table = new Table()
            .Border(TableBorder.Rounded)
            .BorderColor(Color.Blue)
            .AddColumn("[bold]Name[/]")
            .AddColumn("[bold]Specialties[/]");

        foreach (var v in vets)
            table.AddRow(Markup.Escape(v.FullName), Markup.Escape(v.SpecialtiesDisplay));

        AnsiConsole.Write(table);
    }

    private async Task AddVetAsync()
    {
        AnsiConsole.Clear();
        ConsoleHelpers.ShowHeader("Add Veterinarian");

        var vet = await CollectVetDataAsync(null);
        if (vet is null) return;

        var result = await ConsoleHelpers.WithSpinner("Saving...", () => vetService.AddVetAsync(vet));
        if (result.IsSuccess)
            ConsoleHelpers.ShowSuccess("Veterinarian added!");
        else
            ConsoleHelpers.ShowError(result.Error!);

        ConsoleHelpers.PressAnyKey();
    }

    private async Task EditVetAsync(List<Vet> vets)
    {
        if (vets.Count == 0)
        {
            ConsoleHelpers.ShowWarning("No veterinarians to edit.");
            ConsoleHelpers.PressAnyKey();
            return;
        }

        AnsiConsole.Clear();
        ConsoleHelpers.ShowHeader("Edit Veterinarian");

        var selected = AnsiConsole.Prompt(
            new SelectionPrompt<string>()
                .Title("[blue]Select veterinarian to edit:[/]")
                .AddChoices(vets.Select(v => $"[{v.Id}] {v.FullName}")));

        var id = int.Parse(selected.Split(']')[0].TrimStart('['));
        var vet = vets.First(v => v.Id == id);

        var updated = await CollectVetDataAsync(vet);
        if (updated is null) return;

        updated.Id = vet.Id;
        var result = await ConsoleHelpers.WithSpinner("Saving...", () => vetService.UpdateVetAsync(updated));
        if (result.IsSuccess)
            ConsoleHelpers.ShowSuccess("Veterinarian updated!");
        else
            ConsoleHelpers.ShowError(result.Error!);

        ConsoleHelpers.PressAnyKey();
    }

    private async Task DeleteVetAsync(List<Vet> vets)
    {
        if (vets.Count == 0)
        {
            ConsoleHelpers.ShowWarning("No veterinarians to delete.");
            ConsoleHelpers.PressAnyKey();
            return;
        }

        AnsiConsole.Clear();
        ConsoleHelpers.ShowHeader("Delete Veterinarian");

        var selected = AnsiConsole.Prompt(
            new SelectionPrompt<string>()
                .Title("[blue]Select veterinarian to delete:[/]")
                .AddChoices(vets.Select(v => $"[{v.Id}] {v.FullName}")));

        var id = int.Parse(selected.Split(']')[0].TrimStart('['));
        var vet = vets.First(v => v.Id == id);

        if (!ConsoleHelpers.Confirm($"Delete Dr. {vet.FullName}?")) return;

        var result = await ConsoleHelpers.WithSpinner("Deleting...", () => vetService.DeleteVetAsync(id));
        if (result.IsSuccess)
            ConsoleHelpers.ShowSuccess("Veterinarian deleted.");
        else
            ConsoleHelpers.ShowError(result.Error!);

        ConsoleHelpers.PressAnyKey();
    }

    private async Task<Vet?> CollectVetDataAsync(Vet? existing)
    {
        var firstName = AnsiConsole.Prompt(
            new TextPrompt<string>("[blue]First Name:[/]")
                .DefaultValue(existing?.FirstName ?? "")
                .Validate(s => !string.IsNullOrWhiteSpace(s)
                    ? ValidationResult.Success()
                    : ValidationResult.Error("[red]Required.[/]")));

        var lastName = AnsiConsole.Prompt(
            new TextPrompt<string>("[blue]Last Name:[/]")
                .DefaultValue(existing?.LastName ?? "")
                .Validate(s => !string.IsNullOrWhiteSpace(s)
                    ? ValidationResult.Success()
                    : ValidationResult.Error("[red]Required.[/]")));

        var allSpecialties = (await vetService.GetAllSpecialtiesAsync()).ToList();
        var existingNames = existing?.Specialties.Select(s => s.Name).ToList() ?? [];

        var multiPrompt = new MultiSelectionPrompt<string>()
            .Title("[blue]Select Specialties (Space=toggle, Enter=confirm):[/]")
            .NotRequired()
            .PageSize(10)
            .AddChoices(allSpecialties.Select(s => s.Name));

        foreach (var name in existingNames)
            multiPrompt.Select(name);

        var selectedNames = AnsiConsole.Prompt(multiPrompt);

        var selectedSpecialties = allSpecialties
            .Where(s => selectedNames.Contains(s.Name))
            .ToList();

        return new Vet
        {
            FirstName = firstName,
            LastName = lastName,
            Specialties = selectedSpecialties
        };
    }
}
