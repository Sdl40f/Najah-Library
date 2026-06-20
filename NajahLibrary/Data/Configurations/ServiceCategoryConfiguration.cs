using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SmartAdmin.Domain.Entities;

namespace SmartAdmin.Data.Configurations;

public class ServiceCategoryConfiguration : IEntityTypeConfiguration<ServiceCategory>
{
    public void Configure(EntityTypeBuilder<ServiceCategory> b)
    {
        b.ToTable("ServiceCategories");
        b.HasKey(x => x.Id);
        b.Property(x => x.NameAr).HasMaxLength(200).IsRequired();
        b.Property(x => x.NameFr).HasMaxLength(200).IsRequired();
        b.Property(x => x.IconClass).HasMaxLength(100);
        b.Property(x => x.ColorHex).HasMaxLength(20);
        b.Property(x => x.ImageUrl).HasMaxLength(500);
    }
}
