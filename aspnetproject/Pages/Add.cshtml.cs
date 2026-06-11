using GalleryApp.Models;
using GalleryApp.Services;

using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace GalleryApp.Pages;

[Authorize]
public class AddModel : PageModel
{
    private readonly GalleryService _galleryService;

    public string? Message { get; set; }

    public AddModel(GalleryService galleryService)
    {
        _galleryService = galleryService;
    }

    public void OnGet()
    {
    }

    public IActionResult OnPost(string catName, string description, string category, string imageUrl)
    {
        if (string.IsNullOrEmpty(catName) || string.IsNullOrEmpty(description) ||
            string.IsNullOrEmpty(category) || string.IsNullOrEmpty(imageUrl))
        {
            Message = "Please fill in all fields";
            return Page();
        }

        _galleryService.Add(new GalleryImage
        {
            Name = catName,
            Description = description,
            Category = category,
            Url = imageUrl
        });

        Message = $"Cat '{catName}' has been added successfully!";
        ModelState.Clear();
        return Page();
    }
}
