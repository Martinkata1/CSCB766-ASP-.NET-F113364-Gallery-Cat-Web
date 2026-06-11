using GalleryApp.Models;
using GalleryApp.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace GalleryApp.Pages;

public class GalleryModel : PageModel
{
    private readonly GalleryService _galleryService;

    public List<GalleryImage> Images { get; set; } = new();

    [BindProperty(SupportsGet = true)]
    public string? SearchQuery { get; set; }

    public GalleryModel(GalleryService galleryService)
    {
        _galleryService = galleryService;
    }

    public void OnGet()
    {
        var all = _galleryService.GetAll();

        if (!string.IsNullOrWhiteSpace(SearchQuery))
        {
            var query = SearchQuery.ToLower();
            Images = all.Where(i =>
                i.Name.ToLower().Contains(query) ||
                i.Description.ToLower().Contains(query) ||
                i.Category.ToLower().Contains(query)
            ).ToList();
        }
        else
        {
            Images = all;
        }
    }
}