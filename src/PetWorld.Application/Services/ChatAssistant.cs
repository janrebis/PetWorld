using Microsoft.Extensions.Logging;
using PetWorld.Application.Abstractions;
using PetWorld.Application.Models;
using PetWorld.Domain.Entities;

namespace PetWorld.Application.Services;

/// <summary>
/// Implementacja przypadku użycia "zapytaj asystenta".
///
/// To jest miejsce, gdzie żyje wzorzec Writer-Critic. Cała orkiestracja jest tutaj,
/// w warstwie Application, i operuje wyłącznie na abstrakcjach (IWriterAgent, ICriticAgent,
/// IChatInteractionRepository). Nie ma tu ani jednej linii związanej z OpenAI, EF Core czy HTTP.
/// </summary>
public sealed class ChatAssistant : IChatAssistant
{
    /// <summary>Maksymalna liczba rund Writer-Critic (wymóg zadania: maks. 3).</summary>
    private const int MaxIterations = 3;

    private readonly IWriterAgent _writer;
    private readonly ICriticAgent _critic;
    private readonly IChatInteractionRepository _repository;
    private readonly ILogger<ChatAssistant> _logger;

    public ChatAssistant(
        IWriterAgent writer,
        ICriticAgent critic,
        IChatInteractionRepository repository,
        ILogger<ChatAssistant> logger)
    {
        _writer = writer;
        _critic = critic;
        _repository = repository;
        _logger = logger;
    }

    public async Task<AssistantResult> AskAsync(string question, CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(question))
            throw new ArgumentException("Pytanie nie może być puste.", nameof(question));

        string answer = string.Empty;
        string? feedback = null;     // uwagi krytyka przekazywane do kolejnej rundy
        int iterations = 0;          // ile rund faktycznie wykonano

        // PĘTLA WRITER-CRITIC
        // 1. Writer pisze odpowiedź (przy 2. i 3. rundzie uwzględnia uwagi krytyka).
        // 2. Critic ocenia odpowiedź i zwraca approved + feedback.
        // 3. Jeśli approved -> kończymy. Jeśli nie -> kolejna runda z feedbackiem.
        for (int round = 1; round <= MaxIterations; round++)
        {
            iterations = round;

            answer = await _writer.WriteAsync(question, feedback, cancellationToken);
            CriticVerdict verdict = await _critic.ReviewAsync(question, answer, cancellationToken);

            _logger.LogInformation(
                "Runda {Round}/{Max}: approved={Approved}", round, MaxIterations, verdict.Approved);

            if (verdict.Approved)
                break;

            feedback = verdict.Feedback;
        }

        // Zapis do historii (MySQL) przez port repozytorium.
        ChatInteraction interaction = ChatInteraction.Create(question, answer, iterations, DateTime.UtcNow);
        await _repository.AddAsync(interaction, cancellationToken);

        return new AssistantResult(answer, iterations);
    }
}
