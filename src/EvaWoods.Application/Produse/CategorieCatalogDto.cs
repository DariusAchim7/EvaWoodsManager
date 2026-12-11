using EvaWoods.Domain.Produse;

namespace EvaWoods.Application.Produse;

public record CategorieCatalogDto(
    Guid Id,
    string Nume,
    FormularProdus Formular,
    int Ordine,
    Guid? ServiciuAsociatId,
    int NumarProduse);
