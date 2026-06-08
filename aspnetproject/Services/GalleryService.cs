using GalleryApp.Models;

namespace GalleryApp.Services;

public class GalleryService
{
    private readonly object _lock = new();
    private readonly List<GalleryImage> _images = new();
    private int _nextId = 1;

    public GalleryService()
    {
        Add(new GalleryImage
        {
            Name = "Fluffy",
            Description = "A beautiful white cat",
            Category = "White Cats",
            Url = "https://hips.hearstapps.com/hmg-prod/images/white-cat-breeds-kitten-in-grass-67bf648a54a3b.jpg?crop=1.00xw:0.752xh;0,0.147xh&resize=1800:*"
        });

        Add(new GalleryImage
        {
            Name = "Shadow",
            Description = "Small tiger cat with striking stripes",
            Category = "Tiger Cats",
            Url = "https://www.purina.co.uk/sites/default/files/styles/ttt_image_original/public/2020-11/Top-5-Cats-That-Look-Like-Tigers-Leopards-and-OtherHERO.webp?itok=R9FTW07N"
        });

        Add(new GalleryImage
        {
            Name = "Lora",
            Description = "Adorable bread.",
            Category = "Orange Cats",
            Url = "https://images.unsplash.com/photo-1519052537078-e6302a4968d4?w=400&h=300&fit=crop"
        });

        Add(new GalleryImage
        {
            Name = "Luna",
            Description = "Sleepy white cat on the floor",
            Category = "White Cats",
            Url = "https://images.pexels.com/photos/10891007/pexels-photo-10891007.jpeg"
        });

        Add(new GalleryImage
        {
            Name = "The Killer",
            Description = "Cat meowing for food with knife",
            Category = "Colorful Cats",
            Url = "https://encrypted-tbn0.gstatic.com/images?q=tbn:ANd9GcSf8RTqAtrCA62JwdXfVg4JwSuGrNJ9IzTPug&s"
        });
    }

    public List<GalleryImage> GetAll()
    {
        lock (_lock)
        {
            return _images.Select(Clone).ToList();
        }
    }

    public GalleryImage? GetById(int id)
    {
        lock (_lock)
        {
            var image = _images.FirstOrDefault(i => i.Id == id);
            return image is null ? null : Clone(image);
        }
    }

    public GalleryImage Add(GalleryImage image)
    {
        lock (_lock)
        {
            image.Id = _nextId++;
            _images.Add(Clone(image));
            return Clone(image);
        }
    }

    public bool Delete(int id)
    {
        lock (_lock)
        {
            var image = _images.FirstOrDefault(i => i.Id == id);
            if (image == null)
            {
                return false;
            }

            _images.Remove(image);
            return true;
        }
    }

    public bool Update(GalleryImage updatedImage)
    {
        lock (_lock)
        {
            var existing = _images.FirstOrDefault(i => i.Id == updatedImage.Id);
            if (existing == null)
            {
                return false;
            }

            existing.Name = updatedImage.Name;
            existing.Description = updatedImage.Description;
            existing.Category = updatedImage.Category;
            existing.Url = updatedImage.Url;
            return true;
        }
    }

    private static GalleryImage Clone(GalleryImage image)
    {
        return new GalleryImage
        {
            Id = image.Id,
            Name = image.Name,
            Description = image.Description,
            Category = image.Category,
            Url = image.Url
        };
    }
}
