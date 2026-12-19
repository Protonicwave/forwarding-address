using Aldermouth.Web.Data;
using Microsoft.Playwright;

namespace Aldermouth.Web.Tests;

/// <summary>Uses the copy of Chrome already on the machine.</summary>
[Collection(SiteCollection.Name)]
public class CoursePageInBrowserTests(AldermouthSite site) : IAsyncLifetime
{
    private IPlaywright playwright = null!;
    private IPage page = null!;

    public async Task InitializeAsync()
    {
        playwright = await Playwright.CreateAsync();
        var browser = await playwright.Chromium.LaunchAsync(new() { Channel = "chrome" });
        page = await browser.NewPageAsync();
        await page.GotoAsync(new Uri(site.ClientOptions.BaseAddress, "/courses/computer-science").ToString());
    }

    public Task DisposeAsync()
    {
        playwright.Dispose();
        return Task.CompletedTask;
    }

    private Task<IReadOnlyList<string>> VisibleOffers() =>
        page.Locator(".offer:visible strong").AllInnerTextsAsync();

    [Fact]
    public async Task Choosing_an_exam_shows_only_its_offer()
    {
        Assert.Equal(["AAB, with an A in Maths"], await VisibleOffers());

        await page.GetByLabel("IB").CheckAsync();

        Assert.Equal(["34 points, with 6 in Higher Level Maths"], await VisibleOffers());
    }

    [Theory]
    [InlineData(375)]
    [InlineData(900)]
    [InlineData(1440)]
    public async Task The_page_never_scrolls_sideways(int width)
    {
        await page.SetViewportSizeAsync(width, 900);

        Assert.Equal(0, await page.EvaluateAsync<int>("document.documentElement.scrollWidth - innerWidth"));
    }

    [Theory]
    [InlineData("english-literature-and-creative-writing-with-modern-languages-and-a-year-abroad")]
    [InlineData("ceramics")]
    public async Task Long_names_and_closed_courses_fit_a_phone(string slug)
    {
        await page.SetViewportSizeAsync(375, 900);
        await page.GotoAsync(new Uri(site.ClientOptions.BaseAddress, $"/courses/{slug}").ToString());

        Assert.Equal(0, await page.EvaluateAsync<int>("document.documentElement.scrollWidth - innerWidth"));
    }

    [Theory]
    [InlineData(375)]
    [InlineData(861)]
    [InlineData(1161)]
    [InlineData(1301)]
    [InlineData(1440)]
    public async Task Marked_building_is_always_in_view(int width)
    {
        await page.SetViewportSizeAsync(width, 900);

        foreach (var course in CatalogueContent.Courses)
        {
            await page.GotoAsync(new Uri(site.ClientOptions.BaseAddress, $"/courses/{course.Slug}").ToString());

            Assert.True(
                await page.EvaluateAsync<bool>("""
                    () => {
                      const map = document.querySelector(".map").getBoundingClientRect();
                      const building = document.querySelector(".here").getBoundingClientRect();
                      const menu = document.querySelector(".menu").getBoundingClientRect();
                      const covered = building.top < menu.bottom && building.right > menu.left && building.left < menu.right;
                      return !covered && building.left >= 0 && building.right <= innerWidth && building.top >= map.top && building.bottom <= map.bottom;
                    }
                    """),
                $"{course.Name} at {width}px");
        }
    }

    [Fact]
    public async Task Styles_and_fonts_load()
    {
        Assert.True(await page.EvaluateAsync<bool>(
            "document.fonts.ready.then(fonts => ['Besley', 'Commissioner'].every(name => [...fonts].some(font => font.family === name && font.status === 'loaded')))"));
    }
}
