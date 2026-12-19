using System.Net;
using System.Text.Json;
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

            // The old heading has the degree in front, as in "B.Sc. (Hons.) Computer Science".
            Assert.True(
                heading == oldPage.Heading || oldPage.Heading!.EndsWith($") {heading}"),
                $"{oldPage.Address} was \"{oldPage.Heading}\" and is now \"{heading}\"");
        }
    }

    [Fact]
    public async Task Number_address_of_a_moved_course_forwards_for_good_in_one_step()
    {
        var response = await WithoutFollowing().GetAsync("/course.php?id=214");

        Assert.Equal(HttpStatusCode.MovedPermanently, response.StatusCode);
        Assert.Equal("/courses/computer-science", response.Headers.Location!.ToString());
    }

    [Theory]
    [InlineData("/course.php?id=110", HttpStatusCode.OK, "B.Sc. (Hons.) Mathematics")]
    [InlineData("/courses/mathematics", HttpStatusCode.OK, "B.Sc. (Hons.) Mathematics")]
    [InlineData("/course.php?id=nonsense", HttpStatusCode.NotFound, "Record not found")]
    [InlineData("/course.php", HttpStatusCode.NotFound, "Record not found")]
    public async Task Courses_that_have_not_moved_are_answered_by_the_old_site(string address, HttpStatusCode status, string heading)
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

        foreach (var address in new[] { "/research", "/courses/mathematics" })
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
