using EvaWoods.Domain.Produse;

namespace EvaWoods.Application.Produse;

public record ActualizeazaProdusRequest(
    Guid Id,
    string Nume,
    CategorieProdus Categorie,
    string? Subcategorie,
    UnitateMasura UM,
    decimal PretAchizitie,
    decimal? PretCalcul,
    decimal ProcentTva,
    Guid? FurnizorId,
    string? Observatii,
    decimal? LungimeFoaieMm,
    decimal? LatimeFoaieMm,
    decimal? GrosimeMm,
    bool AreFibra,
    decimal? KerfMm,
    Guid? ServiciuAsociatId,
    TipComponenta? TipComponenta = null,
    decimal? SpecificatieMm = null,
    string? Familie = null,
    string? FinisajMdf = null,
    TehnicaMdf? TehnicaMdf = null,
    string? ModelMdf = null,
    Guid? CategorieCatalogId = null,
    string? Culoare = null);