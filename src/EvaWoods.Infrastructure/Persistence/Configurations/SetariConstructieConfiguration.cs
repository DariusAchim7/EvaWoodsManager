using EvaWoods.Domain.Piese;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace EvaWoods.Infrastructure.Persistence.Configurations;

public class SetariConstructieConfiguration : IEntityTypeConfiguration<SetariConstructie>
{
    public void Configure(EntityTypeBuilder<SetariConstructie> builder)
    {
        builder.ToTable("SetariConstructie");
        builder.HasKey(s => s.Id);

        builder.Property(s => s.GrosimePalMm).HasColumnType("numeric(6,2)");
        builder.Property(s => s.InaltimeBlatMm).HasColumnType("numeric(6,2)");
        builder.Property(s => s.LatimeLegaturaMm).HasColumnType("numeric(6,2)");
        builder.Property(s => s.JocUsaMm).HasColumnType("numeric(6,2)");
        builder.Property(s => s.RetragerePolitaMm).HasColumnType("numeric(6,2)");
        builder.Property(s => s.JocPolitaMobilaMm).HasColumnType("numeric(6,2)");
        builder.Property(s => s.ReducereSpateMm).HasColumnType("numeric(6,2)");

        // Valorile implicite ajung și în rândurile existente la migrare.
        builder.Property(s => s.PragBalama2Mm).HasColumnType("numeric(8,2)").HasDefaultValue(900m);
        builder.Property(s => s.PragBalama3Mm).HasColumnType("numeric(8,2)").HasDefaultValue(1600m);
        builder.Property(s => s.PragBalama4Mm).HasColumnType("numeric(8,2)").HasDefaultValue(2000m);
        builder.Property(s => s.PragBalama5Mm).HasColumnType("numeric(8,2)").HasDefaultValue(2400m);
        builder.Property(s => s.LatimeUsaBalamaExtraMm).HasColumnType("numeric(8,2)").HasDefaultValue(600m);
        builder.Property(s => s.BaraBlatMm).HasColumnType("numeric(8,2)").HasDefaultValue(4100m);
        builder.Property(s => s.BaraSocluMm).HasColumnType("numeric(8,2)").HasDefaultValue(4000m);
        builder.Property(s => s.PicioarePerCorp).HasDefaultValue(4);

        builder.Property(s => s.JocAdancimeGlisieraMm).HasColumnType("numeric(6,2)").HasDefaultValue(5m);
        builder.Property(s => s.DeducereGlisieraBileMm).HasColumnType("numeric(6,2)").HasDefaultValue(26m);
        builder.Property(s => s.AdaosLateralCutieMm).HasColumnType("numeric(6,2)").HasDefaultValue(3m);
        builder.Property(s => s.ReducereInaltimeCutieMm).HasColumnType("numeric(6,2)").HasDefaultValue(40m);
        builder.Property(s => s.InaltimeFrontMicMm).HasColumnType("numeric(6,2)").HasDefaultValue(160m);

        builder.Property(s => s.SuportiSuspendarePerCorp).HasDefaultValue(2);
        builder.Property(s => s.ReducereHotaMm).HasColumnType("numeric(6,2)").HasDefaultValue(45m);
        builder.Property(s => s.GolCuptorMm).HasColumnType("numeric(6,2)").HasDefaultValue(590m);
        builder.Property(s => s.LatimeCorpCuptorMm).HasColumnType("numeric(6,2)").HasDefaultValue(600m);
    }
}
