using System.Text.Json;
using Aldermouth.Web.Data;
using AngleSharp.Html.Parser;

namespace Baseline;

/// <summary>Lists every address on the old site, so the checks can notice one that stops working.</summary>
public static class OldSiteRecord
{
    private static readonly JsonSerializerOptions Indented = new() { WriteIndented = true, NewLine = "\n" };

    /// <summary>Addresses that work but that no page links to, so following links would miss them.</summary>
    public static IEnumerable<string> UnlinkedAddresses =>
        [.. OldCatalogueContent.Courses.Select(course => $"/courses/{course.Slug}"), "/search.php", "/search.php?q=Law"];

    public static async Task<List<OldPage>> CrawlAsync(HttpClient site, IEnumerable<string> starts)
    {
        var waiting = new Queue<string>(starts);
        var seen = new HashSet<string>(waiting);
        var pages = new List<OldPage>();

        while (waiting.TryDequeue(out var address))
        {
            var response = await site.GetAsync(address);
            var page = new HtmlParser().ParseDocument(await response.Content.ReadAsStringAsync());
            pages.Add(new OldPage(
                address,
                (int)response.StatusCode,
                page.Title,
                page.QuerySelector("meta[name=description]")?.GetAttribute("content"),
                page.QuerySelector(".h")?.TextContent));

            foreach (var link in page.QuerySelectorAll("a[href^='/']").Select(link => link.GetAttribute("href")!))
            {
                if (seen.Add(link))
                {
                    waiting.Enqueue(link);
                }
            }
        }

        return [.. pages.OrderBy(page => page.Address, StringComparer.Ordinal)];
    }

    public static string ToJson(List<OldPage> pages) => JsonSerializer.Serialize(pages, Indented) + "\n";
}
