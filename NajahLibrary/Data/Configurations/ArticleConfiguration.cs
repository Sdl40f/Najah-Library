using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SmartAdmin.Domain.Entities;

namespace SmartAdmin.Data.Configurations;

public class ArticleConfiguration : IEntityTypeConfiguration<Article>
{
    public void Configure(EntityTypeBuilder<Article> b)
    {
        b.ToTable("Articles");
        b.HasKey(x => x.Id);
        b.Property(x => x.TitleAr).HasMaxLength(500).IsRequired();
        b.Property(x => x.TitleFr).HasMaxLength(500).IsRequired();
        b.Property(x => x.Slug).HasMaxLength(500).IsRequired();
        b.HasIndex(x => x.Slug).IsUnique();
        b.HasOne(x => x.Category)
            .WithMany(c => c.Articles)
            .HasForeignKey(x => x.CategoryId)
            .OnDelete(DeleteBehavior.SetNull);
        b.HasOne(x => x.Author)
            .WithMany()
            .HasForeignKey(x => x.AuthorId)
            .OnDelete(DeleteBehavior.SetNull);
    }
}
