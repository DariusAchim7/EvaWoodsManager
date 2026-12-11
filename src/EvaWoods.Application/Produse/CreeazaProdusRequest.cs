using EvaWoods.Domain.Produse;

namespace EvaWoods.Application.Produse;

public record CreeazaProdusRequest(
    string Nume,
    CategorieProdus Categorie,
    UnitateMasura UM,
    decimal PretAchizitie,
    decimal? PretCalcul = null,
    decimal ProcentTva = 21m,
    string? Subcategorie = null,
    Guid? FurnizorId = null,
    string? Observatii = null,
    decimal? LungimeFoaieMm = null,
    decimal? LatimeFoaieMm = null,
    decimal? GrosimeMm = null,
    bool AreFibra = false,
    decimal? KerfMm = null,
    Guid? ServiciuAsociatId = null,
    TipComponenta? TipComponenta = null,
    decimal? SpecificatieMm = null,
    string? Familie = null,
    string? FinisajMdf = null,
    TehnicaMdf? TehnicaMdf = null,
    string? ModelMdf = null,
    Guid? CategorieCatalogId = null,
    string? Culoare = null);