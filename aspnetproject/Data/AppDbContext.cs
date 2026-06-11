using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using GalleryApp.Models;

namespace GalleryApp.Data
{
    public class AppDbContext : IdentityDbContext<ApplicationUser>
    {
        public AppDbContext(DbContextOptions<AppDbContext> options)
            : base(options) { }

        public DbSet<GalleryImage> GalleryImages { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<GalleryImage>().HasData(
                new GalleryImage { Id = 1, Name = "Fluffy", Description = "A beautiful white cat", Category = "White Cats", Url = "https://hips.hearstapps.com/hmg-prod/images/white-cat-breeds-kitten-in-grass-67bf648a54a3b.jpg?crop=1.00xw:0.752xh;0,0.147xh&resize=1800:*" },
                new GalleryImage { Id = 2, Name = "Shadow", Description = "Small tiger cat with striking stripes", Category = "Tiger Cats", Url = "https://www.purina.co.uk/sites/default/files/styles/ttt_image_original/public/2020-11/Top-5-Cats-That-Look-Like-Tigers-Leopards-and-OtherHERO.webp?itok=R9FTW07N" },
                new GalleryImage { Id = 3, Name = "Lora", Description = "Adorable bread.", Category = "Orange Cats", Url = "https://images.unsplash.com/photo-1519052537078-e6302a4968d4?w=400&h=300&fit=crop" },
                new GalleryImage { Id = 4, Name = "Luna", Description = "Sleepy white cat on the floor", Category = "White Cats", Url = "https://images.pexels.com/photos/10891007/pexels-photo-10891007.jpeg" },
                new GalleryImage { Id = 5, Name = "The Killer", Description = "Cat meowing for food with knife", Category = "Colorful Cats", Url = "https://encrypted-tbn0.gstatic.com/images?q=tbn:ANd9GcSf8RTqAtrCA62JwdXfVg4JwSuGrNJ9IzTPug&s" }
            );
        }
    }
}