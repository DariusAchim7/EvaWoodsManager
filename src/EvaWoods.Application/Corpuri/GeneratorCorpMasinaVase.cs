using EvaWoods.Domain.Piese;

namespace EvaWoods.Application.Corpuri;

/// <summary>
/// Locul mașinii de spălat vase: doar o superioară, lățimea × adâncimea corpului (600 × 500),
/// cu cant pe față. Intră în lungimea blatului și a soclului, dar nu are picioare.
/// </summary>
public static class GeneratorCorpMasinaVase
{
    public static RezultatGenerare Genereaza(decimal latimeMm, decimal adancimeMm, MaterialGenerare? corp)
    {
        var erori = new List<string>();
        var avertismente = new List<string>();
        var piese = new List<PiesaGenerata>();

        if (corp?.ProdusId is null)
            erori.Add("Alege materialul corpului în setările mobilei.");
        if (latimeMm <= 0 || adancimeMm <= 0)
            erori.Add("Dimensiunile trebuie să fie mai mari decât zero.");

        if (erori.Count > 0)
            return new RezultatGenerare(piese, erori, avertismente);

        if (corp!.CantProdusId is null)
            avertismente.Add("Nu e ales cantul corpului: piesele au laturile cantuite marcate, dar fără produs de cant.");

        piese.Add(new PiesaGenerata("Superioară mașină vase", RolPiesa.Superioara,
            Math.Round(latimeMm, 1), Math.Round(adancimeMm, 1), 1, 1, 0, corp));

        return new RezultatGenerare(piese, erori, avertismente);
    }
}
