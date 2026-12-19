using Aldermouth.Web.Data;
using Microsoft.EntityFrameworkCore;

namespace Aldermouth.Web;

public static class OldCourseLinks
{
    /// <summary>Forwards /course.php?id=214 for good once that course has moved. Until then the old site answers.</summary>
    public static async Task AnswerAsync(HttpContext context, CatalogueContext catalogue, OldSiteForwarder oldSite, string? id)
    {
        var slug = int.TryParse(id, out var number)
            ? await catalogue.OldCourses
                .Where(old => old.Id == number && catalogue.Courses.Any(course => course.Slug == old.Slug))
                .Select(old => old.Slug)
                .SingleOrDefaultAsync()
            : null;

        if (slug is null)
        {
            await oldSite.AnswerAsync(context);
        }
        else
        {
            context.Response.Redirect($"/courses/{slug}", permanent: true);
        }
    }
}
