using PetWorld.Application.Abstractions;
using PetWorld.Domain.Entities;

namespace PetWorld.Infrastructure.Catalog;

/// <summary>
/// Katalog produktów PetWorld zaszyty w kodzie - dokładnie wg tabeli z zadania.
/// Zgodnie z wymaganiami katalog trafia do promptu agentów (Writer i Critic),
/// więc nie jest przechowywany w bazie danych.
/// </summary>
public sealed class StaticProductCatalog : IProductCatalog
{
    private static readonly IReadOnlyList<Product> Products = new List<Product>
    {
        new("Royal Canin Adult Dog 15kg",      "Karma dla psów",      289m, "Premium karma dla dorosłych psów średnich ras"),
        new("Whiskas Adult Kurczak 7kg",       "Karma dla kotów",     129m, "Sucha karma dla dorosłych kotów z kurczakiem"),
        new("Tetra AquaSafe 500ml",            "Akwarystyka",          45m, "Uzdatniacz wody do akwarium, neutralizuje chlor"),
        new("Trixie Drapak XL 150cm",          "Akcesoria dla kotów", 399m, "Wysoki drapak z platformami i domkiem"),
        new("Kong Classic Large",              "Zabawki dla psów",     69m, "Wytrzymała zabawka do napełniania smakołykami"),
        new("Ferplast Klatka dla chomika",     "Gryzonie",            189m, "Klatka 60x40cm z wyposażeniem"),
        new("Flexi Smycz automatyczna 8m",     "Akcesoria dla psów",  119m, "Smycz zwijana dla psów do 50kg"),
        new("Brit Premium Kitten 8kg",         "Karma dla kotów",     159m, "Karma dla kociąt do 12 miesiąca życia"),
        new("JBL ProFlora CO2 Set",            "Akwarystyka",         549m, "Kompletny zestaw CO2 dla roślin akwariowych"),
        new("Vitapol Siano dla królików 1kg",  "Gryzonie",             25m, "Naturalne siano łąkowe, podstawa diety"),
    };

    public IReadOnlyList<Product> GetProducts() => Products;
}
