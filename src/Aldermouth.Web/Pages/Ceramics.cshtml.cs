using Aldermouth.Web.Data;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;

namespace Aldermouth.Web.Pages;

/// <summary>The one course that has closed. Old links still lead here, so it says so and offers others.</summary>
public class CeramicsModel(CatalogueContext catalogue) : PageModel
{
    public List<Course> Instead { get; private set; } = [];

    public async Task OnGetAsync() =>
        Instead = await catalogue.Courses
            .Where(course => course.Slug == "fine-art" || course.Slug == "product-design")
            .Include(course => course.Offers.OrderBy(offer => offer.Id))
            .OrderBy(course => course.Name)
            .ToListAsync();
}
