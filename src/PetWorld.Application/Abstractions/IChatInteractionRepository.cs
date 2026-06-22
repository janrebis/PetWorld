using PetWorld.Domain.Entities;

namespace PetWorld.Application.Abstractions;

/// <summary>
/// Port (interfejs) do trwałego zapisu interakcji.
/// Definiujemy go w warstwie Application, a implementację (EF Core + MySQL)
/// dostarcza warstwa Infrastructure. Dzięki temu logika nie wie nic o bazie danych.
/// </summary>
public interface IChatInteractionRepository
{
    Task AddAsync(ChatInteraction interaction, CancellationToken cancellationToken = default);

    Task<IReadOnlyList<ChatInteraction>> GetAllAsync(CancellationToken cancellationToken = default);
}
