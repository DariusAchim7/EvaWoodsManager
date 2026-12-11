namespace EvaWoods.Application.Actualizare;

public record StareActualizareDto(bool CalculeDepasite, bool OfertaDepasita, int PreturiModificate)
{
    public bool AreCeva => CalculeDepasite || OfertaDepasita || PreturiModificate > 0;
}

public record RezultatActualizareDto(
    int CorpuriRegenerate,
    IReadOnlyList<string> Erori,
    IReadOnlyList<string> Avertismente)
{
    public bool Succes => Erori.Count == 0;
}

public interface IActualizareProiectService
{
    /// <summary>Ce e depășit în lanțul piese → calcul → ofertă.</summary>
    Task<StareActualizareDto> ObtineStareAsync(Guid proiectId, CancellationToken ct = default);

    /// <summary>Regenerează corpurile, recalculează materialele și sincronizează oferta, în ordine.</summary>
    Task<RezultatActualizareDto> ActualizeazaTotAsync(Guid proiectId, CancellationToken ct = default);

    /// <summary>Sincronizează oferta; dacă calculele sunt depășite, le refac întâi.</summary>
    Task SincronizeazaOfertaAsync(Guid proiectId, CancellationToken ct = default);
}
