using Microsoft.EntityFrameworkCore;

namespace Aldermouth.Web.Data;

/// <summary>The app's way into the database. Each DbSet is a table.</summary>
public class CatalogueContext(DbContextOptions<CatalogueContext> options) : DbContext(options)
{
    public DbSet<Subject> Subjects => Set<Subject>();
    public DbSet<Course> Courses => Set<Course>();
    public DbSet<Offer> Offers => Set<Offer>();
    public DbSet<StudyYear> StudyYears => Set<StudyYear>();
    public DbSet<Module> Modules => Set<Module>();
    public DbSet<NearbyCourse> NearbyCourses => Set<NearbyCourse>();
    public DbSet<OldDepartment> OldDepartments => Set<OldDepartment>();
    public DbSet<OldCourse> OldCourses => Set<OldCourse>();

    protected override void ConfigureConventions(ModelConfigurationBuilder conventions) =>
        conventions.Properties<string>().HaveMaxLength(300);

    protected override void OnModelCreating(ModelBuilder model)
    {
        model.Entity<Subject>().HasData(CatalogueContent.Subjects);
        model.Entity<Subject>().HasMany<Course>().WithOne().HasForeignKey(course => course.Subject);
        model.Entity<Course>().HasData(CatalogueContent.Courses);
        model.Entity<Offer>().HasData(CatalogueContent.Offers);
        model.Entity<StudyYear>().HasData(CatalogueContent.StudyYears);
        model.Entity<Module>().HasData(CatalogueContent.Modules);

        // Two links to the same table. SQL Server allows only one of them to delete rows automatically.
        model.Entity<Course>().HasMany(course => course.NearbyCourses).WithOne().HasForeignKey(link => link.CourseId);
        model.Entity<NearbyCourse>().HasOne(link => link.Nearby).WithMany().HasForeignKey(link => link.NearbyId).OnDelete(DeleteBehavior.Restrict);
        model.Entity<NearbyCourse>().HasData(CatalogueContent.NearbyCourses);

        model.Entity<OldDepartment>().HasData(OldCatalogueContent.Departments);
        model.Entity<OldDepartment>().HasMany<OldCourse>().WithOne().HasForeignKey(course => course.DepartmentCode);
        model.Entity<OldCourse>().HasData(OldCatalogueContent.Courses);
    }
}
