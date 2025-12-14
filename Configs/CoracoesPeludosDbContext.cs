using System.Text.Json;

using CoracoesPeludos.Classes;
using CoracoesPeludos.Classes.Address;
using CoracoesPeludos.Classes.Adopter;
using CoracoesPeludos.Classes.Animal;
using CoracoesPeludos.Classes.Auth;
using CoracoesPeludos.Classes.Auth.DTO;
using CoracoesPeludos.Classes.File;
using CoracoesPeludos.Classes.Ong;
using CoracoesPeludos.Classes.Ong.Branches;
using CoracoesPeludos.Classes.Ong.Coordenador;
using CoracoesPeludos.Classes.Phone;
using CoracoesPeludos.Classes.SocialMedia;
using CoracoesPeludos.Classes.User;
using CoracoesPeludos.Shared.Base;

using Microsoft.AspNetCore.DataProtection.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace CoracoesPeludos.Configs;

public class CoracoesPeludosDbContext : DbContext, IDataProtectionKeyContext
{
    private readonly ILoggedUserService? _loggedUserService;

    public CoracoesPeludosDbContext(DbContextOptions<CoracoesPeludosDbContext> options,
        ILoggedUserService loggedUserService)
        : base(options)
    {
        _loggedUserService = loggedUserService;
    }

    public DbSet<DataProtectionKey> DataProtectionKeys { get; set; }
    public DbSet<OngClass> Organizations { get; set; } = default!;
    public DbSet<PhoneClass> Phones { get; set; } = default!;
    public DbSet<SocialMediaClass> SocialMedias { get; set; } = default!;
    public DbSet<FileClass> Files { get; set; } = default!;
    public DbSet<AddressClass> Addresses { get; set; } = default!;
    public DbSet<AnimalClass> Animals { get; set; } = default!;
    public DbSet<UserClass> Users { get; set; } = default!;
    public DbSet<UserPermission> UserPermissions { get; set; } = default!;
    public DbSet<AdopterClass> Adopters { get; set; } = default!;
    public DbSet<CoordenadorClass> Coordenadores { get; set; } = default!;
    public DbSet<OngBranchesClass> OngBranches { get; set; } = default!;
    public DbSet<LostFoundAnimalClass> LostFoundAnimals { get; set; } = default!;


    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        // ======================
        // Enum → string no banco
        // ======================
        modelBuilder.Entity<OngClass>()
            .Property(a => a.Status)
            .HasConversion<string>()
            .HasMaxLength(50);

        modelBuilder.Entity<UserPermission>()
            .Property(p => p.Permission)
            .HasConversion<string>()
            .HasMaxLength(50);

        modelBuilder.Entity<AnimalClass>()
            .Property(a => a.AdoptionStatus)
            .HasConversion<string>()
            .HasMaxLength(50);

        modelBuilder.Entity<PhoneClass>()
            .Property(a => a.Label)
            .HasConversion<string>()
            .HasMaxLength(50);

        modelBuilder.Entity<AdopterClass>()
            .Property(a => a.Status)
            .HasConversion<string>()
            .HasMaxLength(50);

        modelBuilder.Entity<LostFoundAnimalClass>()
            .Property(a => a.Status)
            .HasConversion<string>()
            .HasMaxLength(50);

        // ======================
        // Soft Delete (filtro global)
        // ======================
        modelBuilder.Entity<OngClass>().HasQueryFilter(p => !p.Excluded);
        modelBuilder.Entity<PhoneClass>().HasQueryFilter(p => !p.Excluded);
        modelBuilder.Entity<SocialMediaClass>().HasQueryFilter(p => !p.Excluded);
        modelBuilder.Entity<FileClass>().HasQueryFilter(p => !p.Excluded);
        modelBuilder.Entity<AddressClass>().HasQueryFilter(p => !p.Excluded);
        modelBuilder.Entity<UserClass>().HasQueryFilter(p => !p.Excluded);
        modelBuilder.Entity<AnimalClass>().HasQueryFilter(p => !p.Excluded);
        modelBuilder.Entity<AdopterClass>().HasQueryFilter(p => !p.Excluded);
        modelBuilder.Entity<CoordenadorClass>().HasQueryFilter(p => !p.Excluded);
        modelBuilder.Entity<UserPermission>().HasQueryFilter(p => !p.User.Excluded);
        modelBuilder.Entity<LostFoundAnimalClass>().HasQueryFilter(p => !p.Excluded);
        modelBuilder.Entity<OngBranchesClass>().HasQueryFilter(p => !p.Excluded);

        // ======================
        // Relacionamentos
        // ======================

        // User ↔ Permissions
        modelBuilder.Entity<UserClass>()
            .HasMany(u => u.Permissions)
            .WithOne(p => p.User)
            .HasForeignKey(p => p.UserId)
            .IsRequired();
        modelBuilder.Entity<LostFoundAnimalClass>()
            .HasOne(a => a.Address)
            .WithMany()
            .HasForeignKey(a => a.AddressId)
            .OnDelete(DeleteBehavior.Cascade);


        modelBuilder.Entity<OngClass>()
            .HasOne(o => o.User)
            .WithOne(u => u.Ong)
            .HasForeignKey<UserClass>(u => u.OngId);

        // Ong ↔ ProfilePicture (relacionamento 1:1 opcional)
        modelBuilder.Entity<OngClass>()
            .HasOne(o => o.ProfilePicture)
            .WithMany()
            .HasForeignKey(o => o.ProfilePictureId)
            .OnDelete(DeleteBehavior.Restrict)
            .IsRequired(false);

        // Animal ↔ Ong
        modelBuilder.Entity<AnimalClass>()
            .HasOne(a => a.OngClass)
            .WithMany(o => o.Animals)
            .HasForeignKey(a => a.OngId)
            .OnDelete(DeleteBehavior.Restrict);

        // Animal ↔ Address
        modelBuilder.Entity<AnimalClass>()
            .HasOne(a => a.Address)
            .WithMany()
            .HasForeignKey(a => a.AddressId)
            .OnDelete(DeleteBehavior.Cascade);

        // Adopter ↔ Animal
        modelBuilder.Entity<AdopterClass>()
            .HasOne(a => a.Animal)
            .WithMany(b => b.Adopters)
            .HasForeignKey(a => a.AnimalId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<FileClass>()
            .HasOne(t => t.Ong)
            .WithMany(o => o.Files)
            .HasForeignKey(t => t.OngId)
            .IsRequired(false);

        modelBuilder.Entity<FileClass>()
            .HasOne(t => t.Animal)
            .WithMany(o => o.Files)
            .HasForeignKey(t => t.AnimalId)
            .IsRequired(false);

        modelBuilder.Entity<PhoneClass>()
            .HasOne(t => t.Ong)
            .WithMany(o => o.Phones)
            .HasForeignKey(t => t.OngId)
            .IsRequired(false);

        modelBuilder.Entity<PhoneClass>()
            .HasOne(t => t.Coordenador)
            .WithOne(c => c.Phone)
            .HasForeignKey<PhoneClass>(t => t.CoordenadorId)
            .IsRequired(false);

        modelBuilder.Entity<AddressClass>()
            .HasOne(t => t.Ong)
            .WithMany(o => o.Addresses)
            .HasForeignKey(t => t.OngId)
            .IsRequired(false);

        modelBuilder.Entity<SocialMediaClass>()
            .HasOne(t => t.Ong)
            .WithMany(o => o.Socials)
            .HasForeignKey(t => t.OngId)
            .IsRequired(false);

        modelBuilder.Entity<OngBranchesClass>()
            .HasOne(f => f.Ong)
            .WithMany(o => o.Branches)
            .HasForeignKey(f => f.OngId)
            .OnDelete(DeleteBehavior.Cascade);

        modelBuilder.Entity<AddressClass>()
            .HasOne(a => a.OngBranches)
            .WithMany(f => f.Addresses)
            .HasForeignKey(a => a.OngBranchesId)
            .IsRequired(false);

        modelBuilder.Entity<PhoneClass>()
            .HasOne(p => p.OngBranches)
            .WithMany(f => f.Phones)
            .HasForeignKey(p => p.OngBranchesId)
            .IsRequired(false);

        modelBuilder.Entity<SocialMediaClass>()
            .HasOne(s => s.OngBranches)
            .WithMany(f => f.Socials)
            .HasForeignKey(s => s.OngBranchesId)
            .IsRequired(false);

        modelBuilder.Entity<FileClass>()
            .HasOne(f => f.LostFoundAnimal)
            .WithMany(a => a.Photos)
            .HasForeignKey(f => f.LostFoundAnimalId)
            .IsRequired(false);

        modelBuilder.Entity<UserClass>()
            .HasMany(u => u.LostFoundAnimals)
            .WithOne(lf => lf.User)
            .HasForeignKey(lf => lf.UserId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<UserClass>()
            .HasOne(u => u.Phone)
            .WithOne(p => p.User)
            .HasForeignKey<PhoneClass>(p => p.UserId)
            .IsRequired(false);

        base.OnModelCreating(modelBuilder);
    }

    public override async Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
    {
        var auditUserDto = _loggedUserService?.GetAuditUser();
        var now = DateTime.UtcNow;

        var auditUserJson = JsonSerializer.Serialize(auditUserDto ?? new AuditUserDto
        {
            Id = "Sistema",
            Name = "Sistema Corações Peludos",
            Email = "suportecoracoespeludos@gmail.com"
        });

        foreach (var entry in ChangeTracker.Entries<BaseClass>())
        {
            switch (entry.State)
            {
                case EntityState.Added:
                    entry.Entity.Created = now;
                    entry.Entity.CreateBy = auditUserJson;
                    break;

                case EntityState.Modified:
                    entry.Entity.Updated = now;
                    entry.Entity.UpdateBy = auditUserJson;

                    entry.Property(nameof(BaseClass.Created)).IsModified = false;
                    entry.Property(nameof(BaseClass.CreateBy)).IsModified = false;
                    break;

                case EntityState.Deleted:
                    entry.State = EntityState.Modified;
                    entry.Entity.Excluded = true;
                    entry.Entity.Updated = now;
                    entry.Entity.UpdateBy = auditUserJson;
                    break;
            }
        }

        return await base.SaveChangesAsync(cancellationToken);
    }
}
