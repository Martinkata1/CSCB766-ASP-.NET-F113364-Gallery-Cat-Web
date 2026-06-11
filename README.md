# Gallery Cat Web — ASP.NET Core Project

A cat gallery web application built with ASP.NET Core, Razor Pages, Entity Framework Core and ASP.NET Core Identity.

## Features

- Responsive gallery layout with card-based design and hover effects
- Search functionality — search by name, description or category
- User registration and login system (ASP.NET Core Identity)
- Add, edit and delete cats (logged-in users only)
- MS SQL LocalDB database with Entity Framework Core
- Mobile-friendly interface

## Project Structure

```
├── Data/
│   └── AppDbContext.cs             # EF Core database context
├── Models/
│   ├── GalleryImage.cs             # Gallery image model
│   └── ApplicationUser.cs          # Identity user model
├── Pages/
│   ├── Gallery.cshtml              # Gallery page with search
│   ├── Gallery.cshtml.cs           # Gallery page model
│   ├── Add.cshtml                  # Add new cat (requires login)
│   ├── Update.cshtml               # Edit cat (requires login)
│   ├── Delete.cshtml               # Delete cat (requires login)
│   ├── Login.cshtml                # Login page
│   ├── Register.cshtml             # Registration page
│   ├── Logout.cshtml               # Logout handler
│   ├── Index.cshtml                # Home page
│   └── Shared/
│       └── _Layout.cshtml          # Shared layout with navigation
├── Services/
│   └── GalleryService.cs           # Database service layer
├── database/
│   └── init.sql                    # SQL script to initialize the database
├── Program.cs                      # Application startup and configuration
└── appsettings.json                # Application settings and connection string
```

## Getting Started

### Prerequisites

- .NET 10.0 or higher
- Visual Studio 2022 (recommended) or Visual Studio Code
- MS SQL Server Express / LocalDB (included with Visual Studio)

### NuGet Packages

Open **Package Manager Console** in Visual Studio and install:

```powershell
NuGet\Install-Package Microsoft.EntityFrameworkCore.SqlServer -Version 10.0.9
NuGet\Install-Package Microsoft.EntityFrameworkCore.Tools -Version 10.0.9
NuGet\Install-Package Microsoft.EntityFrameworkCore.Design -Version 10.0.9
NuGet\Install-Package Microsoft.AspNetCore.Identity.EntityFrameworkCore -Version 10.0.9
```

### Database Setup

1. Open **SQL Server Object Explorer** in Visual Studio
2. Connect to `(localdb)\MSSQLLocalDB`
3. Right-click on the server → **New Query**
4. Open and execute `database/init.sql`

Or run migrations directly:

```powershell
Update-Database
```

### Running the Application

1. Open `aspnetproject/GalleryApp.csproj` in Visual Studio
2. Press **F5** to build and run
3. Navigate to `https://localhost:7218` or `http://localhost:5042`

## Usage

| Page | URL | Access |
|------|-----|--------|
| Home | `/` | Everyone |
| Gallery | `/Gallery` | Everyone |
| Search | `/Gallery?SearchQuery=white` | Everyone |
| Add Cat | `/Add` | Logged-in users only |
| Edit Cat | `/Update?id=1` | Logged-in users only |
| Delete Cat | `/Delete?catId=1` | Logged-in users only |
| Register | `/Register` | Everyone |
| Login | `/Login` | Everyone |

## Technologies Used

| Technology | Version | Purpose |
|-----------|---------|---------|
| ASP.NET Core | 10.0 | Web framework |
| Razor Pages | 10.0 | UI layer |
| Entity Framework Core | 10.0.9 | Database ORM |
| ASP.NET Core Identity | 10.0.9 | Authentication |
| MS SQL LocalDB | - | Database |
| Bootstrap | 5 | CSS framework |

## License

This project is open source and available under the Apache-2.0 license.
