using Aldermouth.Web.Data;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);
builder.Services.AddRazorPages();
builder.Services.AddDbContext<CatalogueContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("Aldermouth")));

var app = builder.Build();
app.MapStaticAssets();
app.MapRazorPages();
app.Run();
