using Microsoft.AspNetCore.Mvc;
using SmartAdmin.Repositories.Interfaces;
using SmartAdmin.ViewModels;

namespace SmartAdmin.Controllers;

public class BlogController(IUnitOfWork uow) : Controller
{
    public async Task<IActionResult> Index(int? categoryId, string? q, int page = 1)
    {
        int pageSize = 9;
        var articles = (await uow.Articles.FindAsync(a => a.IsPublished)).OrderByDescending(a => a.PublishedAt).ToList();

        if (categoryId.HasValue) articles = articles.Where(a => a.CategoryId == categoryId).ToList();
        if (!string.IsNullOrWhiteSpace(q))
            articles = articles.Where(a => a.TitleAr.Contains(q) || a.TitleFr.Contains(q, StringComparison.OrdinalIgnoreCase)).ToList();

        var vm = new BlogIndexViewModel
        {
            Articles = articles.Skip((page - 1) * pageSize).Take(pageSize),
            FeaturedArticles = articles.Where(a => a.IsFeatured).Take(3),
            Categories = await uow.ArticleCategories.GetAllAsync(),
            SelectedCategoryId = categoryId,
            SearchQuery = q,
            TotalCount = articles.Count,
            Page = page,
            PageSize = pageSize
        };
        return View(vm);
    }

    public async Task<IActionResult> Article(string slug)
    {
        var article = await uow.Articles.FirstOrDefaultAsync(a => a.Slug == slug && a.IsPublished);
        if (article == null) return NotFound();

        article.ViewsCount++;
        uow.Articles.Update(article);
        await uow.SaveChangesAsync();

        var related = (await uow.Articles.FindAsync(a => a.IsPublished && a.CategoryId == article.CategoryId && a.Id != article.Id))
                       .OrderByDescending(a => a.PublishedAt).Take(3);

        return View(new ArticleDetailsViewModel { Article = article, RelatedArticles = related });
    }
}
