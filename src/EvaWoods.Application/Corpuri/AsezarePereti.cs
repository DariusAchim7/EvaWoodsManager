using EvaWoods.Domain.Piese;

namespace EvaWoods.Application.Corpuri;

public enum RandPerete
{
    Jos,
    Sus
}

public record CorpAsezat(CorpDto Corp, decimal PozitieMm);

public record RandAsezat(
    RandPerete Rand,
    decimal DecalajColtMm,
    decimal OcupatMm,
    IReadOnlyList<CorpAsezat> Corpuri);

public record PereteAsezat(
    int Numar,
    string Nume,
    decimal? LungimeMm,
    RandAsezat Jos,
    RandAsezat Sus)
{
    public bool DepasesteJos => LungimeMm.HasValue && Jos.DecalajColtMm + Jos.OcupatMm > LungimeMm.Value;
    public bool DepasesteSus => LungimeMm.HasValue && Sus.DecalajColtMm + Sus.OcupatMm > LungimeMm.Value;
}

/// <summary>
/// Așază corpurile pe pereții camerei. Văzut de sus: 1 sus, 2 dreapta, 3 jos, 4 stânga.
/// Pe fiecare perete corpurile merg de la stânga la dreapta, cum le vezi stând cu fața la perete,
/// în ordinea lor. Vecinul din stânga al peretelui n este n − 1 (al lui 1 este 4).
///
/// Colțul: rândul unui perete începe după adâncimea rândului de același nivel de pe peretele din stânga,
/// dacă acel rând ajunge până în colț (capătul lui din dreapta). Astfel fiecare colț aparține unui singur
/// perete, inclusiv la U sau la 4 pereți. Fără dimensiunile camerei, orice rând vecin ocupă colțul.
/// </summary>
public static class AsezarePereti
{
    public static readonly IReadOnlyList<int> Pereti = new[] { 1, 2, 3, 4 };

    public static string NumePerete(int numar) => numar switch
    {
        1 => "Perete 1 (sus)",
        2 => "Perete 2 (dreapta)",
        3 => "Perete 3 (jos)",
        4 => "Perete 4 (stânga)",
        _ => $"Perete {numar}"
    };

    public static RandPerete RandPentru(TipCorp? tip) =>
        tip == TipCorp.Suspendat ? RandPerete.Sus : RandPerete.Jos;

    /// <summary>Pereții 1 și 3 au lungimea camerei, 2 și 4 lățimea.</summary>
    public static decimal? LungimePerete(int numar, decimal? lungimeCamera, decimal? latimeCamera) =>
        numar is 1 or 3 ? lungimeCamera : latimeCamera;

    public static int VecinStanga(int numar) => numar == 1 ? 4 : numar - 1;

    public static IReadOnlyList<PereteAsezat> Calculeaza(
        decimal? lungimeCamera, decimal? latimeCamera, IEnumerable<CorpDto> corpuri)
    {
        List<CorpDto> lista = corpuri.Where(c => c.Perete is >= 1 and <= 4).ToList();

        decimal AdancimeRand(int perete, RandPerete rand) => lista
            .Where(c => c.Perete == perete && RandPentru(c.Tip) == rand)
            .Select(c => c.AdancimeMm ?? 0)
            .DefaultIfEmpty(0m)
            .Max();

        decimal LatimeRand(int perete, RandPerete rand) => lista
            .Where(c => c.Perete == perete && RandPentru(c.Tip) == rand)
            .Sum(c => c.LatimeMm ?? 0);

        // Rândul vecinului din stânga ajunge în colțul comun dacă se termină la mai puțin de adâncimea
        // rândului nostru de capătul peretelui său (începutul lui îl estimăm cu colțul din stânga lui).
        bool VecinulOcupaColtul(int perete, RandPerete rand)
        {
            var vecin = VecinStanga(perete);
            if (LatimeRand(vecin, rand) <= 0) return false;

            var lungimeVecin = LungimePerete(vecin, lungimeCamera, latimeCamera);
            if (!lungimeVecin.HasValue) return true;

            var capat = AdancimeRand(VecinStanga(vecin), rand) + LatimeRand(vecin, rand);
            return capat > lungimeVecin.Value - AdancimeRand(perete, rand);
        }

        RandAsezat Rand(int perete, RandPerete rand)
        {
            var decalaj = VecinulOcupaColtul(perete, rand) ? AdancimeRand(VecinStanga(perete), rand) : 0m;
            var pozitie = decalaj;
            var asezate = new List<CorpAsezat>();

            foreach (var corp in lista
                .Where(c => c.Perete == perete && RandPentru(c.Tip) == rand)
                .OrderBy(c => c.Ordine))
            {
                asezate.Add(new CorpAsezat(corp, pozitie));
                pozitie += corp.LatimeMm ?? 0;
            }

            return new RandAsezat(rand, asezate.Count > 0 ? decalaj : 0m, pozitie - decalaj, asezate);
        }

        return Pereti
            .Select(n => new PereteAsezat(
                n, NumePerete(n), LungimePerete(n, lungimeCamera, latimeCamera),
                Rand(n, RandPerete.Jos), Rand(n, RandPerete.Sus)))
            .ToList();
    }
}
