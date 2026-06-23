# PetWorld – asystent AI sklepu zoologicznego

Aplikacja webowa (Blazor Server) z asystentem AI, który odpowiada na pytania klientów
o produkty dla zwierząt i rekomenduje pozycje z katalogu. Sercem rozwiązania jest
wzorzec **Writer-Critic** oparty o **Microsoft Agent Framework**: jeden agent pisze
odpowiedź, drugi ją recenzuje, a całość iteruje maksymalnie 3 razy aż do akceptacji.

Architektura: **Onion / Clean Architecture**. Baza: **MySQL** (przechowuje wyłącznie
historię rozmów). Uruchomienie: **jednym poleceniem** `docker compose up`.

---

## Szybki start

Wymagania: zainstalowany Docker oraz Docker Compose. Nic więcej (.NET ani MySQL
nie muszą być zainstalowane lokalnie).

```bash
# 1. Skonfiguruj zmienne środowiskowe (przede wszystkim klucz API)
cp .env.example .env
#    następnie otwórz .env i wpisz swój klucz w AI_API_KEY

# 2. Uruchom całość
docker compose up
```

Po chwili (pierwszy build trwa dłużej) aplikacja jest dostępna pod adresem:

**http://localhost:5000**

Zatrzymanie: `Ctrl+C`, a następnie `docker compose down` (dodaj `-v`, by usunąć dane bazy).

---

## Konfiguracja klucza API

Klucz API można podać na dwa sposoby (zgodnie z wymaganiami zadania):

1. **Zmienna środowiskowa** (zalecane przy Dockerze) – plik `.env`:
   ```
   AI_API_KEY=sk-...
   AI_PROVIDER=OpenAI
   AI_MODEL=gpt-4o-mini
   ```
2. **`appsettings.json`** – sekcja `AI` w `src/PetWorld.Web/appsettings.json`:
   ```json
   "AI": { "Provider": "OpenAI", "Model": "gpt-4o-mini", "ApiKey": "sk-...", "Endpoint": "" }
   ```

### OpenAI (domyślnie)
Wystarczy `AI_API_KEY` i `AI_MODEL` (np. `gpt-4o-mini`). `AI_ENDPOINT` zostaw pusty.

### Azure OpenAI
```
AI_PROVIDER=Azure
AI_ENDPOINT=https://twoja-nazwa.openai.azure.com
AI_MODEL=nazwa-twojego-deploymentu
AI_API_KEY=...
```

> Jeśli klucz nie zostanie podany, aplikacja i tak się uruchomi – baza danych i strona
> „Historia” działają normalnie. Dopiero próba wysłania pytania na stronie „Czat”
> zwróci czytelny komunikat o braku klucza. To celowe: brak konfiguracji nie
> wywraca startu kontenera.

---

## Architektura (Onion / Clean)

Cztery projekty, zależności skierowane **do środka** – w stronę domeny:

```
                ┌──────────────────────────────────────────────┐
                │                  PetWorld.Web                │  Blazor Server (UI)
                │  Strony: Czat, Historia • DI composition root│
                └───────────────┬───────────────┬──────────────┘
                                │               │
                                ▼               ▼
        ┌──────────────────────────┐     ┌──────────────────────────┐
        │ PetWorld.Application     │ ◄── │  PetWorld.Infrastructure │
        │  - logika Writer-        │     │  - EF Core + MySQL       │
        │    Critic (ChatAssistant)│     │  - agenci AI (Agent FW)  │
        │  - PORTY (interfejsy)    │     │  - katalog produktów     │
        └──────────┬───────────────┘     └────────────┬─────────────┘
                   │                                  │
                   ▼                                  ▼
                  ┌──────────────────────────────────────┐
                  │            PetWorld.Domain           │  encje, zero zależności
                  └──────────────────────────────────────┘
```

Kierunek zależności (kompilacyjnych):

- **Domain** – nie zależy od niczego. Czyste encje (`ChatInteraction`, `Product`).
- **Application** – zależy tylko od Domain. Definiuje **porty** (interfejsy:
  `IWriterAgent`, `ICriticAgent`, `IChatInteractionRepository`, `IProductCatalog`,
  `IChatAssistant`) oraz zawiera logikę przypadku użycia (`ChatAssistant`).
  Brak tu jakiejkolwiek wzmianki o OpenAI, EF Core czy HTTP.
- **Infrastructure** – zależy od Application (i Domain). **Implementuje porty**:
  agentów AI na bazie Microsoft Agent Framework, repozytorium na EF Core + MySQL,
  statyczny katalog produktów.
- **Web** – zależy od Application i Infrastructure. To **composition root**: tutaj
  (i tylko tutaj) spina się abstrakcje z implementacjami przez DI.

Kluczowa zasada: warstwa Application steruje przepływem, ale operuje **wyłącznie na
interfejsach**. Zmiana z OpenAI na inny model AI albo z MySQL na inną bazę nie dotyka
logiki biznesowej – wymienia się tylko implementację w Infrastructure.

---

## Jak działa Writer-Critic

Cała orkiestracja znajduje się w `PetWorld.Application/Services/ChatAssistant.cs`
i operuje tylko na portach. Przebieg jednego zapytania:

1. **Writer** (`IWriterAgent`) generuje odpowiedź dla klienta i rekomenduje produkty.
   Katalog produktów jest wstrzyknięty **do promptu** (nie pochodzi z bazy – zgodnie
   z zadaniem). W rundach 2–3 Writer dostaje dodatkowo uwagi krytyka.
2. **Critic** (`ICriticAgent`) ocenia odpowiedź i zwraca **wyłącznie JSON**:
   `{ "approved": true/false, "feedback": "..." }`.
3. Jeśli `approved == true` – kończymy. Jeśli nie – `feedback` trafia do Writera
   w kolejnej rundzie.
4. Pętla wykonuje się **maksymalnie 3 razy** (`MaxIterations = 3`).

Liczba faktycznie wykonanych rund jest zwracana do UI (widoczna pod odpowiedzią) oraz
zapisywana w bazie. Parsowanie werdyktu krytyka jest odporne na błędy: w razie problemu
z odczytem JSON przyjmujemy „zaakceptowano”, żeby pojedyncza nieprawidłowa odpowiedź
modelu nie blokowała działania (fail-open).

Każdy agent powstaje raz, a każde wywołanie `RunAsync` jest bezstanowe (nie przekazujemy
wątku rozmowy), więc Writer i Critic są od siebie odizolowane – to czysta realizacja
wzorca recenzenta.

---

## Baza danych

MySQL przechowuje **tylko historię** (tabela `chat_interactions`: data, pytanie,
odpowiedź, liczba iteracji). Schemat tworzony jest automatycznie przy starcie
(`EnsureCreated`) – nie trzeba uruchamiać migracji. `DatabaseInitializer` ponawia
próby połączenia (kontener bazy może wstawać wolniej niż aplikacja).

W Blazor Server używamy `IDbContextFactory` zamiast współdzielonego `DbContext`,
co jest bezpieczne przy równoległym renderowaniu komponentów.

---

## Strony aplikacji

- **Czat** (`/`) – pole tekstowe, przycisk „Wyślij”, wyświetlenie odpowiedzi oraz
  liczby iteracji Writer-Critic.
- **Historia** (`/historia`) – `QuickGrid` z kolumnami: Data, Pytanie, Odpowiedź,
  Liczba iteracji (sortowanie po dacie i liczbie iteracji).

---

## Struktura projektu

```
PetWorld/
├─ docker-compose.yml          # MySQL + aplikacja web
├─ Dockerfile                  # wieloetapowy build (sdk -> aspnet)
├─ .env.example                # wzór konfiguracji (skopiuj do .env)
├─ PetWorld.sln
└─ src/
   ├─ PetWorld.Domain/         # encje, bez zależności
   ├─ PetWorld.Application/    # porty + logika Writer-Critic
   ├─ PetWorld.Infrastructure/ # AI (Agent Framework), EF Core/MySQL, katalog
   └─ PetWorld.Web/            # Blazor Server, DI composition root
```

---

## Stos technologiczny

- .NET 9 / C#
- Blazor Server + QuickGrid
- Microsoft Agent Framework (`Microsoft.Agents.AI`) + OpenAI SDK
- Entity Framework Core 9 + Pomelo MySQL
- MySQL 8
- Docker / Docker Compose

---

## Uwagi

- Katalog produktów jest celowo statyczny i wstrzykiwany do promptu – baza danych
  służy wyłącznie do historii, zgodnie z treścią zadania.
- Aplikacja w kontenerze nasłuchuje na porcie `8080`, na zewnątrz wystawiona jest
  pod `5000` (`http://localhost:5000`).
