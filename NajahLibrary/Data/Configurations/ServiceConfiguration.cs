using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SmartAdmin.Domain.Entities;

namespace SmartAdmin.Data.Configurations;

public class ServiceConfiguration : IEntityTypeConfiguration<Service>
{
    public void Configure(EntityTypeBuilder<Service> b)
    {
        b.ToTable("Services");
        b.HasKey(x => x.Id);
        b.Property(x => x.NameAr).HasMaxLength(300).IsRequired();
        b.Property(x => x.NameFr).HasMaxLength(300).IsRequired();
        b.Property(x => x.Price).HasColumnType("decimal(10,2)");
        b.Property(x => x.DiscountedPrice).HasColumnType("decimal(10,2)");
        b.Property(x => x.AverageRating).HasColumnType("float");
        b.HasOne(x => x.Category)
            .WithMany(c => c.Services)
            .HasForeignKey(x => x.CategoryId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
