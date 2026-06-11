using GalleryApp.Models;
using GalleryApp.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace GalleryApp.Pages;

[Authorize]
public class DeleteModel : PageModel
{
    private readonly GalleryService _galleryService;

    public string? Message { get; set; }
    public List<GalleryImage> Images { get; set; } = new();
    public int SelectedCatId { get; set; }

    public DeleteModel(GalleryService galleryService)
    {
        _galleryService = galleryService;
    }

    public void OnGet(int? catId)
    {
        Images = _galleryService.GetAll();
        SelectedCatId = catId ?? 0;
    }

    public IActionResult OnPost(int catId)
    {
        if (catId <= 0)
        {
            Message = "Please select a cat to delete.";
            Images = _galleryService.GetAll();
            return Page();
        }

        if (_galleryService.Delete(catId))
        {
            Message = "Cat has been deleted successfully!";
        }
        else
        {
            Message = "Cat not found. Please select a valid cat.";
        }

        Images = _galleryService.GetAll();
        return Page();
    }
}
