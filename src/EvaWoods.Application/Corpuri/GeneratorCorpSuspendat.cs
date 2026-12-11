using EvaWoods.Domain.Piese;

namespace EvaWoods.Application.Corpuri;

public record ParametriCorpSuspendat(
    decimal LatimeMm,
    decimal InaltimeMm,
    decimal AdancimeMm,
    int NrUsi,
    int NrPolitiFixe,
    int NrPolitiMobile,
    TipUsa TipUsa,
    bool EsteHota,
    MaterialGenerare? Corp,
    MaterialGenerare? Spate,
    MaterialGenerare? Fata,
    SetariConstructie Setari);

/// <summary>
/// Corpul suspendat: laterale pe toată înălțimea, inferioara și superioara între laterale, fără legături,
/// soclu sau blat. Cantul e doar pe muchiile vizibile, la fel cu uși sau fără (corp deschis):
/// laterale pe față, sus și jos; inferioara, superioara și polițele doar pe față.
///
/// Exemplu: 600 × 700 × 320, g 18 → laterale 700 × 320, inferioară/superioară 564 × 320,
/// spate 598 × 698, poliță 564 × 310 (mobilă 563 × 310), ușă 697 × 597.
/// Corp de hotă (înălțime 984, reducere 45): laterale 939, spate 937, uși 936.
/// </summary>
public static class GeneratorCorpSuspendat
{
    public static RezultatGenerare Genereaza(ParametriCorpSuspendat p)
    {
        var erori = new List<string>();
        var avertismente = new List<string>();
        var piese = new List<PiesaGenerata>();

        var s = p.Setari;
        var g = s.GrosimePalMm;
        var inaltimeCorp = p.EsteHota ? p.InaltimeMm - s.ReducereHotaMm : p.InaltimeMm;
        var latimeInterioara = p.LatimeMm - 2 * g;

        if (p.Corp?.ProdusId is null)
            erori.Add("Alege materialul corpului în setările mobilei.");
        if (inaltimeCorp <= 2 * g)
            erori.Add($"Înălțimea corpului ({inaltimeCorp:0.#} mm) este prea mică.");
        if (latimeInterioara <= 0)
            erori.Add("Lățimea corpului este prea mică pentru grosimea PAL.");
        if (p.AdancimeMm <= s.RetragerePolitaMm)
            erori.Add("Adâncimea corpului este prea mică.");
        if (p.NrUsi > 0 && p.TipUsa == TipUsa.Incastrata)
            erori.Add("Ușa încastrată nu este disponibilă încă.");

        if (erori.Count > 0)
            return new RezultatGenerare(piese, erori, avertismente);

        var corp = p.Corp!;
        var fata = p.Fata ?? p.Corp;

        if (corp.CantProdusId is null)
            avertismente.Add("Nu e ales cantul corpului: piesele au laturile cantuite marcate, dar fără produs de cant.");
        if (p.Spate?.ProdusId is null)
            avertismente.Add("Nu e ales materialul spatelui: spatele a fost generat fără material.");

        // Laterale „în picioare": cant pe față și pe ambele capete (sus și jos), nu pe muchia din spate.
        piese.Add(new PiesaGenerata("Lateral", RolPiesa.Lateral,
            R(inaltimeCorp), R(p.AdancimeMm), 2, 1, 2, corp));

        // Inferioara și superioara, între laterale, cu fibra pe lățimea corpului. Cant pe față.
        const int cantLungiOrizontale = 1;
        const int cantScurteOrizontale = 0;
        piese.Add(new PiesaGenerata("Inferioară", RolPiesa.Baza,
            R(latimeInterioara), R(p.AdancimeMm), 1, cantLungiOrizontale, cantScurteOrizontale, corp));
        piese.Add(new PiesaGenerata("Superioară", RolPiesa.Superioara,
            R(latimeInterioara), R(p.AdancimeMm), 1, cantLungiOrizontale, cantScurteOrizontale, corp));

        // Spate HPL, mai mic cu reducerea pe lățime și pe înălțime; fără cant.
        piese.Add(new PiesaGenerata("Spate", RolPiesa.Spate,
            R(p.LatimeMm - s.ReducereSpateMm), R(inaltimeCorp - s.ReducereSpateMm), 1, 0, 0, p.Spate));

        var adancimePolita = p.AdancimeMm - s.RetragerePolitaMm;

        if (p.NrPolitiFixe > 0)
        {
            piese.Add(new PiesaGenerata("Poliță fixă", RolPiesa.Polita,
                R(latimeInterioara), R(adancimePolita), p.NrPolitiFixe, cantLungiOrizontale, cantScurteOrizontale, corp));
        }

        if (p.NrPolitiMobile > 0)
        {
            piese.Add(new PiesaGenerata("Poliță mobilă", RolPiesa.Polita,
                R(latimeInterioara - s.JocPolitaMobilaMm), R(adancimePolita), p.NrPolitiMobile, cantLungiOrizontale, cantScurteOrizontale, corp));
        }

        if (p.NrUsi > 0)
        {
            var referinta = p.TipUsa == TipUsa.SemiAplicata ? p.LatimeMm - g : p.LatimeMm;
            var latimeUsa = referinta / p.NrUsi - s.JocUsaMm;
            var inaltimeUsa = inaltimeCorp - s.JocUsaMm;

            if (latimeUsa <= 0 || inaltimeUsa <= 0)
            {
                erori.Add("Dimensiunile ușii ies negative; verifică numărul de uși și dimensiunile corpului.");
                return new RezultatGenerare(new List<PiesaGenerata>(), erori, avertismente);
            }

            // Fibra „în picioare": lungimea piesei e înălțimea ușii. Cant pe toate laturile.
            piese.Add(new PiesaGenerata("Ușă", RolPiesa.Usa,
                R(inaltimeUsa), R(latimeUsa), p.NrUsi, 2, 2, fata));
        }

        return new RezultatGenerare(piese, erori, avertismente);
    }

    private static decimal R(decimal valoare) => Math.Round(valoare, 1, MidpointRounding.AwayFromZero);
}
