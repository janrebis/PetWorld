using Microsoft.Agents.AI;
using Microsoft.Extensions.AI;
using PetWorld.Application.Abstractions;
using PetWorld.Application.Models;

namespace PetWorld.Infrastructure.Ai;

/// <summary>
/// Konkretny agent Critic. Ocenia odpowiedź Writera i zwraca werdykt w formacie JSON,
/// który zamieniamy na obiekt CriticVerdict (z parsowaniem odpornym na błędy).
/// </summary>
public sealed class CriticAgent : ICriticAgent
{
    private readonly AIAgent _agent;

    public CriticAgent(IChatClient chatClient, IProductCatalog catalog)
    {
        string instructions = AgentPrompts.BuildCriticInstructions(catalog.GetProducts());
        _agent = chatClient.AsAIAgent(instructions: instructions, name: "Critic");
    }

    public async Task<CriticVerdict> ReviewAsync(string question, string answer, CancellationToken cancellationToken = default)
    {
        string prompt = $"""
            PYTANIE KLIENTA:
            {question}

            ODPOWIEDŹ DO OCENY:
            {answer}
            """;

        AgentResponse response = await _agent.RunAsync(prompt, cancellationToken: cancellationToken);
        return CriticVerdict.Parse(response.Text ?? string.Empty);
    }
}
