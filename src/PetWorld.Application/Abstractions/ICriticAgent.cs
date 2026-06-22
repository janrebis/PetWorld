using PetWorld.Application.Models;

namespace PetWorld.Application.Abstractions;

/// <summary>
/// Port agenta "Critic". Ocenia odpowiedź Writera i zwraca werdykt:
/// approved = true/false oraz feedback (wskazówki do poprawy).
/// </summary>
public interface ICriticAgent
{
    Task<CriticVerdict> ReviewAsync(string question, string answer, CancellationToken cancellationToken = default);
}
