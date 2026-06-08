using GalleryApp.Models;
using GalleryApp.Services;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace GalleryApp.Pages;

public class GalleryModel : PageModel
{
    private readonly GalleryService _galleryService;

    public List<GalleryImage> Images { get; set; } = new();

    public GalleryModel(GalleryService galleryService)
    {
        _galleryService = galleryService;
    }

    public void OnGet()
    {
        Images = _galleryService.GetAll();
    }
}
