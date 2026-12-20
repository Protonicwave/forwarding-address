using System.Net;
using System.Text.Json;
using Aldermouth.Web.Data;
using Baseline;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;

namespace Aldermouth.Web.Tests;

/// <summary>Needs both sites: the new one in front, and the old one that OldSite prepares.</summary>
[Collection(SiteCollection.Name)]
public class ForwardingTests(AldermouthSite site) : IClassFixture<OldSite>
{
    [Fact]
    public async Task Every_old_address_still_leads_to_its_page()
    {
        var oldPages = JsonSerializer.Deserialize<OldPage[]>(await File.ReadAllTextAsync("baseline.json"))!;
        Assert.NotEmpty(oldPages);
        var client = site.CreateClient();

        foreach (var oldPage in oldPages)
        {
            var page = await client.Open(oldPage.Address);
            var heading = Assert.Single(page.Texts(".h, h1"));

            // Departments and search share the new course list, and the home page no longer says welcome.
            var expected = oldPage.Address switch
            {
                "/" => "Find your course",
                var address when address.StartsWith("/dept.php") || address.StartsWith("/search.php") => "Courses",
                _ => oldPage.Heading!,
            };

            // The old heading has the degree in front, as in "B.Sc. (Hons.) Computer Science".
            Assert.True(
                heading == expected || expected.EndsWith($") {heading}"),
                $"{oldPage.Address} should be \"{expected}\" and is \"{heading}\"");
        }
    }

    [Fact]
    public async Task Number_address_of_a_moved_course_forwards_for_good_in_one_step()
    {
        var response = await WithoutFollowing().GetAsync("/course.php?id=214");

        Assert.Equal(HttpStatusCode.MovedPermanently, response.StatusCode);
        Assert.Equal("/courses/computer-science", response.Headers.Location!.ToString());
    }

    [Fact]
    public async Task Every_number_address_forwards_to_its_course()
    {
        foreach (var course in OldCatalogueContent.Courses)
        {
            var response = await WithoutFollowing().GetAsync($"/course.php?id={course.Id}");

            Assert.Equal(HttpStatusCode.MovedPermanently, response.StatusCode);
            Assert.Equal($"/courses/{course.Slug}", response.Headers.Location!.ToString());
        }
    }

    [Fact]
    public async Task Every_department_forwards_to_the_same_courses()
    {
        foreach (var department in OldCatalogueContent.Departments)
        {
            var address = $"/dept.php?code={department.Code}";
            Assert.Equal(HttpStatusCode.MovedPermanently, (await WithoutFollowing().GetAsync(address)).StatusCode);

            var page = await site.CreateClient().Open(address);

            var courses = OldCatalogueContent.Courses
                .Where(course => course.DepartmentCode == department.Code && course.Slug != "ceramics")
                .Select(course => $"/courses/{course.Slug}");
            Assert.Subset(page.QuerySelectorAll(".list a").Select(link => link.GetAttribute("href")!).ToHashSet(), courses.ToHashSet());
            Assert.Single(page.QuerySelectorAll(".spot.on"));
        }
    }

    [Theory]
    [InlineData("/search.php?q=Law", "/courses?q=Law")]
    [InlineData("/search.php?q=law+%26+french", "/courses?q=law%20%26%20french")]
    [InlineData("/search.php?q=", "/courses")]
    [InlineData("/search.php", "/courses")]
    public async Task Old_searches_forward_for_good_with_their_words(string address, string tidy)
    {
        var response = await WithoutFollowing().GetAsync(address);

        Assert.Equal(HttpStatusCode.MovedPermanently, response.StatusCode);
        Assert.Equal(tidy, response.Headers.Location!.OriginalString);
    }

    [Fact]
    public async Task The_old_name_of_the_home_page_forwards_for_good()
    {
        var response = await WithoutFollowing().GetAsync("/index.php");

        Assert.Equal(HttpStatusCode.MovedPermanently, response.StatusCode);
        Assert.Equal("/", response.Headers.Location!.OriginalString);
    }

    [Fact]
    public async Task The_old_site_still_supplies_the_styles_for_its_own_pages()
    {
        var response = await WithoutFollowing().GetAsync("/style.css");

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.Equal("text/css", response.Content.Headers.ContentType!.MediaType);
    }

    [Theory]
    [InlineData("/dept.php?code=NONE", HttpStatusCode.NotFound, "Record not found")]
    [InlineData("/course.php?id=nonsense", HttpStatusCode.NotFound, "Record not found")]
    [InlineData("/course.php", HttpStatusCode.NotFound, "Record not found")]
    public async Task Whatever_has_not_moved_is_answered_by_the_old_site(string address, HttpStatusCode status, string heading)
    {
        var response = await WithoutFollowing().GetAsync(address);

        Assert.Equal(status, response.StatusCode);
        Assert.Contains($"<span class=\"h\">{heading}</span>", await response.Content.ReadAsStringAsync());
    }

    [Fact]
    public async Task Moved_pages_work_while_the_old_site_is_down()
    {
        await using var withoutOldSite = new WebApplicationFactory<Program>()
            .WithWebHostBuilder(builder => builder.UseSetting("OldSite", "http://127.0.0.1:1"));
        var client = withoutOldSite.CreateClient();

        var moved = await client.Open("/courses/computer-science");
        Assert.Equal(["Computer Science"], moved.Texts("h1"));
        Assert.Equal(["Courses"], moved.Texts(".menu [aria-current]"));

        foreach (var address in new[] { "/research", "/dept.php?code=NONE" })
        {
            var response = await client.GetAsync(address);

            Assert.Equal(HttpStatusCode.BadGateway, response.StatusCode);
            var page = await response.Content.ReadAsStringAsync();
            Assert.Contains("<h1>This page is not answering</h1>", page);
            Assert.DoesNotContain("aria-current", page);
        }
    }

    private HttpClient WithoutFollowing() =>
        new(new HttpClientHandler { AllowAutoRedirect = false }) { BaseAddress = site.ClientOptions.BaseAddress };
}
