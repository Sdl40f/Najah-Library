using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SmartAdmin.Domain.Entities;

namespace SmartAdmin.Data.Configurations;

public class ProductCategoryConfiguration : IEntityTypeConfiguration<ProductCategory>
{
    public void Configure(EntityTypeBuilder<ProductCategory> builder)
    {
        builder.ToTable("ProductCategories");
        builder.HasKey(x => x.Id);
        builder.Property(x => x.NameAr).HasMaxLength(150).IsRequired();
        builder.Property(x => x.NameFr).HasMaxLength(150).IsRequired();
        builder.Property(x => x.IconClass).HasMaxLength(100);
        builder.Property(x => x.ColorHex).HasMaxLength(20);
        builder.Property(x => x.ImageUrl).HasMaxLength(500);
    }
}
