using GalleryApp.Services;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddRazorPages();
builder.Services.AddSingleton<GalleryService>();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error");
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}

// HTTPS redirection is disabled for this project to avoid redirect configuration errors.
app.UseRouting();

app.UseAuthorization();

app.MapStaticAssets();
app.MapRazorPages()
   .WithStaticAssets();

app.Run();
/*
in Package Manager Console copy paste these things every time you shut down and start again
powershellNuGet\Install-Package Microsoft.EntityFrameworkCore.SqlServer -Version 10.0.9
powershellNuGet\Install-Package Microsoft.EntityFrameworkCore.Tools -Version 10.0.9
powershellNuGet\Install-Package Microsoft.EntityFrameworkCore.Design -Version 10.0.9
powershellNuGet\Install-Package Microsoft.AspNetCore.Identity.EntityFrameworkCore -Version 10.0.9
*/