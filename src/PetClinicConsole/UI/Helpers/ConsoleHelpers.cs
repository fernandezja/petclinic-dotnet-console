namespace PetClinicConsole.UI.Helpers;

using Spectre.Console;

/// <summary>Reusable UI helpers for Spectre.Console interactions.</summary>
public static class ConsoleHelpers
{
    public static void ShowHeader(string title)
    {
        AnsiConsole.Write(new Rule($"[bold green]{Markup.Escape(title)}[/]").RuleStyle("green dim"));
    }

    public static void ShowSuccess(string msg) =>
        AnsiConsole.MarkupLine($"[green]✅ {Markup.Escape(msg)}[/]");

    public static void ShowError(string msg) =>
        AnsiConsole.MarkupLine($"[red]❌ {Markup.Escape(msg)}[/]");

    public static void ShowWarning(string msg) =>
        AnsiConsole.MarkupLine($"[yellow]⚠️  {Markup.Escape(msg)}[/]");

    public static void ShowInfo(string msg) =>
        AnsiConsole.MarkupLine($"[blue]ℹ️  {Markup.Escape(msg)}[/]");

    public static bool Confirm(string question) =>
        AnsiConsole.Confirm($"[yellow]{Markup.Escape(question)}[/]", defaultValue: false);

    public static void PressAnyKey()
    {
        AnsiConsole.MarkupLine("[dim]Press any key to continue...[/]");
        Console.ReadKey(intercept: true);
    }

    public static async Task<T> WithSpinner<T>(string message, Func<Task<T>> action)
    {
        T result = default!;
        await AnsiConsole.Status()
            .Spinner(Spinner.Known.Dots)
            .SpinnerStyle(Style.Parse("green"))
            .StartAsync(message, async ctx =>
            {
                result = await action();
            });
        return result;
    }

    public static async Task WithSpinner(string message, Func<Task> action)
    {
        await AnsiConsole.Status()
            .Spinner(Spinner.Known.Dots)
            .SpinnerStyle(Style.Parse("green"))
            .StartAsync(message, async ctx => await action());
    }

    public static DateOnly AskDate(string prompt, DateOnly? defaultValue = null)
    {
        var def = defaultValue ?? DateOnly.FromDateTime(DateTime.Today);
        return AnsiConsole.Prompt(
            new TextPrompt<string>($"[blue]{Markup.Escape(prompt)}[/] [dim](yyyy-MM-dd, default: {def:yyyy-MM-dd})[/]:")
                .DefaultValue(def.ToString("yyyy-MM-dd"))
                .Validate(s =>
                {
                    if (DateOnly.TryParseExact(s, "yyyy-MM-dd", out _))
                        return ValidationResult.Success();
                    return ValidationResult.Error("[red]Invalid date format. Use yyyy-MM-dd.[/]");
                })
                .AllowEmpty()
        ) is { } str && DateOnly.TryParseExact(str, "yyyy-MM-dd", out var date)
            ? date
            : def;
    }
}
