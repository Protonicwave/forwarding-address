using System.Net;
using AngleSharp.Dom;
using AngleSharp.Html.Parser;
using Aldermouth.Web.Data;

namespace Aldermouth.Web.Tests;

[Collection(SiteCollection.Name)]
public class CoursePageTests(AldermouthSite site)
{
    private async Task<IDocument> Open(string address) =>
        new HtmlParser().ParseDocument(await site.CreateClient().GetStringAsync(address));

    private static string[] Texts(IParentNode parent, string selector) =>
        [.. parent.QuerySelectorAll(selector).Select(element => element.TextContent.Replace('\u00a0', ' ').Trim())];

    [Fact]
    public async Task Head_describes_the_course()
    {
        var page = await Open("/courses/computer-science");

        Assert.Equal("Computer Science BSc (Hons), University of Aldermouth", page.Title);
        Assert.Equal(
            "Study Computer Science at Aldermouth. Typical offer AAB, with an A in Maths. 3 years full time, starting September 2027.",
            page.QuerySelector("meta[name=description]")!.GetAttribute("content"));
    }

    [Fact]
    public async Task Summary_gives_one_clear_offer()
    {
        var page = await Open("/courses/computer-science");

        Assert.Equal(["Computer Science"], Texts(page, "h1"));
        Assert.Equal(
            ["AAB, with an A in Maths", "3 years, full time", "September 2027", "G40A", "Computing building"],
            Texts(page, ".facts dd"));
    }

    [Fact]
    public async Task Every_offer_shows_when_scripts_are_off()
    {
        var page = await Open("/courses/computer-science");

        Assert.Equal(["A levels", "BTEC", "International Baccalaureate", "Scottish Highers"], Texts(page, ".offer:not([hidden]) h3"));
        Assert.True(page.QuerySelector(".pick")!.HasAttribute("hidden"));
    }

    [Fact]
    public async Task Modules_are_grouped_by_year()
    {
        var page = await Open("/courses/computer-science");

        Assert.Equal(
            ["Year 1: the foundations", "Year 2: working with others", "Year 3: your own question"],
            Texts(page, ".modules caption"));
        var firstYear = page.QuerySelector(".modules")!;
        Assert.Equal(
            ["Programming", "Algorithms and data structures", "Computer systems", "Discrete maths"],
            Texts(firstYear, "tbody th"));
        Assert.Equal(["70%", "30%"], Texts(firstYear, "tbody tr:first-child td"));
    }

    [Fact]
    public async Task Nearby_courses_link_to_tidy_addresses()
    {
        var page = await Open("/courses/computer-science");

        Assert.Equal(
            ["/courses/computer-science-with-a-year-in-industry", "/courses/data-science", "/courses/mathematics-and-computer-science"],
            page.QuerySelectorAll(".near a").Select(link => link.GetAttribute("href")));
    }

    [Fact]
    public async Task A_course_added_to_the_database_gets_a_page()
    {
        await site.WithCatalogue(async catalogue =>
        {
            var law = new Course
            {
                Slug = "law",
                Name = "Law",
                Award = "LLB (Hons)",
                Summary = "Learn how rules are made.",
                LengthInYears = 3,
                Starts = "September 2027",
                UcasCode = "M100",
                Building = "Old Courthouse",
                EntryNote = "You do not need A level Law.",
            };
            law.Offers.Add(new Offer { CourseId = 0, Exam = "A levels", ShortExam = "A levels", Grades = "AAB", Note = "Any subjects." });
            catalogue.Add(law);
            await catalogue.SaveChangesAsync();
        });

        var page = await Open("/courses/law");

        Assert.Equal(["Law"], Texts(page, "h1"));
        Assert.Equal(["AAB"], Texts(page, ".offer strong"));
    }

    [Fact]
    public async Task An_unknown_course_is_not_found()
    {
        var response = await site.CreateClient().GetAsync("/courses/blacksmithing");

        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }
}
