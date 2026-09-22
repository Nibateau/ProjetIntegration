using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using ProjetIntegration.Data;

public class AppDbContext : IdentityDbContext<ApplicationUser>

{
    public AppDbContext(DbContextOptions<AppDbContext> options)
        : base(options)
    {
    }

    public DbSet<Citoyen> Citoyens => Set<Citoyen>();
    public DbSet<Activite> Activites => Set<Activite>();
    public DbSet<Inscription> Inscriptions => Set<Inscription>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        // ACTIVITE
        modelBuilder.Entity<Activite>()
            .Property(a => a.Statut)
            .HasConversion<string>(); // convert enum to string for database storage
        
        // CITOYEN
        modelBuilder.Entity<Citoyen>()
            .HasIndex(c => c.Courriel)
            .IsUnique(true); // Ensure unique email addresses for Citoyens

        // INSCRIPTION
        modelBuilder.Entity<Inscription>()
            .HasOne(i => i.Citoyen)
            .WithMany(u => u.Inscriptions)
            .HasForeignKey(i => i.ID_Citoyen);

        modelBuilder.Entity<Inscription>()
            .HasOne(i => i.Activite)
            .WithMany(a => a.Inscriptions)
            .HasForeignKey(i => i.ID_Activite);

        modelBuilder.Entity<Inscription>()
            .HasIndex(i => new { i.ID_Citoyen, i.ID_Activite })
            .IsUnique();

        modelBuilder.Entity<Inscription>()
            .HasOne(i => i.Activite)
            .WithMany(a => a.Inscriptions)
            .HasForeignKey(i => i.ID_Activite)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<Inscription>()
            .HasOne(i => i.Citoyen)
            .WithMany(c => c.Inscriptions)
            .HasForeignKey(i => i.ID_Citoyen)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
