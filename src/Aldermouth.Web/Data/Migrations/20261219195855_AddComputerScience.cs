using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace Aldermouth.Web.Data.Migrations
{
    /// <inheritdoc />
    public partial class AddComputerScience : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Courses",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Slug = table.Column<string>(type: "nvarchar(300)", maxLength: 300, nullable: false),
                    Name = table.Column<string>(type: "nvarchar(300)", maxLength: 300, nullable: false),
                    Award = table.Column<string>(type: "nvarchar(300)", maxLength: 300, nullable: false),
                    Summary = table.Column<string>(type: "nvarchar(300)", maxLength: 300, nullable: false),
                    LengthInYears = table.Column<int>(type: "int", nullable: false),
                    Starts = table.Column<string>(type: "nvarchar(300)", maxLength: 300, nullable: false),
                    UcasCode = table.Column<string>(type: "nvarchar(300)", maxLength: 300, nullable: false),
                    Building = table.Column<string>(type: "nvarchar(300)", maxLength: 300, nullable: false),
                    EntryNote = table.Column<string>(type: "nvarchar(300)", maxLength: 300, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Courses", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "NearbyCourses",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    CourseId = table.Column<int>(type: "int", nullable: false),
                    Slug = table.Column<string>(type: "nvarchar(300)", maxLength: 300, nullable: false),
                    Name = table.Column<string>(type: "nvarchar(300)", maxLength: 300, nullable: false),
                    LengthInYears = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_NearbyCourses", x => x.Id);
                    table.ForeignKey(
                        name: "FK_NearbyCourses_Courses_CourseId",
                        column: x => x.CourseId,
                        principalTable: "Courses",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Offers",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    CourseId = table.Column<int>(type: "int", nullable: false),
                    Exam = table.Column<string>(type: "nvarchar(300)", maxLength: 300, nullable: false),
                    ShortExam = table.Column<string>(type: "nvarchar(300)", maxLength: 300, nullable: false),
                    Grades = table.Column<string>(type: "nvarchar(300)", maxLength: 300, nullable: false),
                    Note = table.Column<string>(type: "nvarchar(300)", maxLength: 300, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Offers", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Offers_Courses_CourseId",
                        column: x => x.CourseId,
                        principalTable: "Courses",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "StudyYears",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    CourseId = table.Column<int>(type: "int", nullable: false),
                    Number = table.Column<int>(type: "int", nullable: false),
                    Theme = table.Column<string>(type: "nvarchar(300)", maxLength: 300, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_StudyYears", x => x.Id);
                    table.ForeignKey(
                        name: "FK_StudyYears_Courses_CourseId",
                        column: x => x.CourseId,
                        principalTable: "Courses",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Modules",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    StudyYearId = table.Column<int>(type: "int", nullable: false),
                    Name = table.Column<string>(type: "nvarchar(300)", maxLength: 300, nullable: false),
                    CourseworkPercent = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Modules", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Modules_StudyYears_StudyYearId",
                        column: x => x.StudyYearId,
                        principalTable: "StudyYears",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.InsertData(
                table: "Courses",
                columns: new[] { "Id", "Award", "Building", "EntryNote", "LengthInYears", "Name", "Slug", "Starts", "Summary", "UcasCode" },
                values: new object[] { 1, "BSc (Hons)", "Computing building", "You do not need to have studied Computer Science before.", 3, "Computer Science", "computer-science", "September 2027", "Learn to build software that other people can rely on, and to explain why it works.", "G40A" });

            migrationBuilder.InsertData(
                table: "NearbyCourses",
                columns: new[] { "Id", "CourseId", "LengthInYears", "Name", "Slug" },
                values: new object[,]
                {
                    { 1, 1, 4, "Computer Science with a Year in Industry", "computer-science-with-a-year-in-industry" },
                    { 2, 1, 3, "Data Science", "data-science" },
                    { 3, 1, 3, "Mathematics and Computer Science", "mathematics-and-computer-science" }
                });

            migrationBuilder.InsertData(
                table: "Offers",
                columns: new[] { "Id", "CourseId", "Exam", "Grades", "Note", "ShortExam" },
                values: new object[,]
                {
                    { 1, 1, "A levels", "AAB, with an A in Maths", "If you live in a priority area, or have been in care, the offer is ABB, still with an A in Maths.", "A levels" },
                    { 2, 1, "BTEC", "DD, plus an A in A level Maths", "We take the National Diploma in Computing, Engineering or IT.", "BTEC" },
                    { 3, 1, "International Baccalaureate", "34 points, with 6 in Higher Level Maths", "Either Maths course is fine, as long as it is at Higher Level.", "IB" },
                    { 4, 1, "Scottish Highers", "AAAAB, with Advanced Higher Maths at A", "You can take your Highers over two years.", "Scottish Highers" }
                });

            migrationBuilder.InsertData(
                table: "StudyYears",
                columns: new[] { "Id", "CourseId", "Number", "Theme" },
                values: new object[,]
                {
                    { 1, 1, 1, "the foundations" },
                    { 2, 1, 2, "working with others" },
                    { 3, 1, 3, "your own question" }
                });

            migrationBuilder.InsertData(
                table: "Modules",
                columns: new[] { "Id", "CourseworkPercent", "Name", "StudyYearId" },
                values: new object[,]
                {
                    { 1, 70, "Programming", 1 },
                    { 2, 40, "Algorithms and data structures", 1 },
                    { 3, 50, "Computer systems", 1 },
                    { 4, 20, "Discrete maths", 1 },
                    { 5, 60, "Databases", 2 },
                    { 6, 40, "Networks", 2 },
                    { 7, 100, "Software project, in a team of six", 2 },
                    { 8, 20, "Theory of computation", 2 },
                    { 9, 100, "Dissertation", 3 },
                    { 10, 50, "Security (option)", 3 },
                    { 11, 60, "Machine learning (option)", 3 },
                    { 12, 70, "Graphics (option)", 3 }
                });

            migrationBuilder.CreateIndex(
                name: "IX_Courses_Slug",
                table: "Courses",
                column: "Slug",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Modules_StudyYearId",
                table: "Modules",
                column: "StudyYearId");

            migrationBuilder.CreateIndex(
                name: "IX_NearbyCourses_CourseId",
                table: "NearbyCourses",
                column: "CourseId");

            migrationBuilder.CreateIndex(
                name: "IX_Offers_CourseId",
                table: "Offers",
                column: "CourseId");

            migrationBuilder.CreateIndex(
                name: "IX_StudyYears_CourseId",
                table: "StudyYears",
                column: "CourseId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Modules");

            migrationBuilder.DropTable(
                name: "NearbyCourses");

            migrationBuilder.DropTable(
                name: "Offers");

            migrationBuilder.DropTable(
                name: "StudyYears");

            migrationBuilder.DropTable(
                name: "Courses");
        }
    }
}
