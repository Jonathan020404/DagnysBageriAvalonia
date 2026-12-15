using Core.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Infrastructure.Configuration;

public class AddressConfiguration : IEntityTypeConfiguration<Address>
{
    public void Configure(EntityTypeBuilder<Address> builder)
    {
        builder.ToTable("addresses");

        builder.HasKey(x => x.Id);

        builder.Property(x => x.Id).HasColumnName("id");

        builder
            .Property(x => x.AddressLine)
            .HasColumnName("addressline")
            .HasMaxLength(80)
            .IsRequired();

        builder.Property(x => x.PostalCodeId).HasColumnName("postalcode_id");

        builder
            .HasOne(x => x.PostalCode)
            .WithMany(x => x.Addresses)
            .HasForeignKey(x => x.PostalCodeId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
