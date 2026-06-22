using Microsoft.Agents.AI;
using Microsoft.Extensions.AI;
using PetWorld.Application.Abstractions;

namespace PetWorld.Infrastructure.Ai;

/// <summary>
/// Konkretny agent Writer zbudowany na Microsoft Agent Framework.
///
/// AIAgent tworzymy raz, w konstruktorze, z instrukcją systemową zawierającą katalog.
/// Każde wywołanie RunAsync jest bezstanowe (nie przekazujemy wątku/sesji), więc kolejne
/// pytania klientów się nie mieszają - dokładnie tego chcemy w pętli Writer-Critic.
/// </summary>
public sealed class WriterAgent : IWriterAgent
{
    private readonly AIAgent _agent;

    public WriterAgent(IChatClient chatClient, IProductCatalog catalog)
    {
        string instructions = AgentPrompts.BuildWriterInstructions(catalog.GetProducts());
        _agent = chatClient.AsAIAgent(instructions: instructions, name: "Writer");
    }

    public async Task<string> WriteAsync(string question, string? criticFeedback, CancellationToken cancellationToken = default)
    {
        string prompt = string.IsNullOrWhiteSpace(criticFeedback)
            ? $"Pytanie klienta:\n{question}"
            : $"""
               Pytanie klienta:
               {question}

               Twoja poprzednia odpowiedź wymaga poprawy. Uwagi recenzenta:
               {criticFeedback}

               Napisz poprawioną odpowiedź uwzględniającą powyższe uwagi.
               """;

        AgentResponse response = await _agent.RunAsync(prompt, cancellationToken: cancellationToken);
        return response.Text ?? string.Empty;
    }
}
