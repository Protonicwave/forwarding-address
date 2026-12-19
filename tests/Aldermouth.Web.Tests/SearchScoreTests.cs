using SearchScores;

namespace Aldermouth.Web.Tests;

public class SearchScoreTests(OldSite site) : IClassFixture<OldSite>
{
    [Fact]
    public void Queries_name_real_courses_and_none_is_in_both_sets()
    {
        Query[] all = [.. Queries.Practice, .. Queries.HeldBack];

        Assert.Subset(
            Data.CatalogueContent.Courses.Select(course => course.Slug).ToHashSet(),
            all.SelectMany(query => query.Wanted).ToHashSet());
        Assert.Equal(all.Length, all.Select(query => query.Text.ToLowerInvariant()).Distinct().Count());
    }

    [Fact]
    public async Task Scores_do_not_drop()
    {
        Assert.Equal(37, (await SearchScore.MissesAsync(Queries.Practice, OnOldSite)).Count);
        Assert.Equal(37, (await SearchScore.MissesAsync(Queries.HeldBack, OnOldSite)).Count);
        Assert.InRange((await SearchScore.MissesAsync(Queries.Practice, SearchScore.FirstOnNewSiteAsync)).Count, 0, 6);
        Assert.InRange((await SearchScore.MissesAsync(Queries.HeldBack, SearchScore.FirstOnNewSiteAsync)).Count, 0, 7);
    }

    private Task<string?> OnOldSite(string text) => SearchScore.FirstOnOldSiteAsync(site.Client, text);
}
