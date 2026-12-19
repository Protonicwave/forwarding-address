using Aldermouth.Web.Data;
using Aldermouth.Web.Search;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;

namespace Aldermouth.Web.Pages;

/// <summary>Lists every course, or those that match a search, a subject or both.</summary>
public class CoursesModel(CatalogueContext catalogue) : PageModel
{
    [BindProperty(Name = "q", SupportsGet = true)]
    public string? Query { get; set; }

    [BindProperty(Name = "subject", SupportsGet = true)]
    public string? SubjectId { get; set; }

    /// <summary>True when somebody turned down the corrected search.</summary>
    [BindProperty(Name = "exactly", SupportsGet = true)]
    public bool Exactly { get; set; }

    public List<Subject> Subjects { get; private set; } = [];

    /// <summary>The subject asked for, or null for all of them.</summary>
    public Subject? Subject { get; private set; }

    /// <summary>How the search was read, or null if nobody searched.</summary>
    public SearchResult? Result { get; private set; }

    public List<Course> Shown { get; private set; } = [];
    public int Total { get; private set; }

    public string Count => Shown.Count switch { 0 => "No courses", 1 => "1 course", var count => $"{count} courses" };

    public async Task OnGetAsync()
    {
        Subjects = await catalogue.Subjects.OrderBy(subject => subject.Number).ToListAsync();
        var courses = await catalogue.Courses
            .Include(course => course.Offers.OrderBy(offer => offer.Id))
            .OrderBy(course => course.Name)
            .ToListAsync();
        Total = courses.Count;
        Subject = Subjects.SingleOrDefault(subject => subject.Id == SubjectId);

        Query = Query?.Trim();
        if (!string.IsNullOrEmpty(Query))
        {
            Result = new CourseSearch(courses, Subjects).Find(Query, Exactly);
            courses = Result.Found;
        }

        Shown = [.. courses.Where(course => Subject is null || course.Subject == Subject.Id)];
    }
}
