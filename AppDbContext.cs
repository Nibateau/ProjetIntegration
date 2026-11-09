using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using ProjetIntegration.Data;
using ProjetIntegration.Entities;

public class AppDbContext : IdentityDbContext<ApplicationUser>
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
    {
    }

    public DbSet<Citoyen> Citoyens => Set<Citoyen>();
    public DbSet<Activite> Activites => Set<Activite>();
    public DbSet<Inscription> Inscriptions => Set<Inscription>();
    public DbSet<Utilisateur> Utilisateurs => Set<Utilisateur>();
    public DbSet<Organization> Organizations => Set<Organization>(); // Added this
    public DbSet<Categorie> Categories => Set<Categorie>();
    public DbSet<ActiviteCategorie> ActiviteCategories => Set<ActiviteCategorie>();

    public DbSet<Log> Logs => Set<Log>();

    public DbSet<Organisation> Organisations => Set<Organisation>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<Organization>()
            .ToTable("organisations");
        
        modelBuilder.Entity<Organization>()
            .HasMany(o => o.Utilisateurs)
            .WithOne(u => u.Organisation)
            .HasForeignKey(u => u.ID_Organisation)
            .OnDelete(DeleteBehavior.SetNull);

        // ACTIVITE
        modelBuilder.Entity<Activite>()
            .Property(a => a.Statut)
            .HasConversion<string>();

        modelBuilder.Entity<Activite>()
            .HasMany(a => a.Inscriptions)
            .WithOne(i => i.Activite)
            .OnDelete(DeleteBehavior.Cascade);
        
        // CITOYEN
        modelBuilder.Entity<Citoyen>()
            .HasIndex(c => c.Courriel)
            .IsUnique(true);

        // INSCRIPTION
        modelBuilder.Entity<Inscription>()
            .HasOne(i => i.Citoyen)
            .WithMany(u => u.Inscriptions)
            .HasForeignKey(i => i.ID_Citoyen)
            .OnDelete(DeleteBehavior.Cascade);

        modelBuilder.Entity<Inscription>()
            .HasOne(i => i.Activite)
            .WithMany(a => a.Inscriptions)
            .HasForeignKey(i => i.ID_Activite);

        modelBuilder.Entity<Inscription>()
            .HasIndex(i => new { i.ID_Citoyen, i.ID_Activite })
            .IsUnique();

        modelBuilder.Entity<Log>(e =>
        {
            e.ToTable("Logs");
            e.Property(l => l.TypeLog)
                .HasConversion<string>();
            e.HasOne(l => l.Utilisateur)
                .WithMany()
                .HasForeignKey(l => l.Id_Utilisateur);
        });

        modelBuilder.Entity<Utilisateur>()
            .HasOne(u => u.Organisation)
            .WithMany(o => o.utilisateurs)
            .HasForeignKey(u => u.ID_Organisation);


        // ACTIVITE-CATEGORIES
        modelBuilder.Entity<ActiviteCategorie>()
            .HasKey(ac => new { ac.ID_Activite, ac.ID_Categorie });

        modelBuilder.Entity<ActiviteCategorie>()
            .HasOne(ac => ac.Activite)
            .WithMany(a => a.ActiviteCategories)
            .HasForeignKey(ac => ac.ID_Activite);

        modelBuilder.Entity<ActiviteCategorie>()
            .HasOne(ac => ac.Categorie)
            .WithMany(c => c.ActiviteCategories)
            .HasForeignKey(ac => ac.ID_Categorie);
    }
}