using Core.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Infrastructure.Configurations;

public class PostalCodeConfiguration : IEntityTypeConfiguration<PostalCode>
{
    public void Configure(EntityTypeBuilder<PostalCode> builder)
    {
        builder.ToTable("postalCodes");

        builder.Property(x => x.Id)
            .HasColumnName("id");

        builder.Property(x => x.Code)
            .HasColumnName("code")
            .HasMaxLength(6)
            .IsRequired();
        builder.HasIndex(x => x.Code).IsUnique();

        builder.Property(x => x.CityId)
            .HasColumnName("cityId");

        // builder.HasOne(x => x.City)
        //         .WithMany(c => c.PostalCodes)
        //         .HasForeignKey(x => x.CityId)
        //         .OnDelete(DeleteBehavior.Restrict);
    }
}
