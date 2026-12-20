using Aldermouth.Web.Data;
using Microsoft.EntityFrameworkCore;

namespace Aldermouth.Web;

/// <summary>
/// Forwards the old site's addresses to their tidy ones for good. The old site answers for a course or department it never had.
/// </summary>
public static class OldLinks
{
    /// <summary>For /course.php?id=214.</summary>
    public static async Task AnswerCourseAsync(HttpContext context, CatalogueContext catalogue, OldSiteForwarder oldSite, string? id)
    {
        var course = int.TryParse(id, out var number) ? await catalogue.OldCourses.FindAsync(number) : null;
        await ForwardAsync(context, oldSite, course is null ? null : $"/courses/{course.Slug}");
    }

    /// <summary>For /dept.php?code=CSIS.</summary>
    public static async Task AnswerDepartmentAsync(HttpContext context, CatalogueContext catalogue, OldSiteForwarder oldSite, string? code)
    {
        var subject = await catalogue.Subjects.SingleOrDefaultAsync(subject => subject.OldDepartmentCode == code);
        await ForwardAsync(context, oldSite, subject is null ? null : $"/courses?subject={subject.Id}");
    }

    /// <summary>For /search.php?q=Law.</summary>
    public static IResult AnswerSearch(string? q) =>
        Results.Redirect("/courses" + (string.IsNullOrWhiteSpace(q) ? "" : QueryString.Create("q", q)), permanent: true);

    private static async Task ForwardAsync(HttpContext context, OldSiteForwarder oldSite, string? address)
    {
        if (address is null)
        {
            await oldSite.AnswerAsync(context);
        }
        else
        {
            context.Response.Redirect(address, permanent: true);
        }
    }
}
