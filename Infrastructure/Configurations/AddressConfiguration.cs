using Core.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Infrastructure.Configurations;

public class AddressConfiguration : IEntityTypeConfiguration<Address>
{
    public void Configure(EntityTypeBuilder<Address> builder)
    {
        builder.ToTable("addresses");

        builder.Property(x => x.Id)
            .HasColumnName("id");

        builder.Property(x => x.AddressLine)
            .HasColumnName("addressLine")
            .HasMaxLength(60)
            .IsRequired();

        builder.Property(x => x.PostalCodeId)
            .HasColumnName("postalCodeId");

        // builder.HasOne(x => x.PostalCode)
        //         .WithMany(x => x.Addresses)
        //         .HasForeignKey(x => x.PostalCodeId)
        //         .OnDelete(DeleteBehavior.Restrict);
    }
}
