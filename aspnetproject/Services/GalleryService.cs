using GalleryApp.Data;
using GalleryApp.Models;

namespace GalleryApp.Services;

public class GalleryService
{
    private readonly AppDbContext _db;

    public GalleryService(AppDbContext db)
    {
        _db = db;
    }

    public List<GalleryImage> GetAll()
    {
        return _db.GalleryImages.ToList();
    }

    public GalleryImage? GetById(int id)
    {
        return _db.GalleryImages.Find(id);
    }

    public GalleryImage Add(GalleryImage image)
    {
        _db.GalleryImages.Add(image);
        _db.SaveChanges();
        return image;
    }

    public bool Delete(int id)
    {
        var image = _db.GalleryImages.Find(id);
        if (image == null) return false;

        _db.GalleryImages.Remove(image);
        _db.SaveChanges();
        return true;
    }

    public bool Update(GalleryImage updatedImage)
    {
        var existing = _db.GalleryImages.Find(updatedImage.Id);
        if (existing == null) return false;

        existing.Name = updatedImage.Name;
        existing.Description = updatedImage.Description;
        existing.Category = updatedImage.Category;
        existing.Url = updatedImage.Url;
        _db.SaveChanges();
        return true;
    }
}