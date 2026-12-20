using Aldermouth.Web;
using Aldermouth.Web.Data;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);
builder.Services.AddRazorPages();
builder.Services.AddDbContext<CatalogueContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("Aldermouth")));
builder.Services.AddHttpForwarder();
builder.Services.AddSingleton<OldSiteForwarder>();

var app = builder.Build();
app.UseStatusCodePagesWithReExecute("/old-site-down");
app.MapStaticAssets();
app.MapRazorPages();
app.MapGet("/index.php", () => Results.Redirect("/", permanent: true));
app.Map("/course.php", OldLinks.AnswerCourseAsync);
app.Map("/dept.php", OldLinks.AnswerDepartmentAsync);
app.Map("/search.php", OldLinks.AnswerSearch);

// Anything the new site has no page for is still on the old one.
app.Map("/{**path}", (HttpContext context, OldSiteForwarder oldSite) => oldSite.AnswerAsync(context));
app.Run();
