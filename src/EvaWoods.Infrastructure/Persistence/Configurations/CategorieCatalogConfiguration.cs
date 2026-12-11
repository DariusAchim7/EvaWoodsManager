using EvaWoods.Domain.Produse;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace EvaWoods.Infrastructure.Persistence.Configurations;

public class CategorieCatalogConfiguration : IEntityTypeConfiguration<CategorieCatalog>
{
    public void Configure(EntityTypeBuilder<CategorieCatalog> builder)
    {
        builder.ToTable("CategoriiCatalog");
        builder.HasKey(c => c.Id);

        builder.Property(c => c.Nume).HasMaxLength(100).IsRequired();
        builder.Property(c => c.Formular).HasConversion<string>().HasMaxLength(20);

        builder.HasOne<Produs>().WithMany().HasForeignKey(c => c.ServiciuAsociatId).OnDelete(DeleteBehavior.SetNull);
        builder.HasIndex(c => c.Nume).IsUnique();
    }
}
