using PetWorld.Application;
using PetWorld.Infrastructure;
using PetWorld.Infrastructure.Persistence;
using PetWorld.Web.Components;

var builder = WebApplication.CreateBuilder(args);

// --- Rejestracja usług ---
// Blazor Server (interaktywne komponenty po stronie serwera).
builder.Services.AddRazorComponents()
    .AddInteractiveServerComponents();

// To jest "Composition Root" - jedyne miejsce, gdzie warstwa Web sięga do Infrastructure.
// Application nie wie o Infrastructure; oba moduły dostarczają tylko swoje metody Add*.
builder.Services.AddApplication();
builder.Services.AddInfrastructure(builder.Configuration);

var app = builder.Build();

// --- Inicjalizacja bazy (z ponawianiem, bo MySQL może wstawać wolniej) ---
await DatabaseInitializer.InitializeAsync(app.Services, app.Logger);

// --- Pipeline HTTP ---
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error", createScopeForErrors: true);
}

app.UseStaticFiles();
app.UseAntiforgery();

app.MapRazorComponents<App>()
    .AddInteractiveServerRenderMode();

app.Run();
