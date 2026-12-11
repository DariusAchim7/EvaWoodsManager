using EvaWoods.Domain.Produse;

namespace EvaWoods.Application.Produse;

public interface IProdusService
{
    Task<Guid> CreeazaProdusAsync(CreeazaProdusRequest request, CancellationToken ct = default);
    /// <summary>Creează o familie de variante pe lungime; întoarce numărul de produse create.</summary>
    Task<int> CreeazaVarianteAsync(CreeazaVarianteRequest request, CancellationToken ct = default);
    Task<IReadOnlyList<ProdusDto>> ObtineToateProduseleAsync(CancellationToken ct = default);
    Task ActualizeazaProdusAsync(ActualizeazaProdusRequest request, CancellationToken ct = default);
    Task ComutaActivProdusAsync(Guid id, CancellationToken ct = default);
    Task StergeProdusAsync(Guid id, CancellationToken ct = default);

    /// <summary>Categoriile catalogului; la prima folosire le creează pe cele de bază și mută produsele existente.</summary>
    Task<IReadOnlyList<CategorieCatalogDto>> ObtineCategoriiAsync(CancellationToken ct = default);
    Task<Guid> CreeazaCategorieAsync(string nume, FormularProdus formular, Guid? serviciuAsociatId, CancellationToken ct = default);
    Task ActualizeazaCategorieAsync(Guid id, string nume, Guid? serviciuAsociatId, CancellationToken ct = default);
    Task StergeCategorieAsync(Guid id, CancellationToken ct = default);
}