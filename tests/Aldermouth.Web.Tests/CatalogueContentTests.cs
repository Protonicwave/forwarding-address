using Aldermouth.Web.Data;

namespace Aldermouth.Web.Tests;

public class CatalogueContentTests
{
    [Fact]
    public void Courses_keep_the_facts_the_old_site_gave()
    {
        var old = OldCatalogueContent.Courses
            .Where(course => course.Slug != "ceramics")
            .Select(course => (course.Slug, course.Title, course.LengthInYears, course.Grades));

        var moved = CatalogueContent.Courses.Select(course => (
            course.Slug,
            course.Name,
            course.LengthInYears,
            CatalogueContent.Offers.First(offer => offer.CourseId == course.Id).Grades.Split(',')[0]));

        Assert.Equal(old.Order(), moved.Order());
    }

    [Fact]
    public void Coursework_is_a_percentage()
    {
        Assert.All(CatalogueContent.Modules, module => Assert.InRange(module.CourseworkPercent, 0, 100));
    }
}
