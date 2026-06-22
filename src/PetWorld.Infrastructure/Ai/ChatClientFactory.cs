using System.ClientModel;
using Microsoft.Extensions.AI;
using OpenAI;
using OpenAI.Chat;

namespace PetWorld.Infrastructure.Ai;

/// <summary>
/// Tworzy obiekt IChatClient (abstrakcja z Microsoft.Extensions.AI) na podstawie konfiguracji.
///
/// IChatClient to wspólny "adapter" do różnych dostawców modeli. Microsoft Agent Framework
/// buduje agentów właśnie na tym interfejsie, więc zmiana dostawcy = zmiana tej jednej metody,
/// bez dotykania logiki agentów.
/// </summary>
internal static class ChatClientFactory
{
    public static IChatClient Create(AiOptions options)
    {
        if (string.IsNullOrWhiteSpace(options.ApiKey))
            throw new InvalidOperationException(
                "Brak klucza API. Ustaw AI__ApiKey (zmienna środowiskowa) lub AI:ApiKey w appsettings.json.");

        var credential = new ApiKeyCredential(options.ApiKey);

        bool isAzure = string.Equals(options.Provider, "Azure", StringComparison.OrdinalIgnoreCase)
            || string.Equals(options.Provider, "AzureOpenAI", StringComparison.OrdinalIgnoreCase);

        if (isAzure)
        {
            if (string.IsNullOrWhiteSpace(options.Endpoint))
                throw new InvalidOperationException("Dla Azure wymagany jest AI__Endpoint.");

            // Azure OpenAI udostępnia endpoint zgodny z API OpenAI pod ścieżką /openai/v1/,
            // dzięki czemu możemy użyć tego samego oficjalnego SDK OpenAI z innym adresem bazowym.
            var clientOptions = new OpenAIClientOptions
            {
                Endpoint = new Uri(options.Endpoint.TrimEnd('/') + "/openai/v1/")
            };

            return new ChatClient(options.Model, credential, clientOptions).AsIChatClient();
        }

        // Domyślnie: publiczne API OpenAI.
        return new ChatClient(options.Model, credential).AsIChatClient();
    }
}
