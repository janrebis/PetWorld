namespace PetWorld.Domain.Entities;

/// <summary>
/// Pozycja katalogu produktów PetWorld.
/// Katalog (zgodnie z zadaniem) trafia do promptu agenta Writer, a nie do bazy danych,
/// dlatego modelujemy go jako niezmienny rekord domenowy.
/// </summary>
public sealed record Product(
    string Name,
    string Category,
    decimal Price,
    string Description);
