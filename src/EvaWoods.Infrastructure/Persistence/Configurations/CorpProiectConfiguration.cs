using EvaWoods.Domain.Piese;
using EvaWoods.Domain.Proiecte;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace EvaWoods.Infrastructure.Persistence.Configurations;

public class CorpProiectConfiguration : IEntityTypeConfiguration<CorpProiect>
{
    public void Configure(EntityTypeBuilder<CorpProiect> builder)
    {
        builder.ToTable("CorpuriProiect");
        builder.HasKey(c => c.Id);
        builder.Property(c => c.Nume).HasMaxLength(150).IsRequired();

        builder.Property(c => c.Tip).HasConversion<string>().HasMaxLength(30);
        builder.Property(c => c.TipUsa).HasConversion<string>().HasMaxLength(20);
        builder.Property(c => c.LatimeMm).HasColumnType("numeric(10,2)");
        builder.Property(c => c.InaltimeMm).HasColumnType("numeric(10,2)");
        builder.Property(c => c.AdancimeMm).HasColumnType("numeric(10,2)");
        builder.Property(c => c.InaltimeFrontMicMm).HasColumnType("numeric(10,2)");
        builder.Property(c => c.InaltimeMontareMm).HasColumnType("numeric(10,2)");
        builder.Property(c => c.InaltimeUsaJosMm).HasColumnType("numeric(10,2)");
        builder.HasOne<EvaWoods.Domain.Produse.Produs>().WithMany().HasForeignKey(c => c.MaterialFataId).OnDelete(DeleteBehavior.SetNull);

        builder.HasOne<Proiect>()
            .WithMany()
            .HasForeignKey(c => c.ProiectId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasOne<Mobila>()
            .WithMany()
            .HasForeignKey(c => c.MobilaId)
            .OnDelete(DeleteBehavior.SetNull);
    }
}
