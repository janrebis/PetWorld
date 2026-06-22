using System.Text.Json;

namespace PetWorld.Application.Models;

/// <summary>
/// Werdykt agenta Critic. Agent zwraca tekst w formacie JSON, który tutaj parsujemy
/// do silnie typowanego obiektu.
/// </summary>
public sealed record CriticVerdict(bool Approved, string Feedback)
{
    private static readonly JsonSerializerOptions JsonOptions = new()
    {
        PropertyNameCaseInsensitive = true
    };

    // Pomocniczy kształt do deserializacji odpowiedzi agenta.
    private sealed record CriticJson(bool Approved, string? Feedback);

    /// <summary>
    /// Wyciąga obiekt JSON z odpowiedzi agenta (na wypadek, gdyby model dodał coś poza JSON-em)
    /// i go parsuje.
    ///
    /// Strategia "fail-open": jeśli czegokolwiek nie da się sparsować, traktujemy odpowiedź
    /// jako zaakceptowaną (Approved = true). Dzięki temu wadliwy format krytyka nigdy nie
    /// blokuje użytkownika - i tak pętla jest ograniczona do 3 iteracji.
    /// </summary>
    public static CriticVerdict Parse(string raw)
    {
        if (string.IsNullOrWhiteSpace(raw))
            return new CriticVerdict(true, string.Empty);

        int start = raw.IndexOf('{');
        int end = raw.LastIndexOf('}');
        if (start < 0 || end <= start)
            return new CriticVerdict(true, string.Empty);

        string json = raw.Substring(start, end - start + 1);

        try
        {
            var parsed = JsonSerializer.Deserialize<CriticJson>(json, JsonOptions);
            if (parsed is null)
                return new CriticVerdict(true, string.Empty);

            return new CriticVerdict(parsed.Approved, parsed.Feedback ?? string.Empty);
        }
        catch (JsonException)
        {
            return new CriticVerdict(true, string.Empty);
        }
    }
}
