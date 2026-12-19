using Aldermouth.Web.Data;

namespace Aldermouth.Web.Tests;

[Collection(SiteCollection.Name)]
public class CoursesPageTests(AldermouthSite site)
{
    [Fact]
    public async Task Lists_every_course_with_its_offer_and_building()
    {
        var page = await site.CreateClient().Open("/courses");

        Assert.Equal("Courses, University of Aldermouth", page.Title);
        Assert.Subset(page.Texts(".list b").ToHashSet(), CatalogueContent.Courses.Select(course => course.Name).ToHashSet());
        Assert.Equal([$"{page.QuerySelectorAll(".list li").Length} courses"], page.Texts(".section h2"));
        var computerScience = page.QuerySelector(".list a[href='/courses/computer-science']")!;
        Assert.Equal(
            ["Offer AAB", "BSc (Hons), 3 years", "4Computing building"],
            computerScience.Texts("span"));
        Assert.Equal([""], page.Texts(".said"));
        Assert.Equal(12, page.QuerySelectorAll(".spot").Length);
        Assert.Empty(page.QuerySelectorAll(".spot.on, .find, .nothing"));
    }

    [Fact]
    public async Task Says_what_it_searched_for_and_offers_the_exact_words()
    {
        var page = await site.CreateClient().Open("/courses?q=+compsci+&subject=maths");

        Assert.Equal("compsci: 1 course, University of Aldermouth", page.Title);
        Assert.Equal(["Mathematics and Computer Science"], page.Texts(".list b"));
        Assert.StartsWith("You typed compsci, so we searched for computer science.", page.Texts(".said")[0]);
        Assert.Equal("compsci", page.QuerySelector("#q")!.GetAttribute("value"));
        Assert.Equal(["Mathematics and physics"], page.Texts("#subject [selected]"));
        Assert.Equal(["10"], page.Texts(".spot.on text"));

        var exact = await site.CreateClient().Open(page.QuerySelector(".said a")!.GetAttribute("href")!);

        Assert.Equal("compsci: no courses, University of Aldermouth", exact.Title);
        Assert.Equal(["Nothing here matches compsci."], exact.Texts(".said"));
        Assert.Single(exact.QuerySelectorAll(".narrow-by [name=exactly]"));
        Assert.Single(exact.QuerySelectorAll(".nothing"));
        Assert.Empty(exact.QuerySelectorAll(".list, .spot.on"));
    }

    [Theory]
    [InlineData("q=law&exactly=true", "Searched for exactly law.")]
    [InlineData("q=law+blacksmithing+falconry", "No course mentions “blacksmithing” or “falconry”, so we left that out.")]
    [InlineData("q=law", "")]
    [InlineData("q=<img src=x>", "Nothing here matches <img src=x>.")]
    public async Task Explains_the_search_only_when_there_is_something_to_say(string query, string said)
    {
        var page = await site.CreateClient().Open($"/courses?{query}");

        Assert.Equal([said], page.Texts(".said"));
    }

    [Fact]
    public async Task A_subject_can_be_chosen_without_searching()
    {
        var page = await site.CreateClient().Open("/courses?subject=law");

        Assert.Equal("Law: 2 courses, University of Aldermouth", page.Title);
        Assert.Equal(["Law", "Law with French"], page.Texts(".list b"));
    }

    [Fact]
    public async Task An_unknown_subject_shows_every_course()
    {
        var page = await site.CreateClient().Open("/courses?subject=alchemy");

        Assert.Equal("Courses, University of Aldermouth", page.Title);
        Assert.Empty(page.QuerySelectorAll(".nothing"));
    }
}
