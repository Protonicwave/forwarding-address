using Aldermouth.Web.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;

namespace Aldermouth.Web.Pages;

public class CourseModel(CatalogueContext catalogue, OldSiteForwarder oldSite) : PageModel
{
    public required Course Course { get; set; }

    public async Task<IActionResult> OnGetAsync(string slug)
    {
        // A split query reads each list separately. One joined query would repeat the course on every row.
        var course = await catalogue.Courses
            .Include(c => c.Offers.OrderBy(offer => offer.Id))
            .Include(c => c.StudyYears.OrderBy(year => year.Number))
            .ThenInclude(year => year.Modules.OrderBy(module => module.Id))
            .Include(c => c.NearbyCourses.OrderBy(link => link.Id))
            .ThenInclude(link => link.Nearby)
            .AsSplitQuery()
            .SingleOrDefaultAsync(c => c.Slug == slug);

        if (course is null)
        {
            await oldSite.AnswerAsync(HttpContext);
            return new EmptyResult();
        }

        Course = course;
        return Page();
    }
}
