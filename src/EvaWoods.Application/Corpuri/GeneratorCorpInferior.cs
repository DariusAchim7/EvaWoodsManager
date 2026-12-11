using EvaWoods.Domain.Piese;

namespace EvaWoods.Application.Corpuri;

/// <summary>Materialul unei piese generate: produsul, grosimea, fibra și cantul ales.</summary>
public record MaterialGenerare(Guid? ProdusId, decimal? GrosimeMm, bool AreFibra, Guid? CantProdusId)
{
    /// <summary>Material la m² (fețe MDF): piesele lui nu primesc cant.</summary>
    public bool FaraCant { get; init; }
}

public record ParametriCorpInferior(
    decimal LatimeMm,
    decimal InaltimeMm,
    decimal AdancimeMm,
    int NrUsi,
    int NrPolitiFixe,
    int NrPolitiMobile,
    TipUsa TipUsa,
    int InaltimeSocluMm,
    MaterialGenerare? Corp,
    MaterialGenerare? Spate,
    MaterialGenerare? Fata,
    SetariConstructie Setari);

public record PiesaGenerata(
    string Nume,
    RolPiesa Rol,
    decimal LungimeMm,
    decimal LatimeMm,
    int Cantitate,
    int CantLungi,
    int CantScurte,
    MaterialGenerare? Material)
{
    /// <summary>Fibra e pe lungimea piesei, "în picioare" pe mobilă (convenția aplicației).</summary>
    public DirectieFibra Fibra => Material?.AreFibra == true ? DirectieFibra.Verticala : DirectieFibra.Fara;

    /// <summary>Piesele cu fibră nu se rotesc implicit; utilizatorul poate schimba pe piesă.</summary>
    public bool PermiteRotire => Material?.AreFibra != true;
}

public record RezultatGenerare(
    IReadOnlyList<PiesaGenerata> Piese,
    IReadOnlyList<string> Erori,
    IReadOnlyList<string> Avertismente)
{
    /// <summary>Lungimea glisierei aleasă (doar la corpurile cu sertare).</summary>
    public decimal? LungimeGlisieraMm { get; init; }

    /// <summary>Numărul de fronturi de sertar (câte un mâner și o pereche de glisiere pe fiecare).</summary>
    public int NrFronturi { get; init; }
}

/// <summary>
/// Formulele corpului inferior (baza sub laterale). Funcție pură: aceleași date dau mereu aceleași piese.
/// Exemplu de referință: L 700, A 500, H 898, soclu 100, blat 38, g 18 → corp 760:
/// bază 700×500, laterale 742×500, legături 664×100, poliță 664×490 (mobilă 663×490),
/// spate 698×758, ușă 757×347 la 2 uși.
/// </summary>
public static class GeneratorCorpInferior
{
    public static RezultatGenerare Genereaza(ParametriCorpInferior p)
    {
        var erori = new List<string>();
        var avertismente = new List<string>();
        var piese = new List<PiesaGenerata>();

        var s = p.Setari;
        var g = s.GrosimePalMm;
        var inaltimeCorp = p.InaltimeMm - p.InaltimeSocluMm - s.InaltimeBlatMm;
        var latimeInterioara = p.LatimeMm - 2 * g;

        if (p.Corp?.ProdusId is null)
            erori.Add("Alege materialul corpului în setările mobilei.");
        if (inaltimeCorp <= 2 * g)
            erori.Add($"Înălțimea corpului ({inaltimeCorp:0.#} mm, după soclu și blat) este prea mică.");
        if (latimeInterioara <= 0)
            erori.Add("Lățimea corpului este prea mică pentru grosimea PAL.");
        if (p.AdancimeMm <= s.RetragerePolitaMm)
            erori.Add("Adâncimea corpului este prea mică.");
        if (p.NrUsi > 0 && p.TipUsa == TipUsa.Incastrata)
            erori.Add("Ușa încastrată nu este disponibilă încă (înălțimea ei trebuie confirmată).");

        if (erori.Count > 0)
            return new RezultatGenerare(piese, erori, avertismente);

        var corp = p.Corp;
        var fata = p.Fata ?? p.Corp;

        if (corp!.CantProdusId is null)
            avertismente.Add("Nu e ales cantul corpului: piesele au laturile cantuite marcate, dar fără produs de cant.");
        if (p.Spate?.ProdusId is null)
            avertismente.Add("Nu e ales materialul spatelui: spatele a fost generat fără material.");

        // Baza, sub laterale: 1 lungime + 2 lățimi cantuite.
        piese.Add(new PiesaGenerata("Bază", RolPiesa.Baza,
            R(p.LatimeMm), R(p.AdancimeMm), 1, 1, 2, corp));

        // Laterale: înălțimea corpului minus baza; cant pe față.
        piese.Add(new PiesaGenerata("Lateral", RolPiesa.Lateral,
            R(inaltimeCorp - g), R(p.AdancimeMm), 2, 1, 0, corp));

        // Legături sus: una în față și una în spate, cant pe lungime.
        piese.Add(new PiesaGenerata("Legătură sus", RolPiesa.Legatura,
            R(latimeInterioara), R(s.LatimeLegaturaMm), 2, 1, 0, corp));

        // Spate HPL, mai mic cu reducerea pe lățime și pe înălțime; fără cant.
        piese.Add(new PiesaGenerata("Spate", RolPiesa.Spate,
            R(p.LatimeMm - s.ReducereSpateMm), R(inaltimeCorp - s.ReducereSpateMm), 1, 0, 0, p.Spate));

        var adancimePolita = p.AdancimeMm - s.RetragerePolitaMm;

        if (p.NrPolitiFixe > 0)
        {
            piese.Add(new PiesaGenerata("Poliță fixă", RolPiesa.Polita,
                R(latimeInterioara), R(adancimePolita), p.NrPolitiFixe, 1, 0, corp));
        }

        if (p.NrPolitiMobile > 0)
        {
            piese.Add(new PiesaGenerata("Poliță mobilă", RolPiesa.Polita,
                R(latimeInterioara - s.JocPolitaMobilaMm), R(adancimePolita), p.NrPolitiMobile, 1, 0, corp));
        }

        if (p.NrUsi > 0)
        {
            // Lățimea de referință: aplicată = L, semi-aplicată = L - g.
            var referinta = p.TipUsa == TipUsa.SemiAplicata ? p.LatimeMm - g : p.LatimeMm;
            var latimeUsa = referinta / p.NrUsi - s.JocUsaMm;
            var inaltimeUsa = inaltimeCorp - s.JocUsaMm;

            if (latimeUsa <= 0 || inaltimeUsa <= 0)
            {
                erori.Add("Dimensiunile ușii ies negative; verifică numărul de uși și dimensiunile corpului.");
                return new RezultatGenerare(new List<PiesaGenerata>(), erori, avertismente);
            }

            // Fibra "în picioare": lungimea piesei e dimensiunea verticală. Cant pe toate laturile.
            piese.Add(new PiesaGenerata("Ușă", RolPiesa.Usa,
                R(inaltimeUsa), R(latimeUsa), p.NrUsi, 2, 2, fata));
        }

        return new RezultatGenerare(piese, erori, avertismente);
    }

    private static decimal R(decimal valoare) => Math.Round(valoare, 1, MidpointRounding.AwayFromZero);
}
