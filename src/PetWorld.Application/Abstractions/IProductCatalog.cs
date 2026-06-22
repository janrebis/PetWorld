using PetWorld.Domain.Entities;

namespace PetWorld.Application.Abstractions;

/// <summary>
/// Port dostarczający katalog produktów. Implementacja trzyma listę "na sztywno"
/// (zgodnie z zadaniem katalog trafia do promptu), ale gdyby kiedyś katalog
/// miał pochodzić z bazy/API, wystarczy podmienić implementację bez zmiany logiki.
/// </summary>
public interface IProductCatalog
{
    IReadOnlyList<Product> GetProducts();
}
