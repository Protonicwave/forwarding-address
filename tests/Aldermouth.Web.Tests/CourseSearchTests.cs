using Aldermouth.Web.Data;
using Aldermouth.Web.Search;

namespace Aldermouth.Web.Tests;

public class CourseSearchTests
{
    private static SearchResult Find(string query, bool exactly = false) =>
        new CourseSearch(CatalogueContent.Courses, CatalogueContent.Subjects).Find(query, exactly);

    [Theory]
    [InlineData("compsci", "Computer Science", "computer science")]
    [InlineData("comp sci", "Computer Science", "computer science")]
    [InlineData("compsi", "Computer Science", "computer science")]
    [InlineData("computr scince", "Computer Science", "computer science")]
    [InlineData("phsycology", "Psychology", "psychology")]
    [InlineData("marine biolgy", "Marine Biology", "marine biology")]
    [InlineData("mech eng", "Mechanical Engineering", "mechanical engineering")]
    [InlineData("programmer", "Computer Science", "programming")]
    [InlineData("software engineer", "Computer Science", "programming")]
    [InlineData("hacker", "Cyber Security", "cyber security")]
    public void Short_names_and_typing_mistakes_are_read_as_what_was_meant(string query, string first, string read)
    {
        var result = Find(query);

        Assert.Equal(first, result.Found[0].Name);
        Assert.Equal(read, result.Read);
        Assert.True(result.Changed);
        Assert.Empty(result.LeftOut);
    }

    [Theory]
    [InlineData("Computer Science", "Computer Science")]
    [InlineData("BSc Biology", "Biology")]
    [InlineData("law degree", "Law")]
    [InlineData("law law", "Law")]
    [InlineData("phys", "Physics")]
    [InlineData("art", "Fine Art")]
    public void Words_that_already_match_are_left_alone(string query, string first)
    {
        var result = Find(query);

        Assert.Equal(first, result.Found[0].Name);
        Assert.False(result.Changed);
    }

    [Fact]
    public void A_word_no_course_mentions_is_left_out()
    {
        var result = Find("law blacksmithing");

        Assert.Equal("Law", result.Found[0].Name);
        Assert.Equal(["blacksmithing"], result.LeftOut);
        Assert.False(result.Changed);
    }

    [Fact]
    public void Searching_exactly_changes_nothing()
    {
        Assert.Empty(Find("compsci", exactly: true).Found);
        Assert.Equal("Law", Find("law", exactly: true).Found[0].Name);
    }

    [Theory]
    [InlineData("blacksmithing")]
    [InlineData("medicine")]
    [InlineData("dentistry")]
    [InlineData("architecture")]
    [InlineData("music")]
    [InlineData("xy")]
    [InlineData("degree")]
    [InlineData("?!")]
    public void Subjects_that_are_not_taught_find_nothing(string query)
    {
        Assert.Empty(Find(query).Found);
    }
}
