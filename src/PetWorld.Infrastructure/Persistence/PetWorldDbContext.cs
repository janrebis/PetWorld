using Microsoft.EntityFrameworkCore;
using PetWorld.Domain.Entities;

namespace PetWorld.Infrastructure.Persistence;

/// <summary>
/// Kontekst EF Core. Mapuje encję ChatInteraction na tabelę w MySQL.
/// To jedyny element, który "wie" o bazie danych - reszta aplikacji widzi tylko repozytorium.
/// </summary>
public sealed class PetWorldDbContext : DbContext
{
    public PetWorldDbContext(DbContextOptions<PetWorldDbContext> options) : base(options)
    {
    }

    public DbSet<ChatInteraction> ChatInteractions => Set<ChatInteraction>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<ChatInteraction>(entity =>
        {
            entity.ToTable("chat_interactions");
            entity.HasKey(x => x.Id);

            entity.Property(x => x.CreatedAt).IsRequired();
            entity.Property(x => x.Question).IsRequired().HasMaxLength(2000);
            // Odpowiedź modelu bywa długa -> typ TEXT zamiast VARCHAR.
            entity.Property(x => x.Answer).IsRequired().HasColumnType("TEXT");
            entity.Property(x => x.IterationCount).IsRequired();
        });

        base.OnModelCreating(modelBuilder);
    }
}
