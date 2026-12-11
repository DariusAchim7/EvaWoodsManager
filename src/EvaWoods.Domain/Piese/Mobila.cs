namespace EvaWoods.Domain.Piese;

/// <summary>
/// O mobilă dintr-un proiect (bucătărie, dressing, baie). Ține alegerile care se fac o singură dată
/// pentru toate corpurile ei: materiale, cant, tip ușă, înălțime soclu.
/// </summary>
public class Mobila
{
    public Guid Id { get; private set; }
    public Guid ProiectId { get; private set; }
    public string Nume { get; private set; } = string.Empty;
    public int Ordine { get; private set; }

    public Guid? MaterialCorpId { get; private set; }
    public Guid? CantCorpId { get; private set; }
    public Guid? MaterialSpateId { get; private set; }
    public Guid? MaterialFataId { get; private set; }
    public Guid? CantFataId { get; private set; }

    // Modelele alese pentru componente (produse cu TipComponenta potrivit)
    public Guid? BalamaProdusId { get; private set; }
    public Guid? ManerProdusId { get; private set; }
    public Guid? PiciorProdusId { get; private set; }
    public Guid? BlatProdusId { get; private set; }
    public Guid? SocluPlasticProdusId { get; private set; }

    /// <summary>Un produs din familia de glisiere aleasă; lungimea potrivită se ia din aceeași familie.</summary>
    public Guid? GlisieraProdusId { get; private set; }

    /// <summary>Suportul de suspendare folosit la corpurile suspendate.</summary>
    public Guid? SuportSuspendareProdusId { get; private set; }

    /// <summary>Materialul fundului de sertar (de obicei HDF 3 mm).</summary>
    public Guid? MaterialFundSertarId { get; private set; }

    public TipUsa TipUsaImplicit { get; private set; }
    public int InaltimeSocluMm { get; private set; }

    // Camera, văzută de sus: pereții 1 și 3 au lungimea, pereții 2 și 4 au lățimea.
    public decimal? LungimeCameraMm { get; private set; }
    public decimal? LatimeCameraMm { get; private set; }
    public decimal? InaltimeCameraMm { get; private set; }


    public DateTime DataCreare { get; private set; }

    private Mobila() { }

    public static Mobila Creeaza(Guid proiectId, string nume, int ordine = 0)
    {
        if (proiectId == Guid.Empty)
            throw new ArgumentException("Proiectul este obligatoriu.", nameof(proiectId));
        if (string.IsNullOrWhiteSpace(nume))
            throw new ArgumentException("Numele mobilei este obligatoriu.", nameof(nume));

        return new Mobila
        {
            Id = Guid.NewGuid(),
            ProiectId = proiectId,
            Nume = nume.Trim(),
            Ordine = ordine,
            TipUsaImplicit = TipUsa.Aplicata,
            InaltimeSocluMm = 100,
            DataCreare = DateTime.UtcNow
        };
    }

    public void Actualizeaza(
        string nume,
        Guid? materialCorpId,
        Guid? cantCorpId,
        Guid? materialSpateId,
        Guid? materialFataId,
        Guid? cantFataId,
        TipUsa tipUsaImplicit,
        int inaltimeSocluMm,
        Guid? balamaProdusId,
        Guid? manerProdusId,
        Guid? piciorProdusId,
        Guid? blatProdusId,
        Guid? socluPlasticProdusId,
        Guid? glisieraProdusId = null,
        Guid? materialFundSertarId = null,
        Guid? suportSuspendareProdusId = null)
    {
        if (string.IsNullOrWhiteSpace(nume))
            throw new ArgumentException("Numele mobilei este obligatoriu.", nameof(nume));
        if (inaltimeSocluMm < 0)
            throw new ArgumentException("Înălțimea soclului nu poate fi negativă.", nameof(inaltimeSocluMm));

        Nume = nume.Trim();
        MaterialCorpId = materialCorpId;
        CantCorpId = cantCorpId;
        MaterialSpateId = materialSpateId;
        MaterialFataId = materialFataId;
        CantFataId = cantFataId;
        TipUsaImplicit = tipUsaImplicit;
        InaltimeSocluMm = inaltimeSocluMm;
        BalamaProdusId = balamaProdusId;
        ManerProdusId = manerProdusId;
        PiciorProdusId = piciorProdusId;
        BlatProdusId = blatProdusId;
        SocluPlasticProdusId = socluPlasticProdusId;
        GlisieraProdusId = glisieraProdusId;
        SuportSuspendareProdusId = suportSuspendareProdusId;
        MaterialFundSertarId = materialFundSertarId;
    }

    public void SeteazaCamera(decimal? lungimeMm, decimal? latimeMm, decimal? inaltimeMm)
    {
        if (lungimeMm is <= 0 || latimeMm is <= 0 || inaltimeMm is <= 0)
            throw new ArgumentException("Dimensiunile camerei trebuie să fie mai mari decât zero.");

        LungimeCameraMm = lungimeMm;
        LatimeCameraMm = latimeMm;
        InaltimeCameraMm = inaltimeMm;
    }
}
