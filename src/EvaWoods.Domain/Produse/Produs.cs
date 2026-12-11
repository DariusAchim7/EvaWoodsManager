namespace EvaWoods.Domain.Produse;

public class Produs
{
    public Guid Id { get; private set; }
    public string Cod { get; private set; } = string.Empty;
    public string Nume { get; private set; } = string.Empty;
    public CategorieProdus Categorie { get; private set; }
    public string? Subcategorie { get; private set; }
    public UnitateMasura UM { get; private set; }
    public decimal PretAchizitie { get; private set; }
    public decimal? PretCalcul { get; private set; }
    public decimal ProcentTva { get; private set; }
    public Guid? FurnizorId { get; private set; }
    public bool EsteActiv { get; private set; }
    public DateTime DataUltimeiActualizariPret { get; private set; }
    public string? Observatii { get; private set; }
    public DateTime DataCreare { get; private set; }
    public Guid? ServiciuAsociatId { get; private set; }

    // Doar pentru Categorie == Materiale, pentru algoritmul de debitare:
    public decimal? LungimeFoaieMm { get; private set; }
    public decimal? LatimeFoaieMm { get; private set; }
    public decimal? GrosimeMm { get; private set; }
    public bool AreFibra { get; private set; }
    public decimal? KerfMm { get; private set; }

    /// <summary>Rolul produsului în construcția mobilei (balama, mâner, blat etc.), dacă are unul.</summary>
    public TipComponenta? TipComponenta { get; private set; }

    /// <summary>Specificație în mm: lungimea barei (blat, soclu) sau a glisierei.</summary>
    public decimal? SpecificatieMm { get; private set; }

    /// <summary>Numele familiei de variante (ex.: „Glisieră cu bile”); variantele au aceeași familie și lungimi diferite în SpecificatieMm.</summary>
    public string? Familie { get; private set; }

    // Fețe din MDF (materiale în m², comandate la furnizor, nu debitate în atelier).
    // Prețul diferă după finisaj, tehnică și model, deci fiecare combinație e un produs separat.
    public TehnicaMdf? TehnicaMdf { get; private set; }

    /// <summary>Gama de finisaj, ex. „Ultra mat perlat”, „High gloss 3D”, „Mat”.</summary>
    public string? FinisajMdf { get; private set; }

    /// <summary>Culoarea, ex. „Bej nisip”, „Verde forest”.</summary>
    public string? Culoare { get; private set; }

    /// <summary>Modelul frezării, ex. „R3”, „A356/R3”.</summary>
    public string? ModelMdf { get; private set; }

    /// <summary>Material comandat la m² (de ex. fețe MDF): fără debitare și fără cant.</summary>
    public bool EsteLaMetruPatrat => Categorie == CategorieProdus.Materiale && UM == UnitateMasura.MetruPatrat;

    public decimal PretEfectivCalcul => PretCalcul ?? PretAchizitie;

    private Produs() { }

    public static Produs Creeaza(
        string cod,
        string nume,
        CategorieProdus categorie,
        UnitateMasura um,
        decimal pretAchizitie,
        decimal? pretCalcul = null,
        decimal procentTva = 19m,
        string? subcategorie = null,
        Guid? furnizorId = null,
        string? observatii = null,
        decimal? lungimeFoaieMm = null,
        decimal? latimeFoaieMm = null,
        decimal? grosimeMm = null,
        bool areFibra = false,
        decimal? kerfMm = null,
        Guid? serviciuAsociatId = null,
        TipComponenta? tipComponenta = null,
        decimal? specificatieMm = null,
        string? familie = null)
    {
    {
        if (string.IsNullOrWhiteSpace(nume))
            throw new ArgumentException("Numele produsului este obligatoriu.", nameof(nume));
        if (pretAchizitie < 0)
            throw new ArgumentException("Prețul de achiziție nu poate fi negativ.", nameof(pretAchizitie));
        if (pretCalcul is < 0)
            throw new ArgumentException("Prețul de calcul nu poate fi negativ.", nameof(pretCalcul));

        // Materialele la m² (fețe MDF) nu se debitează, deci nu au nevoie de dimensiunea plăcii.
        if (categorie == CategorieProdus.Materiale && um != UnitateMasura.MetruPatrat)
        {
            if (lungimeFoaieMm is null or <= 0)
                throw new ArgumentException("Lungimea foii este obligatorie pentru materiale.", nameof(lungimeFoaieMm));
            if (latimeFoaieMm is null or <= 0)
                throw new ArgumentException("Lățimea foii este obligatorie pentru materiale.", nameof(latimeFoaieMm));
        }

        return new Produs
        {
            Id = Guid.NewGuid(),
            Cod = cod,
            Nume = nume.Trim(),
            Categorie = categorie,
            Subcategorie = string.IsNullOrWhiteSpace(subcategorie) ? null : subcategorie.Trim(),
            UM = um,
            PretAchizitie = pretAchizitie,
            PretCalcul = pretCalcul,
            ProcentTva = procentTva,
            FurnizorId = furnizorId,
            EsteActiv = true,
            DataUltimeiActualizariPret = DateTime.UtcNow,
            Observatii = string.IsNullOrWhiteSpace(observatii) ? null : observatii.Trim(),
            LungimeFoaieMm = categorie == CategorieProdus.Materiale ? lungimeFoaieMm : null,
            LatimeFoaieMm = categorie == CategorieProdus.Materiale ? latimeFoaieMm : null,
            GrosimeMm = categorie == CategorieProdus.Materiale ? grosimeMm : null,
            AreFibra = categorie == CategorieProdus.Materiale && areFibra,
            KerfMm = categorie == CategorieProdus.Materiale ? (kerfMm ?? 4m) : null,
            ServiciuAsociatId = serviciuAsociatId,
            TipComponenta = tipComponenta,
            SpecificatieMm = specificatieMm,
            Familie = string.IsNullOrWhiteSpace(familie) ? null : familie.Trim(),
            DataCreare = DateTime.UtcNow
            
        };
    }}

    public void Actualizeaza(
        string nume,
        CategorieProdus categorie,
        string? subcategorie,
        UnitateMasura um,
        decimal pretAchizitie,
        decimal? pretCalcul,
        decimal procentTva,
        Guid? furnizorId,
        string? observatii,
        decimal? lungimeFoaieMm,
        decimal? latimeFoaieMm,
        decimal? grosimeMm,
        bool areFibra,
        decimal? kerfMm,
        Guid? serviciuAsociatId,
        TipComponenta? tipComponenta = null,
        decimal? specificatieMm = null,
        string? familie = null)
    {
    {
        if (string.IsNullOrWhiteSpace(nume))
            throw new ArgumentException("Numele produsului este obligatoriu.", nameof(nume));
        if (pretAchizitie < 0)
            throw new ArgumentException("Prețul de achiziție nu poate fi negativ.", nameof(pretAchizitie));

        var pretSchimbat = PretAchizitie != pretAchizitie || PretCalcul != pretCalcul;

        Nume = nume.Trim();
        Categorie = categorie;
        Subcategorie = string.IsNullOrWhiteSpace(subcategorie) ? null : subcategorie.Trim();
        UM = um;
        PretAchizitie = pretAchizitie;
        PretCalcul = pretCalcul;
        ProcentTva = procentTva;
        FurnizorId = furnizorId;
        Observatii = string.IsNullOrWhiteSpace(observatii) ? null : observatii.Trim();
        LungimeFoaieMm = categorie == CategorieProdus.Materiale ? lungimeFoaieMm : null;
        LatimeFoaieMm = categorie == CategorieProdus.Materiale ? latimeFoaieMm : null;
        GrosimeMm = categorie == CategorieProdus.Materiale ? grosimeMm : null;
        AreFibra = categorie == CategorieProdus.Materiale && areFibra;
        KerfMm = categorie == CategorieProdus.Materiale ? (kerfMm ?? 4m) : null;
        ServiciuAsociatId = serviciuAsociatId;
        TipComponenta = tipComponenta;
        SpecificatieMm = specificatieMm;
        Familie = string.IsNullOrWhiteSpace(familie) ? null : familie.Trim();


        if (pretSchimbat)
        {
            DataUltimeiActualizariPret = DateTime.UtcNow;
        }
    }
    }

    public void SeteazaDetaliiMdf(TehnicaMdf? tehnica, string? culoare, string? finisaj, string? model)
    {
        var mdf = EsteLaMetruPatrat;
        TehnicaMdf = mdf ? tehnica : null;
        Culoare = mdf ? Curat(culoare) : null;
        FinisajMdf = mdf ? Curat(finisaj) : null;
        ModelMdf = mdf ? Curat(model) : null;
    }

    /// <summary>Categoria din catalog (definită de utilizator) în care apare produsul.</summary>
    public Guid? CategorieCatalogId { get; private set; }

    public void SeteazaCategorieCatalog(Guid? categorieCatalogId) => CategorieCatalogId = categorieCatalogId;

    public void SeteazaServiciuAsociat(Guid? serviciuAsociatId) => ServiciuAsociatId = serviciuAsociatId;

    private static string? Curat(string? text) => string.IsNullOrWhiteSpace(text) ? null : text.Trim();

    public void ComutaActiv()
    {
        EsteActiv = !EsteActiv;
    }
}