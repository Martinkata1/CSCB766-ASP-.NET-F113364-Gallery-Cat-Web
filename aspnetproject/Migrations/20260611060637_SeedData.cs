using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace GalleryApp.Migrations
{
    /// <inheritdoc />
    public partial class SeedData : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                table: "GalleryImages",
                columns: new[] { "Id", "Category", "Description", "Name", "Url" },
                values: new object[,]
                {
                    { 1, "White Cats", "A beautiful white cat", "Fluffy", "https://hips.hearstapps.com/hmg-prod/images/white-cat-breeds-kitten-in-grass-67bf648a54a3b.jpg?crop=1.00xw:0.752xh;0,0.147xh&resize=1800:*" },
                    { 2, "Tiger Cats", "Small tiger cat with striking stripes", "Shadow", "https://www.purina.co.uk/sites/default/files/styles/ttt_image_original/public/2020-11/Top-5-Cats-That-Look-Like-Tigers-Leopards-and-OtherHERO.webp?itok=R9FTW07N" },
                    { 3, "Orange Cats", "Adorable bread.", "Lora", "https://images.unsplash.com/photo-1519052537078-e6302a4968d4?w=400&h=300&fit=crop" },
                    { 4, "White Cats", "Sleepy white cat on the floor", "Luna", "https://images.pexels.com/photos/10891007/pexels-photo-10891007.jpeg" },
                    { 5, "Colorful Cats", "Cat meowing for food with knife", "The Killer", "https://encrypted-tbn0.gstatic.com/images?q=tbn:ANd9GcSf8RTqAtrCA62JwdXfVg4JwSuGrNJ9IzTPug&s" }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "GalleryImages",
                keyColumn: "Id",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "GalleryImages",
                keyColumn: "Id",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "GalleryImages",
                keyColumn: "Id",
                keyValue: 3);

            migrationBuilder.DeleteData(
                table: "GalleryImages",
                keyColumn: "Id",
                keyValue: 4);

            migrationBuilder.DeleteData(
                table: "GalleryImages",
                keyColumn: "Id",
                keyValue: 5);
        }
    }
}
