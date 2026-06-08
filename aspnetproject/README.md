# Gallery App - ASP.NET Core C# Project

A simple cat gallery web application built with ASP.NET Core and C#.

## Features

- Responsive gallery layout using CSS Grid
- Card-based design with hover effects
- Sample cat gallery data
- Built with Razor Pages
- Mobile-friendly interface

## Project Structure

```
├── Pages/
│   ├── Gallery.cshtml          # Gallery page view
│   ├── Gallery.cshtml.cs       # Gallery page model with sample data
│   ├── Index.cshtml            # Home page
│   ├── Index.cshtml.cs         # Home page model
│   └── ...
├── wwwroot/                    # Static files (CSS, JS, images)
├── GalleryApp.csproj           # Project file
├── Program.cs                  # Application startup configuration
└── appsettings.json            # Application settings
```

## Getting Started

### Prerequisites

- .NET 8.0 or higher
- Visual Studio Code or Visual Studio

### Running the Application

1. Restore dependencies:
   ```bash
   dotnet restore
   ```

2. Build the project:
   ```bash
   dotnet build
   ```

3. Run the application:
   ```bash
   dotnet run
   ```

4. Open your browser and navigate to:
   ```
   http://localhost:5042
   ```
   Or just click on terminal first link you see, starting http://localhost.. and just click with ctrl + mouse left button

5. Navigate to `/Gallery` to view the cat gallery

## Accessing the Gallery

Once the application is running, visit:
- Home page: `http://localhost:5042`
- Gallery: `http://localhost:5042/gallery`

## Customization

### Add More Images

Edit `Pages/Gallery.cshtml.cs` and add more `GalleryImage` objects to the `Images` list:

```csharp
new GalleryImage 
{ 
    Name = "Your Cat Name", 
    Description = "Description here",
    Category = "Category",
    Url = "Image URL here"
}
```

### Styling

Modify the CSS in `Pages/Gallery.cshtml` to customize the gallery appearance.

## Technologies Used

- **Framework**: ASP.NET Core 8.0
- **Language**: C#
- **UI**: Razor Pages with HTML/CSS
- **Styling**: Bootstrap (default)

## License

This project is open source and available under the Apache-2.0 license.
