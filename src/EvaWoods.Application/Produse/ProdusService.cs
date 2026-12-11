using EvaWoods.Domain.Abstractions;
using EvaWoods.Domain.Cheltuieli;
using EvaWoods.Domain.Produse;

namespace EvaWoods.Application.Produse;

public class ProdusService : IProdusService
{
    private readonly IProdusRepository _produsRepository;
    private readonly IFurnizorRepository _furnizorRepository;
    private readonly ICategorieCatalogRepository _categorieRepository;
    private readonly IUnitOfWork _unitOfWork;

    public ProdusService(
        IProdusRepository produsRepository,
        IFurnizorRepository furnizorRepository,
        ICategorieCatalogRepository categorieRepository,
        IUnitOfWork unitOfWork)
    {
        _produsRepository = produsRepository;
        _furnizorRepository = furnizorRepository;
        _categorieRepository = categorieRepository;
        _unitOfWork = unitOfWork;
    }

    public async Task<Guid> CreeazaProdusAsync(CreeazaProdusRequest request, CancellationToken ct = default)
    {
        request = await AplicaCategoriaAsync(request, ct);

        var numarUrmator = await UrmatorulNumarAsync(request.Categorie, ct);
        var cod = $"{PrefixCategorie(request.Categorie)}-{numarUrmator:000}";

        var produs = Produs.Creeaza(
            cod: cod,
            nume: request.Nume,
            categorie: request.Categorie,
            um: request.UM,
            pretAchizitie: request.PretAchizitie,
            pretCalcul: request.PretCalcul,
            procentTva: request.ProcentTva,
            subcategorie: request.Subcategorie,
            furnizorId: request.FurnizorId,
            observatii: request.Observatii,
            lungimeFoaieMm: request.LungimeFoaieMm,
            latimeFoaieMm: request.LatimeFoaieMm,
            grosimeMm: request.GrosimeMm,
            areFibra: request.AreFibra,
            kerfMm: request.KerfMm,
            serviciuAsociatId: request.ServiciuAsociatId,
            tipComponenta: request.TipComponenta,
            specificatieMm: request.SpecificatieMm,
            familie: request.Familie);
        produs.SeteazaDetaliiMdf(request.TehnicaMdf, request.Culoare, request.FinisajMdf, request.ModelMdf);
        produs.SeteazaCategorieCatalog(request.CategorieCatalogId);

        await _produsRepository.AdaugaAsync(produs, ct);
        await _unitOfWork.SalveazaAsync(ct);

        return produs.Id;
    }

    public async Task<int> CreeazaVarianteAsync(CreeazaVarianteRequest request, CancellationToken ct = default)
    {
        var sablon = await AplicaCategoriaAsync(request.Sablon, ct);
        var familie = sablon.Nume.Trim();

        if (string.IsNullOrWhiteSpace(familie))
            throw new InvalidOperationException("Numele familiei este obligatoriu.");
        if (request.Variante.Count == 0)
            throw new InvalidOperationException("Adaugă cel puțin o variantă.");
        if (request.Variante.Any(v => v.LungimeMm <= 0))
            throw new InvalidOperationException("Fiecare variantă are nevoie de o lungime mai mare ca 0.");

        var dublura = request.Variante.GroupBy(v => v.LungimeMm).FirstOrDefault(g => g.Count() > 1);
        if (dublura is not null)
            throw new InvalidOperationException($"Lungimea {dublura.Key:0.##} mm apare de două ori.");

        var numar = await UrmatorulNumarAsync(sablon.Categorie, ct);
        var prefix = PrefixCategorie(sablon.Categorie);

        foreach (var varianta in request.Variante.OrderBy(v => v.LungimeMm))
        {
            var produs = Produs.Creeaza(
                cod: $"{prefix}-{numar++:000}",
                nume: $"{familie} {varianta.LungimeMm:0.##} mm",
                categorie: sablon.Categorie,
                um: sablon.UM,
                pretAchizitie: varianta.PretAchizitie,
                pretCalcul: varianta.PretCalcul,
                procentTva: sablon.ProcentTva,
                subcategorie: sablon.Subcategorie,
                furnizorId: sablon.FurnizorId,
                observatii: sablon.Observatii,
                tipComponenta: sablon.TipComponenta,
                specificatieMm: varianta.LungimeMm,
                familie: familie);
            produs.SeteazaCategorieCatalog(sablon.CategorieCatalogId);

            await _produsRepository.AdaugaAsync(produs, ct);
        }

        await _unitOfWork.SalveazaAsync(ct);
        return request.Variante.Count;
    }

    public async Task<IReadOnlyList<ProdusDto>> ObtineToateProduseleAsync(CancellationToken ct = default)
    {
        var produse = await _produsRepository.ObtineToateAsync(ct);
        var furnizori = await _furnizorRepository.ObtineToateAsync(ct);
        var furnizoriDupaId = furnizori.ToDictionary(f => f.Id);
        var produseDupaId = produse.ToDictionary(p => p.Id);

        return produse.Select(p =>
        {
            string? numeFurnizor = null;
            if (p.FurnizorId.HasValue && furnizoriDupaId.TryGetValue(p.FurnizorId.Value, out var furnizor))
            {
                numeFurnizor = furnizor.Nume;
            }

            string? numeServiciu = null;
            if (p.ServiciuAsociatId.HasValue && produseDupaId.TryGetValue(p.ServiciuAsociatId.Value, out var serviciu))
            {
                numeServiciu = serviciu.Nume;
            }

            return new ProdusDto(
                p.Id, p.Cod, p.Nume, p.Categorie, p.Subcategorie, p.UM,
                p.PretAchizitie, p.PretCalcul, p.ProcentTva,
                p.FurnizorId, numeFurnizor, p.EsteActiv, p.DataUltimeiActualizariPret, p.Observatii,
                p.LungimeFoaieMm, p.LatimeFoaieMm, p.GrosimeMm, p.AreFibra, p.KerfMm,
                p.ServiciuAsociatId, numeServiciu,
                p.TipComponenta, p.SpecificatieMm, p.Familie,
                p.FinisajMdf, p.TehnicaMdf, p.ModelMdf,
                p.CategorieCatalogId, p.Culoare);
        }).ToList();
    }

    public async Task ActualizeazaProdusAsync(ActualizeazaProdusRequest request, CancellationToken ct = default)
    {
        var produs = await _produsRepository.ObtineDupaIdAsync(request.Id, ct)
            ?? throw new InvalidOperationException("Produsul nu a fost găsit.");

        if (request.CategorieCatalogId.HasValue)
        {
            var categorie = await _categorieRepository.ObtineDupaIdAsync(request.CategorieCatalogId.Value, ct)
                ?? throw new InvalidOperationException("Categoria nu a fost găsită.");
            request = request with
            {
                Categorie = categorie.CategorieTehnica,
                UM = categorie.UnitateFixa ?? request.UM,
                ServiciuAsociatId = categorie.ServiciuAsociatId ?? request.ServiciuAsociatId,
                KerfMm = categorie.Formular == FormularProdus.Placa ? request.KerfMm ?? 4m : request.KerfMm
            };
        }

        produs.Actualizeaza(
            nume: request.Nume,
            categorie: request.Categorie,
            subcategorie: request.Subcategorie,
            um: request.UM,
            pretAchizitie: request.PretAchizitie,
            pretCalcul: request.PretCalcul,
            procentTva: request.ProcentTva,
            furnizorId: request.FurnizorId,
            observatii: request.Observatii,
            lungimeFoaieMm: request.LungimeFoaieMm,
            latimeFoaieMm: request.LatimeFoaieMm,
            grosimeMm: request.GrosimeMm,
            areFibra: request.AreFibra,
            kerfMm: request.KerfMm,
            serviciuAsociatId: request.ServiciuAsociatId,
            tipComponenta: request.TipComponenta,
            specificatieMm: request.SpecificatieMm,
            familie: request.Familie);
        produs.SeteazaDetaliiMdf(request.TehnicaMdf, request.Culoare, request.FinisajMdf, request.ModelMdf);
        produs.SeteazaCategorieCatalog(request.CategorieCatalogId ?? produs.CategorieCatalogId);

        await _unitOfWork.SalveazaAsync(ct);
    }

    public async Task ComutaActivProdusAsync(Guid id, CancellationToken ct = default)
    {
        var produs = await _produsRepository.ObtineDupaIdAsync(id, ct)
            ?? throw new InvalidOperationException("Produsul nu a fost găsit.");

        produs.ComutaActiv();
        await _unitOfWork.SalveazaAsync(ct);
    }

    public async Task StergeProdusAsync(Guid id, CancellationToken ct = default)
    {
        var produs = await _produsRepository.ObtineDupaIdAsync(id, ct);
        if (produs is null) return;

        // Un produs folosit în oferte sau proiecte nu se șterge: s-ar strica ofertele și listele de piese.
        var (linii, piese) = await _produsRepository.NumaraUtilizariAsync(id, ct);
        if (linii > 0 || piese > 0)
        {
            var unde = new List<string>();
            if (linii > 0) unde.Add($"{linii} {(linii == 1 ? "linie de ofertă" : "linii de ofertă")}");
            if (piese > 0) unde.Add($"{piese} {(piese == 1 ? "piesă din proiecte" : "piese din proiecte")}");
            throw new InvalidOperationException(
                $"„{produs.Nume}” e folosit în {string.Join(" și ", unde)}. Dezactivează-l în loc să-l ștergi.");
        }

        await _produsRepository.StergeAsync(produs, ct);
        await _unitOfWork.SalveazaAsync(ct);
    }

    // Următorul număr liber din cod (cel mai mare existent + 1), ca să nu se repete după ștergeri.
    private async Task<int> UrmatorulNumarAsync(CategorieProdus categorie, CancellationToken ct)
    {
        var prefix = PrefixCategorie(categorie) + "-";
        var produse = await _produsRepository.ObtineToateAsync(ct);

        var maxim = 0;
        foreach (var produs in produse)
        {
            if (produs.Cod.StartsWith(prefix, StringComparison.Ordinal) &&
                int.TryParse(produs.Cod[prefix.Length..], out var numar) &&
                numar > maxim)
            {
                maxim = numar;
            }
        }

        return maxim + 1;
    }

    private static string PrefixCategorie(CategorieProdus categorie) => categorie switch
    {
        CategorieProdus.Materiale => "MAT",
        CategorieProdus.Consumabile => "CON",
        CategorieProdus.Feronerie => "FER",
        CategorieProdus.Servicii => "SER",
        _ => "PRD"
    };
    // ---------- Categorii de catalog ----------

    /// <summary>Formularul categoriei hotărăște categoria tehnică, unitatea și serviciul de debitare.</summary>
    private async Task<CreeazaProdusRequest> AplicaCategoriaAsync(CreeazaProdusRequest request, CancellationToken ct)
    {
        if (!request.CategorieCatalogId.HasValue) return request;

        var categorie = await _categorieRepository.ObtineDupaIdAsync(request.CategorieCatalogId.Value, ct)
            ?? throw new InvalidOperationException("Categoria nu a fost găsită.");

        return request with
        {
            Categorie = categorie.CategorieTehnica,
            UM = categorie.UnitateFixa ?? request.UM,
            ServiciuAsociatId = categorie.ServiciuAsociatId ?? request.ServiciuAsociatId,
            KerfMm = categorie.Formular == FormularProdus.Placa ? request.KerfMm ?? 4m : request.KerfMm
        };
    }

    public async Task<IReadOnlyList<CategorieCatalogDto>> ObtineCategoriiAsync(CancellationToken ct = default)
    {
        await AsiguraCategoriiAsync(ct);

        var categorii = await _categorieRepository.ObtineToateAsync(ct);
        var produse = await _produsRepository.ObtineToateAsync(ct);

        return categorii
            .Select(c => new CategorieCatalogDto(
                c.Id, c.Nume, c.Formular, c.Ordine, c.ServiciuAsociatId,
                produse.Count(p => p.CategorieCatalogId == c.Id)))
            .ToList();
    }

    public async Task<Guid> CreeazaCategorieAsync(string nume, FormularProdus formular, Guid? serviciuAsociatId, CancellationToken ct = default)
    {
        var existente = await _categorieRepository.ObtineToateAsync(ct);
        if (existente.Any(c => string.Equals(c.Nume, nume?.Trim(), StringComparison.CurrentCultureIgnoreCase)))
            throw new InvalidOperationException("Există deja o categorie cu acest nume.");

        var ordine = existente.Count == 0 ? 0 : existente.Max(c => c.Ordine) + 1;
        var categorie = CategorieCatalog.Creeaza(nume ?? string.Empty, formular, ordine, serviciuAsociatId);

        await _categorieRepository.AdaugaAsync(categorie, ct);
        await _unitOfWork.SalveazaAsync(ct);
        return categorie.Id;
    }

    public async Task ActualizeazaCategorieAsync(Guid id, string nume, Guid? serviciuAsociatId, CancellationToken ct = default)
    {
        var categorie = await _categorieRepository.ObtineDupaIdAsync(id, ct)
            ?? throw new InvalidOperationException("Categoria nu a fost găsită.");

        var existente = await _categorieRepository.ObtineToateAsync(ct);
        if (existente.Any(c => c.Id != id && string.Equals(c.Nume, nume?.Trim(), StringComparison.CurrentCultureIgnoreCase)))
            throw new InvalidOperationException("Există deja o categorie cu acest nume.");

        categorie.Actualizeaza(nume ?? string.Empty, serviciuAsociatId);

        // Serviciul de debitare se aplică și produselor deja existente din categorie.
        if (categorie.Formular == FormularProdus.Placa)
        {
            foreach (var produs in (await _produsRepository.ObtineToateAsync(ct)).Where(p => p.CategorieCatalogId == id))
                produs.SeteazaServiciuAsociat(serviciuAsociatId);
        }

        await _unitOfWork.SalveazaAsync(ct);
    }

    public async Task StergeCategorieAsync(Guid id, CancellationToken ct = default)
    {
        var categorie = await _categorieRepository.ObtineDupaIdAsync(id, ct);
        if (categorie is null) return;

        var produse = await _produsRepository.ObtineToateAsync(ct);
        if (produse.Any(p => p.CategorieCatalogId == id))
            throw new InvalidOperationException("Categoria are produse. Mută-le în altă categorie înainte de ștergere.");

        await _categorieRepository.StergeAsync(categorie, ct);
        await _unitOfWork.SalveazaAsync(ct);
    }

    /// <summary>
    /// La prima folosire creează categoriile de bază și mută în ele produsele existente;
    /// după aceea pune în categorii doar produsele rămase fără (de ex. adăugate din alt loc).
    /// </summary>
    private async Task AsiguraCategoriiAsync(CancellationToken ct)
    {
        var categorii = (await _categorieRepository.ObtineToateAsync(ct)).ToList();
        var produse = await _produsRepository.ObtineToateAsync(ct);
        var modificat = false;

        if (categorii.Count == 0)
        {
            var debitare = produse
                .Where(p => p.Categorie == CategorieProdus.Servicii && p.Nume.Contains("debitare", StringComparison.OrdinalIgnoreCase))
                .OrderByDescending(p => p.Nume.Contains("PAL", StringComparison.OrdinalIgnoreCase))
                .FirstOrDefault()?.Id;

            var implicite = new (string Nume, FormularProdus Formular, Guid? Serviciu)[]
            {
                ("PAL", FormularProdus.Placa, debitare),
                ("MDF", FormularProdus.Placa, debitare),
                ("Front MDF", FormularProdus.FrontMdf, null),
                ("Cant", FormularProdus.Cant, null),
                ("Feronerie", FormularProdus.Feronerie, null),
                ("Consumabile", FormularProdus.Simplu, null),
                ("Servicii", FormularProdus.Serviciu, null)
            };

            for (var i = 0; i < implicite.Length; i++)
            {
                var c = CategorieCatalog.Creeaza(implicite[i].Nume, implicite[i].Formular, i, implicite[i].Serviciu);
                await _categorieRepository.AdaugaAsync(c, ct);
                categorii.Add(c);
            }
            modificat = true;
        }

        CategorieCatalog? Dupa(FormularProdus formular, string? nume = null) =>
            categorii.FirstOrDefault(c => c.Formular == formular && (nume is null || c.Nume == nume))
            ?? categorii.FirstOrDefault(c => c.Formular == formular);

        foreach (var produs in produse.Where(p => p.CategorieCatalogId is null))
        {
            var esteMdf = produs.Nume.Contains("MDF", StringComparison.OrdinalIgnoreCase)
                       || produs.Nume.Contains("HDF", StringComparison.OrdinalIgnoreCase);

            var tinta = produs.Categorie switch
            {
                CategorieProdus.Materiale when produs.UM == UnitateMasura.MetruPatrat => Dupa(FormularProdus.FrontMdf),
                CategorieProdus.Materiale => Dupa(FormularProdus.Placa, esteMdf ? "MDF" : "PAL"),
                CategorieProdus.Feronerie => Dupa(FormularProdus.Feronerie),
                CategorieProdus.Servicii => Dupa(FormularProdus.Serviciu),
                _ when produs.UM == UnitateMasura.MetruLiniar
                       || produs.Nume.Contains("cant", StringComparison.OrdinalIgnoreCase) => Dupa(FormularProdus.Cant),
                _ => Dupa(FormularProdus.Simplu)
            };

            if (tinta is null) continue;
            produs.SeteazaCategorieCatalog(tinta.Id);
            modificat = true;
        }

        if (modificat)
            await _unitOfWork.SalveazaAsync(ct);
    }
}
