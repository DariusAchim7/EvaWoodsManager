using EvaWoods.Domain.Piese;

namespace EvaWoods.Application.Corpuri;

public record ParametriCorpSertare(
    decimal LatimeMm,
    decimal InaltimeMm,
    decimal AdancimeMm,
    int NrSertare,
    int NrSertareMici,
    decimal InaltimeFrontMicMm,
    TipUsa TipFront,
    int InaltimeSocluMm,
    IReadOnlyList<decimal> LungimiGlisiere,
    MaterialGenerare? Corp,
    MaterialGenerare? Spate,
    MaterialGenerare? Fata,
    MaterialGenerare? Fund,
    SetariConstructie Setari);

/// <summary>
/// Corp inferior cu sertare: aceeași carcasă ca la corpul inferior (bază, laterale, legături, spate),
/// fără uși și polițe, plus fronturi și cutii PAL pe glisiere cu bile.
///
/// Exemplu de referință: L 700, A 500, H 898, soclu 100, blat 38, g 18 → corp 760, glisieră 450:
/// cutie exterior (700 − 36) − 26 = 638, față/spate 602, laterale 453, fund 638 × 453.
/// 3 sertare egale: fronturi 760/3 − 3 = 250,3 × 697, cutii înalte 210,3.
/// </summary>
public static class GeneratorCorpSertare
{
    /// <summary>Lungimile standard folosite când nu e aleasă o familie de glisiere: 250–900 din 50 în 50.</summary>
    public static readonly IReadOnlyList<decimal> LungimiStandard =
        Enumerable.Range(0, 14).Select(i => 250m + i * 50m).ToList();

    public static RezultatGenerare Genereaza(ParametriCorpSertare p)
    {
        var s = p.Setari;

        // Carcasa: generatorul corpului inferior fără uși și polițe.
        var carcasa = GeneratorCorpInferior.Genereaza(new ParametriCorpInferior(
            p.LatimeMm, p.InaltimeMm, p.AdancimeMm,
            NrUsi: 0, NrPolitiFixe: 0, NrPolitiMobile: 0,
            TipUsa: p.TipFront,
            p.InaltimeSocluMm,
            p.Corp, p.Spate, p.Fata, s));

        var erori = carcasa.Erori.ToList();
        var avertismente = carcasa.Avertismente.ToList();
        var piese = carcasa.Piese.ToList();

        if (p.NrSertare < 1)
            erori.Add("Corpul trebuie să aibă cel puțin un sertar.");
        if (p.NrSertareMici < 0 || p.NrSertareMici > p.NrSertare)
            erori.Add("Numărul de sertare mici nu poate depăși numărul de sertare.");
        if (erori.Count > 0)
            return new RezultatGenerare(new List<PiesaGenerata>(), erori, avertismente);

        var inaltimeCorp = p.InaltimeMm - p.InaltimeSocluMm - s.InaltimeBlatMm;
        var joc = s.JocUsaMm;

        // Fronturi: ca la uși, fiecare sertar ocupă o parte din înălțimea corpului și frontul e mai mic cu jocul.
        // Sertarele mici au frontul fix; cele mari împart egal restul.
        var nrMari = p.NrSertare - p.NrSertareMici;
        var frontMic = p.InaltimeFrontMicMm;
        var frontMare = nrMari > 0
            ? (inaltimeCorp - p.NrSertareMici * (frontMic + joc)) / nrMari - joc
            : 0m;

        if (nrMari == 0)
        {
            var total = p.NrSertare * (frontMic + joc);
            if (Math.Abs(total - inaltimeCorp) > 0.5m)
                erori.Add($"Toate sertarele sunt mici: fronturile ocupă {total:0.#} mm din {inaltimeCorp:0.#} mm. Lasă cel puțin un sertar mare, care preia restul.");
        }
        else if (frontMare <= 0)
        {
            erori.Add($"Sertarele mici ocupă toată înălțimea corpului ({inaltimeCorp:0.#} mm). Scade numărul sau înălțimea lor.");
        }

        if (erori.Count > 0)
            return new RezultatGenerare(new List<PiesaGenerata>(), erori, avertismente);

        if (nrMari > 0 && p.NrSertareMici > 0 && frontMare < frontMic)
            avertismente.Add($"Sertarele mari ({R(frontMare):0.#} mm) ies mai mici decât cele mici ({frontMic:0.#} mm).");

        var grupe = new List<GrupaSertare>();
        if (p.NrSertareMici > 0) grupe.Add(new GrupaSertare("mic", frontMic, p.NrSertareMici));
        if (nrMari > 0) grupe.Add(new GrupaSertare("", frontMare, nrMari));

        var glisiera = AdaugaSertare(piese, erori, avertismente, grupe,
            p.LatimeMm, p.AdancimeMm, p.TipFront, p.LungimiGlisiere, p.Corp, p.Fata, p.Fund, s);

        if (erori.Count > 0)
            return new RezultatGenerare(new List<PiesaGenerata>(), erori, avertismente);

        return new RezultatGenerare(piese, erori, avertismente)
        {
            LungimeGlisieraMm = glisiera,
            NrFronturi = p.NrSertare
        };
    }

    /// <summary>Sertare cu aceeași înălțime de front: eticheta apare în numele pieselor („mic").</summary>
    public record GrupaSertare(string Eticheta, decimal Front, int Bucati);

    /// <summary>
    /// Fronturile și cutiile PAL pe glisiere cu bile pentru grupele date. Folosit și de corpul cu sertare,
    /// și de coloana de cuptor. Întoarce lungimea glisierei; dacă apar erori, nu adaugă nicio piesă.
    /// </summary>
    public static decimal AdaugaSertare(
        List<PiesaGenerata> piese,
        List<string> erori,
        List<string> avertismente,
        IReadOnlyList<GrupaSertare> grupe,
        decimal latimeMm,
        decimal adancimeMm,
        TipUsa tipFront,
        IReadOnlyList<decimal> lungimiGlisiere,
        MaterialGenerare? corp,
        MaterialGenerare? fata,
        MaterialGenerare? fund,
        SetariConstructie s)
    {
        var g = s.GrosimePalMm;
        var joc = s.JocUsaMm;
        var nrErori = erori.Count;

        if (tipFront == TipUsa.Incastrata)
            erori.Add("Fronturile încastrate nu sunt disponibile încă.");

        // Glisiera: cea mai mare lungime disponibilă ≤ adâncime − joc.
        var adancimeUtila = adancimeMm - s.JocAdancimeGlisieraMm;
        var lungimi = lungimiGlisiere.Count > 0 ? lungimiGlisiere : LungimiStandard;
        var glisiera = lungimi.Where(l => l > 0 && l <= adancimeUtila).DefaultIfEmpty(0m).Max();
        if (glisiera <= 0)
            erori.Add($"Nu există glisieră care să încapă în adâncimea corpului ({adancimeMm:0.#} mm, cu jocul de {s.JocAdancimeGlisieraMm:0.#} mm).");

        var referinta = tipFront == TipUsa.SemiAplicata ? latimeMm - g : latimeMm;
        var latimeFront = referinta - joc;

        var exteriorCutie = latimeMm - 2 * g - s.DeducereGlisieraBileMm;
        var fataSpateCutie = exteriorCutie - 2 * g;
        var lateralCutie = glisiera + s.AdaosLateralCutieMm;

        if (fataSpateCutie <= 0)
            erori.Add("Corpul este prea îngust pentru o cutie de sertar.");

        foreach (var grupa in grupe)
        {
            if (grupa.Front - s.ReducereInaltimeCutieMm <= 0)
                erori.Add($"Frontul de {grupa.Front:0.#} mm e prea mic pentru o cutie (reducerea e {s.ReducereInaltimeCutieMm:0.#} mm).");
        }

        if (erori.Count > nrErori)
            return 0m;

        if (fund?.ProdusId is null)
            avertismente.Add("Nu e ales materialul fundului de sertar: fundul a fost generat fără material.");

        var materialFront = fata ?? corp;

        foreach (var grupa in grupe)
        {
            var sufix = grupa.Eticheta.Length > 0 ? $" {grupa.Eticheta}" : "";
            var n = grupa.Bucati;
            var inaltimeCutie = grupa.Front - s.ReducereInaltimeCutieMm;

            // Front: fibra „în picioare", deci lungimea piesei e înălțimea frontului. Cant pe toate laturile.
            piese.Add(new PiesaGenerata($"Front sertar{sufix}", RolPiesa.Front,
                R(grupa.Front), R(latimeFront), n, 2, 2, materialFront));

            // Cutie PAL: cant pe o lungime (marginea de sus), fibra pe lungime.
            piese.Add(new PiesaGenerata($"Lateral cutie{sufix}", RolPiesa.Cutie,
                R(lateralCutie), R(inaltimeCutie), 2 * n, 1, 0, corp));
            piese.Add(new PiesaGenerata($"Față/spate cutie{sufix}", RolPiesa.Cutie,
                R(fataSpateCutie), R(inaltimeCutie), 2 * n, 1, 0, corp));

            // Fund aplicat pe dedesubt, egal cu exteriorul cutiei, fără cant.
            piese.Add(new PiesaGenerata($"Fund sertar{sufix}", RolPiesa.FundSertar,
                R(exteriorCutie), R(lateralCutie), n, 0, 0, fund));
        }

        return glisiera;
    }

    private static decimal R(decimal valoare) => Math.Round(valoare, 1, MidpointRounding.AwayFromZero);
}
