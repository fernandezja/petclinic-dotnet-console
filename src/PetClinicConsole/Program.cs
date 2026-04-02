using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Spectre.Console;
using PetClinicConsole.Application.Services;
using PetClinicConsole.Domain.Interfaces;
using PetClinicConsole.Infrastructure.Data;
using PetClinicConsole.Infrastructure.Repositories;
using PetClinicConsole.UI;
using PetClinicConsole.UI.Menus;

// Configure DI
var services = new ServiceCollection();

services.AddDbContext<PetClinicDbContext>(options =>
    options.UseSqlite("Data Source=petclinic.db"));

// Repositories
services.AddScoped<IOwnerRepository, OwnerRepository>();
services.AddScoped<IPetRepository, PetRepository>();
services.AddScoped<IVetRepository, VetRepository>();
services.AddScoped<IVisitRepository, VisitRepository>();

// Services
services.AddScoped<OwnerService>();
services.AddScoped<PetService>();
services.AddScoped<VetService>();
services.AddScoped<VisitService>();

// UI
services.AddScoped<MainMenu>();
services.AddScoped<OwnersMenu>();
services.AddScoped<VetsMenu>();
services.AddScoped<PetsMenu>();
services.AddScoped<MenuRunner>();

var provider = services.BuildServiceProvider();

// Apply migrations and seed
using (var scope = provider.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<PetClinicDbContext>();
    await db.Database.EnsureCreatedAsync();
    await DbSeeder.SeedAsync(db);
}

// Splash screen
AnsiConsole.Clear();
AnsiConsole.Write(new FigletText("PetClinic").LeftJustified().Color(Color.Green));
AnsiConsole.MarkupLine("[dim]Powered by .NET 10 + Spectre.Console + SQLite[/]");
AnsiConsole.WriteLine();
await Task.Delay(1000);

// Run
using (var scope = provider.CreateScope())
{
    var runner = scope.ServiceProvider.GetRequiredService<MenuRunner>();
    await runner.RunAsync();
}

