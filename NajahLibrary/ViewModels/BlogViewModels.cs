using SmartAdmin.Domain.Entities;

namespace SmartAdmin.ViewModels;

public class BlogIndexViewModel
{
    public IEnumerable<Article> Articles { get; set; } = [];
    public IEnumerable<Article> FeaturedArticles { get; set; } = [];
    public IEnumerable<ArticleCategory> Categories { get; set; } = [];
    public int? SelectedCategoryId { get; set; }
    public string? SearchQuery { get; set; }
    public int TotalCount { get; set; }
    public int Page { get; set; } = 1;
    public int PageSize { get; set; } = 9;
}

public class ArticleDetailsViewModel
{
    public Article Article { get; set; } = null!;
    public IEnumerable<Article> RelatedArticles { get; set; } = [];
}
