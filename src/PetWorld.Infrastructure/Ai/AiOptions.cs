namespace PetWorld.Infrastructure.Ai;

/// <summary>
/// Konfiguracja dostawcy modelu. Wczytywana z sekcji "AI" w appsettings.json
/// lub ze zmiennych środowiskowych (AI__Provider, AI__Model, AI__ApiKey, AI__Endpoint).
/// </summary>
public sealed class AiOptions
{
    /// <summary>"OpenAI" (domyślnie) lub "AzureOpenAI".</summary>
    public string Provider { get; set; } = "OpenAI";

    /// <summary>Nazwa modelu (OpenAI) lub nazwa deploymentu (Azure).</summary>
    public string Model { get; set; } = "gpt-4o-mini";

    /// <summary>Klucz API.</summary>
    public string ApiKey { get; set; } = string.Empty;

    /// <summary>Wymagane tylko dla Azure OpenAI, np. https://nazwa.openai.azure.com</summary>
    public string Endpoint { get; set; } = string.Empty;
}
