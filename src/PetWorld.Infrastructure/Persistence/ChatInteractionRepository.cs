using Microsoft.EntityFrameworkCore;
using PetWorld.Application.Abstractions;
using PetWorld.Domain.Entities;

namespace PetWorld.Infrastructure.Persistence;

/// <summary>
/// Implementacja portu IChatInteractionRepository oparta o EF Core.
///
/// Używamy IDbContextFactory zamiast wstrzykiwanego DbContext, ponieważ w Blazor Server
/// zakres usług (scope) żyje przez cały czas połączenia (circuit). Tworzenie krótkożyjącego
/// kontekstu na każdą operację eliminuje ryzyko równoległego użycia jednego DbContext.
/// </summary>
public sealed class ChatInteractionRepository : IChatInteractionRepository
{
    private readonly IDbContextFactory<PetWorldDbContext> _contextFactory;

    public ChatInteractionRepository(IDbContextFactory<PetWorldDbContext> contextFactory)
    {
        _contextFactory = contextFactory;
    }

    public async Task AddAsync(ChatInteraction interaction, CancellationToken cancellationToken = default)
    {
        await using PetWorldDbContext db = await _contextFactory.CreateDbContextAsync(cancellationToken);
        db.ChatInteractions.Add(interaction);
        await db.SaveChangesAsync(cancellationToken);
    }

    public async Task<IReadOnlyList<ChatInteraction>> GetAllAsync(CancellationToken cancellationToken = default)
    {
        await using PetWorldDbContext db = await _contextFactory.CreateDbContextAsync(cancellationToken);
        return await db.ChatInteractions
            .AsNoTracking()
            .OrderByDescending(x => x.CreatedAt)
            .ToListAsync(cancellationToken);
    }
}
