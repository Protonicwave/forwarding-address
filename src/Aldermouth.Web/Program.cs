using Aldermouth.Web.Data;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);
builder.Services.AddDbContext<CatalogueContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("Aldermouth")));

var app = builder.Build();
app.Run();
