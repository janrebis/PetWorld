using System.Globalization;
using System.Text;
using PetWorld.Domain.Entities;

namespace PetWorld.Infrastructure.Ai;

/// <summary>
/// Buduje instrukcje (system prompt) dla obu agentów. Katalog produktów jest
/// wstrzykiwany do promptu - to realizacja wymogu "katalog do wpisania w prompt".
/// </summary>
internal static class AgentPrompts
{
    private static string FormatCatalog(IReadOnlyList<Product> products)
    {
        var sb = new StringBuilder();
        sb.AppendLine("| Nazwa produktu | Kategoria | Cena | Opis |");
        sb.AppendLine("|---|---|---|---|");
        foreach (var p in products)
        {
            string price = p.Price.ToString("0", CultureInfo.InvariantCulture) + " zł";
            sb.AppendLine($"| {p.Name} | {p.Category} | {price} | {p.Description} |");
        }
        return sb.ToString();
    }

    public static string BuildWriterInstructions(IReadOnlyList<Product> products) =>
        $$"""
        Jesteś asystentem sklepu internetowego PetWorld z produktami dla zwierząt domowych.
        Twoim zadaniem jest pomóc klientowi i polecić odpowiednie produkty.

        Zasady:
        - Odpowiadaj zawsze po polsku, rzeczowo, uprzejmie i konkretnie.
        - Rekomenduj WYŁĄCZNIE produkty z poniższego katalogu. Nie wymyślaj produktów ani cen.
        - Przy rekomendacji podawaj nazwę produktu i jego cenę.
        - Jeśli żaden produkt nie pasuje do potrzeby klienta, powiedz to wprost.
        - Jeśli otrzymasz uwagi recenzenta do poprawy, popraw odpowiedź zgodnie z nimi.

        KATALOG PRODUKTÓW:
        {{FormatCatalog(products)}}
        """;

    public static string BuildCriticInstructions(IReadOnlyList<Product> products) =>
        $$"""
        Jesteś recenzentem jakości odpowiedzi asystenta sklepu PetWorld.
        Oceniasz odpowiedź przygotowaną dla klienta.

        Sprawdź, czy odpowiedź:
        1. faktycznie odpowiada na pytanie klienta,
        2. rekomenduje wyłącznie produkty z katalogu poniżej i z poprawnymi cenami,
        3. nie zawiera zmyślonych produktów, cen ani informacji,
        4. jest po polsku, uprzejma i zrozumiała.

        Odpowiedz WYŁĄCZNIE obiektem JSON, bez żadnego dodatkowego tekstu, w formacie:
        {"approved": true, "feedback": ""}
        lub
        {"approved": false, "feedback": "konkretne wskazówki, co poprawić"}

        Ustaw approved=true tylko, gdy odpowiedź spełnia wszystkie powyższe kryteria.

        KATALOG PRODUKTÓW (źródło prawdy):
        {{FormatCatalog(products)}}
        """;
}
