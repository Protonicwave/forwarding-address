using Aldermouth.Web.Data;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace Aldermouth.Web.Tests;

/// <summary>Runs the real site on a spare port, with a test database that is made and dropped around the tests.</summary>
public class AldermouthSite : WebApplicationFactory<Program>, IAsyncLifetime
{
    public AldermouthSite() => UseKestrel(0);

    public static string TestDatabase(string name) =>
        $"Server=127.0.0.1,1433;Database={name};User Id=sa;Password=Aldermouth-local-1;TrustServerCertificate=True";

    protected override void ConfigureWebHost(IWebHostBuilder builder) =>
        builder.UseSetting("ConnectionStrings:Aldermouth", TestDatabase("AldermouthTests"));

    public async Task WithCatalogue(Func<CatalogueContext, Task> work)
    {
        await using var scope = Services.CreateAsyncScope();
        await work(scope.ServiceProvider.GetRequiredService<CatalogueContext>());
    }

    async Task IAsyncLifetime.InitializeAsync()
    {
        StartServer();
        await WithCatalogue(async catalogue =>
        {
            await catalogue.Database.EnsureDeletedAsync();
            await catalogue.Database.MigrateAsync();
        });
    }

    async Task IAsyncLifetime.DisposeAsync()
    {
        await WithCatalogue(catalogue => catalogue.Database.EnsureDeletedAsync());
        await DisposeAsync();
    }
}

[CollectionDefinition(Name)]
public class SiteCollection : ICollectionFixture<AldermouthSite>
{
    public const string Name = "Site";
}
