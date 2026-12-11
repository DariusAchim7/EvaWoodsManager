using EvaWoods.Application.Corpuri;
using EvaWoods.Application.Materiale;
using EvaWoods.Application.Oferte;
using EvaWoods.Domain.Materiale;
using EvaWoods.Domain.Oferte;
using EvaWoods.Domain.Piese;

namespace EvaWoods.Application.Actualizare;

public class ActualizareProiectService : IActualizareProiectService
{
    private readonly ICorpService _corpService;
    private readonly ICalculMaterialService _calculService;
    private readonly IOfertaService _ofertaService;
    private readonly IPiesaRepository _piesaRepository;
    private readonly ILinieOfertaRepository _linieRepository;

    public ActualizareProiectService(
        ICorpService corpService,
        ICalculMaterialService calculService,
        IOfertaService ofertaService,
        IPiesaRepository piesaRepository,
        ILinieOfertaRepository linieRepository)
    {
        _corpService = corpService;
        _calculService = calculService;
        _ofertaService = ofertaService;
        _piesaRepository = piesaRepository;
        _linieRepository = linieRepository;
    }

    public async Task<StareActualizareDto> ObtineStareAsync(Guid proiectId, CancellationToken ct = default)
    {
        var piese = await _piesaRepository.ObtineDupaProiectAsync(proiectId, ct);
        var calcule = await _calculService.ObtineCalculeAsync(proiectId, ct);
        var linii = await _linieRepository.ObtineDupaProiectAsync(proiectId, ct);
        var liniiDto = await _ofertaService.ObtineLiniiAsync(proiectId, ct);

        // Calcule: marcate depășite, sau materiale folosite fără calcul, sau calcule rămase fără piese.
        var materialeFolosite = piese
            .Where(p => p.MaterialProdusId.HasValue)
            .Select(p => p.MaterialProdusId!.Value)
            .ToHashSet();
        var materialeCalculate = calcule.Select(c => c.MaterialProdusId).ToHashSet();

        var calculeDepasite =
            calcule.Any(c => c.Status == StatusCalculMaterial.NecesitaRecalculare) ||
            !materialeFolosite.IsSubsetOf(materialeCalculate) ||
            !materialeCalculate.IsSubsetOf(materialeFolosite);

        // Ofertă: nu are rânduri automate deși există piese, are rânduri automate deși nu mai
        // există piese, sau ultimul calcul e mai nou decât ultima sincronizare.
        var automate = linii.Where(l => l.EsteAutomat).ToList();
        bool ofertaDepasita;
        if (piese.Count == 0)
        {
            ofertaDepasita = automate.Count > 0;
        }
        else if (automate.Count == 0)
        {
            ofertaDepasita = true;
        }
        else
        {
            ofertaDepasita = calcule.Count > 0 &&
                calcule.Max(c => c.DataCalcul) > automate.Max(l => l.DataAdaugare);
        }

        var preturiModificate = liniiDto.Count(l =>
            l.PretCurentCatalog.HasValue && l.PretCurentCatalog.Value != l.PretVanzare);

        return new StareActualizareDto(calculeDepasite, ofertaDepasita, preturiModificate);
    }

    public async Task<RezultatActualizareDto> ActualizeazaTotAsync(Guid proiectId, CancellationToken ct = default)
    {
        var erori = new List<string>();
        var avertismente = new List<string>();
        var regenerate = 0;

        // 1. Corpuri → piese generate (piesele modificate manual rămân neatinse).
        var mobile = await _corpService.ObtineMobileAsync(proiectId, ct);
        foreach (var mobila in mobile)
        {
            var rezultate = await _corpService.RegenereazaMobilaAsync(mobila.Id, ct);
            foreach (var rezultat in rezultate)
            {
                if (rezultat.Succes) regenerate++;
                erori.AddRange(rezultat.Erori.Select(e => $"{mobila.Nume}: {e}"));
                avertismente.AddRange(rezultat.Avertismente.Select(a => $"{mobila.Nume}: {a}"));
            }
        }

        // 2. Piese → calcul de debitare.
        await _calculService.RecalculeazaAsync(proiectId, ct);

        // 3. Calcul + corpuri → ofertă (rândurile automate se refac cu prețurile curente).
        await _ofertaService.SincronizeazaLiniiAutomateAsync(proiectId, ct);

        return new RezultatActualizareDto(regenerate, erori, avertismente);
    }

    public async Task SincronizeazaOfertaAsync(Guid proiectId, CancellationToken ct = default)
    {
        var stare = await ObtineStareAsync(proiectId, ct);
        if (stare.CalculeDepasite)
        {
            await _calculService.RecalculeazaAsync(proiectId, ct);
        }

        await _ofertaService.SincronizeazaLiniiAutomateAsync(proiectId, ct);
    }
}
