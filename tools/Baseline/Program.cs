using System.Diagnostics.CodeAnalysis;
using Baseline;

using var site = new HttpClient { BaseAddress = new Uri("http://localhost:5272") };
var pages = await OldSiteRecord.CrawlAsync(site, ["/", .. OldSiteRecord.UnlinkedAddresses]);
await File.WriteAllTextAsync("old-site/baseline.json", OldSiteRecord.ToJson(pages));
Console.WriteLine($"Recorded {pages.Count} addresses in old-site/baseline.json");

[ExcludeFromCodeCoverage(Justification = "Only joins the tested crawler to a file.")]
internal partial class Program;
