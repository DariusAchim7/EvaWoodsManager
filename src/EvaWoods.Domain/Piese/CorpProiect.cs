namespace EvaWoods.Domain.Piese;

/// <summary>
/// Un corp de mobilă. Corpurile create vechi (doar cu nume) au Tip = null și servesc doar ca grupare de piese;
/// cele configurate au tip, dimensiuni și opțiuni, iar piesele lor se generează automat.
/// </summary>
public class CorpProiect
{
    public Guid Id { get; private set; }
    public Guid ProiectId { get; private set; }
    public string Nume { get; private set; } = string.Empty;
    public DateTime DataCreare { get; private set; }

    public Guid? MobilaId { get; private set; }
    public int Ordine { get; private set; }
    public TipCorp? Tip { get; private set; }

    /// <summary>Lățimea corpului (dimensiunea pe orizontală, în față).</summary>
    public decimal? LatimeMm { get; private set; }

    /// <summary>Corpul inferior: înălțimea finală, cu soclu și blat. Corpul suspendat: înălțimea corpului.</summary>
    public decimal? InaltimeMm { get; private set; }

    public decimal? AdancimeMm { get; private set; }

    public int NrUsi { get; private set; }
    public int NrPolitiFixe { get; private set; }
    public int NrPolitiMobile { get; private set; }

    /// <summary>Dacă lipsește, se folosește tipul implicit al mobilei.</summary>
    public TipUsa? TipUsa { get; private set; }

    // Corp cu sertare: numărul de sertare și câte dintre ele sunt mici (sus).
    // Sertarele mari își împart egal înălțimea rămasă.
    public int NrSertare { get; private set; }
    public int NrSertareMici { get; private set; }

    /// <summary>Înălțimea frontului unui sertar mic; dacă lipsește, se ia din setări.</summary>
    public decimal? InaltimeFrontMicMm { get; private set; }

    // Corp suspendat
    /// <summary>Corp de hotă: lateralele și restul pieselor sunt mai scurte cu reducerea din setări; aliniat sus cu celelalte.</summary>
    public bool EsteHota { get; private set; }

    /// <summary>Distanța de la pardoseală la baza corpului (fără reducerea de hotă). Opțională până la camera 3D.</summary>
    public decimal? InaltimeMontareMm { get; private set; }

    /// <summary>Coloană: înălțimea ușii de jos; ușa de sus ia restul. Null = o singură ușă pe toată înălțimea.</summary>
    public decimal? InaltimeUsaJosMm { get; private set; }

    /// <summary>Coloană de cuptor: gol pentru cuptor deasupra zonei de jos (ușă sau sertare, după NrSertare).</summary>
    public bool EsteCuptor { get; private set; }

    /// <summary>Peretele camerei pe care stă corpul: 1 sus, 2 dreapta, 3 jos, 4 stânga (văzut de sus). Null = nealocat.</summary>
    public int? Perete { get; private set; }

    /// <summary>Materialul fețelor doar pentru acest corp; null = cel al mobilei.</summary>
    public Guid? MaterialFataId { get; private set; }


    private CorpProiect() { }

    public static CorpProiect Creeaza(Guid proiectId, string nume)
    {
        if (proiectId == Guid.Empty)
            throw new ArgumentException("Proiectul este obligatoriu.", nameof(proiectId));
        if (string.IsNullOrWhiteSpace(nume))
            throw new ArgumentException("Numele corpului este obligatoriu.", nameof(nume));

        return new CorpProiect
        {
            Id = Guid.NewGuid(),
            ProiectId = proiectId,
            Nume = nume.Trim(),
            DataCreare = DateTime.UtcNow
        };
    }

    public static CorpProiect CreeazaConfigurat(
        Guid proiectId,
        Guid mobilaId,
        string nume,
        TipCorp tip,
        decimal latimeMm,
        decimal inaltimeMm,
        decimal adancimeMm,
        int nrUsi,
        int nrPolitiFixe,
        int nrPolitiMobile,
        TipUsa? tipUsa,
        int ordine,
        int nrSertare = 0,
        int nrSertareMici = 0,
        decimal? inaltimeFrontMicMm = null,
        bool esteHota = false,
        decimal? inaltimeMontareMm = null,
        decimal? inaltimeUsaJosMm = null,
        bool esteCuptor = false,
        int? perete = null)
    {
        var corp = Creeaza(proiectId, nume);
        corp.MobilaId = mobilaId;
        corp.Configureaza(nume, tip, latimeMm, inaltimeMm, adancimeMm, nrUsi, nrPolitiFixe, nrPolitiMobile, tipUsa,
            nrSertare, nrSertareMici, inaltimeFrontMicMm, esteHota, inaltimeMontareMm, inaltimeUsaJosMm, esteCuptor, perete);
        corp.Ordine = ordine;
        return corp;
    }

    public void Configureaza(
        string nume,
        TipCorp tip,
        decimal latimeMm,
        decimal inaltimeMm,
        decimal adancimeMm,
        int nrUsi,
        int nrPolitiFixe,
        int nrPolitiMobile,
        TipUsa? tipUsa,
        int nrSertare = 0,
        int nrSertareMici = 0,
        decimal? inaltimeFrontMicMm = null,
        bool esteHota = false,
        decimal? inaltimeMontareMm = null,
        decimal? inaltimeUsaJosMm = null,
        bool esteCuptor = false,
        int? perete = null)
    {
        if (perete is < 1 or > 4)
            throw new ArgumentException("Peretele trebuie să fie între 1 și 4.");
        if (inaltimeUsaJosMm is <= 0)
            throw new ArgumentException("Înălțimea ușii de jos trebuie să fie mai mare decât zero.");
        if (string.IsNullOrWhiteSpace(nume))
            throw new ArgumentException("Numele corpului este obligatoriu.", nameof(nume));
        if (latimeMm <= 0 || inaltimeMm <= 0 || adancimeMm <= 0)
            throw new ArgumentException("Dimensiunile corpului trebuie să fie mai mari decât zero.");
        if (nrUsi < 0 || nrPolitiFixe < 0 || nrPolitiMobile < 0)
            throw new ArgumentException("Numerele de uși și polițe nu pot fi negative.");
        if (nrSertare < 0 || nrSertareMici < 0 || nrSertareMici > nrSertare)
            throw new ArgumentException("Numărul de sertare mici nu poate depăși numărul de sertare.");
        if (tip == TipCorp.Sertare && nrSertare == 0)
            throw new ArgumentException("Corpul cu sertare trebuie să aibă cel puțin un sertar.");
        if (inaltimeMontareMm is < 0)
            throw new ArgumentException("Înălțimea de montare nu poate fi negativă.");
        if (inaltimeFrontMicMm is <= 0)
            throw new ArgumentException("Înălțimea frontului mic trebuie să fie mai mare decât zero.");

        Nume = nume.Trim();
        Tip = tip;
        LatimeMm = latimeMm;
        InaltimeMm = inaltimeMm;
        AdancimeMm = adancimeMm;
        NrUsi = nrUsi;
        NrPolitiFixe = nrPolitiFixe;
        NrPolitiMobile = nrPolitiMobile;
        TipUsa = tipUsa;

        var cuSertare = tip == TipCorp.Sertare;
        var cuptor = tip == TipCorp.Coloana && esteCuptor;
        EsteCuptor = cuptor;

        // La coloana de cuptor, NrSertare > 0 înseamnă sertare sub cuptor în loc de ușă.
        NrSertare = cuSertare || cuptor ? nrSertare : 0;
        NrSertareMici = cuSertare ? nrSertareMici : 0;
        InaltimeFrontMicMm = cuSertare && nrSertareMici > 0 ? inaltimeFrontMicMm : null;

        var suspendat = tip == TipCorp.Suspendat;
        EsteHota = suspendat && esteHota;
        InaltimeMontareMm = suspendat ? inaltimeMontareMm : null;
        InaltimeUsaJosMm = tip == TipCorp.Coloana ? inaltimeUsaJosMm : null;
        Perete = perete;
    }

    public void MutaInMobila(Guid mobilaId, int ordine)
    {
        MobilaId = mobilaId;
        Ordine = ordine;
    }

    public void SchimbaOrdine(int ordine) => Ordine = ordine;

    public void SeteazaFata(Guid? materialFataId) => MaterialFataId = materialFataId;
}
