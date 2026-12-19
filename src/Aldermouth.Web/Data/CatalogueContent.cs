namespace Aldermouth.Web.Data;

/// <summary>
/// The invented courses. After a change here, run "dotnet ef migrations add" and
/// "dotnet ef database update" to carry it into the database.
/// Pages list rows in Id order.
/// </summary>
public static class CatalogueContent
{
    public static readonly Course[] Courses =
    [
        new()
        {
            Id = 1,
            Slug = "computer-science",
            Name = "Computer Science",
            Award = "BSc (Hons)",
            Summary = "Learn to build software that other people can rely on, and to explain why it works.",
            LengthInYears = 3,
            Starts = "September 2027",
            UcasCode = "G40A",
            Building = "Computing building",
            EntryNote = "You do not need to have studied Computer Science before.",
        },
    ];

    public static readonly Offer[] Offers =
    [
        new()
        {
            Id = 1, CourseId = 1, Exam = "A levels", ShortExam = "A levels",
            Grades = "AAB, with an A in Maths",
            Note = "If you live in a priority area, or have been in care, the offer is ABB, still with an A in Maths.",
        },
        new()
        {
            Id = 2, CourseId = 1, Exam = "BTEC", ShortExam = "BTEC",
            Grades = "DD, plus an A in A level Maths",
            Note = "We take the National Diploma in Computing, Engineering or IT.",
        },
        new()
        {
            Id = 3, CourseId = 1, Exam = "International Baccalaureate", ShortExam = "IB",
            Grades = "34 points, with 6 in Higher Level Maths",
            Note = "Either Maths course is fine, as long as it is at Higher Level.",
        },
        new()
        {
            Id = 4, CourseId = 1, Exam = "Scottish Highers", ShortExam = "Scottish Highers",
            Grades = "AAAAB, with Advanced Higher Maths at A",
            Note = "You can take your Highers over two years.",
        },
    ];

    public static readonly StudyYear[] StudyYears =
    [
        new() { Id = 1, CourseId = 1, Number = 1, Theme = "the foundations" },
        new() { Id = 2, CourseId = 1, Number = 2, Theme = "working with others" },
        new() { Id = 3, CourseId = 1, Number = 3, Theme = "your own question" },
    ];

    public static readonly Module[] Modules =
    [
        new() { Id = 1, StudyYearId = 1, Name = "Programming", CourseworkPercent = 70 },
        new() { Id = 2, StudyYearId = 1, Name = "Algorithms and data structures", CourseworkPercent = 40 },
        new() { Id = 3, StudyYearId = 1, Name = "Computer systems", CourseworkPercent = 50 },
        new() { Id = 4, StudyYearId = 1, Name = "Discrete maths", CourseworkPercent = 20 },
        new() { Id = 5, StudyYearId = 2, Name = "Databases", CourseworkPercent = 60 },
        new() { Id = 6, StudyYearId = 2, Name = "Networks", CourseworkPercent = 40 },
        new() { Id = 7, StudyYearId = 2, Name = "Software project, in a team of six", CourseworkPercent = 100 },
        new() { Id = 8, StudyYearId = 2, Name = "Theory of computation", CourseworkPercent = 20 },
        new() { Id = 9, StudyYearId = 3, Name = "Dissertation", CourseworkPercent = 100 },
        new() { Id = 10, StudyYearId = 3, Name = "Security (option)", CourseworkPercent = 50 },
        new() { Id = 11, StudyYearId = 3, Name = "Machine learning (option)", CourseworkPercent = 60 },
        new() { Id = 12, StudyYearId = 3, Name = "Graphics (option)", CourseworkPercent = 70 },
    ];

    public static readonly NearbyCourse[] NearbyCourses =
    [
        new() { Id = 1, CourseId = 1, Slug = "computer-science-with-a-year-in-industry", Name = "Computer Science with a Year in Industry", LengthInYears = 4 },
        new() { Id = 2, CourseId = 1, Slug = "data-science", Name = "Data Science", LengthInYears = 3 },
        new() { Id = 3, CourseId = 1, Slug = "mathematics-and-computer-science", Name = "Mathematics and Computer Science", LengthInYears = 3 },
    ];
}
