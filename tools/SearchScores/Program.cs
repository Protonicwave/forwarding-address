using System.Diagnostics.CodeAnalysis;
using SearchScores;

using var oldSite = new HttpClient { BaseAddress = new Uri("http://localhost:5272") };
await ReportAsync("Old site", text => SearchScore.FirstOnOldSiteAsync(oldSite, text));
var practiceMisses = await ReportAsync("New site", SearchScore.FirstOnNewSiteAsync);

// Only the practice misses are named, so that nobody tunes the search to the queries held back.
Console.WriteLine($"New site, practice misses: {string.Join(", ", practiceMisses.Select(query => query.Text))}");

static async Task<List<Query>> ReportAsync(string site, Func<string, Task<string?>> first)
{
    var practice = await SearchScore.MissesAsync(Queries.Practice, first);
    var heldBack = await SearchScore.MissesAsync(Queries.HeldBack, first);
    Console.WriteLine(
        $"{site}: practice {Queries.Practice.Length - practice.Count} of {Queries.Practice.Length}, "
        + $"held back {Queries.HeldBack.Length - heldBack.Count} of {Queries.HeldBack.Length}");
    return practice;
}

[ExcludeFromCodeCoverage(Justification = "Only prints what the tested scorer finds.")]
internal partial class Program;
