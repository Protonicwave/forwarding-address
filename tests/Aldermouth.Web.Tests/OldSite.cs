using Aldermouth.Web.Data;
using Microsoft.EntityFrameworkCore;

namespace Aldermouth.Web.Tests;

/// <summary>The old PHP site in its container, which reads the same database as "dotnet run".</summary>
public class OldSite : IAsyncLifetime
{
    public HttpClient Client { get; } = new() { BaseAddress = new Uri("http://localhost:5272") };

    public async Task InitializeAsync()
    {
        var options = new DbContextOptionsBuilder<CatalogueContext>()
            .UseSqlServer(AldermouthSite.ConnectionTo("Aldermouth"))
            .Options;
        await using var catalogue = new CatalogueContext(options);
        await catalogue.Database.MigrateAsync();
    }

    public Task DisposeAsync()
    {
        Client.Dispose();
        return Task.CompletedTask;
    }
}
