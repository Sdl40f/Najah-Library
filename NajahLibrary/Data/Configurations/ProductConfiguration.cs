using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SmartAdmin.Domain.Entities;

namespace SmartAdmin.Data.Configurations;

public class ProductConfiguration : IEntityTypeConfiguration<Product>
{
    public void Configure(EntityTypeBuilder<Product> builder)
    {
        builder.ToTable("Products");
        builder.HasKey(x => x.Id);
        builder.Property(x => x.NameAr).HasMaxLength(300).IsRequired();
        builder.Property(x => x.NameFr).HasMaxLength(300).IsRequired();
        builder.Property(x => x.Price).HasColumnType("decimal(10,2)");
        builder.Property(x => x.DiscountedPrice).HasColumnType("decimal(10,2)");
        builder.Property(x => x.Brand).HasMaxLength(100);
        builder.Property(x => x.ImageUrl).HasMaxLength(600);

        builder.HasOne(x => x.Category)
               .WithMany(c => c.Products)
               .HasForeignKey(x => x.CategoryId)
               .OnDelete(DeleteBehavior.Restrict);

        builder.Ignore(x => x.EffectivePrice);
        builder.Ignore(x => x.HasDiscount);
        builder.Ignore(x => x.DiscountPercent);
    }
}
