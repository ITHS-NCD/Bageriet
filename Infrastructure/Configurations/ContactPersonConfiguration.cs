using Core.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Infrastructure.Configurations;

public class ContactPersonConfiguration : IEntityTypeConfiguration<ContactPerson>
{
    public void Configure(EntityTypeBuilder<ContactPerson> builder)
    {
        builder.ToTable("contactPersons");

        builder.Property(x => x.Id)
            .HasColumnName("id");

        builder.Property(x => x.FirstName)
            .HasColumnName("firstName")
            .HasMaxLength(20)
            .IsRequired();

        builder.Property(x => x.LastName)
            .HasColumnName("lastName")
            .HasMaxLength(80)
            .IsRequired();

        builder.Property(x => x.Email)
            .HasColumnName("email")
            .HasMaxLength(128)
            .IsRequired();
        builder.HasIndex(x => x.Email).IsUnique();

        builder.Property(x => x.Phone)
            .HasColumnName("phone")
            .HasMaxLength(15)
            .IsRequired();

        builder.Property(x => x.AddressId)
            .HasColumnName("addressId");
    }
}
