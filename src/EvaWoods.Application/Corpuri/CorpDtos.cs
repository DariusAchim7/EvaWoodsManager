using EvaWoods.Domain.Piese;
using EvaWoods.Domain.Produse;

namespace EvaWoods.Application.Corpuri;

public record MobilaDto(
    Guid Id,
    string Nume,
    Guid? MaterialCorpId,
    Guid? CantCorpId,
    Guid? MaterialSpateId,
    Guid? MaterialFataId,
    Guid? CantFataId,
    TipUsa TipUsaImplicit,
    int InaltimeSocluMm,
    Guid? BalamaProdusId,
    Guid? ManerProdusId,
    Guid? PiciorProdusId,
    Guid? BlatProdusId,
    Guid? SocluPlasticProdusId,
    Guid? GlisieraProdusId,
    Guid? MaterialFundSertarId,
    Guid? SuportSuspendareProdusId,
    decimal? LungimeCameraMm = null,
    decimal? LatimeCameraMm = null,
    decimal? InaltimeCameraMm = null);

public record ActualizeazaMobilaRequest(
    Guid Id,
    string Nume,
    Guid? MaterialCorpId,
    Guid? CantCorpId,
    Guid? MaterialSpateId,
    Guid? MaterialFataId,
    Guid? CantFataId,
    TipUsa TipUsaImplicit,
    int InaltimeSocluMm,
    Guid? BalamaProdusId,
    Guid? ManerProdusId,
    Guid? PiciorProdusId,
    Guid? BlatProdusId,
    Guid? SocluPlasticProdusId,
    Guid? GlisieraProdusId,
    Guid? MaterialFundSertarId,
    Guid? SuportSuspendareProdusId,
    decimal? LungimeCameraMm = null,
    decimal? LatimeCameraMm = null,
    decimal? InaltimeCameraMm = null);

public record SetariConstructieDto(
    decimal GrosimePalMm,
    decimal InaltimeBlatMm,
    decimal LatimeLegaturaMm,
    decimal JocUsaMm,
    decimal RetragerePolitaMm,
    decimal JocPolitaMobilaMm,
    decimal ReducereSpateMm,
    decimal PragBalama2Mm,
    decimal PragBalama3Mm,
    decimal PragBalama4Mm,
    decimal PragBalama5Mm,
    decimal LatimeUsaBalamaExtraMm,
    decimal BaraBlatMm,
    decimal BaraSocluMm,
    int PicioarePerCorp,
    decimal JocAdancimeGlisieraMm,
    decimal DeducereGlisieraBileMm,
    decimal AdaosLateralCutieMm,
    decimal ReducereInaltimeCutieMm,
    decimal InaltimeFrontMicMm,
    int SuportiSuspendarePerCorp,
    decimal ReducereHotaMm,
    decimal GolCuptorMm,
    decimal LatimeCorpCuptorMm);

public record CorpDto(
    Guid Id,
    Guid? MobilaId,
    string Nume,
    TipCorp? Tip,
    decimal? LatimeMm,
    decimal? InaltimeMm,
    decimal? AdancimeMm,
    int NrUsi,
    int NrPolitiFixe,
    int NrPolitiMobile,
    TipUsa? TipUsa,
    int NumarPiese,
    int NumarPieseModificate,
    int NrSertare = 0,
    int NrSertareMici = 0,
    decimal? InaltimeFrontMicMm = null,
    bool EsteHota = false,
    decimal? InaltimeMontareMm = null,
    decimal? InaltimeUsaJosMm = null,
    bool EsteCuptor = false,
    int? Perete = null,
    int Ordine = 0,
    Guid? MaterialFataId = null);

/// <summary>Cerere de creare (Id null) sau de editare a unui corp configurat.</summary>
public record SalveazaCorpRequest(
    Guid? Id,
    Guid ProiectId,
    Guid MobilaId,
    string Nume,
    TipCorp Tip,
    decimal LatimeMm,
    decimal InaltimeMm,
    decimal AdancimeMm,
    int NrUsi,
    int NrPolitiFixe,
    int NrPolitiMobile,
    TipUsa? TipUsa,
    int NrSertare = 0,
    int NrSertareMici = 0,
    decimal? InaltimeFrontMicMm = null,
    bool EsteHota = false,
    decimal? InaltimeMontareMm = null,
    decimal? InaltimeUsaJosMm = null,
    bool EsteCuptor = false,
    int? Perete = null,
    Guid? MaterialFataId = null);

public record RezultatCorp(
    Guid? CorpId,
    int PieseGenerate,
    IReadOnlyList<string> Erori,
    IReadOnlyList<string> Avertismente)
{
    public bool Succes => Erori.Count == 0;
}

/// <summary>Necesar de componentă calculat din corpuri (înainte de preț), pentru oferta automată.</summary>
public record LinieNecesar(
    Guid? ProdusId,
    TipComponenta Tip,
    string Descriere,
    decimal Cantitate,
    string? Nota);
