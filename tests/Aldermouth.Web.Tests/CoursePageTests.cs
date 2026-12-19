using System.Net;
using Aldermouth.Web.Data;

namespace Aldermouth.Web.Tests;

[Collection(SiteCollection.Name)]
public class CoursePageTests(AldermouthSite site)
{
    [Fact]
    public async Task Head_describes_the_course()
    {
        var page = await site.CreateClient().Open("/courses/computer-science");

        Assert.Equal("Computer Science BSc (Hons), University of Aldermouth", page.Title);
        Assert.Equal(
            "Study Computer Science at Aldermouth. Typical offer AAB, with an A in Maths. 3 years full time, starting September 2027.",
            page.QuerySelector("meta[name=description]")!.GetAttribute("content"));
    }

    [Fact]
    public async Task Summary_gives_one_clear_offer()
    {
        var page = await site.CreateClient().Open("/courses/computer-science");

        Assert.Equal(["Computer Science"], page.Texts("h1"));
        Assert.Equal(
            ["AAB, with an A in Maths", "3 years, full time", "September 2027", "G40A", "Computing building"],
            page.Texts(".facts dd"));
    }

    [Fact]
    public async Task Every_offer_shows_when_scripts_are_off()
    {
        var page = await site.CreateClient().Open("/courses/computer-science");

        Assert.Equal(["A levels", "BTEC", "International Baccalaureate", "Scottish Highers"], page.Texts(".offer:not([hidden]) h3"));
        Assert.True(page.QuerySelector(".pick")!.HasAttribute("hidden"));
    }

    [Fact]
    public async Task Modules_are_grouped_by_year()
    {
        var page = await site.CreateClient().Open("/courses/computer-science");

        Assert.Equal(
            ["Year 1: the foundations", "Year 2: working with others", "Year 3: your own question"],
            page.Texts(".modules caption"));
        var firstYear = page.QuerySelector(".modules")!;
        Assert.Equal(
            ["Programming", "Algorithms and data structures", "Computer systems", "Discrete maths"],
            firstYear.Texts("tbody th"));
        Assert.Equal(["70%", "30%"], firstYear.Texts("tbody tr:first-child td"));
    }

    [Fact]
    public async Task Nearby_courses_link_to_tidy_addresses()
    {
        var page = await site.CreateClient().Open("/courses/computer-science");

        Assert.Equal(
            ["/courses/computer-science-with-a-year-in-industry", "/courses/data-science", "/courses/mathematics-and-computer-science"],
            page.QuerySelectorAll(".near a").Select(link => link.GetAttribute("href")));
    }

    [Fact]
    public async Task A_course_added_to_the_database_gets_a_page()
    {
        await site.WithCatalogue(async catalogue =>
        {
            var folklore = new Course
            {
                Subject = "history",
                Slug = "folklore",
                Name = "Folklore",
                Award = "BA (Hons)",
                Summary = "Learn how stories travel.",
                LengthInYears = 3,
                Starts = "September 2027",
                UcasCode = "V999",
                Building = "Market Hall",
                EntryNote = "You do not need to have studied Folklore before.",
            };
            folklore.Offers.Add(new Offer { CourseId = 0, Exam = "A levels", ShortExam = "A levels", Grades = "AAB", Note = "Any subjects." });
            catalogue.Add(folklore);
            await catalogue.SaveChangesAsync();
        });

        var page = await site.CreateClient().Open("/courses/folklore");

        Assert.Equal(["Folklore"], page.Texts("h1"));
        Assert.Equal(["AAB"], page.Texts(".offer strong"));
    }

    [Fact]
    public async Task Every_course_has_a_full_page()
    {
        foreach (var course in CatalogueContent.Courses)
        {
            var page = await site.CreateClient().Open($"/courses/{course.Slug}");

            Assert.Equal([course.Name], page.Texts("h1"));
            Assert.Equal(4, page.QuerySelectorAll(".offer").Length);
            Assert.Equal(course.LengthInYears, page.QuerySelectorAll(".modules").Length);
            Assert.Equal(3, page.QuerySelectorAll(".near a").Length);
            Assert.Single(page.QuerySelectorAll(".map .here"));
        }
    }

    [Fact]
    public async Task Closed_course_says_so_and_offers_others()
    {
        var page = await site.CreateClient().Open("/courses/ceramics");

        Assert.Equal("Ceramics BA (Hons), closed to new students, University of Aldermouth", page.Title);
        Assert.Equal(["/courses/fine-art", "/courses/product-design"], page.QuerySelectorAll(".near a").Select(link => link.GetAttribute("href")));
        Assert.Equal(["Offer BBC", "Offer BBC"], page.Texts(".near .grades"));
        Assert.Empty(page.QuerySelectorAll(".map .here"));
    }

    [Fact]
    public async Task An_unknown_course_is_not_found()
    {
        var response = await site.CreateClient().GetAsync("/courses/blacksmithing");

        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }
}
