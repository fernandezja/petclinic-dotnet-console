namespace PetClinicConsole.UI.Menus;

using Spectre.Console;
using PetClinicConsole.Application.Services;
using PetClinicConsole.Domain.Entities;
using PetClinicConsole.UI.Helpers;

/// <summary>Handles all owner-related UI flows.</summary>
public class OwnersMenu(OwnerService ownerService, PetService petService, VisitService visitService)
{
    public async Task ShowAsync()
    {
        while (true)
        {
            AnsiConsole.Clear();
            ConsoleHelpers.ShowHeader("Owners");

            var lastName = AnsiConsole.Prompt(
                new TextPrompt<string>("[blue]Search by last name[/] [dim](Enter = show all):[/]")
                    .AllowEmpty());

            IEnumerable<Owner> owners = [];
            await ConsoleHelpers.WithSpinner("Loading...", async () =>
            {
                owners = string.IsNullOrWhiteSpace(lastName)
                    ? await ownerService.GetAllOwnersAsync()
                    : await ownerService.FindOwnersByLastNameAsync(lastName);
                await ShowOwnerListAsync(owners.ToList());
            });
            return;
        }
    }

    private async Task ShowOwnerListAsync(List<Owner> owners)
    {
        AnsiConsole.Clear();
        ConsoleHelpers.ShowHeader("Owners List");

        if (owners.Count == 0)
        {
            AnsiConsole.Write(new Panel("[red]No owners found.[/]").BorderColor(Color.Red));
            ConsoleHelpers.PressAnyKey();
            return;
        }

        const int pageSize = 10;
        int page = 0;
        int totalPages = (int)Math.Ceiling(owners.Count / (double)pageSize);

        while (true)
        {
            AnsiConsole.Clear();
            ConsoleHelpers.ShowHeader($"Owners (Page {page + 1}/{totalPages})");

            var pageOwners = owners.Skip(page * pageSize).Take(pageSize).ToList();
            RenderOwnersTable(pageOwners);

            var choices = pageOwners.Select(o => $"[{o.Id}] {o.FullName} - {o.City}").ToList();
            if (page < totalPages - 1) choices.Add("▶ Next page");
            if (page > 0) choices.Add("◀ Previous page");
            choices.Add("➕ Add New Owner");
            choices.Add("← Back");

            var choice = AnsiConsole.Prompt(
                new SelectionPrompt<string>()
                    .Title("[bold]Select an owner or action:[/]")
                    .PageSize(15)
                    .HighlightStyle(Style.Parse("bold green"))
                    .AddChoices(choices));

            if (choice == "← Back") return;
            if (choice == "▶ Next page") { page++; continue; }
            if (choice == "◀ Previous page") { page--; continue; }
            if (choice == "➕ Add New Owner") { await AddOwnerAsync(); continue; }

            // Extract owner id from choice string "[id] ..."
            var id = int.Parse(choice.Split(']')[0].TrimStart('['));
            var owner = await ConsoleHelpers.WithSpinner("Loading owner...",
                () => ownerService.GetOwnerWithPetsAsync(id));

            if (owner is not null)
                await ShowOwnerDetailAsync(owner);
        }
    }

    private void RenderOwnersTable(List<Owner> owners)
    {
        var table = new Table()
            .Border(TableBorder.Rounded)
            .BorderColor(Color.Green)
            .AddColumn("[bold]ID[/]")
            .AddColumn("[bold]Name[/]")
            .AddColumn("[bold]Address[/]")
            .AddColumn("[bold]City[/]")
            .AddColumn("[bold]Phone[/]");

        foreach (var o in owners)
            table.AddRow(o.Id.ToString(), Markup.Escape(o.FullName), Markup.Escape(o.Address),
                Markup.Escape(o.City), o.Telephone);

        AnsiConsole.Write(table);
    }

    private async Task ShowOwnerDetailAsync(Owner owner)
    {
        while (true)
        {
            AnsiConsole.Clear();

            var petsTable = new Table()
                .Border(TableBorder.SimpleHeavy)
                .BorderColor(Color.Green)
                .AddColumn("[bold]Name[/]")
                .AddColumn("[bold]Type[/]")
                .AddColumn("[bold]Birth Date[/]")
                .AddColumn("[bold]Visits[/]");

            foreach (var pet in owner.Pets)
                petsTable.AddRow(
                    Markup.Escape(pet.Name),
                    Markup.Escape(pet.Type?.Name ?? ""),
                    pet.BirthDate.ToString("yyyy-MM-dd"),
                    pet.Visits.Count.ToString());

            var panel = new Panel(
                new Rows(
                    new Markup($"[bold]Address:[/] {Markup.Escape(owner.Address)}, {Markup.Escape(owner.City)}"),
                    new Markup($"[bold]Telephone:[/] {owner.Telephone}"),
                    new Markup(""),
                    new Markup("[bold]Pets:[/]"),
                    petsTable))
            {
                Header = new PanelHeader($"[bold green] Owner: {Markup.Escape(owner.FullName)} [/]"),
                Border = BoxBorder.Rounded,
                BorderStyle = Style.Parse("green")
            };

            AnsiConsole.Write(panel);
            AnsiConsole.WriteLine();

            const string addPet = "➕ Add New Pet";
            const string editOwner = "✏️  Edit Owner";
            const string addVisit = "📅 Add Visit to Pet";
            const string viewVisits = "📋 View Pet Visits";
            const string deleteOwner = "🗑️  Delete Owner";
            const string back = "← Back";

            var action = AnsiConsole.Prompt(
                new SelectionPrompt<string>()
                    .Title("[bold]Actions:[/]")
                    .HighlightStyle(Style.Parse("bold green"))
                    .AddChoices(addPet, editOwner, addVisit, viewVisits, deleteOwner, back));

            switch (action)
            {
                case addPet:
                    await AddPetToOwnerAsync(owner);
                    owner = (await ownerService.GetOwnerWithPetsAsync(owner.Id))!;
                    break;
                case editOwner:
                    await EditOwnerAsync(owner);
                    owner = (await ownerService.GetOwnerWithPetsAsync(owner.Id))!;
                    break;
                case addVisit:
                    await AddVisitAsync(owner);
                    owner = (await ownerService.GetOwnerWithPetsAsync(owner.Id))!;
                    break;
                case viewVisits:
                    await ViewPetVisitsAsync(owner);
                    break;
                case deleteOwner:
                    if (await DeleteOwnerAsync(owner)) return;
                    break;
                case back:
                    return;
            }
        }
    }

    private async Task AddOwnerAsync()
    {
        AnsiConsole.Clear();
        ConsoleHelpers.ShowHeader("Add New Owner");

        var owner = CollectOwnerData(null);
        if (owner is null) return;

        var result = await ConsoleHelpers.WithSpinner("Saving...", () => ownerService.AddOwnerAsync(owner));
        if (result.IsSuccess)
            ConsoleHelpers.ShowSuccess("Owner added successfully!");
        else
            ConsoleHelpers.ShowError(result.Error!);

        ConsoleHelpers.PressAnyKey();
    }

    private async Task EditOwnerAsync(Owner owner)
    {
        AnsiConsole.Clear();
        ConsoleHelpers.ShowHeader($"Edit Owner: {owner.FullName}");

        var updated = CollectOwnerData(owner);
        if (updated is null) return;

        updated.Id = owner.Id;
        var result = await ConsoleHelpers.WithSpinner("Saving...", () => ownerService.UpdateOwnerAsync(updated));
        if (result.IsSuccess)
            ConsoleHelpers.ShowSuccess("Owner updated successfully!");
        else
            ConsoleHelpers.ShowError(result.Error!);

        ConsoleHelpers.PressAnyKey();
    }

    private Owner? CollectOwnerData(Owner? existing)
    {
        var firstName = AnsiConsole.Prompt(
            new TextPrompt<string>("[blue]First Name:[/]")
                .DefaultValue(existing?.FirstName ?? "")
                .Validate(s => !string.IsNullOrWhiteSpace(s) && s.Length <= 30
                    ? ValidationResult.Success()
                    : ValidationResult.Error("[red]Required, max 30 chars.[/]")));

        var lastName = AnsiConsole.Prompt(
            new TextPrompt<string>("[blue]Last Name:[/]")
                .DefaultValue(existing?.LastName ?? "")
                .Validate(s => !string.IsNullOrWhiteSpace(s) && s.Length <= 30
                    ? ValidationResult.Success()
                    : ValidationResult.Error("[red]Required, max 30 chars.[/]")));

        var address = AnsiConsole.Prompt(
            new TextPrompt<string>("[blue]Address:[/]")
                .DefaultValue(existing?.Address ?? "")
                .Validate(s => !string.IsNullOrWhiteSpace(s)
                    ? ValidationResult.Success()
                    : ValidationResult.Error("[red]Required.[/]")));

        var city = AnsiConsole.Prompt(
            new TextPrompt<string>("[blue]City:[/]")
                .DefaultValue(existing?.City ?? "")
                .Validate(s => !string.IsNullOrWhiteSpace(s)
                    ? ValidationResult.Success()
                    : ValidationResult.Error("[red]Required.[/]")));

        var telephone = AnsiConsole.Prompt(
            new TextPrompt<string>("[blue]Telephone (10 digits):[/]")
                .DefaultValue(existing?.Telephone ?? "")
                .Validate(s => s.Length == 10 && s.All(char.IsDigit)
                    ? ValidationResult.Success()
                    : ValidationResult.Error("[red]Must be exactly 10 digits.[/]")));

        return new Owner
        {
            FirstName = firstName,
            LastName = lastName,
            Address = address,
            City = city,
            Telephone = telephone
        };
    }

    private async Task AddPetToOwnerAsync(Owner owner)
    {
        AnsiConsole.Clear();
        ConsoleHelpers.ShowHeader($"Add Pet to {owner.FullName}");

        var types = (await petService.GetPetTypesAsync()).ToList();

        var name = AnsiConsole.Prompt(
            new TextPrompt<string>("[blue]Pet Name:[/]")
                .Validate(s => !string.IsNullOrWhiteSpace(s)
                    ? ValidationResult.Success()
                    : ValidationResult.Error("[red]Required.[/]")));

        var birthDate = ConsoleHelpers.AskDate("Birth Date");

        var typeName = AnsiConsole.Prompt(
            new SelectionPrompt<string>()
                .Title("[blue]Pet Type:[/]")
                .AddChoices(types.Select(t => t.Name)));

        var type = types.First(t => t.Name == typeName);

        var pet = new Pet
        {
            Name = name,
            BirthDate = birthDate,
            TypeId = type.Id,
            Type = type,
            OwnerId = owner.Id
        };

        var result = await ConsoleHelpers.WithSpinner("Saving...", () => petService.AddPetAsync(pet));
        if (result.IsSuccess)
            ConsoleHelpers.ShowSuccess("Pet added successfully!");
        else
            ConsoleHelpers.ShowError(result.Error!);

        ConsoleHelpers.PressAnyKey();
    }

    private async Task AddVisitAsync(Owner owner)
    {
        if (!owner.Pets.Any())
        {
            ConsoleHelpers.ShowWarning("This owner has no pets.");
            ConsoleHelpers.PressAnyKey();
            return;
        }

        AnsiConsole.Clear();
        ConsoleHelpers.ShowHeader("Add Visit");

        Pet pet;
        if (owner.Pets.Count == 1)
        {
            pet = owner.Pets.First();
        }
        else
        {
            var petName = AnsiConsole.Prompt(
                new SelectionPrompt<string>()
                    .Title("[blue]Select Pet:[/]")
                    .AddChoices(owner.Pets.Select(p => $"{p.Name} ({p.Type?.Name})")));
            pet = owner.Pets.First(p => petName.StartsWith(p.Name));
        }

        var visitDate = ConsoleHelpers.AskDate("Visit Date", DateOnly.FromDateTime(DateTime.Today));

        var description = AnsiConsole.Prompt(
            new TextPrompt<string>("[blue]Description:[/]")
                .Validate(s => !string.IsNullOrWhiteSpace(s)
                    ? ValidationResult.Success()
                    : ValidationResult.Error("[red]Required.[/]")));

        var visit = new Visit { PetId = pet.Id, VisitDate = visitDate, Description = description };

        var result = await ConsoleHelpers.WithSpinner("Saving visit...", () => visitService.AddVisitAsync(visit));
        if (result.IsSuccess)
            ConsoleHelpers.ShowSuccess("Visit added successfully!");
        else
            ConsoleHelpers.ShowError(result.Error!);

        ConsoleHelpers.PressAnyKey();
    }

    private async Task ViewPetVisitsAsync(Owner owner)
    {
        if (!owner.Pets.Any())
        {
            ConsoleHelpers.ShowWarning("This owner has no pets.");
            ConsoleHelpers.PressAnyKey();
            return;
        }

        AnsiConsole.Clear();
        ConsoleHelpers.ShowHeader($"Pet Visits - {owner.FullName}");

        Pet pet;
        if (owner.Pets.Count == 1)
        {
            pet = owner.Pets.First();
        }
        else
        {
            var petName = AnsiConsole.Prompt(
                new SelectionPrompt<string>()
                    .Title("[blue]Select Pet:[/]")
                    .AddChoices(owner.Pets.Select(p => $"{p.Name} ({p.Type?.Name})")));
            pet = owner.Pets.First(p => petName.StartsWith(p.Name));
        }

        var visits = (await visitService.GetVisitsByPetAsync(pet.Id)).ToList();

        if (visits.Count == 0)
        {
            ConsoleHelpers.ShowInfo($"No visits recorded for {pet.Name}.");
        }
        else
        {
            var table = new Table()
                .Border(TableBorder.Rounded)
                .BorderColor(Color.Blue)
                .Title($"[bold]Visits for {Markup.Escape(pet.Name)}[/]")
                .AddColumn("[bold]Date[/]")
                .AddColumn("[bold]Description[/]");

            foreach (var v in visits)
                table.AddRow(v.VisitDate.ToString("yyyy-MM-dd"), Markup.Escape(v.Description));

            AnsiConsole.Write(table);
        }

        ConsoleHelpers.PressAnyKey();
    }

    private async Task<bool> DeleteOwnerAsync(Owner owner)
    {
        if (!ConsoleHelpers.Confirm($"Delete owner '{owner.FullName}' and all their pets? This cannot be undone."))
            return false;

        var result = await ConsoleHelpers.WithSpinner("Deleting...", () => ownerService.DeleteOwnerAsync(owner.Id));
        if (result.IsSuccess)
        {
            ConsoleHelpers.ShowSuccess("Owner deleted.");
            ConsoleHelpers.PressAnyKey();
            return true;
        }

        ConsoleHelpers.ShowError(result.Error!);
        ConsoleHelpers.PressAnyKey();
        return false;
    }
}
