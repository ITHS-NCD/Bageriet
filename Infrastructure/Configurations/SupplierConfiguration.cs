using Core.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Infrastructure.Configurations;

public class SupplierConfiguration : IEntityTypeConfiguration<Supplier>
{
    public void Configure(EntityTypeBuilder<Supplier> builder)
    {
        builder.ToTable("suppliers");

        builder.Property(n => n.SupplierName)
            .HasColumnName("supplierName")
            .HasColumnType("VARCHAR(80)")
            .IsRequired();

        builder.Property(i => i.Id)
            .HasColumnName("id");
    }
}
