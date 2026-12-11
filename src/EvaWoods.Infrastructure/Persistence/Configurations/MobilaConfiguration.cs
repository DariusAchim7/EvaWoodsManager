using EvaWoods.Domain.Piese;
using EvaWoods.Domain.Produse;
using EvaWoods.Domain.Proiecte;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace EvaWoods.Infrastructure.Persistence.Configurations;

public class MobilaConfiguration : IEntityTypeConfiguration<Mobila>
{
    public void Configure(EntityTypeBuilder<Mobila> builder)
    {
        builder.ToTable("Mobile");
        builder.HasKey(m => m.Id);
        builder.Property(m => m.Nume).HasMaxLength(150).IsRequired();
        builder.Property(m => m.TipUsaImplicit).HasConversion<string>().HasMaxLength(20);

        builder.HasOne<Proiect>()
            .WithMany()
            .HasForeignKey(m => m.ProiectId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasOne<Produs>().WithMany().HasForeignKey(m => m.MaterialCorpId).OnDelete(DeleteBehavior.SetNull);
        builder.HasOne<Produs>().WithMany().HasForeignKey(m => m.CantCorpId).OnDelete(DeleteBehavior.SetNull);
        builder.HasOne<Produs>().WithMany().HasForeignKey(m => m.MaterialSpateId).OnDelete(DeleteBehavior.SetNull);
        builder.HasOne<Produs>().WithMany().HasForeignKey(m => m.MaterialFataId).OnDelete(DeleteBehavior.SetNull);
        builder.HasOne<Produs>().WithMany().HasForeignKey(m => m.CantFataId).OnDelete(DeleteBehavior.SetNull);
        builder.HasOne<Produs>().WithMany().HasForeignKey(m => m.BalamaProdusId).OnDelete(DeleteBehavior.SetNull);
        builder.HasOne<Produs>().WithMany().HasForeignKey(m => m.ManerProdusId).OnDelete(DeleteBehavior.SetNull);
        builder.HasOne<Produs>().WithMany().HasForeignKey(m => m.PiciorProdusId).OnDelete(DeleteBehavior.SetNull);
        builder.HasOne<Produs>().WithMany().HasForeignKey(m => m.BlatProdusId).OnDelete(DeleteBehavior.SetNull);
        builder.HasOne<Produs>().WithMany().HasForeignKey(m => m.SocluPlasticProdusId).OnDelete(DeleteBehavior.SetNull);
        builder.HasOne<Produs>().WithMany().HasForeignKey(m => m.GlisieraProdusId).OnDelete(DeleteBehavior.SetNull);
        builder.HasOne<Produs>().WithMany().HasForeignKey(m => m.SuportSuspendareProdusId).OnDelete(DeleteBehavior.SetNull);

        builder.Property(m => m.LungimeCameraMm).HasColumnType("numeric(10,2)");
        builder.Property(m => m.LatimeCameraMm).HasColumnType("numeric(10,2)");
        builder.Property(m => m.InaltimeCameraMm).HasColumnType("numeric(10,2)");
        builder.HasOne<Produs>().WithMany().HasForeignKey(m => m.MaterialFundSertarId).OnDelete(DeleteBehavior.SetNull);
    }
}
