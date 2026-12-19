using Aldermouth.Web.Data;
using Aldermouth.Web.Search;
using AngleSharp.Html.Parser;

namespace SearchScores;

/// <summary>Scores a search by how often its first result is a course the person wanted.</summary>
public static class SearchScore
{
    private static readonly CourseSearch NewSearch = new(CatalogueContent.Courses, CatalogueContent.Subjects);

    /// <summary>Asks the old site itself, and gives the course's slug.</summary>
    public static async Task<string?> FirstOnOldSiteAsync(HttpClient oldSite, string text)
    {
        var page = new HtmlParser().ParseDocument(await oldSite.GetStringAsync($"/search.php?q={Uri.EscapeDataString(text)}"));
        var address = page.QuerySelector("a[href^='/course.php']")?.GetAttribute("href");
        return OldCatalogueContent.Courses.SingleOrDefault(course => address == $"/course.php?id={course.Id}")?.Slug;
    }

    public static Task<string?> FirstOnNewSiteAsync(string text) =>
        Task.FromResult(NewSearch.Find(text, exactly: false).Found.FirstOrDefault()?.Slug);

    /// <summary>The queries whose first result was wrong or missing.</summary>
    public static async Task<List<Query>> MissesAsync(IEnumerable<Query> queries, Func<string, Task<string?>> first)
    {
        var misses = new List<Query>();
        foreach (var query in queries)
        {
            var slug = await first(query.Text);
            if (!query.Wanted.Contains(slug))
            {
                misses.Add(query);
            }
        }

        return misses;
    }
}
