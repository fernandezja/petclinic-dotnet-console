# PetClinic .NET 10 Console App

[![CI](https://github.com/fernandezja/petclinic-dotnet-console/actions/workflows/ci.yaml/badge.svg?branch=main)](https://github.com/fernandezja/petclinic-dotnet-console/actions/workflows/ci.yaml)

A migration of the classic Spring PetClinic to a .NET 10 console application with interactive UI using Spectre.Console and SQLite.


## Prerequisites

- .NET 10 SDK

## Getting Started

```bash
# Restore dependencies
dotnet restore

# Run the application (database is created automatically on first run)
dotnet run --project src/PetClinicConsole

# Run tests
dotnet test
```

## Features

- Owner Management — Search, add, edit, and delete pet owners
- Pet Management — Add and manage pets per owner with type selection
- Visit Tracking — Record and view veterinary visits per pet
- Vet Directory — List, add, edit, and manage veterinarians and their specialties
- SQLite Database — Local persistence, auto-seeded with sample data
- Spectre.Console UI — Rich interactive terminal UI with colors, tables, and prompts

## Architecture

```
src/PetClinicConsole/
├── Domain/           # Entities and repository interfaces
├── Infrastructure/   # EF Core DbContext, repositories, seeder
├── Application/      # Business services and Result type
└── UI/               # Spectre.Console menus and helpers
```

## Sample Data

The app auto-seeds 10 owners, their pets (various types), 6 vets with specialties, and sample visits on first run.
