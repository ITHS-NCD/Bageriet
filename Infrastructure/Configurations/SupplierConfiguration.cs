using System.Security.Cryptography.X509Certificates;
using Core.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Infrastructure.Configurations;

public class SupplierConfiguration : IEntityTypeConfiguration<Supplier>
{
    public void Configure(EntityTypeBuilder<Supplier> builder)
    {
        builder.ToTable("suppliers");

        builder.Property(x => x.Id)
            .HasColumnName("id");

        builder.Property(n => n.SupplierName)
            .HasColumnName("supplierName")
            .HasColumnType("VARCHAR(80)")
            .IsRequired();
        builder.HasIndex(x => x.SupplierName).IsUnique();

        builder.Property(i => i.Id)
            .HasColumnName("id");

        builder.Property(x => x.ContactPersonId)
            .HasColumnName("contactPersonId");

        builder.Property(x => x.AddressId)
            .HasColumnName("addressId");

        // builder.HasOne(x => x.ContactPerson)
        //         .WithOne()
        //         .HasForeignKey<Supplier>(x => x.ContactPersonId)
        //         .OnDelete(DeleteBehavior.Restrict);

        // builder.HasOne(x => x.Address)
        //         .WithOne()
        //         .HasForeignKey<Supplier>(x => x.AddressId)
        //         .OnDelete(DeleteBehavior.Restrict);
    }
}
