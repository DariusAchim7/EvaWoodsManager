namespace EvaWoods.Domain.Piese;

/// <summary>Tipul de construcție al unui corp. Se completează pe măsură ce adăugăm tipuri.</summary>
public enum TipCorp
{
    Inferior,

    /// <summary>Corp inferior cu sertare (cutie PAL pe glisiere cu bile), fără uși și polițe.</summary>
    Sertare,

    /// <summary>Corp suspendat: inferioară și superioară între laterale, fără soclu și blat.</summary>
    Suspendat,

    /// <summary>Coloană: pe picioare și soclu, fără blat; uși împărțite pe înălțime.</summary>
    Coloana,

    /// <summary>Loc pentru mașina de spălat vase: doar o superioară sub blat.</summary>
    MasinaVase
}

public enum TipUsa
{
    Aplicata,
    SemiAplicata,
    Incastrata
}

/// <summary>Rolul unei piese generate dintr-un corp.</summary>
public enum RolPiesa
{
    Baza,
    Lateral,
    Legatura,
    Spate,
    Polita,
    Usa,
    Front,
    Soclu,
    Cutie,
    FundSertar,
    Superioara
}
