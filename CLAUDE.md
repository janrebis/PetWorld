# CLAUDE.md

This file provides guidance to Claude Code (claude.ai/code) when working with code in this repository.

## Project

PetWorld — a Blazor Server pet-shop assistant. A Writer-Critic pair of AI agents
(built on Microsoft Agent Framework, `Microsoft.Agents.AI`) answers customer questions
and recommends products from a static, in-prompt catalog. Conversation history is
persisted to MySQL. README.md is in Polish and contains the full design rationale —
read it for context on *why*, not just *what*.

## Commands

Requires Docker + Docker Compose only (no local .NET/MySQL needed) for the documented
run path, but `dotnet` works directly too if the SDK (net9.0) is installed.

```bash
# Run everything (MySQL + web app) via Docker — the primary supported path
cp .env.example .env      # then set AI_API_KEY (and AI_PROVIDER/AI_MODEL if not OpenAI)
docker compose up
# App: http://localhost:5000  (container listens internally on 8080)
docker compose down -v    # stop and wipe DB volume

# Build / run locally without Docker (needs a reachable MySQL matching ConnectionStrings:Default)
dotnet build PetWorld.sln
dotnet run --project src/PetWorld.Web/PetWorld.Web.csproj
```

There is no test project in this repo and no lint/format tooling configured beyond the
default `dotnet build` warnings.

The AI key can be supplied via `AI_API_KEY` env var (Docker) or the `AI` section of
`src/PetWorld.Web/appsettings.json` directly. Missing key does not crash the app —
only asking a question on the Chat page fails with a readable error (fail-soft startup
by design).

## Architecture

Onion/Clean Architecture, four projects, dependencies point inward toward Domain:

- **PetWorld.Domain** — entities only (`ChatInteraction`, `Product`), zero dependencies.
- **PetWorld.Application** — depends only on Domain. Defines the ports (interfaces)
  `IWriterAgent`, `ICriticAgent`, `IChatInteractionRepository`, `IProductCatalog`,
  `IChatAssistant` in `Abstractions/`, and contains the actual Writer-Critic
  orchestration in `Services/ChatAssistant.cs`. Knows nothing about OpenAI, EF Core, or HTTP.
- **PetWorld.Infrastructure** — depends on Application (+ Domain). Implements the ports:
  AI agents (`Ai/WriterAgent.cs`, `Ai/CriticAgent.cs`, built on `Microsoft.Agents.AI`),
  `ChatClientFactory` (builds the `IChatClient` for OpenAI or Azure OpenAI based on
  `AiOptions`), EF Core + Pomelo MySQL persistence (`Persistence/`), and the static
  product catalog (`Catalog/StaticProductCatalog.cs`).
- **PetWorld.Web** — depends on Application + Infrastructure. The only composition
  root: `Program.cs` wires `AddApplication()` + `AddInfrastructure()` via DI. Blazor
  Server pages live in `Components/Pages/` (`Chat.razor`, `History.razor` using `QuickGrid`).

Swapping the AI provider or the database only means changing the Infrastructure
implementation — Application's orchestration logic never changes because it only
talks to interfaces.

### Writer-Critic loop

All orchestration is in `PetWorld.Application/Services/ChatAssistant.cs::AskAsync`,
operating purely on ports:

1. `IWriterAgent.WriteAsync` generates an answer (the static product catalog is
   injected into the prompt, not read from the DB — the catalog is intentionally
   static per the task spec). From round 2 onward it also receives the critic's feedback.
2. `ICriticAgent.ReviewAsync` returns a verdict as JSON: `{ "approved": bool, "feedback": "..." }`.
3. Loop ends when `approved == true`, or after `MaxIterations = 3` rounds.
4. Critic verdict parsing is fail-open: a JSON parse failure is treated as approved,
   so one malformed model response can't block the flow.
5. Each agent is constructed once; every `RunAsync` call is stateless (no thread/history
   passed in) — Writer and Critic are fully isolated from each other.

The actual iteration count is returned to the UI and persisted alongside the interaction.

### Persistence

MySQL stores only chat history (`chat_interactions`: timestamp, question, answer,
iteration count) — schema is created via `EnsureCreated` at startup
(`Persistence/DatabaseInitializer.cs`), no EF migrations. `DatabaseInitializer` retries
the connection since the DB container can come up slower than the app. Blazor Server
uses `IDbContextFactory<PetWorldDbContext>` (not a shared `DbContext`) since it's safe
under concurrent component rendering.
