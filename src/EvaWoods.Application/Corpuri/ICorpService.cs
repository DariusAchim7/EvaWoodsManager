namespace EvaWoods.Application.Corpuri;

public interface ICorpService
{
    // Setări globale de construcție
    Task<SetariConstructieDto> ObtineSetariAsync(CancellationToken ct = default);
    Task ActualizeazaSetariAsync(SetariConstructieDto setari, CancellationToken ct = default);

    // Mobile
    Task<IReadOnlyList<MobilaDto>> ObtineMobileAsync(Guid proiectId, CancellationToken ct = default);
    Task<Guid> AdaugaMobilaAsync(Guid proiectId, string nume, CancellationToken ct = default);
    Task ActualizeazaMobilaAsync(ActualizeazaMobilaRequest request, CancellationToken ct = default);
    Task StergeMobilaAsync(Guid mobilaId, CancellationToken ct = default);

    /// <summary>Regenerează piesele tuturor corpurilor mobilei (după schimbarea materialelor sau a setărilor).</summary>
    Task<IReadOnlyList<RezultatCorp>> RegenereazaMobilaAsync(Guid mobilaId, CancellationToken ct = default);

    // Corpuri
    Task<IReadOnlyList<CorpDto>> ObtineCorpuriAsync(Guid proiectId, CancellationToken ct = default);
    Task<RezultatCorp> SalveazaCorpAsync(SalveazaCorpRequest request, CancellationToken ct = default);

    /// <summary>Calculează piesele fără să salveze nimic (previzualizare în dialogul de corp).</summary>
    Task<RezultatGenerare> PrevizualizeazaAsync(SalveazaCorpRequest request, CancellationToken ct = default);
    Task<RezultatCorp> RegenereazaCorpAsync(Guid corpId, CancellationToken ct = default);
    Task<RezultatCorp> DuplicaCorpAsync(Guid corpId, CancellationToken ct = default);
    Task StergeCorpAsync(Guid corpId, CancellationToken ct = default);

    /// <summary>Mută corpul cu o poziție pe perete: −1 la stânga, +1 la dreapta.</summary>
    Task MutaCorpAsync(Guid corpId, int directie, CancellationToken ct = default);

    /// <summary>Feronerie, blat și soclu din plastic necesare, calculate din corpurile proiectului.</summary>
    Task<IReadOnlyList<LinieNecesar>> ObtineNecesarAsync(Guid proiectId, CancellationToken ct = default);
}
