using System.Net;
using Baseline;

namespace Aldermouth.Web.Tests;

public class BaselineTests(OldSite site) : IClassFixture<OldSite>
{
    [Fact]
    public async Task Old_site_still_matches_the_baseline()
    {
        var pages = await OldSiteRecord.CrawlAsync(site.Client, ["/", .. OldSiteRecord.UnlinkedAddresses]);

        Assert.Equal(await File.ReadAllTextAsync("baseline.json"), OldSiteRecord.ToJson(pages), ignoreLineEndingDifferences: true);
    }

    [Fact]
    public async Task Crawl_follows_each_link_once_and_records_what_it_finds()
    {
        using var client = new HttpClient(new TwoPageSite()) { BaseAddress = new Uri("http://old.example") };

        var pages = await OldSiteRecord.CrawlAsync(client, ["/"]);

        Assert.Equal(
            [
                new OldPage("/", 200, "Home", "The first page.", "Welcome"),
                new OldPage("/gone", 404, "", null, null),
            ],
            pages);
    }

    private class TwoPageSite : HttpMessageHandler
    {
        protected override Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellation) =>
            Task.FromResult(request.RequestUri!.AbsolutePath == "/"
                ? new HttpResponseMessage(HttpStatusCode.OK)
                {
                    Content = new StringContent(
                        """
                        <title>Home</title><meta name="description" content="The first page."><p class="h">Welcome</p>
                        <a href="/">Home</a><a href="/gone">Gone</a><a href="/gone">Gone again</a>
                        <a href="#">Nowhere</a><a href="http://elsewhere.example/">Elsewhere</a>
                        """),
                }
                : new HttpResponseMessage(HttpStatusCode.NotFound));
    }
}
