using Aldermouth.Web.Data;

namespace Aldermouth.Web.Tests;

[Collection(SiteCollection.Name)]
public class HomePageTests(AldermouthSite site)
{
    [Fact]
    public async Task Offers_search_and_every_subject()
    {
        var page = await site.CreateClient().Open("/");

        Assert.Equal("University of Aldermouth: find your course", page.Title);
        Assert.Equal(page.Title, page.QuerySelector("meta[property='og:title']")!.GetAttribute("content"));
        Assert.Contains("an invented university", page.QuerySelector("meta[name=description]")!.GetAttribute("content"));
        Assert.Equal("/courses", page.QuerySelector("[role=search]")!.GetAttribute("action"));
        Assert.Equal(CatalogueContent.Subjects.Select(subject => subject.Name), page.Texts(".subjects a"));
        Assert.Empty(page.QuerySelectorAll(".spot.on, .find, .menu [aria-current]"));
    }

    [Fact]
    public async Task Every_subject_leads_to_its_courses_from_the_list_and_the_map()
    {
        var client = site.CreateClient();
        var home = await client.Open("/");

        foreach (var subject in CatalogueContent.Subjects)
        {
            var addresses = home.QuerySelectorAll($"[data-subject={subject.Id}]")
                .Select(part => (part.QuerySelector("a") ?? part).GetAttribute("href")!)
                .ToArray();
            Assert.Equal(2, addresses.Length);

            var courses = await client.Open(Assert.Single(addresses.Distinct()));
            Assert.StartsWith($"{subject.Name}: ", courses.Title);
        }
    }
}
