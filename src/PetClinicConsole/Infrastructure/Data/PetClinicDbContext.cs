namespace PetClinicConsole.Infrastructure.Data;

using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Storage.ValueConversion;
using PetClinicConsole.Domain.Entities;

public class PetClinicDbContext : DbContext
{
    public PetClinicDbContext(DbContextOptions<PetClinicDbContext> options) : base(options) { }

    public DbSet<Owner> Owners => Set<Owner>();
    public DbSet<Pet> Pets => Set<Pet>();
    public DbSet<PetType> PetTypes => Set<PetType>();
    public DbSet<Visit> Visits => Set<Visit>();
    public DbSet<Vet> Vets => Set<Vet>();
    public DbSet<Specialty> Specialties => Set<Specialty>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        var dateOnlyConverter = new ValueConverter<DateOnly, string>(
            d => d.ToString("yyyy-MM-dd"),
            s => DateOnly.Parse(s));

        modelBuilder.Entity<Owner>(e =>
        {
            e.ToTable("owners");
            e.HasKey(o => o.Id);
            e.Property(o => o.Id).HasColumnName("id");
            e.Property(o => o.FirstName).HasColumnName("first_name").IsRequired().HasMaxLength(30);
            e.Property(o => o.LastName).HasColumnName("last_name").IsRequired().HasMaxLength(30);
            e.Property(o => o.Address).HasColumnName("address").IsRequired().HasMaxLength(255);
            e.Property(o => o.City).HasColumnName("city").IsRequired().HasMaxLength(80);
            e.Property(o => o.Telephone).HasColumnName("telephone").IsRequired().HasMaxLength(10);
            e.HasMany(o => o.Pets).WithOne(p => p.Owner).HasForeignKey(p => p.OwnerId);
        });

        modelBuilder.Entity<PetType>(e =>
        {
            e.ToTable("types");
            e.HasKey(t => t.Id);
            e.Property(t => t.Id).HasColumnName("id");
            e.Property(t => t.Name).HasColumnName("name").IsRequired().HasMaxLength(80);
        });

        modelBuilder.Entity<Pet>(e =>
        {
            e.ToTable("pets");
            e.HasKey(p => p.Id);
            e.Property(p => p.Id).HasColumnName("id");
            e.Property(p => p.Name).HasColumnName("name").IsRequired().HasMaxLength(30);
            e.Property(p => p.BirthDate).HasColumnName("birth_date").HasConversion(dateOnlyConverter);
            e.Property(p => p.TypeId).HasColumnName("type_id");
            e.Property(p => p.OwnerId).HasColumnName("owner_id");
            e.HasOne(p => p.Type).WithMany(t => t.Pets).HasForeignKey(p => p.TypeId);
            e.HasOne(p => p.Owner).WithMany(o => o.Pets).HasForeignKey(p => p.OwnerId);
            e.HasMany(p => p.Visits).WithOne(v => v.Pet).HasForeignKey(v => v.PetId);
        });

        modelBuilder.Entity<Visit>(e =>
        {
            e.ToTable("visits");
            e.HasKey(v => v.Id);
            e.Property(v => v.Id).HasColumnName("id");
            e.Property(v => v.VisitDate).HasColumnName("visit_date").HasConversion(dateOnlyConverter);
            e.Property(v => v.Description).HasColumnName("description").IsRequired().HasMaxLength(255);
            e.Property(v => v.PetId).HasColumnName("pet_id");
        });

        modelBuilder.Entity<Vet>(e =>
        {
            e.ToTable("vets");
            e.HasKey(v => v.Id);
            e.Property(v => v.Id).HasColumnName("id");
            e.Property(v => v.FirstName).HasColumnName("first_name").IsRequired().HasMaxLength(30);
            e.Property(v => v.LastName).HasColumnName("last_name").IsRequired().HasMaxLength(30);
            e.HasMany(v => v.Specialties)
             .WithMany(s => s.Vets)
             .UsingEntity(j => j.ToTable("vet_specialties"));
        });

        modelBuilder.Entity<Specialty>(e =>
        {
            e.ToTable("specialties");
            e.HasKey(s => s.Id);
            e.Property(s => s.Id).HasColumnName("id");
            e.Property(s => s.Name).HasColumnName("name").IsRequired().HasMaxLength(80);
        });
    }
}
