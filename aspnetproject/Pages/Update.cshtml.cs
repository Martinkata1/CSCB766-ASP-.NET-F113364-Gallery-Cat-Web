using GalleryApp.Models;
using GalleryApp.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace GalleryApp.Pages;

[Authorize]
public class UpdateModel : PageModel
{
    private readonly GalleryService _galleryService;

    public List<GalleryImage> Images { get; set; } = new();
    public GalleryImage? SelectedImage { get; set; }
    public string? Message { get; set; }

    public UpdateModel(GalleryService galleryService)
    {
        _galleryService = galleryService;
    }

    public void OnGet(int? id)
    {
        Images = _galleryService.GetAll();
        if (id.HasValue)
        {
            SelectedImage = _galleryService.GetById(id.Value);
        }
    }

    public IActionResult OnPost(int catId, string catName, string description, string category, string imageUrl)
    {
        Images = _galleryService.GetAll();

        if (catId <= 0 || string.IsNullOrEmpty(catName) || string.IsNullOrEmpty(description) ||
            string.IsNullOrEmpty(category) || string.IsNullOrEmpty(imageUrl))
        {
            Message = "Please select a cat and fill in all fields.";
            SelectedImage = _galleryService.GetById(catId);
            return Page();
        }

        var updated = new GalleryImage
        {
            Id = catId,
            Name = catName,
            Description = description,
            Category = category,
            Url = imageUrl
        };

        if (_galleryService.Update(updated))
        {
            Message = $"Cat '{catName}' has been updated successfully!";
            SelectedImage = _galleryService.GetById(catId);
        }
        else
        {
            Message = "Unable to update the selected cat.";
            SelectedImage = _galleryService.GetById(catId);
        }

        return Page();
    }
}
