namespace EvaWoods.Application.Produse;

/// <summary>O lungime dintr-o familie de variante, cu prețurile ei.</summary>
public record VariantaLungime(decimal LungimeMm, decimal PretAchizitie, decimal? PretCalcul = null);

/// <summary>
/// Creează dintr-o dată toate variantele unei familii. Sablon.Nume e numele familiei;
/// fiecare variantă primește numele „{familie} {lungime} mm”.
/// </summary>
public record CreeazaVarianteRequest(CreeazaProdusRequest Sablon, IReadOnlyList<VariantaLungime> Variante);
