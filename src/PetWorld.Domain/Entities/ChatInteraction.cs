namespace PetWorld.Domain.Entities;

/// <summary>
/// Encja domenowa reprezentująca pojedynczą interakcję klienta z asystentem AI.
/// To jest serce modelu, które trafia do bazy danych (strona "Historia").
/// Warstwa Domain nie zależy od niczego - nie ma tu EF Core, ASP.NET ani AI.
/// </summary>
public class ChatInteraction
{
    public int Id { get; private set; }

    /// <summary>Data i godzina zadania pytania (UTC).</summary>
    public DateTime CreatedAt { get; private set; }

    /// <summary>Pytanie zadane przez klienta.</summary>
    public string Question { get; private set; } = string.Empty;

    /// <summary>Ostateczna odpowiedź zaakceptowana (lub po wyczerpaniu iteracji).</summary>
    public string Answer { get; private set; } = string.Empty;

    /// <summary>Liczba pętli Writer-Critic, które wykonano (1-3).</summary>
    public int IterationCount { get; private set; }

    // Konstruktor bezparametrowy wymagany przez EF Core do materializacji z bazy.
    private ChatInteraction() { }

    private ChatInteraction(string question, string answer, int iterationCount, DateTime createdAt)
    {
        Question = question;
        Answer = answer;
        IterationCount = iterationCount;
        CreatedAt = createdAt;
    }

    /// <summary>
    /// Fabryka tworząca poprawny rekord. Wymusza, że encja powstaje zawsze w spójnym stanie.
    /// </summary>
    public static ChatInteraction Create(string question, string answer, int iterationCount, DateTime createdAt)
    {
        if (string.IsNullOrWhiteSpace(question))
            throw new ArgumentException("Pytanie nie może być puste.", nameof(question));
        if (iterationCount < 1)
            throw new ArgumentOutOfRangeException(nameof(iterationCount), "Musi być co najmniej 1 iteracja.");

        return new ChatInteraction(question.Trim(), answer ?? string.Empty, iterationCount, createdAt);
    }
}
