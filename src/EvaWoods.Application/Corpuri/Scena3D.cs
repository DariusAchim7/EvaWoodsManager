using EvaWoods.Domain.Piese;

namespace EvaWoods.Application.Corpuri;

/// <summary>Un dreptunghi pe fața corpului, măsurat de la colțul stânga-jos al carcasei. Fel: usa, sertar, cuptor, vase.</summary>
public record Front3D(decimal X, decimal Y, decimal Latime, decimal Inaltime, string Fel);

/// <summary>
/// Un corp gata de desenat. Pozitie = distanța de la capătul din stânga al peretelui; BazaY = înălțimea
/// de la pardoseală a carcasei. Soclul (sub carcasă) și blatul (deasupra) se desenează doar dacă au grosime.
/// </summary>
public record Corp3D(
    Guid Id,
    string Nume,
    int Perete,
    decimal Pozitie,
    decimal BazaY,
    decimal Latime,
    decimal Inaltime,
    decimal Adancime,
    decimal Soclu,
    decimal Blat,
    IReadOnlyList<Front3D> Fronturi);

public record Scena3DDto(
    decimal Lungime,
    decimal Latime,
    decimal Inaltime,
    bool CameraCompletata,
    IReadOnlyList<Corp3D> Corpuri);

/// <summary>
/// Transformă corpurile așezate pe pereți într-o descriere simplă pentru camera 3D (Three.js).
/// Scena doar desenează: dimensiunile vin din aceleași reguli ca piesele, dar fronturile sunt aproximate
/// geometric (pozițiile ușilor și ale sertarelor), fără grosimi de material.
/// </summary>
public static class Scena3D
{
    private const decimal MontareImplicita = 1400m;
    private const decimal InaltimeCameraImplicita = 2600m;

    public static Scena3DDto Construieste(MobilaDto mobila, IEnumerable<CorpDto> corpuri, SetariConstructieDto s)
    {
        var lista = corpuri.Where(c => c.MobilaId == mobila.Id && c.Tip.HasValue).ToList();
        var pereti = AsezarePereti.Calculeaza(mobila.LungimeCameraMm, mobila.LatimeCameraMm, lista);
        var soclu = (decimal)mobila.InaltimeSocluMm;

        var rezultat = new List<Corp3D>();
        foreach (var perete in pereti)
        {
            foreach (var asezat in perete.Jos.Corpuri.Concat(perete.Sus.Corpuri))
            {
                var corp = Corp(asezat.Corp, perete.Numar, asezat.PozitieMm, soclu, s);
                if (corp is not null) rezultat.Add(corp);
            }
        }

        // Fără cameră completată, o încadrăm în ce ocupă corpurile, ca scena să rămână vizibilă.
        var lungime = mobila.LungimeCameraMm ?? Max(pereti.Where(p => p.Numar is 1 or 3), 3000m);
        var latime = mobila.LatimeCameraMm ?? Max(pereti.Where(p => p.Numar is 2 or 4), 2500m);
        var inaltime = mobila.InaltimeCameraMm ?? InaltimeCameraImplicita;
        var completata = mobila.LungimeCameraMm.HasValue && mobila.LatimeCameraMm.HasValue;

        return new Scena3DDto(lungime, latime, inaltime, completata, rezultat);
    }

    private static decimal Max(IEnumerable<PereteAsezat> pereti, decimal minim) =>
        pereti.Select(p => Math.Max(p.Jos.DecalajColtMm + p.Jos.OcupatMm, p.Sus.DecalajColtMm + p.Sus.OcupatMm))
              .Append(minim)
              .Max();

    private static Corp3D? Corp(CorpDto c, int perete, decimal pozitie, decimal soclu, SetariConstructieDto s)
    {
        var l = c.LatimeMm ?? 0;
        var h = c.InaltimeMm ?? 0;
        var a = c.AdancimeMm ?? 0;
        if (l <= 0 || h <= 0 || a <= 0) return null;

        var joc = s.JocUsaMm;
        var blat = s.InaltimeBlatMm;

        switch (c.Tip)
        {
            case TipCorp.Suspendat:
            {
                var reducere = c.EsteHota ? s.ReducereHotaMm : 0m;
                var hc = h - reducere;
                var baza = (c.InaltimeMontareMm ?? MontareImplicita) + reducere;
                return new Corp3D(c.Id, c.Nume, perete, pozitie, baza, l, hc, a, 0, 0,
                    Usi(l, 0, hc, c.NrUsi, joc));
            }

            case TipCorp.Coloana:
            {
                var hc = h - soclu;
                return new Corp3D(c.Id, c.Nume, perete, pozitie, soclu, l, hc, a, soclu, 0,
                    FronturiColoana(c, l, hc, s));
            }

            case TipCorp.Sertare:
            {
                var hc = h - soclu - blat;
                return new Corp3D(c.Id, c.Nume, perete, pozitie, soclu, l, hc, a, soclu, blat,
                    FronturiSertare(c, l, hc, s));
            }

            case TipCorp.MasinaVase:
            {
                // Fața mașinii încorporate ocupă tot golul.
                var hc = h - soclu - blat;
                return new Corp3D(c.Id, c.Nume, perete, pozitie, soclu, l, hc, a, soclu, blat,
                    new[] { new Front3D(joc / 2, joc / 2, l - joc, hc - joc, "vase") });
            }

            default:
            {
                var hc = h - soclu - blat;
                return new Corp3D(c.Id, c.Nume, perete, pozitie, soclu, l, hc, a, soclu, blat,
                    Usi(l, 0, hc, c.NrUsi, joc));
            }
        }
    }

    /// <summary>n uși alăturate într-o zonă de înălțime dată, fiecare cu jocul ei.</summary>
    private static List<Front3D> Usi(decimal l, decimal y, decimal inaltimeZona, int n, decimal joc, string fel = "usa")
    {
        var fronturi = new List<Front3D>();
        if (n <= 0 || inaltimeZona <= joc) return fronturi;

        var latime = l / n;
        for (var i = 0; i < n; i++)
            fronturi.Add(new Front3D(i * latime + joc / 2, y + joc / 2, latime - joc, inaltimeZona - joc, fel));
        return fronturi;
    }

    /// <summary>Fronturi suprapuse de jos în sus, câte unul pe fiecare zonă.</summary>
    private static List<Front3D> Stiva(decimal l, decimal y, IEnumerable<decimal> zone, decimal joc, string fel)
    {
        var fronturi = new List<Front3D>();
        foreach (var zona in zone)
        {
            if (zona > joc)
                fronturi.Add(new Front3D(joc / 2, y + joc / 2, l - joc, zona - joc, fel));
            y += zona;
        }
        return fronturi;
    }

    private static List<Front3D> FronturiSertare(CorpDto c, decimal l, decimal hc, SetariConstructieDto s)
    {
        var joc = s.JocUsaMm;
        var mici = Math.Min(c.NrSertareMici, c.NrSertare);
        var mari = c.NrSertare - mici;
        var zonaMica = (c.InaltimeFrontMicMm ?? s.InaltimeFrontMicMm) + joc;
        var zonaMare = mari > 0 ? (hc - mici * zonaMica) / mari : 0m;

        // Cele mari jos, cele mici sus.
        var zone = Enumerable.Repeat(zonaMare, mari).Concat(Enumerable.Repeat(zonaMica, mici));
        return Stiva(l, 0, zone, joc, "sertar");
    }

    private static List<Front3D> FronturiColoana(CorpDto c, decimal l, decimal hc, SetariConstructieDto s)
    {
        var joc = s.JocUsaMm;
        var jos = c.InaltimeUsaJosMm;

        if (c.EsteCuptor && jos is > 0)
        {
            var zonaJos = jos.Value + joc;
            var gol = s.GolCuptorMm;
            var fronturi = c.NrSertare > 0
                ? Stiva(l, 0, Enumerable.Repeat(zonaJos / c.NrSertare, c.NrSertare), joc, "sertar")
                : Usi(l, 0, zonaJos, c.NrUsi, joc);

            // Golul cuptorului, între cele două polițe: îl desenăm ca fața cuptorului.
            fronturi.Add(new Front3D(joc / 2, zonaJos, l - joc, gol, "cuptor"));
            fronturi.AddRange(Usi(l, zonaJos + gol, hc - zonaJos - gol, c.NrUsi, joc));
            return fronturi;
        }

        if (jos is > 0 && c.NrUsi > 0)
        {
            var zonaJos = jos.Value + joc;
            var fronturi = Usi(l, 0, zonaJos, c.NrUsi, joc);
            fronturi.AddRange(Usi(l, zonaJos, hc - zonaJos, c.NrUsi, joc));
            return fronturi;
        }

        return Usi(l, 0, hc, c.NrUsi, joc);
    }
}
