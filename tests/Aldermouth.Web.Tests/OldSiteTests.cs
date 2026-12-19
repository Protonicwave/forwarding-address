using System.Net;
using Aldermouth.Web.Data;

namespace Aldermouth.Web.Tests;

public class OldSiteTests(OldSite site) : IClassFixture<OldSite>
{
    [Fact]
    public async Task Home_links_to_every_department()
    {
        var page = await site.Client.Open("/");

        Assert.Equal("Welcome", page.Title);
        Assert.Equal(["Est. 1961"], page.Texts(".top small"));
        Assert.Equal(
            OldCatalogueContent.Departments.Select(department => $"/dept.php?code={department.Code}").Order(),
            page.QuerySelectorAll(".grid a").Select(link => link.GetAttribute("href")).Order());
    }

    [Fact]
    public async Task Departments_list_their_courses()
    {
        foreach (var department in OldCatalogueContent.Departments)
        {
            var page = await site.Client.Open($"/dept.php?code={department.Code}");

            Assert.Equal([department.Name], page.Texts(".top small"));
            Assert.Equal(
                OldCatalogueContent.Courses
                    .Where(course => course.DepartmentCode == department.Code)
                    .Select(course => $"/course.php?id={course.Id}"),
                page.QuerySelectorAll(".body a[href*=course]").Select(link => link.GetAttribute("href")));
        }
    }

    [Fact]
    public async Task Every_course_answers_at_both_its_addresses()
    {
        foreach (var course in OldCatalogueContent.Courses)
        {
            foreach (var address in new[] { $"/course.php?id={course.Id}", $"/courses/{course.Slug}" })
            {
                var page = await site.Client.Open(address);

                Assert.Equal([$"{course.Degree} {course.Title}"], page.Texts(".h"));
            }
        }
    }

    [Fact]
    public async Task Offer_is_buried_in_a_paragraph()
    {
        var page = await site.Client.Open("/course.php?id=214");

        Assert.Contains(
            "Welcome to the course page for B.Sc. (Hons.) Computer Science. The programme is of three years duration (full-time) "
            + "and is delivered by the Department at the Quayside site. Candidates will normally be expected to offer three subjects "
            + "at A2 including Mathematics, with grades in the region of AAB, although all applications are considered on their merits, "
            + "and candidates offering other qualifications should contact the Admissions Secretary. For the structure of the programme "
            + "click here. For entry requirements click here.",
            page.Texts(".body p"));
        Assert.Contains("Last modified: 14th September 2006, 09:14:02.", page.Body!.TextContent);
    }

    [Fact]
    public async Task Course_length_and_required_subject_fit_the_sentence()
    {
        var noSubject = await site.Client.Open("/courses/politics-and-international-relations");
        var fourYears = await site.Client.Open("/courses/law-with-french");

        Assert.Contains("three subjects at A2, with grades", noSubject.Body!.TextContent);
        Assert.Contains("of four years duration", fourYears.Body!.TextContent);
        Assert.Equal(["Yr", "1", "2", "3", "4"], fourYears.Texts(".grid td:first-child"));
    }

    [Fact]
    public async Task Course_page_keeps_its_faults()
    {
        var page = await site.Client.Open("/course.php?id=214");

        Assert.Equal("Course Details", page.Title);
        Assert.Null(page.QuerySelector("meta[name=description]"));
        Assert.Null(page.QuerySelector("label"));
        Assert.Equal(2, page.Texts(".body a").Count(text => text == "click here"));
    }

    [Theory]
    [InlineData("computer science", 1)]
    [InlineData("compsci", 0)]
    [InlineData("Computer Scienc", 0)]
    [InlineData("", 0)]
    [InlineData("' OR 1=1 --", 0)]
    public async Task Search_finds_exact_titles_only(string query, int found)
    {
        var page = await site.Client.Open($"/search.php?q={Uri.EscapeDataString(query)}");

        Assert.Contains($"Your search returned {found} record(s).", page.Body!.TextContent);
        Assert.Equal(found, page.QuerySelectorAll(".body a[href='/course.php?id=214']").Length);
    }

    [Theory]
    [InlineData("/course.php?id=9999")]
    [InlineData("/course.php")]
    [InlineData("/courses/blacksmithing")]
    [InlineData("/dept.php")]
    public async Task Unknown_records_are_not_found(string address)
    {
        var response = await site.Client.GetAsync(address);

        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
        Assert.Contains("Record not found", await response.Content.ReadAsStringAsync());
    }

    [Fact]
    public async Task Pages_say_the_university_is_invented_and_stay_out_of_search_engines()
    {
        var response = await site.Client.GetAsync("/");

        Assert.Equal(["noindex"], response.Headers.GetValues("X-Robots-Tag"));
        Assert.Contains("This university is invented.", await response.Content.ReadAsStringAsync());
    }
}
