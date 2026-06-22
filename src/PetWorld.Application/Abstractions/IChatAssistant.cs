using PetWorld.Application.Models;

namespace PetWorld.Application.Abstractions;

/// <summary>
/// Główny przypadek użycia, z którego korzysta UI (Blazor).
/// UI nie zna ani agentów, ani repozytorium - zna tylko ten jeden interfejs.
/// </summary>
public interface IChatAssistant
{
    /// <summary>
    /// Przeprowadza pełny cykl Writer-Critic dla pytania klienta,
    /// zapisuje wynik w historii i zwraca odpowiedź wraz z liczbą iteracji.
    /// </summary>
    Task<AssistantResult> AskAsync(string question, CancellationToken cancellationToken = default);
}
