namespace SmartAdmin.Domain.Entities;

public class Article
{
    public int Id { get; set; }
    public int? CategoryId { get; set; }
    public string TitleAr { get; set; } = string.Empty;
    public string TitleFr { get; set; } = string.Empty;
    public string Slug { get; set; } = string.Empty;
    public string? SummaryAr { get; set; }
    public string? SummaryFr { get; set; }
    public string ContentAr { get; set; } = string.Empty;
    public string ContentFr { get; set; } = string.Empty;
    public string? ImageUrl { get; set; }
    public string? AuthorId { get; set; }
    public bool IsPublished { get; set; } = true;
    public bool IsFeatured { get; set; }
    public int ViewsCount { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime? PublishedAt { get; set; }
    public DateTime? UpdatedAt { get; set; }

    public ArticleCategory? Category { get; set; }
    public ApplicationUser? Author { get; set; }
}
