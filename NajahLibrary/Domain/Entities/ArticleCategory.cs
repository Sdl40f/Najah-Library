namespace SmartAdmin.Domain.Entities;

public class ArticleCategory
{
    public int Id { get; set; }
    public string NameAr { get; set; } = string.Empty;
    public string NameFr { get; set; } = string.Empty;
    public string Slug { get; set; } = string.Empty;
    public string? ColorHex { get; set; }
    public bool IsActive { get; set; } = true;

    public ICollection<Article> Articles { get; set; } = [];
}
