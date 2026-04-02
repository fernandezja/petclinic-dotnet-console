namespace PetClinicConsole.UI.Menus;

using Spectre.Console;
using PetClinicConsole.UI.Helpers;

/// <summary>The main application menu.</summary>
public class MainMenu(OwnersMenu ownersMenu, VetsMenu vetsMenu)
{
    private const string FindOwners = "🐾 Find/List Owners";
    private const string ListVets = "🩺 List Veterinarians";
    private const string Exit = "🚪 Exit";

    public async Task<bool> ShowAsync()
    {
        AnsiConsole.Clear();
        AnsiConsole.Write(
            new FigletText("PetClinic")
                .LeftJustified()
                .Color(Color.Green));
        AnsiConsole.MarkupLine("[dim]Powered by .NET 10 + Spectre.Console + SQLite[/]");
        AnsiConsole.WriteLine();

        var choice = AnsiConsole.Prompt(
            new SelectionPrompt<string>()
                .Title("[bold]What would you like to do?[/]")
                .PageSize(10)
                .HighlightStyle(Style.Parse("bold green"))
                .AddChoices(FindOwners, ListVets, Exit));

        switch (choice)
        {
            case FindOwners:
                await ownersMenu.ShowAsync();
                return true;
            case ListVets:
                await vetsMenu.ShowAsync();
                return true;
            case Exit:
                return false;
            default:
                return true;
        }
    }
}
