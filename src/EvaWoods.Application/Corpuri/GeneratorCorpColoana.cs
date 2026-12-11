using EvaWoods.Domain.Piese;

namespace EvaWoods.Application.Corpuri;

public record ParametriCorpColoana(
    decimal LatimeMm,
    decimal InaltimeMm,
    decimal AdancimeMm,
    int NrUsiPeRand,
    decimal? InaltimeUsaJosMm,
    int NrPolitiFixe,
    int NrPolitiMobile,
    TipUsa TipUsa,
    int InaltimeSocluMm,
    MaterialGenerare? Corp,
    MaterialGenerare? Spate,
    MaterialGenerare? Fata,
    SetariConstructie Setari)
{
    // Coloană de cuptor: zona de jos (InaltimeUsaJosMm) e ușă sau sertare, deasupra golul cuptorului.
    public bool EsteCuptor { get; init; }
    public int NrSertareJos { get; init; }
    public IReadOnlyList<decimal> LungimiGlisiere { get; init; } = Array.Empty<decimal>();
    public MaterialGenerare? Fund { get; init; }
}

/// <summary>
/// Coloana: stă pe picioare și soclu ca un corp inferior, dar fără blat. Baza sub laterale,
/// superioara între laterale. Ușile se împart pe înălțime: ușa de jos o dă utilizatorul, cea de sus
/// ia restul, iar la împărțire se pune automat o poliță fixă. Fără înălțime de jos, o singură ușă întreagă.
///
/// Exemplu: 600 × 2100 × 560, soclu 100 → corp 2000: bază 600 × 560, laterale 1982 × 560,
/// superioară 564 × 560, spate 598 × 1998, ușă jos 1300 × 597, ușă sus 694 × 597.
///
/// Coloană de cuptor (lățime 600, gol 590), zonă jos 700: ușă jos 700, poliță sub cuptor cu fața de sus
/// la 703, gol 590, poliță deasupra cu fața de jos la 1293, ușă sus 2000 − 700 − 590 − 3 × 3 = 701.
/// Polițele cuptorului au toată adâncimea; spatele lipsește în dreptul cuptorului (două bucăți).
/// </summary>
public static class GeneratorCorpColoana
{
    public static RezultatGenerare Genereaza(ParametriCorpColoana p)
    {
        if (p.EsteCuptor)
            return GenereazaCuptor(p);

        var erori = new List<string>();
        var avertismente = new List<string>();
        var piese = new List<PiesaGenerata>();

        var s = p.Setari;
        var g = s.GrosimePalMm;
        var joc = s.JocUsaMm;
        var inaltimeCorp = p.InaltimeMm - p.InaltimeSocluMm;
        var latimeInterioara = p.LatimeMm - 2 * g;

        if (p.Corp?.ProdusId is null)
            erori.Add("Alege materialul corpului în setările mobilei.");
        if (inaltimeCorp <= 2 * g)
            erori.Add($"Înălțimea corpului ({inaltimeCorp:0.#} mm, după soclu) este prea mică.");
        if (latimeInterioara <= 0)
            erori.Add("Lățimea corpului este prea mică pentru grosimea PAL.");
        if (p.AdancimeMm <= s.RetragerePolitaMm)
            erori.Add("Adâncimea corpului este prea mică.");
        if (p.NrUsiPeRand > 0 && p.TipUsa == TipUsa.Incastrata)
            erori.Add("Ușa încastrată nu este disponibilă încă.");

        decimal? usaJos = p.NrUsiPeRand > 0 ? p.InaltimeUsaJosMm : null;
        var usaSus = usaJos.HasValue ? inaltimeCorp - (usaJos.Value + joc) - joc : 0m;
        if (usaJos is <= 0)
            erori.Add("Înălțimea ușii de jos trebuie să fie mai mare decât zero.");
        else if (usaJos.HasValue && usaSus <= 0)
            erori.Add($"Ușa de jos ({usaJos:0.#} mm) nu lasă loc pentru ușa de sus în corpul de {inaltimeCorp:0.#} mm.");

        if (erori.Count > 0)
            return new RezultatGenerare(piese, erori, avertismente);

        if (usaJos.HasValue && usaSus < 100)
            avertismente.Add($"Ușa de sus iese foarte mică ({usaSus:0.#} mm).");

        var corp = p.Corp!;
        var fata = p.Fata ?? p.Corp;

        if (corp.CantProdusId is null)
            avertismente.Add("Nu e ales cantul corpului: piesele au laturile cantuite marcate, dar fără produs de cant.");
        if (p.Spate?.ProdusId is null)
            avertismente.Add("Nu e ales materialul spatelui: spatele a fost generat fără material.");

        // Baza, sub laterale: față + ambele capete, ca la corpul inferior.
        piese.Add(new PiesaGenerata("Bază", RolPiesa.Baza,
            R(p.LatimeMm), R(p.AdancimeMm), 1, 1, 2, corp));

        // Laterale pe bază; fără blat, marginea de sus rămâne la vedere: cant pe față și sus.
        piese.Add(new PiesaGenerata("Lateral", RolPiesa.Lateral,
            R(inaltimeCorp - g), R(p.AdancimeMm), 2, 1, 1, corp));

        // Superioara, între laterale, cant pe față.
        piese.Add(new PiesaGenerata("Superioară", RolPiesa.Superioara,
            R(latimeInterioara), R(p.AdancimeMm), 1, 1, 0, corp));

        piese.Add(new PiesaGenerata("Spate", RolPiesa.Spate,
            R(p.LatimeMm - s.ReducereSpateMm), R(inaltimeCorp - s.ReducereSpateMm), 1, 0, 0, p.Spate));

        var adancimePolita = p.AdancimeMm - s.RetragerePolitaMm;

        // La împărțirea ușilor se pune automat o poliță fixă, pe lângă cele cerute.
        var politiFixe = p.NrPolitiFixe + (usaJos.HasValue ? 1 : 0);
        if (politiFixe > 0)
        {
            piese.Add(new PiesaGenerata("Poliță fixă", RolPiesa.Polita,
                R(latimeInterioara), R(adancimePolita), politiFixe, 1, 0, corp));
        }

        if (p.NrPolitiMobile > 0)
        {
            piese.Add(new PiesaGenerata("Poliță mobilă", RolPiesa.Polita,
                R(latimeInterioara - s.JocPolitaMobilaMm), R(adancimePolita), p.NrPolitiMobile, 1, 0, corp));
        }

        if (p.NrUsiPeRand > 0)
        {
            var referinta = p.TipUsa == TipUsa.SemiAplicata ? p.LatimeMm - g : p.LatimeMm;
            var latimeUsa = referinta / p.NrUsiPeRand - joc;
            if (latimeUsa <= 0)
            {
                erori.Add("Lățimea ușii iese negativă; verifică numărul de uși.");
                return new RezultatGenerare(new List<PiesaGenerata>(), erori, avertismente);
            }

            // Fibra „în picioare": lungimea piesei e înălțimea ușii. Cant pe toate laturile.
            if (usaJos.HasValue)
            {
                piese.Add(new PiesaGenerata("Ușă jos", RolPiesa.Usa,
                    R(usaJos.Value), R(latimeUsa), p.NrUsiPeRand, 2, 2, fata));
                piese.Add(new PiesaGenerata("Ușă sus", RolPiesa.Usa,
                    R(usaSus), R(latimeUsa), p.NrUsiPeRand, 2, 2, fata));
            }
            else
            {
                piese.Add(new PiesaGenerata("Ușă", RolPiesa.Usa,
                    R(inaltimeCorp - joc), R(latimeUsa), p.NrUsiPeRand, 2, 2, fata));
            }
        }

        return new RezultatGenerare(piese, erori, avertismente);
    }

    private static RezultatGenerare GenereazaCuptor(ParametriCorpColoana p)
    {
        var erori = new List<string>();
        var avertismente = new List<string>();
        var piese = new List<PiesaGenerata>();

        var s = p.Setari;
        var g = s.GrosimePalMm;
        var joc = s.JocUsaMm;
        var gol = s.GolCuptorMm;
        var inaltimeCorp = p.InaltimeMm - p.InaltimeSocluMm;
        var latimeInterioara = p.LatimeMm - 2 * g;
        var zonaJos = p.InaltimeUsaJosMm ?? 0m;
        var usaSus = inaltimeCorp - zonaJos - gol - 3 * joc;

        if (p.Corp?.ProdusId is null)
            erori.Add("Alege materialul corpului în setările mobilei.");
        if (p.LatimeMm != s.LatimeCorpCuptorMm)
            erori.Add($"Coloana de cuptor trebuie să aibă {s.LatimeCorpCuptorMm:0.#} mm lățime.");
        if (zonaJos <= 0)
            erori.Add("Completează înălțimea zonei de sub cuptor.");
        else if (usaSus <= 0)
            erori.Add($"Zona de jos ({zonaJos:0.#} mm) și golul cuptorului ({gol:0.#} mm) nu încap în corpul de {inaltimeCorp:0.#} mm.");
        if (p.AdancimeMm <= s.RetragerePolitaMm)
            erori.Add("Adâncimea corpului este prea mică.");
        if (p.NrUsiPeRand > 0 && p.TipUsa == TipUsa.Incastrata)
            erori.Add("Ușa încastrată nu este disponibilă încă.");

        if (erori.Count > 0)
            return new RezultatGenerare(piese, erori, avertismente);

        if (p.NrUsiPeRand > 0 && usaSus < 100)
            avertismente.Add($"Ușa de sus iese foarte mică ({usaSus:0.#} mm).");

        var corp = p.Corp!;
        var fata = p.Fata ?? p.Corp;

        if (corp.CantProdusId is null)
            avertismente.Add("Nu e ales cantul corpului: piesele au laturile cantuite marcate, dar fără produs de cant.");
        if (p.Spate?.ProdusId is null)
            avertismente.Add("Nu e ales materialul spatelui: spatele a fost generat fără material.");

        // Carcasa, ca la coloană.
        piese.Add(new PiesaGenerata("Bază", RolPiesa.Baza,
            R(p.LatimeMm), R(p.AdancimeMm), 1, 1, 2, corp));
        piese.Add(new PiesaGenerata("Lateral", RolPiesa.Lateral,
            R(inaltimeCorp - g), R(p.AdancimeMm), 2, 1, 1, corp));
        piese.Add(new PiesaGenerata("Superioară", RolPiesa.Superioara,
            R(latimeInterioara), R(p.AdancimeMm), 1, 1, 0, corp));

        // Polițele cuptorului: pe toată adâncimea, cant pe față. Între ele rămâne golul.
        piese.Add(new PiesaGenerata("Poliță cuptor", RolPiesa.Polita,
            R(latimeInterioara), R(p.AdancimeMm), 2, 1, 0, corp));

        // Spatele lipsește în dreptul cuptorului: o bucată sub golul lui, una deasupra.
        // Fața de sus a poliței de jos e la zona de jos + joc; fața de jos a celei de sus, cu golul mai sus.
        var sub = zonaJos + joc;
        var deasupra = inaltimeCorp - (sub + gol);
        var jumatateReducere = s.ReducereSpateMm / 2;
        piese.Add(new PiesaGenerata("Spate jos", RolPiesa.Spate,
            R(p.LatimeMm - s.ReducereSpateMm), R(sub - jumatateReducere), 1, 0, 0, p.Spate));
        piese.Add(new PiesaGenerata("Spate sus", RolPiesa.Spate,
            R(p.LatimeMm - s.ReducereSpateMm), R(deasupra - jumatateReducere), 1, 0, 0, p.Spate));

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

        var referinta = p.TipUsa == TipUsa.SemiAplicata ? p.LatimeMm - g : p.LatimeMm;
        decimal? glisiera = null;

        if (p.NrSertareJos > 0)
        {
            // Sertarele împart egal zona de jos, fiecare cu jocul lui.
            var front = (zonaJos + joc) / p.NrSertareJos - joc;
            var lungime = GeneratorCorpSertare.AdaugaSertare(piese, erori, avertismente,
                new[] { new GeneratorCorpSertare.GrupaSertare("", front, p.NrSertareJos) },
                p.LatimeMm, p.AdancimeMm, p.TipUsa, p.LungimiGlisiere, corp, fata, p.Fund, s);
            if (erori.Count > 0)
                return new RezultatGenerare(new List<PiesaGenerata>(), erori, avertismente);
            glisiera = lungime;
        }
        else if (p.NrUsiPeRand > 0)
        {
            piese.Add(new PiesaGenerata("Ușă jos", RolPiesa.Usa,
                R(zonaJos), R(referinta / p.NrUsiPeRand - joc), p.NrUsiPeRand, 2, 2, fata));
        }

        if (p.NrUsiPeRand > 0)
        {
            piese.Add(new PiesaGenerata("Ușă sus", RolPiesa.Usa,
                R(usaSus), R(referinta / p.NrUsiPeRand - joc), p.NrUsiPeRand, 2, 2, fata));
        }

        return new RezultatGenerare(piese, erori, avertismente)
        {
            LungimeGlisieraMm = glisiera,
            NrFronturi = glisiera.HasValue ? p.NrSertareJos : 0
        };
    }

    private static decimal R(decimal valoare) => Math.Round(valoare, 1, MidpointRounding.AwayFromZero);
}
