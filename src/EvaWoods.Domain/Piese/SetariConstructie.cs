namespace EvaWoods.Domain.Piese;

/// <summary>
/// Constantele de construcție ale mobilei, editabile din aplicație. Există un singur rând în tabel.
/// Structura fiecărui tip de corp stă în cod; aici stau doar valorile.
/// </summary>
public class SetariConstructie
{
    public Guid Id { get; private set; }

    public decimal GrosimePalMm { get; private set; }
    public decimal InaltimeBlatMm { get; private set; }
    public decimal LatimeLegaturaMm { get; private set; }
    public decimal JocUsaMm { get; private set; }
    public decimal RetragerePolitaMm { get; private set; }
    public decimal JocPolitaMobilaMm { get; private set; }
    public decimal ReducereSpateMm { get; private set; }

    // Balamale: numărul pe ușă după înălțimea ușii (praguri în mm) și o balama în plus la uși late
    public decimal PragBalama2Mm { get; private set; }
    public decimal PragBalama3Mm { get; private set; }
    public decimal PragBalama4Mm { get; private set; }
    public decimal PragBalama5Mm { get; private set; }
    public decimal LatimeUsaBalamaExtraMm { get; private set; }

    // Bare și numere pe corp
    public decimal BaraBlatMm { get; private set; }
    public decimal BaraSocluMm { get; private set; }
    public int PicioarePerCorp { get; private set; }

    // Sertare pe glisiere cu bile
    /// <summary>Glisiera = cea mai mare lungime standard ≤ adâncimea corpului − acest joc (maxim 10).</summary>
    public decimal JocAdancimeGlisieraMm { get; private set; }

    /// <summary>Lățimea exterioară a cutiei = lățimea interioară a corpului − această deducere.</summary>
    public decimal DeducereGlisieraBileMm { get; private set; }

    /// <summary>Lungimea lateralei de cutie = lungimea glisierei + acest adaos.</summary>
    public decimal AdaosLateralCutieMm { get; private set; }

    /// <summary>Înălțimea cutiei = înălțimea frontului − această reducere.</summary>
    public decimal ReducereInaltimeCutieMm { get; private set; }

    /// <summary>Înălțimea implicită a frontului unui sertar mic.</summary>
    public decimal InaltimeFrontMicMm { get; private set; }

    // Corpuri suspendate
    public int SuportiSuspendarePerCorp { get; private set; }

    /// <summary>Cu cât sunt mai scurte lateralele (și restul pieselor) la corpul de hotă.</summary>
    public decimal ReducereHotaMm { get; private set; }

    // Coloană de cuptor
    /// <summary>Spațiul liber dintre polița de sub cuptor și cea de deasupra.</summary>
    public decimal GolCuptorMm { get; private set; }

    /// <summary>Lățimea obligatorie a coloanei de cuptor.</summary>
    public decimal LatimeCorpCuptorMm { get; private set; }

    private SetariConstructie() { }

    public static SetariConstructie CuValoriImplicite() => new()
    {
        Id = Guid.NewGuid(),
        GrosimePalMm = 18m,
        InaltimeBlatMm = 38m,
        LatimeLegaturaMm = 100m,
        JocUsaMm = 3m,
        RetragerePolitaMm = 10m,
        JocPolitaMobilaMm = 1m,
        ReducereSpateMm = 2m,
        PragBalama2Mm = 900m,
        PragBalama3Mm = 1600m,
        PragBalama4Mm = 2000m,
        PragBalama5Mm = 2400m,
        LatimeUsaBalamaExtraMm = 600m,
        BaraBlatMm = 4100m,
        BaraSocluMm = 4000m,
        PicioarePerCorp = 4,
        JocAdancimeGlisieraMm = 5m,
        DeducereGlisieraBileMm = 26m,
        AdaosLateralCutieMm = 3m,
        ReducereInaltimeCutieMm = 40m,
        InaltimeFrontMicMm = 160m,
        SuportiSuspendarePerCorp = 2,
        ReducereHotaMm = 45m,
        GolCuptorMm = 590m,
        LatimeCorpCuptorMm = 600m
    };

    public void Actualizeaza(
        decimal grosimePalMm,
        decimal inaltimeBlatMm,
        decimal latimeLegaturaMm,
        decimal jocUsaMm,
        decimal retragerePolitaMm,
        decimal jocPolitaMobilaMm,
        decimal reducereSpateMm,
        decimal pragBalama2Mm,
        decimal pragBalama3Mm,
        decimal pragBalama4Mm,
        decimal pragBalama5Mm,
        decimal latimeUsaBalamaExtraMm,
        decimal baraBlatMm,
        decimal baraSocluMm,
        int picioarePerCorp)
    {
        if (grosimePalMm <= 0)
            throw new ArgumentException("Grosimea PAL trebuie să fie mai mare decât zero.", nameof(grosimePalMm));
        if (inaltimeBlatMm < 0 || latimeLegaturaMm <= 0 || jocUsaMm < 0 ||
            retragerePolitaMm < 0 || jocPolitaMobilaMm < 0 || reducereSpateMm < 0)
            throw new ArgumentException("Valorile setărilor nu pot fi negative.");
        if (!(pragBalama2Mm > 0 && pragBalama2Mm < pragBalama3Mm && pragBalama3Mm < pragBalama4Mm && pragBalama4Mm < pragBalama5Mm))
            throw new ArgumentException("Pragurile de balamale trebuie să fie pozitive și crescătoare.");
        if (latimeUsaBalamaExtraMm < 0 || baraBlatMm <= 0 || baraSocluMm <= 0 || picioarePerCorp < 0)
            throw new ArgumentException("Lungimile barelor trebuie să fie mai mari decât zero, iar valorile nu pot fi negative.");

        GrosimePalMm = grosimePalMm;
        InaltimeBlatMm = inaltimeBlatMm;
        LatimeLegaturaMm = latimeLegaturaMm;
        JocUsaMm = jocUsaMm;
        RetragerePolitaMm = retragerePolitaMm;
        JocPolitaMobilaMm = jocPolitaMobilaMm;
        ReducereSpateMm = reducereSpateMm;
        PragBalama2Mm = pragBalama2Mm;
        PragBalama3Mm = pragBalama3Mm;
        PragBalama4Mm = pragBalama4Mm;
        PragBalama5Mm = pragBalama5Mm;
        LatimeUsaBalamaExtraMm = latimeUsaBalamaExtraMm;
        BaraBlatMm = baraBlatMm;
        BaraSocluMm = baraSocluMm;
        PicioarePerCorp = picioarePerCorp;
    }

    public void ActualizeazaSertare(
        decimal jocAdancimeGlisieraMm,
        decimal deducereGlisieraBileMm,
        decimal adaosLateralCutieMm,
        decimal reducereInaltimeCutieMm,
        decimal inaltimeFrontMicMm)
    {
        if (jocAdancimeGlisieraMm < 0 || jocAdancimeGlisieraMm > 10)
            throw new ArgumentException("Jocul de adâncime pentru glisiere trebuie să fie între 0 și 10 mm.", nameof(jocAdancimeGlisieraMm));
        if (deducereGlisieraBileMm < 0 || adaosLateralCutieMm < 0 || reducereInaltimeCutieMm < 0)
            throw new ArgumentException("Valorile pentru sertare nu pot fi negative.");
        if (inaltimeFrontMicMm <= 0)
            throw new ArgumentException("Înălțimea frontului mic trebuie să fie mai mare decât zero.", nameof(inaltimeFrontMicMm));

        JocAdancimeGlisieraMm = jocAdancimeGlisieraMm;
        DeducereGlisieraBileMm = deducereGlisieraBileMm;
        AdaosLateralCutieMm = adaosLateralCutieMm;
        ReducereInaltimeCutieMm = reducereInaltimeCutieMm;
        InaltimeFrontMicMm = inaltimeFrontMicMm;
    }

    public void ActualizeazaSuspendate(int suportiSuspendarePerCorp, decimal reducereHotaMm)
    {
        if (suportiSuspendarePerCorp < 0)
            throw new ArgumentException("Numărul de suporturi nu poate fi negativ.", nameof(suportiSuspendarePerCorp));
        if (reducereHotaMm < 0)
            throw new ArgumentException("Reducerea la hotă nu poate fi negativă.", nameof(reducereHotaMm));

        SuportiSuspendarePerCorp = suportiSuspendarePerCorp;
        ReducereHotaMm = reducereHotaMm;
    }

    public void ActualizeazaCuptor(decimal golCuptorMm, decimal latimeCorpCuptorMm)
    {
        if (golCuptorMm <= 0 || latimeCorpCuptorMm <= 0)
            throw new ArgumentException("Golul și lățimea corpului de cuptor trebuie să fie mai mari decât zero.");

        GolCuptorMm = golCuptorMm;
        LatimeCorpCuptorMm = latimeCorpCuptorMm;
    }
}
