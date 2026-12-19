using Aldermouth.Web.Data;
using Microsoft.EntityFrameworkCore;

namespace Aldermouth.Web;

public static class OldCourseLinks
{
    /// <summary>Forwards /course.php?id=214 to its tidy address for good. The old site answers for a number it never had.</summary>
    public static async Task AnswerAsync(HttpContext context, CatalogueContext catalogue, OldSiteForwarder oldSite, string? id)
    {
        var course = int.TryParse(id, out var number) ? await catalogue.OldCourses.FindAsync(number) : null;

        if (course is null)
        {
            await oldSite.AnswerAsync(context);
        }
        else
        {
            context.Response.Redirect($"/courses/{course.Slug}", permanent: true);
        }
    }
}
