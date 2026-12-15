using Core.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Infrastructure.Configuration;

public class SupplierConfiguration : IEntityTypeConfiguration<Supplier>
{
    public void Configure(EntityTypeBuilder<Supplier> builder)
    {
        builder.ToTable("suppliers");

        builder.HasKey(x => x.Id);

        builder.Property(x => x.Id).HasColumnName("id");

        builder
            .Property(x => x.SupplierName)
            .HasColumnName("suppliername")
            .HasMaxLength(50)
            .IsRequired();

        builder
            .Property(x => x.ContactPerson)
            .HasColumnName("contactperson")
            .HasMaxLength(80)
            .IsRequired();

        builder.Property(x => x.Phone).HasColumnName("phone").HasMaxLength(15).IsRequired();

        builder.Property(x => x.Email).HasColumnName("email").HasMaxLength(128).IsRequired();

        builder.Property(x => x.AddressId).HasColumnName("address_id");

        builder
            .HasOne(x => x.Address)
            .WithMany(x => x.Suppliers)
            .HasForeignKey(x => x.AddressId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
