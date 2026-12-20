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

    [Theory]
    [InlineData("/courses", 375)]
    [InlineData("/", 375)]
    [InlineData("/courses", 861)]
    [InlineData("/", 861)]
    [InlineData("/courses", 1241)]
    [InlineData("/", 1241)]
    [InlineData("/courses", 1440)]
    [InlineData("/", 1440)]
    [InlineData("/courses", 1920)]
    [InlineData("/", 1920)]
    public async Task Numbered_buildings_are_always_in_view(string address, int width)
    {
        await page.SetViewportSizeAsync(width, 900);
        await page.GotoAsync(new Uri(site.ClientOptions.BaseAddress, address).ToString());

        Assert.Equal(0, await page.EvaluateAsync<int>("document.documentElement.scrollWidth - innerWidth"));
        var outOfView = await page.EvaluateAsync<string[]>("""
            () => {
              const map = document.querySelector(".map").getBoundingClientRect();
              const menu = document.querySelector(".menu").getBoundingClientRect();
              const hidden = (number) => {
                const box = number.getBoundingClientRect();
                const covered = box.top < menu.bottom && box.right > menu.left && box.left < menu.right;
                return covered || box.left < 0 || box.right > innerWidth || box.top < map.top || box.bottom > map.bottom;
              };
              return [...document.querySelectorAll(".spot text")].filter(hidden).map((number) => number.textContent);
            }
            """);
        Assert.Empty(outOfView);
    }

    [Fact]
    public async Task Searching_then_choosing_a_subject_narrows_the_list()
    {
        await page.GotoAsync(new Uri(site.ClientOptions.BaseAddress, "/courses").ToString());
        await page.GetByLabel("Course, subject or job").FillAsync("compsci");
        await page.Keyboard.PressAsync("Enter");
        await page.GetByLabel("Subject", new() { Exact = true }).SelectOptionAsync("maths");
        await page.GetByRole(AriaRole.Button, new() { Name = "Show" }).ClickAsync();

        Assert.Equal(["Mathematics and Computer Science"], await page.Locator(".list b").AllInnerTextsAsync());
        Assert.EndsWith("/courses?subject=maths&q=compsci", page.Url);
    }

    [Fact]
    public async Task Home_lights_a_subject_in_the_list_and_on_the_map_together()
    {
        await page.SetViewportSizeAsync(1440, 900);
        await page.GotoAsync(site.ClientOptions.BaseAddress.ToString());
        var lit = page.Locator(".on[data-subject=law]");

        await page.GetByRole(AriaRole.Link, new() { Name = "Law" }).HoverAsync();
        await Assertions.Expect(lit).ToHaveCountAsync(2);

        await page.GetByRole(AriaRole.Heading, new() { Name = "Find your course" }).HoverAsync();
        await Assertions.Expect(page.Locator(".on")).ToHaveCountAsync(0);

        await page.GetByRole(AriaRole.Link, new() { Name = "Law" }).FocusAsync();
        await Assertions.Expect(lit).ToHaveCountAsync(2);

        await page.GetByLabel("Course, subject or job").FocusAsync();
        await Assertions.Expect(page.Locator(".on")).ToHaveCountAsync(0);

        await page.Locator(".spot[data-subject=law]").HoverAsync();
        await Assertions.Expect(lit).ToHaveCountAsync(2);
    }

    [Fact]
    public async Task Home_leads_to_a_course_by_search()
    {
        await page.GotoAsync(site.ClientOptions.BaseAddress.ToString());
        await page.GetByLabel("Course, subject or job").FillAsync("compsci");
        await page.GetByRole(AriaRole.Button, new() { Name = "Search courses" }).ClickAsync();
        await page.Locator(".list a").First.ClickAsync();

        Assert.EndsWith("/courses/computer-science", page.Url);
    }

    [Fact]
    public async Task Styles_and_fonts_load()
    {
        Assert.True(await page.EvaluateAsync<bool>(
            "document.fonts.ready.then(fonts => ['Besley', 'Commissioner'].every(name => [...fonts].some(font => font.family === name && font.status === 'loaded')))"));
    }
}
