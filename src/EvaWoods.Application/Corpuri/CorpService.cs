using EvaWoods.Domain.Abstractions;
using EvaWoods.Domain.Materiale;
using EvaWoods.Domain.Piese;
using EvaWoods.Domain.Produse;

namespace EvaWoods.Application.Corpuri;

public class CorpService : ICorpService
{
    private readonly IMobilaRepository _mobilaRepository;
    private readonly ICorpProiectRepository _corpRepository;
    private readonly IPiesaRepository _piesaRepository;
    private readonly ISetariConstructieRepository _setariRepository;
    private readonly IProdusRepository _produsRepository;
    private readonly ICalculMaterialRepository _calculMaterialRepository;
    private readonly IUnitOfWork _unitOfWork;

    public CorpService(
        IMobilaRepository mobilaRepository,
        ICorpProiectRepository corpRepository,
        IPiesaRepository piesaRepository,
        ISetariConstructieRepository setariRepository,
        IProdusRepository produsRepository,
        ICalculMaterialRepository calculMaterialRepository,
        IUnitOfWork unitOfWork)
    {
        _mobilaRepository = mobilaRepository;
        _corpRepository = corpRepository;
        _piesaRepository = piesaRepository;
        _setariRepository = setariRepository;
        _produsRepository = produsRepository;
        _calculMaterialRepository = calculMaterialRepository;
        _unitOfWork = unitOfWork;
    }

    // ---------- Setări ----------

    public async Task<SetariConstructieDto> ObtineSetariAsync(CancellationToken ct = default)
    {
        var s = await ObtineSauCreeazaSetariAsync(ct);
        return new SetariConstructieDto(
            s.GrosimePalMm, s.InaltimeBlatMm, s.LatimeLegaturaMm, s.JocUsaMm,
            s.RetragerePolitaMm, s.JocPolitaMobilaMm, s.ReducereSpateMm,
            s.PragBalama2Mm, s.PragBalama3Mm, s.PragBalama4Mm, s.PragBalama5Mm,
            s.LatimeUsaBalamaExtraMm, s.BaraBlatMm, s.BaraSocluMm, s.PicioarePerCorp,
            s.JocAdancimeGlisieraMm, s.DeducereGlisieraBileMm, s.AdaosLateralCutieMm,
            s.ReducereInaltimeCutieMm, s.InaltimeFrontMicMm,
            s.SuportiSuspendarePerCorp, s.ReducereHotaMm,
            s.GolCuptorMm, s.LatimeCorpCuptorMm);
    }

    public async Task ActualizeazaSetariAsync(SetariConstructieDto setari, CancellationToken ct = default)
    {
        var s = await ObtineSauCreeazaSetariAsync(ct);
        s.Actualizeaza(
            setari.GrosimePalMm, setari.InaltimeBlatMm, setari.LatimeLegaturaMm, setari.JocUsaMm,
            setari.RetragerePolitaMm, setari.JocPolitaMobilaMm, setari.ReducereSpateMm,
            setari.PragBalama2Mm, setari.PragBalama3Mm, setari.PragBalama4Mm, setari.PragBalama5Mm,
            setari.LatimeUsaBalamaExtraMm, setari.BaraBlatMm, setari.BaraSocluMm, setari.PicioarePerCorp);
        s.ActualizeazaSertare(
            setari.JocAdancimeGlisieraMm, setari.DeducereGlisieraBileMm, setari.AdaosLateralCutieMm,
            setari.ReducereInaltimeCutieMm, setari.InaltimeFrontMicMm);
        s.ActualizeazaSuspendate(setari.SuportiSuspendarePerCorp, setari.ReducereHotaMm);
        s.ActualizeazaCuptor(setari.GolCuptorMm, setari.LatimeCorpCuptorMm);
        await _unitOfWork.SalveazaAsync(ct);
    }

    private async Task<SetariConstructie> ObtineSauCreeazaSetariAsync(CancellationToken ct)
    {
        var setari = await _setariRepository.ObtineAsync(ct);
        if (setari is null)
        {
            setari = SetariConstructie.CuValoriImplicite();
            await _setariRepository.AdaugaAsync(setari, ct);
            await _unitOfWork.SalveazaAsync(ct);
        }

        return setari;
    }

    // ---------- Mobile ----------

    public async Task<IReadOnlyList<MobilaDto>> ObtineMobileAsync(Guid proiectId, CancellationToken ct = default)
    {
        var mobile = await _mobilaRepository.ObtineDupaProiectAsync(proiectId, ct);
        return mobile.Select(ToDto).ToList();
    }

    public async Task<Guid> AdaugaMobilaAsync(Guid proiectId, string nume, CancellationToken ct = default)
    {
        var existente = await _mobilaRepository.ObtineDupaProiectAsync(proiectId, ct);
        var mobila = Mobila.Creeaza(proiectId, nume, existente.Count);
        await _mobilaRepository.AdaugaAsync(mobila, ct);
        await _unitOfWork.SalveazaAsync(ct);
        return mobila.Id;
    }

    public async Task ActualizeazaMobilaAsync(ActualizeazaMobilaRequest request, CancellationToken ct = default)
    {
        var mobila = await _mobilaRepository.ObtineDupaIdAsync(request.Id, ct)
            ?? throw new InvalidOperationException("Mobila nu a fost găsită.");

        mobila.Actualizeaza(
            request.Nume, request.MaterialCorpId, request.CantCorpId, request.MaterialSpateId,
            request.MaterialFataId, request.CantFataId, request.TipUsaImplicit, request.InaltimeSocluMm,
            request.BalamaProdusId, request.ManerProdusId, request.PiciorProdusId,
            request.BlatProdusId, request.SocluPlasticProdusId,
            request.GlisieraProdusId, request.MaterialFundSertarId, request.SuportSuspendareProdusId);
        mobila.SeteazaCamera(request.LungimeCameraMm, request.LatimeCameraMm, request.InaltimeCameraMm);

        await _unitOfWork.SalveazaAsync(ct);
    }

    public async Task MutaCorpAsync(Guid corpId, int directie, CancellationToken ct = default)
    {
        var corp = await _corpRepository.ObtineDupaIdAsync(corpId, ct)
            ?? throw new InvalidOperationException("Corpul nu a fost găsit.");

        // Vecinii de pe același perete și rând; schimbăm locul cu cel din direcția cerută (−1 stânga, +1 dreapta).
        var rand = AsezarePereti.RandPentru(corp.Tip);
        var vecini = (await _corpRepository.ObtineDupaProiectAsync(corp.ProiectId, ct))
            .Where(c => c.MobilaId == corp.MobilaId && c.Perete == corp.Perete && c.Tip.HasValue
                        && AsezarePereti.RandPentru(c.Tip) == rand)
            .OrderBy(c => c.Ordine)
            .ThenBy(c => c.DataCreare)
            .ToList();

        var index = vecini.FindIndex(c => c.Id == corp.Id);
        var tinta = index + Math.Sign(directie);
        if (index < 0 || tinta < 0 || tinta >= vecini.Count) return;

        (vecini[index], vecini[tinta]) = (vecini[tinta], vecini[index]);

        // Ordinile existente, distincte și crescătoare, redistribuite în noua ordine.
        var ordini = vecini.Select(c => c.Ordine).OrderBy(o => o).ToList();
        for (var i = 1; i < ordini.Count; i++)
            ordini[i] = Math.Max(ordini[i], ordini[i - 1] + 1);
        for (var i = 0; i < vecini.Count; i++)
            vecini[i].SchimbaOrdine(ordini[i]);

        await _unitOfWork.SalveazaAsync(ct);
    }

    public async Task StergeMobilaAsync(Guid mobilaId, CancellationToken ct = default)
    {
        var mobila = await _mobilaRepository.ObtineDupaIdAsync(mobilaId, ct);
        if (mobila is null) return;

        var corpuri = await _corpRepository.ObtineDupaProiectAsync(mobila.ProiectId, ct);
        if (corpuri.Any(c => c.MobilaId == mobilaId))
            throw new InvalidOperationException("Șterge mai întâi corpurile mobilei.");

        await _mobilaRepository.StergeAsync(mobila, ct);
        await _unitOfWork.SalveazaAsync(ct);
    }

    public async Task<IReadOnlyList<RezultatCorp>> RegenereazaMobilaAsync(Guid mobilaId, CancellationToken ct = default)
    {
        var mobila = await _mobilaRepository.ObtineDupaIdAsync(mobilaId, ct)
            ?? throw new InvalidOperationException("Mobila nu a fost găsită.");

        var corpuri = (await _corpRepository.ObtineDupaProiectAsync(mobila.ProiectId, ct))
            .Where(c => c.MobilaId == mobilaId && c.Tip.HasValue)
            .ToList();

        var rezultate = new List<RezultatCorp>();
        foreach (var corp in corpuri)
        {
            rezultate.Add(await RegenereazaCorpAsync(corp.Id, ct));
        }

        return rezultate;
    }

    // ---------- Corpuri ----------

    public async Task<IReadOnlyList<CorpDto>> ObtineCorpuriAsync(Guid proiectId, CancellationToken ct = default)
    {
        var corpuri = await _corpRepository.ObtineDupaProiectAsync(proiectId, ct);
        var piese = await _piesaRepository.ObtineDupaProiectAsync(proiectId, ct);

        return corpuri.Select(c =>
        {
            var pieseCorp = piese.Where(p => p.CorpId == c.Id).ToList();
            return new CorpDto(
                c.Id, c.MobilaId, c.Nume, c.Tip, c.LatimeMm, c.InaltimeMm, c.AdancimeMm,
                c.NrUsi, c.NrPolitiFixe, c.NrPolitiMobile, c.TipUsa,
                pieseCorp.Count(p => p.EsteGenerata),
                pieseCorp.Count(p => p.EsteGenerata && p.ModificataManual),
                c.NrSertare, c.NrSertareMici, c.InaltimeFrontMicMm,
                c.EsteHota, c.InaltimeMontareMm, c.InaltimeUsaJosMm, c.EsteCuptor,
                c.Perete, c.Ordine, c.MaterialFataId);
        }).ToList();
    }

    public async Task<RezultatCorp> SalveazaCorpAsync(SalveazaCorpRequest request, CancellationToken ct = default)
    {
        var mobila = await _mobilaRepository.ObtineDupaIdAsync(request.MobilaId, ct)
            ?? throw new InvalidOperationException("Mobila nu a fost găsită.");

        var rezultat = await CalculeazaAsync(mobila, DateCorp.DinCerere(request), ct);

        // Dacă regulile nu ies, nu salvăm nimic și nu atingem piesele existente.
        if (rezultat.Erori.Count > 0)
            return new RezultatCorp(request.Id, 0, rezultat.Erori, rezultat.Avertismente);

        CorpProiect corp;
        if (request.Id.HasValue)
        {
            corp = await _corpRepository.ObtineDupaIdAsync(request.Id.Value, ct)
                ?? throw new InvalidOperationException("Corpul nu a fost găsit.");

            corp.Configureaza(
                request.Nume, request.Tip, request.LatimeMm, request.InaltimeMm, request.AdancimeMm,
                request.NrUsi, request.NrPolitiFixe, request.NrPolitiMobile, request.TipUsa,
                request.NrSertare, request.NrSertareMici, request.InaltimeFrontMicMm,
                request.EsteHota, request.InaltimeMontareMm, request.InaltimeUsaJosMm, request.EsteCuptor,
                request.Perete);
            corp.SeteazaFata(request.MaterialFataId);
            corp.MutaInMobila(request.MobilaId, corp.Ordine);
        }
        else
        {
            var existente = await _corpRepository.ObtineDupaProiectAsync(request.ProiectId, ct);
            var ordine = existente.Count(c => c.MobilaId == request.MobilaId);

            corp = CorpProiect.CreeazaConfigurat(
                request.ProiectId, request.MobilaId, request.Nume, request.Tip,
                request.LatimeMm, request.InaltimeMm, request.AdancimeMm,
                request.NrUsi, request.NrPolitiFixe, request.NrPolitiMobile, request.TipUsa, ordine,
                request.NrSertare, request.NrSertareMici, request.InaltimeFrontMicMm,
                request.EsteHota, request.InaltimeMontareMm, request.InaltimeUsaJosMm, request.EsteCuptor,
                request.Perete);
            corp.SeteazaFata(request.MaterialFataId);

            await _corpRepository.AdaugaAsync(corp, ct);
        }

        await InlocuiestePieseAsync(corp, rezultat.Piese, ct);
        await _unitOfWork.SalveazaAsync(ct);

        return new RezultatCorp(corp.Id, rezultat.Piese.Count, rezultat.Erori, rezultat.Avertismente);
    }

    public async Task<RezultatGenerare> PrevizualizeazaAsync(SalveazaCorpRequest request, CancellationToken ct = default)
    {
        var mobila = await _mobilaRepository.ObtineDupaIdAsync(request.MobilaId, ct)
            ?? throw new InvalidOperationException("Mobila nu a fost găsită.");

        return await CalculeazaAsync(mobila, DateCorp.DinCerere(request), ct);
    }

    public async Task<RezultatCorp> RegenereazaCorpAsync(Guid corpId, CancellationToken ct = default)
    {
        var corp = await _corpRepository.ObtineDupaIdAsync(corpId, ct)
            ?? throw new InvalidOperationException("Corpul nu a fost găsit.");

        if (!corp.MobilaId.HasValue || !corp.Tip.HasValue)
            return new RezultatCorp(corpId, 0, new[] { "Corpul nu e configurat; nu are piese generate." }, Array.Empty<string>());

        var mobila = await _mobilaRepository.ObtineDupaIdAsync(corp.MobilaId.Value, ct)
            ?? throw new InvalidOperationException("Mobila nu a fost găsită.");

        var rezultat = await CalculeazaAsync(mobila, DateCorp.DinCorp(corp), ct);

        if (rezultat.Erori.Count > 0)
            return new RezultatCorp(corpId, 0, rezultat.Erori, rezultat.Avertismente);

        await InlocuiestePieseAsync(corp, rezultat.Piese, ct);
        await _unitOfWork.SalveazaAsync(ct);

        return new RezultatCorp(corpId, rezultat.Piese.Count, rezultat.Erori, rezultat.Avertismente);
    }

    public async Task<RezultatCorp> DuplicaCorpAsync(Guid corpId, CancellationToken ct = default)
    {
        var corp = await _corpRepository.ObtineDupaIdAsync(corpId, ct)
            ?? throw new InvalidOperationException("Corpul nu a fost găsit.");

        if (!corp.MobilaId.HasValue || !corp.Tip.HasValue)
            return new RezultatCorp(null, 0, new[] { "Doar corpurile configurate se pot duplica." }, Array.Empty<string>());

        return await SalveazaCorpAsync(new SalveazaCorpRequest(
            Id: null,
            ProiectId: corp.ProiectId,
            MobilaId: corp.MobilaId.Value,
            Nume: $"{corp.Nume} (copie)",
            Tip: corp.Tip.Value,
            LatimeMm: corp.LatimeMm ?? 0,
            InaltimeMm: corp.InaltimeMm ?? 0,
            AdancimeMm: corp.AdancimeMm ?? 0,
            NrUsi: corp.NrUsi,
            NrPolitiFixe: corp.NrPolitiFixe,
            NrPolitiMobile: corp.NrPolitiMobile,
            TipUsa: corp.TipUsa,
            NrSertare: corp.NrSertare,
            NrSertareMici: corp.NrSertareMici,
            InaltimeFrontMicMm: corp.InaltimeFrontMicMm,
            EsteHota: corp.EsteHota,
            InaltimeMontareMm: corp.InaltimeMontareMm,
            InaltimeUsaJosMm: corp.InaltimeUsaJosMm,
            EsteCuptor: corp.EsteCuptor,
            Perete: corp.Perete,
            MaterialFataId: corp.MaterialFataId), ct);
    }

    public async Task StergeCorpAsync(Guid corpId, CancellationToken ct = default)
    {
        var corp = await _corpRepository.ObtineDupaIdAsync(corpId, ct);
        if (corp is null) return;

        // Piesele generate și nemodificate dispar cu corpul; cele modificate manual rămân (fără corp).
        var piese = await _piesaRepository.ObtineDupaCorpAsync(corpId, ct);
        foreach (var piesa in piese.Where(p => p.EsteGenerata && !p.ModificataManual))
        {
            await _piesaRepository.StergeAsync(piesa, ct);
        }

        await _corpRepository.StergeAsync(corp, ct);
        await InvalideazaCaluleleAsync(corp.ProiectId, ct);
        await _unitOfWork.SalveazaAsync(ct);
    }

    // ---------- Necesar pentru ofertă ----------

    public async Task<IReadOnlyList<LinieNecesar>> ObtineNecesarAsync(Guid proiectId, CancellationToken ct = default)
    {
        var setari = await ObtineSauCreeazaSetariAsync(ct);
        var mobile = await _mobilaRepository.ObtineDupaProiectAsync(proiectId, ct);
        var corpuri = (await _corpRepository.ObtineDupaProiectAsync(proiectId, ct))
            .Where(c => c.Tip.HasValue && c.MobilaId.HasValue)
            .ToList();
        var produse = (await _produsRepository.ObtineToateAsync(ct)).ToList();

        var brut = new List<(Guid? ProdusId, TipComponenta Tip, string Descriere, decimal Cantitate, string Mobila)>();

        foreach (var mobila in mobile)
        {
            var corpuriMobila = corpuri.Where(c => c.MobilaId == mobila.Id).ToList();
            if (corpuriMobila.Count == 0) continue;

            var balamale = 0;
            var manere = 0;
            var glisiere = new Dictionary<decimal, int>();

            foreach (var corp in corpuriMobila)
            {
                var generare = await CalculeazaAsync(mobila, DateCorp.DinCorp(corp), ct);
                if (generare.Erori.Count > 0) continue;

                // Fiecare ușă cu balamalele ei (coloana are uși de înălțimi diferite).
                // În piesa ușii: lungimea e înălțimea ușii, lățimea e lățimea ei.
                foreach (var usa in generare.Piese.Where(p => p.Rol == RolPiesa.Usa))
                {
                    balamale += usa.Cantitate * NumarBalamalePeUsa(usa.LungimeMm, usa.LatimeMm, setari);
                    manere += usa.Cantitate;
                }

                // Sertare: un mâner pe front și o pereche de glisiere pe sertar.
                if (generare.NrFronturi > 0 && generare.LungimeGlisieraMm is > 0)
                {
                    manere += generare.NrFronturi;
                    var lungime = generare.LungimeGlisieraMm.Value;
                    glisiere[lungime] = glisiere.GetValueOrDefault(lungime) + generare.NrFronturi;
                }
            }

            // Picioarele, blatul și soclul țin doar de corpurile de jos; suporturile, doar de cele suspendate.
            var corpuriJos = corpuriMobila.Where(c => c.Tip != TipCorp.Suspendat).ToList();
            var nrSuspendate = corpuriMobila.Count - corpuriJos.Count;
            var lungimeTotala = corpuriJos.Sum(c => c.LatimeMm ?? 0);
            // Coloanele stau pe soclu, dar nu au blat.
            var lungimeBlat = corpuriJos.Where(c => c.Tip != TipCorp.Coloana).Sum(c => c.LatimeMm ?? 0);

            brut.Add((mobila.BalamaProdusId, TipComponenta.Balama, NumeComponenta(TipComponenta.Balama), balamale, mobila.Nume));
            brut.Add((mobila.ManerProdusId, TipComponenta.Maner, NumeComponenta(TipComponenta.Maner), manere, mobila.Nume));
            // Mașina de spălat vase are picioarele ei.
            var cuPicioare = corpuriJos.Count(c => c.Tip != TipCorp.MasinaVase);
            brut.Add((mobila.PiciorProdusId, TipComponenta.Picior, NumeComponenta(TipComponenta.Picior), cuPicioare * setari.PicioarePerCorp, mobila.Nume));
            brut.Add((mobila.SuportSuspendareProdusId, TipComponenta.SuportSuspendare, NumeComponenta(TipComponenta.SuportSuspendare), nrSuspendate * setari.SuportiSuspendarePerCorp, mobila.Nume));

            foreach (var (lungime, perechi) in glisiere.OrderBy(x => x.Key))
            {
                var produsGlisiera = VariantaGlisiera(produse, mobila.GlisieraProdusId, lungime);
                brut.Add((produsGlisiera?.Id, TipComponenta.Glisiera, $"Glisieră cu bile {lungime:0.#} mm (pereche)", perechi, mobila.Nume));
            }

            var bucatiBlat = await NumarBucatiAsync(mobila.BlatProdusId, lungimeBlat, setari.BaraBlatMm, ct);
            brut.Add((mobila.BlatProdusId, TipComponenta.Blat, NumeComponenta(TipComponenta.Blat), bucatiBlat, mobila.Nume));

            var bucatiSoclu = await NumarBucatiAsync(mobila.SocluPlasticProdusId, lungimeTotala, setari.BaraSocluMm, ct);
            brut.Add((mobila.SocluPlasticProdusId, TipComponenta.SocluPlastic, NumeComponenta(TipComponenta.SocluPlastic), bucatiSoclu, mobila.Nume));
        }

        return brut
            .Where(b => b.Cantitate > 0)
            .GroupBy(b => (b.ProdusId, b.Tip, b.Descriere))
            .OrderBy(g => g.Key.Tip)
            .ThenBy(g => g.Key.Descriere)
            .Select(g => new LinieNecesar(
                g.Key.ProdusId,
                g.Key.Tip,
                g.Key.Descriere,
                g.Sum(x => x.Cantitate),
                "Din corpuri: " + string.Join(", ", g.Select(x => x.Mobila).Distinct())))
            .ToList();
    }

    /// <summary>
    /// Varianta de glisieră cu lungimea cerută, din familia produsului ales pe mobilă.
    /// Fără familie, produsul ales se folosește doar dacă are exact lungimea cerută.
    /// </summary>
    private static Produs? VariantaGlisiera(IReadOnlyList<Produs> produse, Guid? produsAlesId, decimal lungimeMm)
    {
        if (!produsAlesId.HasValue) return null;

        var ales = produse.FirstOrDefault(p => p.Id == produsAlesId.Value);
        if (ales is null) return null;

        if (string.IsNullOrWhiteSpace(ales.Familie))
            return ales.SpecificatieMm == lungimeMm ? ales : null;

        return produse.FirstOrDefault(p =>
            p.EsteActiv &&
            p.TipComponenta == TipComponenta.Glisiera &&
            p.Familie == ales.Familie &&
            p.SpecificatieMm == lungimeMm);
    }

    /// <summary>Lungimile disponibile în familia de glisiere aleasă pe mobilă; goală = lungimile standard.</summary>
    private async Task<IReadOnlyList<decimal>> LungimiGlisiereAsync(Guid? produsAlesId, CancellationToken ct)
    {
        if (!produsAlesId.HasValue) return Array.Empty<decimal>();

        var ales = await _produsRepository.ObtineDupaIdAsync(produsAlesId.Value, ct);
        if (ales is null || string.IsNullOrWhiteSpace(ales.Familie))
            return ales?.SpecificatieMm is > 0 ? new[] { ales.SpecificatieMm.Value } : Array.Empty<decimal>();

        var produse = await _produsRepository.ObtineToateAsync(ct);
        return produse
            .Where(p => p.EsteActiv && p.TipComponenta == TipComponenta.Glisiera && p.Familie == ales.Familie && p.SpecificatieMm is > 0)
            .Select(p => p.SpecificatieMm!.Value)
            .Distinct()
            .OrderBy(l => l)
            .ToList();
    }

    /// <summary>Număr de balamale pe o ușă: după înălțime, plus una la uși late.</summary>
    private static int NumarBalamalePeUsa(decimal inaltimeUsaMm, decimal latimeUsaMm, SetariConstructie s)
    {
        var dupaInaltime =
            inaltimeUsaMm <= s.PragBalama2Mm ? 2 :
            inaltimeUsaMm <= s.PragBalama3Mm ? 3 :
            inaltimeUsaMm <= s.PragBalama4Mm ? 4 :
            inaltimeUsaMm <= s.PragBalama5Mm ? 5 : 6;

        return dupaInaltime + (latimeUsaMm > s.LatimeUsaBalamaExtraMm ? 1 : 0);
    }

    /// <summary>Bucăți întregi (rotunjite în sus) necesare pentru o lungime, după lungimea barei produsului.</summary>
    private async Task<decimal> NumarBucatiAsync(Guid? produsId, decimal lungimeTotalaMm, decimal lungimeBaraImplicitaMm, CancellationToken ct)
    {
        if (lungimeTotalaMm <= 0) return 0;

        var lungimeBara = lungimeBaraImplicitaMm;
        if (produsId.HasValue)
        {
            var produs = await _produsRepository.ObtineDupaIdAsync(produsId.Value, ct);
            if (produs?.SpecificatieMm is > 0)
            {
                lungimeBara = produs.SpecificatieMm.Value;
            }
        }

        return lungimeBara > 0 ? Math.Ceiling(lungimeTotalaMm / lungimeBara) : 0;
    }

    private static string NumeComponenta(TipComponenta tip) => tip switch
    {
        TipComponenta.Balama => "Balamă",
        TipComponenta.Picior => "Picior",
        TipComponenta.Maner => "Mâner",
        TipComponenta.Blat => "Blat",
        TipComponenta.SocluPlastic => "Soclu din plastic",
        TipComponenta.Glisiera => "Glisieră",
        TipComponenta.SuportSuspendare => "Suport suspendare",
        _ => tip.ToString()
    };

    // ---------- Ajutătoare ----------

    /// <summary>Datele unui corp necesare generatorului, fie din cerere, fie din corpul salvat.</summary>
    private record DateCorp(
        TipCorp Tip,
        decimal LatimeMm, decimal InaltimeMm, decimal AdancimeMm,
        int NrUsi, int NrPolitiFixe, int NrPolitiMobile, TipUsa? TipUsa,
        int NrSertare, int NrSertareMici, decimal? InaltimeFrontMicMm,
        bool EsteHota, decimal? InaltimeUsaJosMm, bool EsteCuptor, Guid? MaterialFataId)
    {
        public static DateCorp DinCerere(SalveazaCorpRequest r) => new(
            r.Tip, r.LatimeMm, r.InaltimeMm, r.AdancimeMm,
            r.NrUsi, r.NrPolitiFixe, r.NrPolitiMobile, r.TipUsa,
            r.NrSertare, r.NrSertareMici, r.InaltimeFrontMicMm,
            r.EsteHota, r.InaltimeUsaJosMm, r.EsteCuptor, r.MaterialFataId);

        public static DateCorp DinCorp(CorpProiect c) => new(
            c.Tip ?? TipCorp.Inferior, c.LatimeMm ?? 0, c.InaltimeMm ?? 0, c.AdancimeMm ?? 0,
            c.NrUsi, c.NrPolitiFixe, c.NrPolitiMobile, c.TipUsa,
            c.NrSertare, c.NrSertareMici, c.InaltimeFrontMicMm,
            c.EsteHota, c.InaltimeUsaJosMm, c.EsteCuptor, c.MaterialFataId);
    }

    private async Task<RezultatGenerare> CalculeazaAsync(Mobila mobila, DateCorp d, CancellationToken ct)
    {
        var rezultat = await GenereazaAsync(mobila, d, ct);

        // Fețele la m² (MDF) vin finisate de la furnizor: fără cant pe ele.
        if (!rezultat.Piese.Any(p => p.Material?.FaraCant == true))
            return rezultat;

        var piese = rezultat.Piese
            .Select(p => p.Material?.FaraCant == true ? p with { CantLungi = 0, CantScurte = 0 } : p)
            .ToList();
        return rezultat with { Piese = piese };
    }

    private async Task<RezultatGenerare> GenereazaAsync(Mobila mobila, DateCorp d, CancellationToken ct)
    {
        var setari = await ObtineSauCreeazaSetariAsync(ct);

        var corp = await IncarcaMaterialAsync(mobila.MaterialCorpId, mobila.CantCorpId, ct);
        var spate = await IncarcaMaterialAsync(mobila.MaterialSpateId, null, ct);

        // Fața: materialul corpului dacă e ales pe corp, altfel cel al mobilei, altfel ca la corp.
        var fata = await IncarcaMaterialAsync(
            d.MaterialFataId ?? mobila.MaterialFataId ?? mobila.MaterialCorpId,
            mobila.CantFataId ?? mobila.CantCorpId,
            ct);

        if (d.Tip == TipCorp.Sertare)
        {
            var fund = await IncarcaMaterialAsync(mobila.MaterialFundSertarId, null, ct);
            var lungimi = await LungimiGlisiereAsync(mobila.GlisieraProdusId, ct);

            return GeneratorCorpSertare.Genereaza(new ParametriCorpSertare(
                d.LatimeMm, d.InaltimeMm, d.AdancimeMm,
                d.NrSertare, d.NrSertareMici,
                d.InaltimeFrontMicMm ?? setari.InaltimeFrontMicMm,
                d.TipUsa ?? mobila.TipUsaImplicit,
                mobila.InaltimeSocluMm,
                lungimi,
                corp, spate, fata, fund, setari));
        }

        if (d.Tip == TipCorp.MasinaVase)
            return GeneratorCorpMasinaVase.Genereaza(d.LatimeMm, d.AdancimeMm, corp);

        if (d.Tip == TipCorp.Coloana)
        {
            var cuSertare = d.EsteCuptor && d.NrSertare > 0;
            return GeneratorCorpColoana.Genereaza(new ParametriCorpColoana(
                d.LatimeMm, d.InaltimeMm, d.AdancimeMm,
                d.NrUsi, d.InaltimeUsaJosMm,
                d.NrPolitiFixe, d.NrPolitiMobile,
                d.TipUsa ?? mobila.TipUsaImplicit,
                mobila.InaltimeSocluMm,
                corp, spate, fata, setari)
            {
                EsteCuptor = d.EsteCuptor,
                NrSertareJos = d.EsteCuptor ? d.NrSertare : 0,
                LungimiGlisiere = cuSertare ? await LungimiGlisiereAsync(mobila.GlisieraProdusId, ct) : Array.Empty<decimal>(),
                Fund = cuSertare ? await IncarcaMaterialAsync(mobila.MaterialFundSertarId, null, ct) : null
            });
        }

        if (d.Tip == TipCorp.Suspendat)
        {
            return GeneratorCorpSuspendat.Genereaza(new ParametriCorpSuspendat(
                d.LatimeMm, d.InaltimeMm, d.AdancimeMm,
                d.NrUsi, d.NrPolitiFixe, d.NrPolitiMobile,
                d.TipUsa ?? mobila.TipUsaImplicit,
                d.EsteHota,
                corp, spate, fata, setari));
        }

        var parametri = new ParametriCorpInferior(
            d.LatimeMm, d.InaltimeMm, d.AdancimeMm,
            d.NrUsi, d.NrPolitiFixe, d.NrPolitiMobile,
            d.TipUsa ?? mobila.TipUsaImplicit,
            mobila.InaltimeSocluMm,
            corp, spate, fata, setari);

        return GeneratorCorpInferior.Genereaza(parametri);
    }

    private async Task<MaterialGenerare?> IncarcaMaterialAsync(Guid? produsId, Guid? cantId, CancellationToken ct)
    {
        if (!produsId.HasValue) return null;

        var produs = await _produsRepository.ObtineDupaIdAsync(produsId.Value, ct);
        if (produs is null) return null;

        return new MaterialGenerare(produs.Id, produs.GrosimeMm, produs.AreFibra, produs.EsteLaMetruPatrat ? null : cantId)
        {
            FaraCant = produs.EsteLaMetruPatrat
        };
    }

    /// <summary>Înlocuiește doar piesele generate și nemodificate manual; restul rămân neatinse.</summary>
    private async Task InlocuiestePieseAsync(CorpProiect corp, IReadOnlyList<PiesaGenerata> noi, CancellationToken ct)
    {
        var existente = await _piesaRepository.ObtineDupaCorpAsync(corp.Id, ct);
        foreach (var piesa in existente.Where(p => p.EsteGenerata && !p.ModificataManual))
        {
            await _piesaRepository.StergeAsync(piesa, ct);
        }

        foreach (var g in noi)
        {
            var piesa = Piesa.Creeaza(
                proiectId: corp.ProiectId,
                lungimeMm: g.LungimeMm,
                latimeMm: g.LatimeMm,
                cantitate: g.Cantitate,
                nume: g.Nume,
                corpId: corp.Id,
                materialProdusId: g.Material?.ProdusId,
                grosimeMm: g.Material?.GrosimeMm,
                cantLaturiLungi: g.CantLungi,
                cantLaturiScurte: g.CantScurte,
                materialCantProdusId: g.Material?.CantProdusId,
                directieFibra: g.Fibra,
                permiteRotire: g.PermiteRotire,
                rol: g.Rol,
                esteGenerata: true);

            await _piesaRepository.AdaugaAsync(piesa, ct);
        }

        await InvalideazaCaluleleAsync(corp.ProiectId, ct);
    }

    private async Task InvalideazaCaluleleAsync(Guid proiectId, CancellationToken ct)
    {
        var calcule = await _calculMaterialRepository.ObtineDupaProiectAsync(proiectId, ct);
        foreach (var calcul in calcule)
        {
            calcul.MarcheazaNecesitaRecalculare();
        }
    }

    private static MobilaDto ToDto(Mobila m) => new(
        m.Id, m.Nume, m.MaterialCorpId, m.CantCorpId, m.MaterialSpateId,
        m.MaterialFataId, m.CantFataId, m.TipUsaImplicit, m.InaltimeSocluMm,
        m.BalamaProdusId, m.ManerProdusId, m.PiciorProdusId, m.BlatProdusId, m.SocluPlasticProdusId,
        m.GlisieraProdusId, m.MaterialFundSertarId, m.SuportSuspendareProdusId,
        m.LungimeCameraMm, m.LatimeCameraMm, m.InaltimeCameraMm);
}
