namespace EvaWoods.Domain.Produse;

/// <summary>
/// Formularul unei categorii: ce câmpuri are un produs din ea și cum se calculează.
/// Categoriile le definește utilizatorul (PAL, MDF, Soclu și plinte...), formularele sunt fixe.
/// </summary>
public enum FormularProdus
{
    /// <summary>Placă debitată în atelier (PAL, MDF): foaie, dimensiuni, fibră, serviciu de debitare.</summary>
    Placa,

    /// <summary>Front din MDF comandat la furnizor: m², vopsit/infoliat, culoare, finisaj, model.</summary>
    FrontMdf,

    /// <summary>Cant la metru liniar.</summary>
    Cant,

    /// <summary>Feronerie: tip componentă în mobilă, variante pe lungime.</summary>
    Feronerie,

    /// <summary>Servicii și manoperă.</summary>
    Serviciu,

    /// <summary>Orice altceva: nume, unitate de măsură, prețuri.</summary>
    Simplu
}

/// <summary>O categorie a catalogului de produse, definită de utilizator.</summary>
public class CategorieCatalog
{
    public Guid Id { get; private set; }
    public string Nume { get; private set; } = string.Empty;
    public FormularProdus Formular { get; private set; }
    public int Ordine { get; private set; }

    /// <summary>Serviciul pus automat pe produsele din categorie (ex. „Debitare PAL” la PAL și MDF).</summary>
    public Guid? ServiciuAsociatId { get; private set; }

    private CategorieCatalog() { }

    public static CategorieCatalog Creeaza(string nume, FormularProdus formular, int ordine, Guid? serviciuAsociatId = null)
    {
        if (string.IsNullOrWhiteSpace(nume))
            throw new ArgumentException("Numele categoriei este obligatoriu.", nameof(nume));

        return new CategorieCatalog
        {
            Id = Guid.NewGuid(),
            Nume = nume.Trim(),
            Formular = formular,
            Ordine = ordine,
            ServiciuAsociatId = serviciuAsociatId
        };
    }

    public void Actualizeaza(string nume, Guid? serviciuAsociatId)
    {
        if (string.IsNullOrWhiteSpace(nume))
            throw new ArgumentException("Numele categoriei este obligatoriu.", nameof(nume));

        Nume = nume.Trim();
        ServiciuAsociatId = serviciuAsociatId;
    }

    /// <summary>Categoria tehnică folosită de calcule (debitare, ofertă, cant, feronerie).</summary>
    public CategorieProdus CategorieTehnica => Formular switch
    {
        FormularProdus.Placa or FormularProdus.FrontMdf => CategorieProdus.Materiale,
        FormularProdus.Feronerie => CategorieProdus.Feronerie,
        FormularProdus.Serviciu => CategorieProdus.Servicii,
        _ => CategorieProdus.Consumabile
    };

    /// <summary>Unitatea de măsură impusă de formular; null = o alege utilizatorul.</summary>
    public UnitateMasura? UnitateFixa => Formular switch
    {
        FormularProdus.Placa => UnitateMasura.Foaie,
        FormularProdus.FrontMdf => UnitateMasura.MetruPatrat,
        FormularProdus.Cant => UnitateMasura.MetruLiniar,
        _ => null
    };
}

public interface ICategorieCatalogRepository
{
    Task<IReadOnlyList<CategorieCatalog>> ObtineToateAsync(CancellationToken ct = default);
    Task<CategorieCatalog?> ObtineDupaIdAsync(Guid id, CancellationToken ct = default);
    Task AdaugaAsync(CategorieCatalog categorie, CancellationToken ct = default);
    Task StergeAsync(CategorieCatalog categorie, CancellationToken ct = default);
}
