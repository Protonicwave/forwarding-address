using Aldermouth.Web.Data;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;

namespace Aldermouth.Web.Tests;

public class MigrationTests
{
    [Fact]
    public async Task Migrations_store_the_content_and_can_be_undone()
    {
        var options = new DbContextOptionsBuilder<CatalogueContext>()
            .UseSqlServer(AldermouthSite.ConnectionTo("AldermouthMigrationTests"))
            .Options;
        await using var catalogue = new CatalogueContext(options);
        await catalogue.Database.EnsureDeletedAsync();
        try
        {
            Assert.False(catalogue.Database.HasPendingModelChanges());

            await catalogue.Database.MigrateAsync();
            Assert.Equivalent(CatalogueContent.Subjects, await catalogue.Subjects.AsNoTracking().ToArrayAsync(), strict: true);
            Assert.Equivalent(CatalogueContent.Courses, await catalogue.Courses.AsNoTracking().ToArrayAsync(), strict: true);
            Assert.Equivalent(CatalogueContent.Offers, await catalogue.Offers.AsNoTracking().ToArrayAsync(), strict: true);
            Assert.Equivalent(CatalogueContent.StudyYears, await catalogue.StudyYears.AsNoTracking().ToArrayAsync(), strict: true);
            Assert.Equivalent(CatalogueContent.Modules, await catalogue.Modules.AsNoTracking().ToArrayAsync(), strict: true);
            Assert.Equivalent(CatalogueContent.NearbyCourses, await catalogue.NearbyCourses.AsNoTracking().ToArrayAsync(), strict: true);
            Assert.Equivalent(OldCatalogueContent.Departments, await catalogue.OldDepartments.AsNoTracking().ToArrayAsync(), strict: true);
            Assert.Equivalent(OldCatalogueContent.Courses, await catalogue.OldCourses.AsNoTracking().ToArrayAsync(), strict: true);

            await catalogue.Database.MigrateAsync("0");
            await Assert.ThrowsAsync<SqlException>(() => catalogue.Courses.CountAsync());
        }
        finally
        {
            await catalogue.Database.EnsureDeletedAsync();
        }
    }
}
