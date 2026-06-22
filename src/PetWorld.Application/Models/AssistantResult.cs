namespace PetWorld.Application.Models;

/// <summary>
/// Wynik przypadku użycia zwracany do UI: gotowa odpowiedź i liczba iteracji Writer-Critic.
/// </summary>
public sealed record AssistantResult(string Answer, int Iterations);
