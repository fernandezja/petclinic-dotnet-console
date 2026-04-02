namespace PetClinicConsole.UI;

using Spectre.Console;
using PetClinicConsole.UI.Menus;

/// <summary>Coordinates the main application loop.</summary>
public class MenuRunner(MainMenu mainMenu)
{
    public async Task RunAsync()
    {
        while (true)
        {
            var continuar = await mainMenu.ShowAsync();
            if (!continuar) break;
        }
        AnsiConsole.Clear();
        AnsiConsole.MarkupLine("[green bold]Thank you for using PetClinic. Goodbye! 🐾[/]");
    }
}
