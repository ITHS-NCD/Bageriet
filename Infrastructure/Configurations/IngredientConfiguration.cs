using Core.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Infrastructure.Configurations;

public class IngredientConfiguration : IEntityTypeConfiguration<Ingredient>
{
    public void Configure(EntityTypeBuilder<Ingredient> builder)
    {
        builder.ToTable("ingredients");

        builder.Property(n => n.IngredientName)
            .HasColumnName("ingredientName")
            .HasMaxLength(40)
            .IsRequired();

        builder.Property(i => i.Id)
            .HasColumnName("id");

        builder.Property(n => n.ItemNumber)
            .HasColumnName("itemNumber")
            .HasMaxLength(15)
            .IsRequired();
        builder.HasIndex(x => x.ItemNumber).IsUnique();

        builder.Property(p => p.KgPrice)
            .HasColumnName("kgprice")
            .HasPrecision(18, 2);

        builder.Property(s => s.SupplierId)
                .HasColumnName("supplierId");

        builder.HasOne(x => x.Supplier)
            .WithMany(x => x.Ingredients)
            .OnDelete(DeleteBehavior.SetNull);

        builder.ToTable(x => x.HasCheckConstraint(
            "CK_IngredientPrice_NonNegative",
            "kgprice >= 0"
        ));
    }
}
