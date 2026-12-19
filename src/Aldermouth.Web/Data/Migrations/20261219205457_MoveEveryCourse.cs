using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace Aldermouth.Web.Data.Migrations
{
    /// <inheritdoc />
    public partial class MoveEveryCourse : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "Modules",
                keyColumn: "Id",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "Modules",
                keyColumn: "Id",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "Modules",
                keyColumn: "Id",
                keyValue: 3);

            migrationBuilder.DeleteData(
                table: "Modules",
                keyColumn: "Id",
                keyValue: 4);

            migrationBuilder.DeleteData(
                table: "Modules",
                keyColumn: "Id",
                keyValue: 5);

            migrationBuilder.DeleteData(
                table: "Modules",
                keyColumn: "Id",
                keyValue: 6);

            migrationBuilder.DeleteData(
                table: "Modules",
                keyColumn: "Id",
                keyValue: 7);

            migrationBuilder.DeleteData(
                table: "Modules",
                keyColumn: "Id",
                keyValue: 8);

            migrationBuilder.DeleteData(
                table: "Modules",
                keyColumn: "Id",
                keyValue: 9);

            migrationBuilder.DeleteData(
                table: "Modules",
                keyColumn: "Id",
                keyValue: 10);

            migrationBuilder.DeleteData(
                table: "Modules",
                keyColumn: "Id",
                keyValue: 11);

            migrationBuilder.DeleteData(
                table: "Modules",
                keyColumn: "Id",
                keyValue: 12);

            migrationBuilder.DeleteData(
                table: "NearbyCourses",
                keyColumn: "Id",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "NearbyCourses",
                keyColumn: "Id",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "NearbyCourses",
                keyColumn: "Id",
                keyValue: 3);

            migrationBuilder.DeleteData(
                table: "Offers",
                keyColumn: "Id",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "Offers",
                keyColumn: "Id",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "Offers",
                keyColumn: "Id",
                keyValue: 3);

            migrationBuilder.DeleteData(
                table: "Offers",
                keyColumn: "Id",
                keyValue: 4);

            migrationBuilder.DeleteData(
                table: "StudyYears",
                keyColumn: "Id",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "StudyYears",
                keyColumn: "Id",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "StudyYears",
                keyColumn: "Id",
                keyValue: 3);

            migrationBuilder.DropColumn(
                name: "Name",
                table: "NearbyCourses");

            migrationBuilder.DropColumn(
                name: "Slug",
                table: "NearbyCourses");

            migrationBuilder.RenameColumn(
                name: "LengthInYears",
                table: "NearbyCourses",
                newName: "NearbyId");

            migrationBuilder.AddColumn<string>(
                name: "Subject",
                table: "Courses",
                type: "nvarchar(300)",
                maxLength: 300,
                nullable: false,
                defaultValue: "");

            migrationBuilder.UpdateData(
                table: "Courses",
                keyColumn: "Id",
                keyValue: 1,
                column: "Subject",
                value: "computing");

            migrationBuilder.InsertData(
                table: "Courses",
                columns: new[] { "Id", "Award", "Building", "EntryNote", "LengthInYears", "Name", "Slug", "Starts", "Subject", "Summary", "UcasCode" },
                values: new object[,]
                {
                    { 2, "BSc (Hons)", "Station Road, Old town", "You do not need to have studied Accounting before.", 3, "Accounting and Finance", "accounting-and-finance", "September 2027", "business", "Learn what a set of accounts shows, what it can hide, and how to tell the difference.", "N420" },
                    { 3, "BSc (Hons)", "Quayside campus", "We will ask you to come for an interview.", 3, "Adult Nursing", "adult-nursing", "September 2027", "nursing", "Learn to look after adults safely, spending half of the course on placement.", "B740" },
                    { 4, "BSc (Hons)", "Computing building", "You do not need to have studied Computer Science before.", 3, "Artificial Intelligence", "artificial-intelligence", "September 2027", "computing", "Learn how machines find patterns, make decisions and get things wrong.", "G700" },
                    { 5, "BSc (Hons)", "Quayside campus", "Biology helps, but you can catch up in the first term.", 3, "Biochemistry", "biochemistry", "September 2027", "biology", "Study the chemical reactions that keep living things alive, and what happens when they fail.", "C700" },
                    { 6, "BSc (Hons)", "Quayside campus", "Any two other subjects are fine alongside Biology.", 3, "Biology", "biology", "September 2027", "biology", "Study life from single cells to whole estuaries, in the laboratory and on the mud flats.", "C100" },
                    { 7, "BSc (Hons)", "Station Road, Old town", "You do not need to have studied Business before.", 3, "Business Management", "business-management", "September 2027", "business", "Find out how organisations work by studying real ones, including firms in the town.", "N200" },
                    { 8, "BEng (Hons)", "Quayside campus", "Physics helps, but we do not ask for it.", 3, "Civil Engineering", "civil-engineering", "September 2027", "engineering", "Learn to design the bridges, roads and buildings that people use without thinking about them.", "H200" },
                    { 9, "BEng (Hons)", "Quayside campus", "Geography or Physics helps, but we do not ask for either.", 3, "Coastal and Flood Engineering", "coastal-and-flood-engineering", "September 2027", "engineering", "Learn to protect people from rivers and the sea, beside an estuary that floods.", "H250" },
                    { 10, "BSc (Hons)", "Computing building", "You do not need to have studied Computer Science before.", 4, "Computer Science with a Year in Industry", "computer-science-with-a-year-in-industry", "September 2027", "computing", "Study Computer Science, then spend a paid year doing it before you finish your degree.", "G40B" },
                    { 11, "BSc (Hons)", "Computing building", "You do not need to have studied Computer Science before.", 3, "Cyber Security", "cyber-security", "September 2027", "computing", "Learn how computer systems are attacked, and how to defend them within the law.", "G550" },
                    { 12, "BSc (Hons)", "Computing building", "You do not need to have studied Statistics or Computer Science before.", 3, "Data Science", "data-science", "September 2027", "computing", "Learn to collect data, question it and explain what it does and does not show.", "G300" },
                    { 13, "BSc (Hons)", "Station Road, Old town", "You do not need to have studied Economics before.", 3, "Economics", "economics", "September 2027", "business", "Learn why prices, wages and jobs change, and how to test what people claim about them.", "L100" },
                    { 14, "MEng (Hons)", "Quayside campus", "Physics or Electronics helps, but we do not ask for either.", 4, "Electrical and Electronic Engineering", "electrical-and-electronic-engineering", "September 2027", "engineering", "Design the circuits and power systems that other engineers depend on, over four years.", "H600" },
                    { 15, "BA (Hons)", "Bridge Street, Old town", "English Language and Literature counts as English Literature.", 3, "English Literature", "english-literature", "September 2027", "english", "Read widely from the Renaissance to last year, and learn to argue about what you read.", "Q320" },
                    { 16, "BA (Hons)", "Bridge Street, Old town", "You can start a language from scratch. We teach French, Spanish and German.", 4, "English Literature and Creative Writing with Modern Languages and a Year Abroad", "english-literature-and-creative-writing-with-modern-languages-and-a-year-abroad", "September 2027", "english", "Read, write and learn a language, then spend a year living in it.", "QW38" },
                    { 17, "BSc (Hons)", "Tidal Laboratory, Ferry Bank", "One science subject helps, but we do not ask for it.", 3, "Environmental Science", "environmental-science", "September 2027", "geography", "Measure what is happening to air, land and water, and work out what can be done about it.", "F750" },
                    { 18, "BA (Hons)", "Boat Sheds, Ferry Bank", "We will ask to see ten pieces of your work.", 3, "Fine Art", "fine-art", "September 2027", "art", "Make your own work in the Boat Sheds, with a studio space from the first week.", "W100" },
                    { 19, "BA (Hons)", "Bridge Street, Old town", "You need one of the two languages. You can start the other from scratch.", 4, "French and Spanish", "french-and-spanish", "September 2027", "english", "Study both languages to the same level, with a year living where they are spoken.", "RR14" },
                    { 20, "BA (Hons)", "Tidal Laboratory, Ferry Bank", "Any two other subjects are fine alongside Geography.", 3, "Geography", "geography", "September 2027", "geography", "Study how land, water and people shape each other, starting with the estuary outside.", "L700" },
                    { 21, "BA (Hons)", "Boat Sheds, Ferry Bank", "We will ask to see ten pieces of your work.", 3, "Graphic Design", "graphic-design", "September 2027", "art", "Learn to make words and pictures clear, on paper, on screens and on signs.", "W210" },
                    { 22, "BA (Hons)", "Market Hall, Old town", "Any two other subjects are fine alongside History.", 3, "History", "history", "September 2027", "history", "Work with original records from the first term, including those kept in the Market Hall.", "V100" },
                    { 23, "BA (Hons)", "Market Hall, Old town", "You do not need to have studied Politics before.", 3, "History and Politics", "history-and-politics", "September 2027", "history", "Study how power was won in the past and how it is used now.", "VL12" },
                    { 24, "LLB (Hons)", "Old Courthouse, Old town", "You do not need to have studied Law before.", 3, "Law", "law", "September 2027", "law", "Learn how rules are made, argued over and applied, with mock trials in the old courthouse.", "M100" },
                    { 25, "LLB (Hons)", "Old Courthouse, Old town", "You do not need to have studied Law before.", 4, "Law with French", "law-with-french", "September 2027", "law", "Study English law and French law, with a year at a French-speaking university.", "M1R1" },
                    { 26, "BSc (Hons)", "Quayside campus", "You do not need to be able to dive.", 3, "Marine Biology", "marine-biology", "September 2027", "biology", "Study life in the estuary and the open sea, with fieldwork timed around the tide.", "C160" },
                    { 27, "BSc (Hons)", "Quayside campus", "Further Maths helps, but we do not ask for it.", 3, "Mathematics", "mathematics", "September 2027", "maths", "Move from solving problems to proving why the answers are true.", "G100" },
                    { 28, "BSc (Hons)", "Quayside campus", "You do not need to have studied Computer Science before.", 3, "Mathematics and Computer Science", "mathematics-and-computer-science", "September 2027", "maths", "Study the maths that makes computing possible, and the computing that helps with the maths.", "GG14" },
                    { 29, "BEng (Hons)", "Quayside campus", "Physics helps, but we do not ask for it.", 3, "Mechanical Engineering", "mechanical-engineering", "September 2027", "engineering", "Learn to design machines that work, can be made and can be mended.", "H300" },
                    { 30, "BSc (Hons)", "Quayside campus", "We will ask you to come for an interview.", 3, "Mental Health Nursing", "mental-health-nursing", "September 2027", "nursing", "Learn to support people with their mental health, spending half of the course on placement.", "B760" },
                    { 31, "BSc (Hons)", "Tidal Laboratory, Ferry Bank", "You do not need any experience with boats.", 3, "Ocean Science", "ocean-science", "September 2027", "geography", "Study how the sea moves and changes, from the Tidal Laboratory beside the mud flats.", "F700" },
                    { 32, "BSc (Hons)", "Quayside campus", "Any third subject is fine alongside Maths and Physics.", 3, "Physics", "physics", "September 2027", "maths", "Learn to explain the world with a few rules, then test them in the laboratory.", "F300" },
                    { 33, "MPhys (Hons)", "Quayside campus", "Any third subject is fine alongside Maths and Physics.", 4, "Physics with Astronomy", "physics-with-astronomy", "September 2027", "maths", "Study physics for four years and use it to understand stars, planets and galaxies.", "F3F5" },
                    { 34, "BSc (Hons)", "Quayside campus", "We count Physical Education as a second subject, but not in place of Biology.", 3, "Physiotherapy", "physiotherapy", "September 2027", "nursing", "Learn to help people move again after injury, illness or a stroke.", "B160" },
                    { 35, "BA (Hons)", "Market Hall, Old town", "You do not need to have studied Politics before.", 3, "Politics and International Relations", "politics-and-international-relations", "September 2027", "history", "Learn how decisions are made, in town halls as well as between countries.", "L290" },
                    { 36, "BA (Hons)", "Boat Sheds, Ferry Bank", "We will ask to see ten pieces of your work.", 3, "Product Design", "product-design", "September 2027", "art", "Design useful things, then make them yourself in the Boat Sheds workshops.", "W240" },
                    { 37, "BSc (Hons)", "Quayside campus", "You do not need to have studied Psychology before.", 3, "Psychology", "psychology", "September 2027", "psychology", "Find out why people think and act as they do, and how to test it fairly.", "C800" },
                    { 38, "BSc (Hons)", "Quayside campus", "You do not need to have studied Psychology or Sociology before.", 3, "Psychology with Criminology", "psychology-with-criminology", "September 2027", "psychology", "Study why people commit crimes, how it affects others and what reduces it.", "C8M9" }
                });

            migrationBuilder.InsertData(
                table: "Offers",
                columns: new[] { "Id", "CourseId", "Exam", "Grades", "Note", "ShortExam" },
                values: new object[,]
                {
                    { 11, 1, "A levels", "AAB, with an A in Maths", "If you live in a priority area, or have been in care, the offer is ABB, still with an A in Maths.", "A levels" },
                    { 12, 1, "BTEC", "DD, plus an A in A level Maths", "We take the National Diploma in Computing, Engineering or IT.", "BTEC" },
                    { 13, 1, "International Baccalaureate", "34 points, with 6 in Higher Level Maths", "Either Maths course is fine, as long as it is at Higher Level.", "IB" },
                    { 14, 1, "Scottish Highers", "AAAAB, with Advanced Higher Maths at A", "You can take your Highers over two years.", "Scottish Highers" }
                });

            migrationBuilder.InsertData(
                table: "StudyYears",
                columns: new[] { "Id", "CourseId", "Number", "Theme" },
                values: new object[,]
                {
                    { 11, 1, 1, "the foundations" },
                    { 12, 1, 2, "working with others" },
                    { 13, 1, 3, "your own question" }
                });

            migrationBuilder.InsertData(
                table: "Modules",
                columns: new[] { "Id", "CourseworkPercent", "Name", "StudyYearId" },
                values: new object[,]
                {
                    { 111, 70, "Programming", 11 },
                    { 112, 40, "Algorithms and data structures", 11 },
                    { 113, 50, "Computer systems", 11 },
                    { 114, 20, "Discrete maths", 11 },
                    { 121, 60, "Databases", 12 },
                    { 122, 40, "Networks", 12 },
                    { 123, 100, "Software project, in a team of six", 12 },
                    { 124, 20, "Theory of computation", 12 },
                    { 131, 100, "Dissertation", 13 },
                    { 132, 50, "Security (option)", 13 },
                    { 133, 60, "Machine learning (option)", 13 },
                    { 134, 70, "Graphics (option)", 13 }
                });

            migrationBuilder.InsertData(
                table: "NearbyCourses",
                columns: new[] { "Id", "CourseId", "NearbyId" },
                values: new object[,]
                {
                    { 11, 1, 10 },
                    { 12, 1, 12 },
                    { 13, 1, 28 },
                    { 21, 2, 13 },
                    { 22, 2, 7 },
                    { 23, 2, 27 },
                    { 31, 3, 30 },
                    { 32, 3, 34 },
                    { 33, 3, 37 },
                    { 41, 4, 1 },
                    { 42, 4, 12 },
                    { 43, 4, 28 },
                    { 51, 5, 6 },
                    { 52, 5, 26 },
                    { 53, 5, 34 },
                    { 61, 6, 26 },
                    { 62, 6, 5 },
                    { 63, 6, 17 },
                    { 71, 7, 2 },
                    { 72, 7, 13 },
                    { 73, 7, 35 },
                    { 81, 8, 9 },
                    { 82, 8, 29 },
                    { 83, 8, 20 },
                    { 91, 9, 8 },
                    { 92, 9, 31 },
                    { 93, 9, 17 },
                    { 101, 10, 1 },
                    { 102, 10, 11 },
                    { 103, 10, 12 },
                    { 111, 11, 1 },
                    { 112, 11, 10 },
                    { 113, 11, 38 },
                    { 121, 12, 1 },
                    { 122, 12, 27 },
                    { 123, 12, 4 },
                    { 131, 13, 2 },
                    { 132, 13, 35 },
                    { 133, 13, 27 },
                    { 141, 14, 29 },
                    { 142, 14, 1 },
                    { 143, 14, 32 },
                    { 151, 15, 16 },
                    { 152, 15, 22 },
                    { 153, 15, 19 },
                    { 161, 16, 15 },
                    { 162, 16, 19 },
                    { 163, 16, 22 },
                    { 171, 17, 20 },
                    { 172, 17, 31 },
                    { 173, 17, 6 },
                    { 181, 18, 21 },
                    { 182, 18, 36 },
                    { 183, 18, 15 },
                    { 191, 19, 15 },
                    { 192, 19, 25 },
                    { 193, 19, 35 },
                    { 201, 20, 17 },
                    { 202, 20, 31 },
                    { 203, 20, 22 },
                    { 211, 21, 18 },
                    { 212, 21, 36 },
                    { 213, 21, 1 },
                    { 221, 22, 23 },
                    { 222, 22, 15 },
                    { 223, 22, 35 },
                    { 231, 23, 22 },
                    { 232, 23, 35 },
                    { 233, 23, 24 },
                    { 241, 24, 25 },
                    { 242, 24, 23 },
                    { 243, 24, 35 },
                    { 251, 25, 24 },
                    { 252, 25, 19 },
                    { 253, 25, 35 },
                    { 261, 26, 6 },
                    { 262, 26, 31 },
                    { 263, 26, 17 },
                    { 271, 27, 28 },
                    { 272, 27, 32 },
                    { 273, 27, 12 },
                    { 281, 28, 1 },
                    { 282, 28, 27 },
                    { 283, 28, 12 },
                    { 291, 29, 14 },
                    { 292, 29, 8 },
                    { 293, 29, 36 },
                    { 301, 30, 3 },
                    { 302, 30, 37 },
                    { 303, 30, 34 },
                    { 311, 31, 26 },
                    { 312, 31, 17 },
                    { 313, 31, 9 },
                    { 321, 32, 33 },
                    { 322, 32, 27 },
                    { 323, 32, 14 },
                    { 331, 33, 32 },
                    { 332, 33, 27 },
                    { 333, 33, 31 },
                    { 341, 34, 3 },
                    { 342, 34, 37 },
                    { 343, 34, 6 },
                    { 351, 35, 23 },
                    { 352, 35, 13 },
                    { 353, 35, 24 },
                    { 361, 36, 18 },
                    { 362, 36, 21 },
                    { 363, 36, 29 },
                    { 371, 37, 38 },
                    { 372, 37, 30 },
                    { 373, 37, 6 },
                    { 381, 38, 37 },
                    { 382, 38, 24 },
                    { 383, 38, 35 }
                });

            migrationBuilder.InsertData(
                table: "Offers",
                columns: new[] { "Id", "CourseId", "Exam", "Grades", "Note", "ShortExam" },
                values: new object[,]
                {
                    { 21, 2, "A levels", "ABB, with a B in Maths", "If you live in a priority area, or have been in care, the offer is BBB, still with a B in Maths.", "A levels" },
                    { 22, 2, "BTEC", "DD, plus a B in A level Maths", "We take the National Diploma in Business.", "BTEC" },
                    { 23, 2, "International Baccalaureate", "32 points, with 5 in Higher Level Maths", "Either Maths course is fine, as long as it is at Higher Level.", "IB" },
                    { 24, 2, "Scottish Highers", "AAABB, with Advanced Higher Maths at B", "You can take your Highers over two years.", "Scottish Highers" },
                    { 31, 3, "A levels", "BBB", "If you live in a priority area, or have been in care, the offer is BBC.", "A levels" },
                    { 32, 3, "BTEC", "DMM", "We take the National Extended Diploma in Health and Social Care or Applied Science.", "BTEC" },
                    { 33, 3, "International Baccalaureate", "30 points", "Any subjects count, as long as three are at Higher Level.", "IB" },
                    { 34, 3, "Scottish Highers", "AABBB", "You can take your Highers over two years.", "Scottish Highers" },
                    { 41, 4, "A levels", "AAA, with an A in Maths", "If you live in a priority area, or have been in care, the offer is AAB, still with an A in Maths.", "A levels" },
                    { 42, 4, "BTEC", "D*D, plus an A in A level Maths", "We take the National Diploma in Computing, Engineering or IT.", "BTEC" },
                    { 43, 4, "International Baccalaureate", "36 points, with 6 in Higher Level Maths", "Either Maths course is fine, as long as it is at Higher Level.", "IB" },
                    { 44, 4, "Scottish Highers", "AAAAA, with Advanced Higher Maths at A", "You can take your Highers over two years.", "Scottish Highers" },
                    { 51, 5, "A levels", "AAB, with an A in Chemistry", "If you live in a priority area, or have been in care, the offer is ABB, still with an A in Chemistry.", "A levels" },
                    { 52, 5, "BTEC", "DD, plus an A in A level Chemistry", "We take the National Diploma in Applied Science.", "BTEC" },
                    { 53, 5, "International Baccalaureate", "34 points, with 6 in Higher Level Chemistry", "Your other two Higher Level subjects can be anything.", "IB" },
                    { 54, 5, "Scottish Highers", "AAAAB, with Advanced Higher Chemistry at A", "You can take your Highers over two years.", "Scottish Highers" },
                    { 61, 6, "A levels", "ABB, with a B in Biology", "If you live in a priority area, or have been in care, the offer is BBB, still with a B in Biology.", "A levels" },
                    { 62, 6, "BTEC", "DD, plus a B in A level Biology", "We take the National Diploma in Applied Science.", "BTEC" },
                    { 63, 6, "International Baccalaureate", "32 points, with 5 in Higher Level Biology", "Your other two Higher Level subjects can be anything.", "IB" },
                    { 64, 6, "Scottish Highers", "AAABB, with Advanced Higher Biology at B", "You can take your Highers over two years.", "Scottish Highers" },
                    { 71, 7, "A levels", "ABB", "If you live in a priority area, or have been in care, the offer is BBB.", "A levels" },
                    { 72, 7, "BTEC", "DDM", "We take the National Extended Diploma in Business.", "BTEC" },
                    { 73, 7, "International Baccalaureate", "32 points", "Any subjects count, as long as three are at Higher Level.", "IB" },
                    { 74, 7, "Scottish Highers", "AAABB", "You can take your Highers over two years.", "Scottish Highers" },
                    { 81, 8, "A levels", "ABB, with a B in Maths", "If you live in a priority area, or have been in care, the offer is BBB, still with a B in Maths.", "A levels" },
                    { 82, 8, "BTEC", "DD, plus a B in A level Maths", "We take the National Diploma in Engineering.", "BTEC" },
                    { 83, 8, "International Baccalaureate", "32 points, with 5 in Higher Level Maths", "Either Maths course is fine, as long as it is at Higher Level.", "IB" },
                    { 84, 8, "Scottish Highers", "AAABB, with Advanced Higher Maths at B", "You can take your Highers over two years.", "Scottish Highers" },
                    { 91, 9, "A levels", "ABB, with a B in Maths", "If you live in a priority area, or have been in care, the offer is BBB, still with a B in Maths.", "A levels" },
                    { 92, 9, "BTEC", "DD, plus a B in A level Maths", "We take the National Diploma in Engineering.", "BTEC" },
                    { 93, 9, "International Baccalaureate", "32 points, with 5 in Higher Level Maths", "Either Maths course is fine, as long as it is at Higher Level.", "IB" },
                    { 94, 9, "Scottish Highers", "AAABB, with Advanced Higher Maths at B", "You can take your Highers over two years.", "Scottish Highers" },
                    { 101, 10, "A levels", "AAB, with an A in Maths", "If you live in a priority area, or have been in care, the offer is ABB, still with an A in Maths.", "A levels" },
                    { 102, 10, "BTEC", "DD, plus an A in A level Maths", "We take the National Diploma in Computing, Engineering or IT.", "BTEC" },
                    { 103, 10, "International Baccalaureate", "34 points, with 6 in Higher Level Maths", "Either Maths course is fine, as long as it is at Higher Level.", "IB" },
                    { 104, 10, "Scottish Highers", "AAAAB, with Advanced Higher Maths at A", "You can take your Highers over two years.", "Scottish Highers" },
                    { 111, 11, "A levels", "ABB", "If you live in a priority area, or have been in care, the offer is BBB.", "A levels" },
                    { 112, 11, "BTEC", "DDM", "We take the National Extended Diploma in Computing, Engineering or IT.", "BTEC" },
                    { 113, 11, "International Baccalaureate", "32 points", "Any subjects count, as long as three are at Higher Level.", "IB" },
                    { 114, 11, "Scottish Highers", "AAABB", "You can take your Highers over two years.", "Scottish Highers" },
                    { 121, 12, "A levels", "AAB, with an A in Maths", "If you live in a priority area, or have been in care, the offer is ABB, still with an A in Maths.", "A levels" },
                    { 122, 12, "BTEC", "DD, plus an A in A level Maths", "We take the National Diploma in Computing, Engineering or IT.", "BTEC" },
                    { 123, 12, "International Baccalaureate", "34 points, with 6 in Higher Level Maths", "Either Maths course is fine, as long as it is at Higher Level.", "IB" },
                    { 124, 12, "Scottish Highers", "AAAAB, with Advanced Higher Maths at A", "You can take your Highers over two years.", "Scottish Highers" },
                    { 131, 13, "A levels", "AAB, with an A in Maths", "If you live in a priority area, or have been in care, the offer is ABB, still with an A in Maths.", "A levels" },
                    { 132, 13, "BTEC", "DD, plus an A in A level Maths", "We take the National Diploma in Business.", "BTEC" },
                    { 133, 13, "International Baccalaureate", "34 points, with 6 in Higher Level Maths", "Either Maths course is fine, as long as it is at Higher Level.", "IB" },
                    { 134, 13, "Scottish Highers", "AAAAB, with Advanced Higher Maths at A", "You can take your Highers over two years.", "Scottish Highers" },
                    { 141, 14, "A levels", "AAB, with an A in Maths", "If you live in a priority area, or have been in care, the offer is ABB, still with an A in Maths.", "A levels" },
                    { 142, 14, "BTEC", "DD, plus an A in A level Maths", "We take the National Diploma in Engineering.", "BTEC" },
                    { 143, 14, "International Baccalaureate", "34 points, with 6 in Higher Level Maths", "Either Maths course is fine, as long as it is at Higher Level.", "IB" },
                    { 144, 14, "Scottish Highers", "AAAAB, with Advanced Higher Maths at A", "You can take your Highers over two years.", "Scottish Highers" },
                    { 151, 15, "A levels", "ABB, with a B in English Literature", "If you live in a priority area, or have been in care, the offer is BBB, still with a B in English Literature.", "A levels" },
                    { 152, 15, "BTEC", "DD, plus a B in A level English Literature", "We take the National Diploma in any subject.", "BTEC" },
                    { 153, 15, "International Baccalaureate", "32 points, with 5 in Higher Level English", "Your other two Higher Level subjects can be anything.", "IB" },
                    { 154, 15, "Scottish Highers", "AAABB, with Advanced Higher English at B", "You can take your Highers over two years.", "Scottish Highers" },
                    { 161, 16, "A levels", "ABB, with a B in English Literature", "If you live in a priority area, or have been in care, the offer is BBB, still with a B in English Literature.", "A levels" },
                    { 162, 16, "BTEC", "DD, plus a B in A level English Literature", "We take the National Diploma in any subject.", "BTEC" },
                    { 163, 16, "International Baccalaureate", "32 points, with 5 in Higher Level English", "Your other two Higher Level subjects can be anything.", "IB" },
                    { 164, 16, "Scottish Highers", "AAABB, with Advanced Higher English at B", "You can take your Highers over two years.", "Scottish Highers" },
                    { 171, 17, "A levels", "BBB", "If you live in a priority area, or have been in care, the offer is BBC.", "A levels" },
                    { 172, 17, "BTEC", "DMM", "We take the National Extended Diploma in Applied Science.", "BTEC" },
                    { 173, 17, "International Baccalaureate", "30 points", "Any subjects count, as long as three are at Higher Level.", "IB" },
                    { 174, 17, "Scottish Highers", "AABBB", "You can take your Highers over two years.", "Scottish Highers" },
                    { 181, 18, "A levels", "BBC", "If you live in a priority area, or have been in care, the offer is BCC.", "A levels" },
                    { 182, 18, "BTEC", "MMM", "We take the National Extended Diploma in Art and Design.", "BTEC" },
                    { 183, 18, "International Baccalaureate", "28 points", "Any subjects count, as long as three are at Higher Level.", "IB" },
                    { 184, 18, "Scottish Highers", "ABBBB", "You can take your Highers over two years.", "Scottish Highers" },
                    { 191, 19, "A levels", "BBB, with a B in French or Spanish", "If you live in a priority area, or have been in care, the offer is BBC, still with a B in French or Spanish.", "A levels" },
                    { 192, 19, "BTEC", "DM, plus a B in A level French or Spanish", "We take the National Diploma in any subject.", "BTEC" },
                    { 193, 19, "International Baccalaureate", "30 points, with 5 in Higher Level French or Spanish", "Your other two Higher Level subjects can be anything.", "IB" },
                    { 194, 19, "Scottish Highers", "AABBB, with Advanced Higher French or Spanish at B", "You can take your Highers over two years.", "Scottish Highers" },
                    { 201, 20, "A levels", "ABB, with a B in Geography", "If you live in a priority area, or have been in care, the offer is BBB, still with a B in Geography.", "A levels" },
                    { 202, 20, "BTEC", "DD, plus a B in A level Geography", "We take the National Diploma in Applied Science.", "BTEC" },
                    { 203, 20, "International Baccalaureate", "32 points, with 5 in Higher Level Geography", "Your other two Higher Level subjects can be anything.", "IB" },
                    { 204, 20, "Scottish Highers", "AAABB, with Advanced Higher Geography at B", "You can take your Highers over two years.", "Scottish Highers" },
                    { 211, 21, "A levels", "BBC", "If you live in a priority area, or have been in care, the offer is BCC.", "A levels" },
                    { 212, 21, "BTEC", "MMM", "We take the National Extended Diploma in Art and Design.", "BTEC" },
                    { 213, 21, "International Baccalaureate", "28 points", "Any subjects count, as long as three are at Higher Level.", "IB" },
                    { 214, 21, "Scottish Highers", "ABBBB", "You can take your Highers over two years.", "Scottish Highers" },
                    { 221, 22, "A levels", "ABB, with a B in History", "If you live in a priority area, or have been in care, the offer is BBB, still with a B in History.", "A levels" },
                    { 222, 22, "BTEC", "DD, plus a B in A level History", "We take the National Diploma in any subject.", "BTEC" },
                    { 223, 22, "International Baccalaureate", "32 points, with 5 in Higher Level History", "Your other two Higher Level subjects can be anything.", "IB" },
                    { 224, 22, "Scottish Highers", "AAABB, with Advanced Higher History at B", "You can take your Highers over two years.", "Scottish Highers" },
                    { 231, 23, "A levels", "ABB, with a B in History", "If you live in a priority area, or have been in care, the offer is BBB, still with a B in History.", "A levels" },
                    { 232, 23, "BTEC", "DD, plus a B in A level History", "We take the National Diploma in any subject.", "BTEC" },
                    { 233, 23, "International Baccalaureate", "32 points, with 5 in Higher Level History", "Your other two Higher Level subjects can be anything.", "IB" },
                    { 234, 23, "Scottish Highers", "AAABB, with Advanced Higher History at B", "You can take your Highers over two years.", "Scottish Highers" },
                    { 241, 24, "A levels", "AAB", "If you live in a priority area, or have been in care, the offer is ABB.", "A levels" },
                    { 242, 24, "BTEC", "DDD", "We take the National Extended Diploma in any subject.", "BTEC" },
                    { 243, 24, "International Baccalaureate", "34 points", "Any subjects count, as long as three are at Higher Level.", "IB" },
                    { 244, 24, "Scottish Highers", "AAAAB", "You can take your Highers over two years.", "Scottish Highers" },
                    { 251, 25, "A levels", "AAB, with an A in French", "If you live in a priority area, or have been in care, the offer is ABB, still with an A in French.", "A levels" },
                    { 252, 25, "BTEC", "DD, plus an A in A level French", "We take the National Diploma in any subject.", "BTEC" },
                    { 253, 25, "International Baccalaureate", "34 points, with 6 in Higher Level French", "Your other two Higher Level subjects can be anything.", "IB" },
                    { 254, 25, "Scottish Highers", "AAAAB, with Advanced Higher French at A", "You can take your Highers over two years.", "Scottish Highers" },
                    { 261, 26, "A levels", "ABB, with a B in Biology", "If you live in a priority area, or have been in care, the offer is BBB, still with a B in Biology.", "A levels" },
                    { 262, 26, "BTEC", "DD, plus a B in A level Biology", "We take the National Diploma in Applied Science.", "BTEC" },
                    { 263, 26, "International Baccalaureate", "32 points, with 5 in Higher Level Biology", "Your other two Higher Level subjects can be anything.", "IB" },
                    { 264, 26, "Scottish Highers", "AAABB, with Advanced Higher Biology at B", "You can take your Highers over two years.", "Scottish Highers" },
                    { 271, 27, "A levels", "AAA, with an A in Maths", "If you live in a priority area, or have been in care, the offer is AAB, still with an A in Maths.", "A levels" },
                    { 272, 27, "BTEC", "D*D, plus an A in A level Maths", "We take the National Diploma in Engineering or Applied Science.", "BTEC" },
                    { 273, 27, "International Baccalaureate", "36 points, with 6 in Higher Level Maths", "Either Maths course is fine, as long as it is at Higher Level.", "IB" },
                    { 274, 27, "Scottish Highers", "AAAAA, with Advanced Higher Maths at A", "You can take your Highers over two years.", "Scottish Highers" },
                    { 281, 28, "A levels", "AAA, with an A in Maths", "If you live in a priority area, or have been in care, the offer is AAB, still with an A in Maths.", "A levels" },
                    { 282, 28, "BTEC", "D*D, plus an A in A level Maths", "We take the National Diploma in Engineering or Applied Science.", "BTEC" },
                    { 283, 28, "International Baccalaureate", "36 points, with 6 in Higher Level Maths", "Either Maths course is fine, as long as it is at Higher Level.", "IB" },
                    { 284, 28, "Scottish Highers", "AAAAA, with Advanced Higher Maths at A", "You can take your Highers over two years.", "Scottish Highers" },
                    { 291, 29, "A levels", "AAB, with an A in Maths", "If you live in a priority area, or have been in care, the offer is ABB, still with an A in Maths.", "A levels" },
                    { 292, 29, "BTEC", "DD, plus an A in A level Maths", "We take the National Diploma in Engineering.", "BTEC" },
                    { 293, 29, "International Baccalaureate", "34 points, with 6 in Higher Level Maths", "Either Maths course is fine, as long as it is at Higher Level.", "IB" },
                    { 294, 29, "Scottish Highers", "AAAAB, with Advanced Higher Maths at A", "You can take your Highers over two years.", "Scottish Highers" },
                    { 301, 30, "A levels", "BBB", "If you live in a priority area, or have been in care, the offer is BBC.", "A levels" },
                    { 302, 30, "BTEC", "DMM", "We take the National Extended Diploma in Health and Social Care or Applied Science.", "BTEC" },
                    { 303, 30, "International Baccalaureate", "30 points", "Any subjects count, as long as three are at Higher Level.", "IB" },
                    { 304, 30, "Scottish Highers", "AABBB", "You can take your Highers over two years.", "Scottish Highers" },
                    { 311, 31, "A levels", "ABB, with a B in Maths or Physics", "If you live in a priority area, or have been in care, the offer is BBB, still with a B in Maths or Physics.", "A levels" },
                    { 312, 31, "BTEC", "DD, plus a B in A level Maths or Physics", "We take the National Diploma in Applied Science.", "BTEC" },
                    { 313, 31, "International Baccalaureate", "32 points, with 5 in Higher Level Maths or Physics", "Your other two Higher Level subjects can be anything.", "IB" },
                    { 314, 31, "Scottish Highers", "AAABB, with Advanced Higher Maths or Physics at B", "You can take your Highers over two years.", "Scottish Highers" },
                    { 321, 32, "A levels", "AAB, with an A in Maths and in Physics", "If you live in a priority area, or have been in care, the offer is ABB, with an A in either Maths or Physics.", "A levels" },
                    { 322, 32, "BTEC", "D, plus an A in A level Maths and A level Physics", "We take the National Extended Certificate in Engineering or Applied Science.", "BTEC" },
                    { 323, 32, "International Baccalaureate", "34 points, with 6 in Higher Level Maths and Physics", "Your third Higher Level subject can be anything.", "IB" },
                    { 324, 32, "Scottish Highers", "AAAAB, with Advanced Higher Maths and Physics at A", "You can take your Highers over two years.", "Scottish Highers" },
                    { 331, 33, "A levels", "AAA, with an A in Maths and in Physics", "If you live in a priority area, or have been in care, the offer is AAB, still with an A in Maths and in Physics.", "A levels" },
                    { 332, 33, "BTEC", "D, plus an A in A level Maths and A level Physics", "We take the National Extended Certificate in Engineering or Applied Science.", "BTEC" },
                    { 333, 33, "International Baccalaureate", "36 points, with 6 in Higher Level Maths and Physics", "Your third Higher Level subject can be anything.", "IB" },
                    { 334, 33, "Scottish Highers", "AAAAA, with Advanced Higher Maths and Physics at A", "You can take your Highers over two years.", "Scottish Highers" },
                    { 341, 34, "A levels", "AAB, with an A in Biology", "If you live in a priority area, or have been in care, the offer is ABB, still with an A in Biology.", "A levels" },
                    { 342, 34, "BTEC", "DD, plus an A in A level Biology", "We take the National Diploma in Health and Social Care or Applied Science.", "BTEC" },
                    { 343, 34, "International Baccalaureate", "34 points, with 6 in Higher Level Biology", "Your other two Higher Level subjects can be anything.", "IB" },
                    { 344, 34, "Scottish Highers", "AAAAB, with Advanced Higher Biology at A", "You can take your Highers over two years.", "Scottish Highers" },
                    { 351, 35, "A levels", "ABB", "If you live in a priority area, or have been in care, the offer is BBB.", "A levels" },
                    { 352, 35, "BTEC", "DDM", "We take the National Extended Diploma in any subject.", "BTEC" },
                    { 353, 35, "International Baccalaureate", "32 points", "Any subjects count, as long as three are at Higher Level.", "IB" },
                    { 354, 35, "Scottish Highers", "AAABB", "You can take your Highers over two years.", "Scottish Highers" },
                    { 361, 36, "A levels", "BBC", "If you live in a priority area, or have been in care, the offer is BCC.", "A levels" },
                    { 362, 36, "BTEC", "MMM", "We take the National Extended Diploma in Art and Design.", "BTEC" },
                    { 363, 36, "International Baccalaureate", "28 points", "Any subjects count, as long as three are at Higher Level.", "IB" },
                    { 364, 36, "Scottish Highers", "ABBBB", "You can take your Highers over two years.", "Scottish Highers" },
                    { 371, 37, "A levels", "AAB", "If you live in a priority area, or have been in care, the offer is ABB.", "A levels" },
                    { 372, 37, "BTEC", "DDD", "We take the National Extended Diploma in any subject.", "BTEC" },
                    { 373, 37, "International Baccalaureate", "34 points", "Any subjects count, as long as three are at Higher Level.", "IB" },
                    { 374, 37, "Scottish Highers", "AAAAB", "You can take your Highers over two years.", "Scottish Highers" },
                    { 381, 38, "A levels", "ABB", "If you live in a priority area, or have been in care, the offer is BBB.", "A levels" },
                    { 382, 38, "BTEC", "DDM", "We take the National Extended Diploma in any subject.", "BTEC" },
                    { 383, 38, "International Baccalaureate", "32 points", "Any subjects count, as long as three are at Higher Level.", "IB" },
                    { 384, 38, "Scottish Highers", "AAABB", "You can take your Highers over two years.", "Scottish Highers" }
                });

            migrationBuilder.InsertData(
                table: "StudyYears",
                columns: new[] { "Id", "CourseId", "Number", "Theme" },
                values: new object[,]
                {
                    { 21, 2, 1, "keeping the books" },
                    { 22, 2, 2, "advice and judgement" },
                    { 23, 2, 3, "your own question" },
                    { 31, 3, 1, "the basics of care" },
                    { 32, 3, 2, "on the wards" },
                    { 33, 3, 3, "ready to register" },
                    { 41, 4, 1, "the foundations" },
                    { 42, 4, 2, "machines that learn" },
                    { 43, 4, 3, "your own question" },
                    { 51, 5, 1, "the chemistry of life" },
                    { 52, 5, 2, "inside the cell" },
                    { 53, 5, 3, "your own experiment" },
                    { 61, 6, 1, "the living world" },
                    { 62, 6, 2, "how bodies work" },
                    { 63, 6, 3, "your own experiment" },
                    { 71, 7, 1, "how business works" },
                    { 72, 7, 2, "making it run" },
                    { 73, 7, 3, "making it last" },
                    { 81, 8, 1, "forces and materials" },
                    { 82, 8, 2, "ground, water and structures" },
                    { 83, 8, 3, "a design of your own" },
                    { 91, 9, 1, "forces and tides" },
                    { 92, 9, 2, "rivers, sand and risk" },
                    { 93, 9, 3, "a design of your own" },
                    { 101, 10, 1, "the foundations" },
                    { 102, 10, 2, "working with others" },
                    { 103, 10, 3, "in industry" },
                    { 104, 10, 4, "your own question" },
                    { 111, 11, 1, "how systems work" },
                    { 112, 11, 2, "how systems fail" },
                    { 113, 11, 3, "an investigation of your own" },
                    { 121, 12, 1, "numbers and code" },
                    { 122, 12, 2, "patterns and models" },
                    { 123, 12, 3, "your own question" },
                    { 131, 13, 1, "how economies work" },
                    { 132, 13, 2, "testing ideas" },
                    { 133, 13, 3, "your own question" },
                    { 141, 14, 1, "circuits and logic" },
                    { 142, 14, 2, "signals and power" },
                    { 143, 14, 3, "a project of your own" },
                    { 144, 14, 4, "engineering in a team" },
                    { 151, 15, 1, "ways of reading" },
                    { 152, 15, 2, "writers in their time" },
                    { 153, 15, 3, "your own question" },
                    { 161, 16, 1, "reading and writing" },
                    { 162, 16, 2, "finding a voice" },
                    { 163, 16, 3, "abroad" },
                    { 164, 16, 4, "your own book" },
                    { 171, 17, 1, "air, land and water" },
                    { 172, 17, 2, "damage and repair" },
                    { 173, 17, 3, "your own question" },
                    { 181, 18, 1, "trying everything" },
                    { 182, 18, 2, "finding your subject" },
                    { 183, 18, 3, "your own show" },
                    { 191, 19, 1, "building fluency" },
                    { 192, 19, 2, "language in use" },
                    { 193, 19, 3, "abroad" },
                    { 194, 19, 4, "working between languages" },
                    { 201, 20, 1, "people and places" },
                    { 202, 20, 2, "measuring the world" },
                    { 203, 20, 3, "your own question" },
                    { 211, 21, 1, "type and image" },
                    { 212, 21, 2, "page and screen" },
                    { 213, 21, 3, "your own show" },
                    { 221, 22, 1, "reading the past" },
                    { 222, 22, 2, "whose history" },
                    { 223, 22, 3, "your own question" },
                    { 231, 23, 1, "past and present" },
                    { 232, 23, 2, "power and ideas" },
                    { 233, 23, 3, "your own question" },
                    { 241, 24, 1, "how law is made" },
                    { 242, 24, 2, "rights and duties" },
                    { 243, 24, 3, "law in practice" },
                    { 251, 25, 1, "two legal systems" },
                    { 252, 25, 2, "rights and duties" },
                    { 253, 25, 3, "abroad" },
                    { 254, 25, 4, "law in practice" },
                    { 261, 26, 1, "life and water" },
                    { 262, 26, 2, "the living coast" },
                    { 263, 26, 3, "your own experiment" },
                    { 271, 27, 1, "the foundations" },
                    { 272, 27, 2, "proof and change" },
                    { 273, 27, 3, "your own problem" },
                    { 281, 28, 1, "proof and programs" },
                    { 282, 28, 2, "structure and speed" },
                    { 283, 28, 3, "your own problem" },
                    { 291, 29, 1, "forces and heat" },
                    { 292, 29, 2, "making things move" },
                    { 293, 29, 3, "a design of your own" },
                    { 301, 30, 1, "listening and learning" },
                    { 302, 30, 2, "care in the community" },
                    { 303, 30, 3, "ready to register" },
                    { 311, 31, 1, "how the sea works" },
                    { 312, 31, 2, "measuring the sea" },
                    { 313, 31, 3, "your own question" },
                    { 321, 32, 1, "matter and motion" },
                    { 322, 32, 2, "the very small" },
                    { 323, 32, 3, "your own project" },
                    { 331, 33, 1, "matter and motion" },
                    { 332, 33, 2, "light and stars" },
                    { 333, 33, 3, "the wider universe" },
                    { 334, 33, 4, "your own project" },
                    { 341, 34, 1, "how bodies move" },
                    { 342, 34, 2, "helping people recover" },
                    { 343, 34, 3, "ready to register" },
                    { 351, 35, 1, "who decides" },
                    { 352, 35, 2, "ideas and nations" },
                    { 353, 35, 3, "your own question" },
                    { 361, 36, 1, "making and breaking" },
                    { 362, 36, 2, "from idea to object" },
                    { 363, 36, 3, "your own show" },
                    { 371, 37, 1, "minds and methods" },
                    { 372, 37, 2, "people and their lives" },
                    { 373, 37, 3, "your own study" },
                    { 381, 38, 1, "minds and methods" },
                    { 382, 38, 2, "crime and its effects" },
                    { 383, 38, 3, "your own study" }
                });

            migrationBuilder.InsertData(
                table: "Modules",
                columns: new[] { "Id", "CourseworkPercent", "Name", "StudyYearId" },
                values: new object[,]
                {
                    { 211, 30, "Financial accounting", 21 },
                    { 212, 40, "Management accounting", 21 },
                    { 213, 30, "Microeconomics", 21 },
                    { 214, 100, "Business writing", 21 },
                    { 221, 50, "Auditing", 22 },
                    { 222, 30, "Taxation", 22 },
                    { 223, 40, "Corporate finance", 22 },
                    { 224, 100, "Accounting software", 22 },
                    { 231, 100, "Dissertation", 23 },
                    { 232, 60, "Forensic accounting (option)", 23 },
                    { 233, 40, "Investment (option)", 23 },
                    { 234, 50, "Financial regulation (option)", 23 },
                    { 311, 20, "Anatomy and physiology", 31 },
                    { 312, 60, "Care skills", 31 },
                    { 313, 100, "First placement", 31 },
                    { 314, 70, "Health and society", 31 },
                    { 321, 30, "Medicines and how they work", 32 },
                    { 322, 50, "Acute care", 32 },
                    { 323, 100, "Second placement", 32 },
                    { 324, 60, "Long-term conditions", 32 },
                    { 331, 70, "Leading a care team", 33 },
                    { 332, 100, "Final placement", 33 },
                    { 411, 70, "Programming", 41 },
                    { 412, 60, "Introduction to artificial intelligence", 41 },
                    { 413, 20, "Discrete maths", 41 },
                    { 414, 50, "Computer systems", 41 },
                    { 421, 60, "Machine learning", 42 },
                    { 422, 20, "Logic and reasoning", 42 },
                    { 423, 100, "Software project, in a team of six", 42 },
                    { 424, 60, "Language and computers", 42 },
                    { 431, 100, "Dissertation", 43 },
                    { 432, 80, "Robotics (option)", 43 },
                    { 433, 60, "Computer vision (option)", 43 },
                    { 434, 100, "Ethics of AI (option)", 43 },
                    { 511, 30, "Cells", 51 },
                    { 512, 30, "Biological chemistry", 51 },
                    { 513, 30, "Organic chemistry", 51 },
                    { 514, 30, "Genetics", 51 },
                    { 521, 30, "Enzymes", 52 },
                    { 522, 30, "Metabolism", 52 },
                    { 523, 100, "Laboratory skills", 52 },
                    { 524, 40, "Proteins", 52 },
                    { 531, 100, "Research project", 53 },
                    { 532, 50, "Drug design (option)", 53 },
                    { 533, 40, "The chemistry of disease (option)", 53 },
                    { 534, 50, "Plant biochemistry (option)", 53 },
                    { 611, 30, "Cells", 61 },
                    { 612, 30, "Genetics", 61 },
                    { 613, 50, "Ecology", 61 },
                    { 614, 40, "Plants", 61 },
                    { 621, 40, "Evolution", 62 },
                    { 622, 30, "Physiology", 62 },
                    { 623, 100, "Laboratory skills", 62 },
                    { 624, 40, "Microbes", 62 },
                    { 631, 100, "Research project", 63 },
                    { 632, 60, "Conservation (option)", 63 },
                    { 633, 50, "Animal behaviour (option)", 63 },
                    { 634, 40, "Infection (option)", 63 },
                    { 711, 60, "How organisations work", 71 },
                    { 712, 70, "Marketing", 71 },
                    { 713, 30, "Financial accounting", 71 },
                    { 714, 40, "Economics for managers", 71 },
                    { 721, 60, "Managing people", 72 },
                    { 722, 50, "Running operations", 72 },
                    { 723, 30, "Business law", 72 },
                    { 724, 80, "Project management", 72 },
                    { 731, 100, "Dissertation", 73 },
                    { 732, 60, "Strategy", 73 },
                    { 733, 100, "Starting a business (option)", 73 },
                    { 734, 50, "International business (option)", 73 },
                    { 735, 60, "Managing change (option)", 73 },
                    { 811, 20, "Engineering maths", 81 },
                    { 812, 40, "Mechanics of materials", 81 },
                    { 813, 70, "Surveying", 81 },
                    { 814, 100, "Drawing and modelling", 81 },
                    { 821, 40, "Structures", 82 },
                    { 822, 40, "Soil mechanics", 82 },
                    { 823, 40, "Hydraulics", 82 },
                    { 824, 50, "Building materials", 82 },
                    { 831, 100, "Individual project", 83 },
                    { 832, 100, "Design project, in a team", 83 },
                    { 833, 50, "Bridges (option)", 83 },
                    { 834, 50, "Railways (option)", 83 },
                    { 835, 50, "Water supply (option)", 83 },
                    { 911, 20, "Engineering maths", 91 },
                    { 912, 40, "Mechanics of materials", 91 },
                    { 913, 40, "Tides", 91 },
                    { 914, 100, "Drawing and modelling", 91 },
                    { 921, 40, "Hydraulics", 92 },
                    { 922, 50, "How sediment moves", 92 },
                    { 923, 60, "Flood risk", 92 },
                    { 924, 40, "Soil mechanics", 92 },
                    { 931, 100, "Individual project", 93 },
                    { 932, 100, "Coastal design", 93 },
                    { 933, 60, "Sea walls and harbours (option)", 93 },
                    { 934, 70, "Working with natural defences (option)", 93 },
                    { 935, 50, "Flood forecasting (option)", 93 },
                    { 1011, 70, "Programming", 101 },
                    { 1012, 40, "Algorithms and data structures", 101 },
                    { 1013, 50, "Computer systems", 101 },
                    { 1014, 20, "Discrete maths", 101 },
                    { 1021, 60, "Databases", 102 },
                    { 1022, 40, "Networks", 102 },
                    { 1023, 100, "Software project, in a team of six", 102 },
                    { 1024, 20, "Theory of computation", 102 },
                    { 1031, 100, "Industrial placement", 103 },
                    { 1041, 100, "Dissertation", 104 },
                    { 1042, 50, "Security (option)", 104 },
                    { 1043, 60, "Machine learning (option)", 104 },
                    { 1044, 70, "Graphics (option)", 104 },
                    { 1111, 70, "Programming", 111 },
                    { 1112, 50, "Computer systems", 111 },
                    { 1113, 50, "Introduction to security", 111 },
                    { 1114, 20, "Discrete maths", 111 },
                    { 1121, 40, "Networks", 112 },
                    { 1122, 30, "Cryptography", 112 },
                    { 1123, 100, "Software project, in a team of six", 112 },
                    { 1124, 80, "Attack and defence", 112 },
                    { 1131, 100, "Dissertation", 113 },
                    { 1132, 70, "Digital forensics", 113 },
                    { 1133, 70, "Security and the law (option)", 113 },
                    { 1134, 60, "Safer software (option)", 113 },
                    { 1135, 80, "Security for small firms (option)", 113 },
                    { 1211, 70, "Programming", 121 },
                    { 1212, 30, "Probability and statistics", 121 },
                    { 1213, 20, "Discrete maths", 121 },
                    { 1214, 100, "Telling stories with data", 121 },
                    { 1221, 60, "Databases", 122 },
                    { 1222, 60, "Machine learning", 122 },
                    { 1223, 50, "Linear models", 122 },
                    { 1224, 100, "Data in practice, in a team", 122 },
                    { 1231, 100, "Dissertation", 123 },
                    { 1232, 50, "Forecasting (option)", 123 },
                    { 1233, 80, "Data and privacy (option)", 123 },
                    { 1234, 60, "Health data (option)", 123 },
                    { 1311, 30, "Microeconomics", 131 },
                    { 1312, 30, "Macroeconomics", 131 },
                    { 1313, 20, "Maths and statistics for economists", 131 },
                    { 1314, 60, "Economic history", 131 },
                    { 1321, 30, "Microeconomics: markets and choices", 132 },
                    { 1322, 40, "Macroeconomics: growth and crises", 132 },
                    { 1323, 60, "Econometrics", 132 },
                    { 1324, 60, "Public policy", 132 },
                    { 1331, 100, "Dissertation", 133 },
                    { 1332, 40, "Money and banking (option)", 133 },
                    { 1333, 50, "Environmental economics (option)", 133 },
                    { 1334, 50, "Labour and pay (option)", 133 },
                    { 1411, 20, "Engineering maths", 141 },
                    { 1412, 40, "Circuits", 141 },
                    { 1413, 50, "Digital logic", 141 },
                    { 1414, 70, "Programming for engineers", 141 },
                    { 1421, 30, "Signals", 142 },
                    { 1422, 40, "Power", 142 },
                    { 1423, 40, "Control", 142 },
                    { 1424, 80, "Electronic design", 142 },
                    { 1431, 100, "Individual project", 143 },
                    { 1432, 40, "Communications", 143 },
                    { 1441, 100, "Group project", 144 },
                    { 1442, 50, "Renewable power (option)", 144 },
                    { 1443, 80, "Robotics (option)", 144 },
                    { 1444, 60, "Chip design (option)", 144 },
                    { 1511, 60, "Poetry", 151 },
                    { 1512, 60, "The novel", 151 },
                    { 1513, 60, "Drama", 151 },
                    { 1514, 80, "Reading closely", 151 },
                    { 1521, 50, "Renaissance writing", 152 },
                    { 1522, 50, "The Romantics", 152 },
                    { 1523, 50, "The Victorians", 152 },
                    { 1524, 60, "Writing and empire", 152 },
                    { 1531, 100, "Dissertation", 153 },
                    { 1532, 60, "Writing about the sea (option)", 153 },
                    { 1533, 60, "Modern poetry (option)", 153 },
                    { 1534, 60, "Books for children (option)", 153 },
                    { 1611, 60, "Poetry", 161 },
                    { 1612, 100, "Writing workshop", 161 },
                    { 1613, 50, "Language, first level", 161 },
                    { 1614, 60, "The novel", 161 },
                    { 1621, 50, "The Romantics", 162 },
                    { 1622, 100, "Second writing workshop", 162 },
                    { 1623, 50, "Language, second level", 162 },
                    { 1624, 80, "Translation", 162 },
                    { 1631, 100, "Year abroad", 163 },
                    { 1641, 100, "Dissertation", 164 },
                    { 1642, 100, "Writing portfolio", 164 },
                    { 1643, 50, "Language, third level", 164 },
                    { 1711, 40, "Earth systems", 171 },
                    { 1712, 40, "Climate", 171 },
                    { 1713, 50, "Ecology", 171 },
                    { 1714, 40, "Chemistry of the environment", 171 },
                    { 1721, 50, "Pollution", 172 },
                    { 1722, 100, "Mapping with computers", 172 },
                    { 1723, 100, "Field course", 172 },
                    { 1724, 60, "Rivers and wetlands", 172 },
                    { 1731, 100, "Dissertation", 173 },
                    { 1732, 60, "Environmental law (option)", 173 },
                    { 1733, 70, "Restoring habitats (option)", 173 },
                    { 1734, 50, "Energy (option)", 173 },
                    { 1811, 100, "Drawing", 181 },
                    { 1812, 100, "Painting", 181 },
                    { 1813, 60, "History of art", 181 },
                    { 1814, 100, "Sculpture", 181 },
                    { 1821, 100, "Studio practice", 182 },
                    { 1822, 100, "Printmaking", 182 },
                    { 1823, 100, "Art in public places", 182 },
                    { 1831, 100, "Final show", 183 },
                    { 1832, 100, "Essay", 183 },
                    { 1833, 100, "Working as an artist (option)", 183 },
                    { 1834, 100, "Curating (option)", 183 },
                    { 1911, 50, "French, first level", 191 },
                    { 1912, 50, "Spanish, first level", 191 },
                    { 1913, 50, "How languages work", 191 },
                    { 1914, 60, "France and Spain today", 191 },
                    { 1921, 50, "French, second level", 192 },
                    { 1922, 50, "Spanish, second level", 192 },
                    { 1923, 80, "Translation", 192 },
                    { 1931, 100, "Year abroad", 193 },
                    { 1941, 50, "French, third level", 194 },
                    { 1942, 50, "Spanish, third level", 194 },
                    { 1943, 100, "Dissertation", 194 },
                    { 1944, 60, "French cinema (option)", 194 },
                    { 1945, 60, "Writing from Latin America (option)", 194 },
                    { 1946, 70, "Interpreting (option)", 194 },
                    { 2011, 40, "Earth systems", 201 },
                    { 2012, 60, "Human geography", 201 },
                    { 2013, 80, "Maps", 201 },
                    { 2014, 40, "Climate", 201 },
                    { 2021, 100, "Mapping with computers", 202 },
                    { 2022, 60, "Cities", 202 },
                    { 2023, 100, "Field course", 202 },
                    { 2024, 50, "Coasts and rivers", 202 },
                    { 2031, 100, "Dissertation", 203 },
                    { 2032, 50, "Flood and drought (option)", 203 },
                    { 2033, 60, "Migration (option)", 203 },
                    { 2034, 70, "Planning towns (option)", 203 },
                    { 2111, 100, "Drawing", 211 },
                    { 2112, 100, "Type", 211 },
                    { 2113, 100, "Image making", 211 },
                    { 2114, 100, "Printing", 211 },
                    { 2121, 100, "Page layout", 212 },
                    { 2122, 100, "Design for screens", 212 },
                    { 2123, 100, "Signs and wayfinding", 212 },
                    { 2131, 100, "Final show", 213 },
                    { 2132, 100, "Essay", 213 },
                    { 2133, 100, "Working for a client (option)", 213 },
                    { 2134, 100, "Animation (option)", 213 },
                    { 2211, 50, "Medieval Europe", 221 },
                    { 2212, 50, "Modern Britain", 221 },
                    { 2213, 100, "Working with sources", 221 },
                    { 2214, 50, "The ancient world", 221 },
                    { 2221, 50, "Empire", 222 },
                    { 2222, 100, "Local history", 222 },
                    { 2223, 50, "The Cold War", 222 },
                    { 2224, 60, "The history of medicine", 222 },
                    { 2231, 100, "Dissertation", 223 },
                    { 2232, 60, "Aldermouth and the sea (option)", 223 },
                    { 2233, 50, "Revolutions (option)", 223 },
                    { 2234, 80, "Museums and archives (option)", 223 },
                    { 2311, 50, "Modern Britain", 231 },
                    { 2312, 100, "Working with sources", 231 },
                    { 2313, 50, "Government", 231 },
                    { 2314, 50, "World politics", 231 },
                    { 2321, 50, "The Cold War", 232 },
                    { 2322, 40, "Political theory", 232 },
                    { 2323, 70, "Elections", 232 },
                    { 2324, 60, "Political parties", 232 },
                    { 2331, 100, "Dissertation", 233 },
                    { 2332, 50, "Revolutions (option)", 233 },
                    { 2333, 60, "Public policy (option)", 233 },
                    { 2334, 60, "Propaganda (option)", 233 },
                    { 2411, 30, "Contract law", 241 },
                    { 2412, 30, "Criminal law", 241 },
                    { 2413, 50, "The legal system", 241 },
                    { 2414, 100, "Legal writing", 241 },
                    { 2421, 30, "Tort law", 242 },
                    { 2422, 30, "Land law", 242 },
                    { 2423, 40, "European Union law", 242 },
                    { 2424, 50, "Human rights", 242 },
                    { 2431, 30, "Equity and trusts", 243 },
                    { 2432, 40, "Family law (option)", 243 },
                    { 2433, 40, "Company law (option)", 243 },
                    { 2434, 50, "Law of the sea (option)", 243 },
                    { 2511, 30, "Contract law", 251 },
                    { 2512, 50, "The legal system", 251 },
                    { 2513, 50, "French, first level", 251 },
                    { 2514, 100, "Legal writing", 251 },
                    { 2521, 30, "Tort law", 252 },
                    { 2522, 30, "Land law", 252 },
                    { 2523, 50, "French, second level", 252 },
                    { 2524, 50, "French law", 252 },
                    { 2531, 100, "Year abroad", 253 },
                    { 2541, 30, "Equity and trusts", 254 },
                    { 2542, 40, "European Union law", 254 },
                    { 2543, 50, "French, third level", 254 },
                    { 2611, 30, "Cells", 261 },
                    { 2612, 50, "Ecology", 261 },
                    { 2613, 40, "Tides", 261 },
                    { 2614, 30, "Genetics", 261 },
                    { 2621, 50, "Marine invertebrates", 262 },
                    { 2622, 60, "Fisheries", 262 },
                    { 2623, 100, "Laboratory skills", 262 },
                    { 2624, 80, "Life on the shore", 262 },
                    { 2631, 100, "Research project", 263 },
                    { 2632, 50, "Whales, dolphins and seals (option)", 263 },
                    { 2633, 60, "Seaweeds (option)", 263 },
                    { 2634, 70, "Protecting the sea (option)", 263 },
                    { 2711, 20, "Calculus", 271 },
                    { 2712, 20, "Linear algebra", 271 },
                    { 2713, 30, "Probability and statistics", 271 },
                    { 2714, 100, "Mathematical writing", 271 },
                    { 2721, 10, "Analysis", 272 },
                    { 2722, 10, "Groups", 272 },
                    { 2723, 20, "Differential equations", 272 },
                    { 2724, 30, "Statistics", 272 },
                    { 2731, 100, "Project", 273 },
                    { 2732, 10, "Number theory (option)", 273 },
                    { 2733, 60, "Modelling (option)", 273 },
                    { 2734, 20, "Codes (option)", 273 },
                    { 2811, 20, "Calculus", 281 },
                    { 2812, 20, "Discrete maths", 281 },
                    { 2813, 70, "Programming", 281 },
                    { 2814, 20, "Linear algebra", 281 },
                    { 2821, 10, "Groups", 282 },
                    { 2822, 40, "Algorithms and data structures", 282 },
                    { 2823, 60, "Databases", 282 },
                    { 2824, 20, "Theory of computation", 282 },
                    { 2831, 100, "Project", 283 },
                    { 2832, 20, "Codes (option)", 283 },
                    { 2833, 70, "Graphics (option)", 283 },
                    { 2834, 60, "Modelling (option)", 283 },
                    { 2911, 20, "Engineering maths", 291 },
                    { 2912, 40, "Mechanics of materials", 291 },
                    { 2913, 30, "Thermodynamics", 291 },
                    { 2914, 100, "Drawing and modelling", 291 },
                    { 2921, 30, "Dynamics", 292 },
                    { 2922, 30, "Fluids", 292 },
                    { 2923, 70, "Manufacturing", 292 },
                    { 2924, 40, "Control", 292 },
                    { 2931, 100, "Individual project", 293 },
                    { 2932, 100, "Design project, in a team", 293 },
                    { 2933, 60, "Wind and tidal turbines (option)", 293 },
                    { 2934, 60, "Vehicles (option)", 293 },
                    { 2935, 70, "Medical devices (option)", 293 },
                    { 3011, 20, "Anatomy and physiology", 301 },
                    { 3012, 80, "Communication skills", 301 },
                    { 3013, 100, "First placement", 301 },
                    { 3014, 70, "Health and society", 301 },
                    { 3021, 50, "Mental health law", 302 },
                    { 3022, 70, "Talking therapies", 302 },
                    { 3023, 100, "Second placement", 302 },
                    { 3024, 60, "Crisis care", 302 },
                    { 3031, 70, "Leading a care team", 303 },
                    { 3032, 100, "Final placement", 303 },
                    { 3111, 40, "Tides", 311 },
                    { 3112, 40, "Sea water", 311 },
                    { 3113, 40, "Climate", 311 },
                    { 3114, 20, "Maths for ocean science", 311 },
                    { 3121, 30, "Waves", 312 },
                    { 3122, 40, "Sediments", 312 },
                    { 3123, 100, "Working from boats", 312 },
                    { 3124, 50, "Life in the sea", 312 },
                    { 3131, 100, "Dissertation", 313 },
                    { 3132, 50, "Ocean and climate (option)", 313 },
                    { 3133, 80, "Mapping the sea bed (option)", 313 },
                    { 3134, 60, "Pollution at sea (option)", 313 },
                    { 3211, 20, "Mechanics", 321 },
                    { 3212, 20, "Electricity and magnetism", 321 },
                    { 3213, 20, "Calculus", 321 },
                    { 3214, 80, "Programming for physics", 321 },
                    { 3221, 20, "Quantum physics", 322 },
                    { 3222, 20, "Thermal physics", 322 },
                    { 3223, 100, "Laboratory work", 322 },
                    { 3224, 30, "Light", 322 },
                    { 3231, 100, "Project", 323 },
                    { 3232, 20, "Particles (option)", 323 },
                    { 3233, 30, "Materials (option)", 323 },
                    { 3234, 40, "Medical physics (option)", 323 },
                    { 3311, 20, "Mechanics", 331 },
                    { 3312, 40, "Introduction to astronomy", 331 },
                    { 3313, 20, "Calculus", 331 },
                    { 3314, 80, "Programming for physics", 331 },
                    { 3321, 20, "Quantum physics", 332 },
                    { 3322, 30, "Stars", 332 },
                    { 3323, 100, "Laboratory work", 332 },
                    { 3324, 30, "Light", 332 },
                    { 3331, 30, "Cosmology", 333 },
                    { 3332, 100, "Observing", 333 },
                    { 3341, 100, "Project", 334 },
                    { 3342, 30, "Galaxies (option)", 334 },
                    { 3343, 20, "Particles (option)", 334 },
                    { 3344, 40, "Planets (option)", 334 },
                    { 3411, 20, "Anatomy and physiology", 341 },
                    { 3412, 50, "Human movement", 341 },
                    { 3413, 100, "First placement", 341 },
                    { 3414, 70, "Health and society", 341 },
                    { 3421, 50, "Neurological physiotherapy", 342 },
                    { 3422, 50, "Heart and lung physiotherapy", 342 },
                    { 3423, 100, "Second placement", 342 },
                    { 3424, 50, "Muscles and joints", 342 },
                    { 3431, 100, "Dissertation", 343 },
                    { 3432, 100, "Final placement", 343 },
                    { 3511, 50, "Government", 351 },
                    { 3512, 50, "World politics", 351 },
                    { 3513, 50, "Modern Britain", 351 },
                    { 3514, 100, "Political argument", 351 },
                    { 3521, 40, "Political theory", 352 },
                    { 3522, 60, "Diplomacy", 352 },
                    { 3523, 50, "The European Union", 352 },
                    { 3524, 50, "War and peace", 352 },
                    { 3531, 100, "Dissertation", 353 },
                    { 3532, 60, "Politics of the sea (option)", 353 },
                    { 3533, 60, "Public policy (option)", 353 },
                    { 3534, 50, "Human rights (option)", 353 },
                    { 3611, 100, "Drawing", 361 },
                    { 3612, 80, "Materials", 361 },
                    { 3613, 100, "Workshop practice", 361 },
                    { 3614, 100, "Sketching and model making", 361 },
                    { 3621, 100, "Furniture", 362 },
                    { 3622, 100, "Computer-aided design", 362 },
                    { 3623, 100, "Design for repair", 362 },
                    { 3631, 100, "Final show", 363 },
                    { 3632, 100, "Essay", 363 },
                    { 3633, 100, "Working for a client (option)", 363 },
                    { 3634, 100, "Design and ageing (option)", 363 },
                    { 3711, 30, "Introduction to psychology", 371 },
                    { 3712, 80, "Research methods", 371 },
                    { 3713, 40, "Statistics", 371 },
                    { 3714, 30, "Brain and behaviour", 371 },
                    { 3721, 40, "Memory", 372 },
                    { 3722, 50, "Social psychology", 372 },
                    { 3723, 50, "How children develop", 372 },
                    { 3724, 50, "Mental health", 372 },
                    { 3731, 100, "Dissertation", 373 },
                    { 3732, 50, "Sleep (option)", 373 },
                    { 3733, 60, "Psychology at work (option)", 373 },
                    { 3734, 50, "Language and thought (option)", 373 },
                    { 3811, 30, "Introduction to psychology", 381 },
                    { 3812, 80, "Research methods", 381 },
                    { 3813, 60, "Crime and society", 381 },
                    { 3814, 30, "Brain and behaviour", 381 },
                    { 3821, 50, "Social psychology", 382 },
                    { 3822, 60, "Victims", 382 },
                    { 3823, 60, "Policing", 382 },
                    { 3824, 50, "Mental health", 382 },
                    { 3831, 100, "Dissertation", 383 },
                    { 3832, 50, "Witnesses and memory (option)", 383 },
                    { 3833, 60, "Prisons (option)", 383 },
                    { 3834, 60, "Young people and crime (option)", 383 }
                });

            migrationBuilder.CreateIndex(
                name: "IX_NearbyCourses_NearbyId",
                table: "NearbyCourses",
                column: "NearbyId");

            migrationBuilder.AddForeignKey(
                name: "FK_NearbyCourses_Courses_NearbyId",
                table: "NearbyCourses",
                column: "NearbyId",
                principalTable: "Courses",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_NearbyCourses_Courses_NearbyId",
                table: "NearbyCourses");

            migrationBuilder.DropIndex(
                name: "IX_NearbyCourses_NearbyId",
                table: "NearbyCourses");

            migrationBuilder.DeleteData(
                table: "Modules",
                keyColumn: "Id",
                keyValue: 111);

            migrationBuilder.DeleteData(
                table: "Modules",
                keyColumn: "Id",
                keyValue: 112);

            migrationBuilder.DeleteData(
                table: "Modules",
                keyColumn: "Id",
                keyValue: 113);

            migrationBuilder.DeleteData(
                table: "Modules",
                keyColumn: "Id",
                keyValue: 114);

            migrationBuilder.DeleteData(
                table: "Modules",
                keyColumn: "Id",
                keyValue: 121);

            migrationBuilder.DeleteData(
                table: "Modules",
                keyColumn: "Id",
                keyValue: 122);

            migrationBuilder.DeleteData(
                table: "Modules",
                keyColumn: "Id",
                keyValue: 123);

            migrationBuilder.DeleteData(
                table: "Modules",
                keyColumn: "Id",
                keyValue: 124);

            migrationBuilder.DeleteData(
                table: "Modules",
                keyColumn: "Id",
                keyValue: 131);

            migrationBuilder.DeleteData(
                table: "Modules",
                keyColumn: "Id",
                keyValue: 132);

            migrationBuilder.DeleteData(
                table: "Modules",
                keyColumn: "Id",
                keyValue: 133);

            migrationBuilder.DeleteData(
                table: "Modules",
                keyColumn: "Id",
                keyValue: 134);

            migrationBuilder.DeleteData(
                table: "Modules",
                keyColumn: "Id",
                keyValue: 211);

            migrationBuilder.DeleteData(
                table: "Modules",
                keyColumn: "Id",
                keyValue: 212);

            migrationBuilder.DeleteData(
                table: "Modules",
                keyColumn: "Id",
                keyValue: 213);

            migrationBuilder.DeleteData(
                table: "Modules",
                keyColumn: "Id",
                keyValue: 214);

            migrationBuilder.DeleteData(
                table: "Modules",
                keyColumn: "Id",
                keyValue: 221);

            migrationBuilder.DeleteData(
                table: "Modules",
                keyColumn: "Id",
                keyValue: 222);

            migrationBuilder.DeleteData(
                table: "Modules",
                keyColumn: "Id",
                keyValue: 223);

            migrationBuilder.DeleteData(
                table: "Modules",
                keyColumn: "Id",
                keyValue: 224);

            migrationBuilder.DeleteData(
                table: "Modules",
                keyColumn: "Id",
                keyValue: 231);

            migrationBuilder.DeleteData(
                table: "Modules",
                keyColumn: "Id",
                keyValue: 232);

            migrationBuilder.DeleteData(
                table: "Modules",
                keyColumn: "Id",
                keyValue: 233);

            migrationBuilder.DeleteData(
                table: "Modules",
                keyColumn: "Id",
                keyValue: 234);

            migrationBuilder.DeleteData(
                table: "Modules",
                keyColumn: "Id",
                keyValue: 311);

            migrationBuilder.DeleteData(
                table: "Modules",
                keyColumn: "Id",
                keyValue: 312);

            migrationBuilder.DeleteData(
                table: "Modules",
                keyColumn: "Id",
                keyValue: 313);

            migrationBuilder.DeleteData(
                table: "Modules",
                keyColumn: "Id",
                keyValue: 314);

            migrationBuilder.DeleteData(
                table: "Modules",
                keyColumn: "Id",
                keyValue: 321);

            migrationBuilder.DeleteData(
                table: "Modules",
                keyColumn: "Id",
                keyValue: 322);

            migrationBuilder.DeleteData(
                table: "Modules",
                keyColumn: "Id",
                keyValue: 323);

            migrationBuilder.DeleteData(
                table: "Modules",
                keyColumn: "Id",
                keyValue: 324);

            migrationBuilder.DeleteData(
                table: "Modules",
                keyColumn: "Id",
                keyValue: 331);

            migrationBuilder.DeleteData(
                table: "Modules",
                keyColumn: "Id",
                keyValue: 332);

            migrationBuilder.DeleteData(
                table: "Modules",
                keyColumn: "Id",
                keyValue: 411);

            migrationBuilder.DeleteData(
                table: "Modules",
                keyColumn: "Id",
                keyValue: 412);

            migrationBuilder.DeleteData(
                table: "Modules",
                keyColumn: "Id",
                keyValue: 413);

            migrationBuilder.DeleteData(
                table: "Modules",
                keyColumn: "Id",
                keyValue: 414);

            migrationBuilder.DeleteData(
                table: "Modules",
                keyColumn: "Id",
                keyValue: 421);

            migrationBuilder.DeleteData(
                table: "Modules",
                keyColumn: "Id",
                keyValue: 422);

            migrationBuilder.DeleteData(
                table: "Modules",
                keyColumn: "Id",
                keyValue: 423);

            migrationBuilder.DeleteData(
                table: "Modules",
                keyColumn: "Id",
                keyValue: 424);

            migrationBuilder.DeleteData(
                table: "Modules",
                keyColumn: "Id",
                keyValue: 431);

            migrationBuilder.DeleteData(
                table: "Modules",
                keyColumn: "Id",
                keyValue: 432);

            migrationBuilder.DeleteData(
                table: "Modules",
                keyColumn: "Id",
                keyValue: 433);

            migrationBuilder.DeleteData(
                table: "Modules",
                keyColumn: "Id",
                keyValue: 434);

            migrationBuilder.DeleteData(
                table: "Modules",
                keyColumn: "Id",
                keyValue: 511);

            migrationBuilder.DeleteData(
                table: "Modules",
                keyColumn: "Id",
                keyValue: 512);

            migrationBuilder.DeleteData(
                table: "Modules",
                keyColumn: "Id",
                keyValue: 513);

            migrationBuilder.DeleteData(
                table: "Modules",
                keyColumn: "Id",
                keyValue: 514);

            migrationBuilder.DeleteData(
                table: "Modules",
                keyColumn: "Id",
                keyValue: 521);

            migrationBuilder.DeleteData(
                table: "Modules",
                keyColumn: "Id",
                keyValue: 522);

            migrationBuilder.DeleteData(
                table: "Modules",
                keyColumn: "Id",
                keyValue: 523);

            migrationBuilder.DeleteData(
                table: "Modules",
                keyColumn: "Id",
                keyValue: 524);

            migrationBuilder.DeleteData(
                table: "Modules",
                keyColumn: "Id",
                keyValue: 531);

            migrationBuilder.DeleteData(
                table: "Modules",
                keyColumn: "Id",
                keyValue: 532);

            migrationBuilder.DeleteData(
                table: "Modules",
                keyColumn: "Id",
                keyValue: 533);

            migrationBuilder.DeleteData(
                table: "Modules",
                keyColumn: "Id",
                keyValue: 534);

            migrationBuilder.DeleteData(
                table: "Modules",
                keyColumn: "Id",
                keyValue: 611);

            migrationBuilder.DeleteData(
                table: "Modules",
                keyColumn: "Id",
                keyValue: 612);

            migrationBuilder.DeleteData(
                table: "Modules",
                keyColumn: "Id",
                keyValue: 613);

            migrationBuilder.DeleteData(
                table: "Modules",
                keyColumn: "Id",
                keyValue: 614);

            migrationBuilder.DeleteData(
                table: "Modules",
                keyColumn: "Id",
                keyValue: 621);

            migrationBuilder.DeleteData(
                table: "Modules",
                keyColumn: "Id",
                keyValue: 622);

            migrationBuilder.DeleteData(
                table: "Modules",
                keyColumn: "Id",
                keyValue: 623);

            migrationBuilder.DeleteData(
                table: "Modules",
                keyColumn: "Id",
                keyValue: 624);

            migrationBuilder.DeleteData(
                table: "Modules",
                keyColumn: "Id",
                keyValue: 631);

            migrationBuilder.DeleteData(
                table: "Modules",
                keyColumn: "Id",
                keyValue: 632);

            migrationBuilder.DeleteData(
                table: "Modules",
                keyColumn: "Id",
                keyValue: 633);

            migrationBuilder.DeleteData(
                table: "Modules",
                keyColumn: "Id",
                keyValue: 634);

            migrationBuilder.DeleteData(
                table: "Modules",
                keyColumn: "Id",
                keyValue: 711);

            migrationBuilder.DeleteData(
                table: "Modules",
                keyColumn: "Id",
                keyValue: 712);

            migrationBuilder.DeleteData(
                table: "Modules",
                keyColumn: "Id",
                keyValue: 713);

            migrationBuilder.DeleteData(
                table: "Modules",
                keyColumn: "Id",
                keyValue: 714);

            migrationBuilder.DeleteData(
                table: "Modules",
                keyColumn: "Id",
                keyValue: 721);

            migrationBuilder.DeleteData(
                table: "Modules",
                keyColumn: "Id",
                keyValue: 722);

            migrationBuilder.DeleteData(
                table: "Modules",
                keyColumn: "Id",
                keyValue: 723);

            migrationBuilder.DeleteData(
                table: "Modules",
                keyColumn: "Id",
                keyValue: 724);

            migrationBuilder.DeleteData(
                table: "Modules",
                keyColumn: "Id",
                keyValue: 731);

            migrationBuilder.DeleteData(
                table: "Modules",
                keyColumn: "Id",
                keyValue: 732);

            migrationBuilder.DeleteData(
                table: "Modules",
                keyColumn: "Id",
                keyValue: 733);

            migrationBuilder.DeleteData(
                table: "Modules",
                keyColumn: "Id",
                keyValue: 734);

            migrationBuilder.DeleteData(
                table: "Modules",
                keyColumn: "Id",
                keyValue: 735);

            migrationBuilder.DeleteData(
                table: "Modules",
                keyColumn: "Id",
                keyValue: 811);

            migrationBuilder.DeleteData(
                table: "Modules",
                keyColumn: "Id",
                keyValue: 812);

            migrationBuilder.DeleteData(
                table: "Modules",
                keyColumn: "Id",
                keyValue: 813);

            migrationBuilder.DeleteData(
                table: "Modules",
                keyColumn: "Id",
                keyValue: 814);

            migrationBuilder.DeleteData(
                table: "Modules",
                keyColumn: "Id",
                keyValue: 821);

            migrationBuilder.DeleteData(
                table: "Modules",
                keyColumn: "Id",
                keyValue: 822);

            migrationBuilder.DeleteData(
                table: "Modules",
                keyColumn: "Id",
                keyValue: 823);

            migrationBuilder.DeleteData(
                table: "Modules",
                keyColumn: "Id",
                keyValue: 824);

            migrationBuilder.DeleteData(
                table: "Modules",
                keyColumn: "Id",
                keyValue: 831);

            migrationBuilder.DeleteData(
                table: "Modules",
                keyColumn: "Id",
                keyValue: 832);

            migrationBuilder.DeleteData(
                table: "Modules",
                keyColumn: "Id",
                keyValue: 833);

            migrationBuilder.DeleteData(
                table: "Modules",
                keyColumn: "Id",
                keyValue: 834);

            migrationBuilder.DeleteData(
                table: "Modules",
                keyColumn: "Id",
                keyValue: 835);

            migrationBuilder.DeleteData(
                table: "Modules",
                keyColumn: "Id",
                keyValue: 911);

            migrationBuilder.DeleteData(
                table: "Modules",
                keyColumn: "Id",
                keyValue: 912);

            migrationBuilder.DeleteData(
                table: "Modules",
                keyColumn: "Id",
                keyValue: 913);

            migrationBuilder.DeleteData(
                table: "Modules",
                keyColumn: "Id",
                keyValue: 914);

            migrationBuilder.DeleteData(
                table: "Modules",
                keyColumn: "Id",
                keyValue: 921);

            migrationBuilder.DeleteData(
                table: "Modules",
                keyColumn: "Id",
                keyValue: 922);

            migrationBuilder.DeleteData(
                table: "Modules",
                keyColumn: "Id",
                keyValue: 923);

            migrationBuilder.DeleteData(
                table: "Modules",
                keyColumn: "Id",
                keyValue: 924);

            migrationBuilder.DeleteData(
                table: "Modules",
                keyColumn: "Id",
                keyValue: 931);

            migrationBuilder.DeleteData(
                table: "Modules",
                keyColumn: "Id",
                keyValue: 932);

            migrationBuilder.DeleteData(
                table: "Modules",
                keyColumn: "Id",
                keyValue: 933);

            migrationBuilder.DeleteData(
                table: "Modules",
                keyColumn: "Id",
                keyValue: 934);

            migrationBuilder.DeleteData(
                table: "Modules",
                keyColumn: "Id",
                keyValue: 935);

            migrationBuilder.DeleteData(
                table: "Modules",
                keyColumn: "Id",
                keyValue: 1011);

            migrationBuilder.DeleteData(
                table: "Modules",
                keyColumn: "Id",
                keyValue: 1012);

            migrationBuilder.DeleteData(
                table: "Modules",
                keyColumn: "Id",
                keyValue: 1013);

            migrationBuilder.DeleteData(
                table: "Modules",
                keyColumn: "Id",
                keyValue: 1014);

            migrationBuilder.DeleteData(
                table: "Modules",
                keyColumn: "Id",
                keyValue: 1021);

            migrationBuilder.DeleteData(
                table: "Modules",
                keyColumn: "Id",
                keyValue: 1022);

            migrationBuilder.DeleteData(
                table: "Modules",
                keyColumn: "Id",
                keyValue: 1023);

            migrationBuilder.DeleteData(
                table: "Modules",
                keyColumn: "Id",
                keyValue: 1024);

            migrationBuilder.DeleteData(
                table: "Modules",
                keyColumn: "Id",
                keyValue: 1031);

            migrationBuilder.DeleteData(
                table: "Modules",
                keyColumn: "Id",
                keyValue: 1041);

            migrationBuilder.DeleteData(
                table: "Modules",
                keyColumn: "Id",
                keyValue: 1042);

            migrationBuilder.DeleteData(
                table: "Modules",
                keyColumn: "Id",
                keyValue: 1043);

            migrationBuilder.DeleteData(
                table: "Modules",
                keyColumn: "Id",
                keyValue: 1044);

            migrationBuilder.DeleteData(
                table: "Modules",
                keyColumn: "Id",
                keyValue: 1111);

            migrationBuilder.DeleteData(
                table: "Modules",
                keyColumn: "Id",
                keyValue: 1112);

            migrationBuilder.DeleteData(
                table: "Modules",
                keyColumn: "Id",
                keyValue: 1113);

            migrationBuilder.DeleteData(
                table: "Modules",
                keyColumn: "Id",
                keyValue: 1114);

            migrationBuilder.DeleteData(
                table: "Modules",
                keyColumn: "Id",
                keyValue: 1121);

            migrationBuilder.DeleteData(
                table: "Modules",
                keyColumn: "Id",
                keyValue: 1122);

            migrationBuilder.DeleteData(
                table: "Modules",
                keyColumn: "Id",
                keyValue: 1123);

            migrationBuilder.DeleteData(
                table: "Modules",
                keyColumn: "Id",
                keyValue: 1124);

            migrationBuilder.DeleteData(
                table: "Modules",
                keyColumn: "Id",
                keyValue: 1131);

            migrationBuilder.DeleteData(
                table: "Modules",
                keyColumn: "Id",
                keyValue: 1132);

            migrationBuilder.DeleteData(
                table: "Modules",
                keyColumn: "Id",
                keyValue: 1133);

            migrationBuilder.DeleteData(
                table: "Modules",
                keyColumn: "Id",
                keyValue: 1134);

            migrationBuilder.DeleteData(
                table: "Modules",
                keyColumn: "Id",
                keyValue: 1135);

            migrationBuilder.DeleteData(
                table: "Modules",
                keyColumn: "Id",
                keyValue: 1211);

            migrationBuilder.DeleteData(
                table: "Modules",
                keyColumn: "Id",
                keyValue: 1212);

            migrationBuilder.DeleteData(
                table: "Modules",
                keyColumn: "Id",
                keyValue: 1213);

            migrationBuilder.DeleteData(
                table: "Modules",
                keyColumn: "Id",
                keyValue: 1214);

            migrationBuilder.DeleteData(
                table: "Modules",
                keyColumn: "Id",
                keyValue: 1221);

            migrationBuilder.DeleteData(
                table: "Modules",
                keyColumn: "Id",
                keyValue: 1222);

            migrationBuilder.DeleteData(
                table: "Modules",
                keyColumn: "Id",
                keyValue: 1223);

            migrationBuilder.DeleteData(
                table: "Modules",
                keyColumn: "Id",
                keyValue: 1224);

            migrationBuilder.DeleteData(
                table: "Modules",
                keyColumn: "Id",
                keyValue: 1231);

            migrationBuilder.DeleteData(
                table: "Modules",
                keyColumn: "Id",
                keyValue: 1232);

            migrationBuilder.DeleteData(
                table: "Modules",
                keyColumn: "Id",
                keyValue: 1233);

            migrationBuilder.DeleteData(
                table: "Modules",
                keyColumn: "Id",
                keyValue: 1234);

            migrationBuilder.DeleteData(
                table: "Modules",
                keyColumn: "Id",
                keyValue: 1311);

            migrationBuilder.DeleteData(
                table: "Modules",
                keyColumn: "Id",
                keyValue: 1312);

            migrationBuilder.DeleteData(
                table: "Modules",
                keyColumn: "Id",
                keyValue: 1313);

            migrationBuilder.DeleteData(
                table: "Modules",
                keyColumn: "Id",
                keyValue: 1314);

            migrationBuilder.DeleteData(
                table: "Modules",
                keyColumn: "Id",
                keyValue: 1321);

            migrationBuilder.DeleteData(
                table: "Modules",
                keyColumn: "Id",
                keyValue: 1322);

            migrationBuilder.DeleteData(
                table: "Modules",
                keyColumn: "Id",
                keyValue: 1323);

            migrationBuilder.DeleteData(
                table: "Modules",
                keyColumn: "Id",
                keyValue: 1324);

            migrationBuilder.DeleteData(
                table: "Modules",
                keyColumn: "Id",
                keyValue: 1331);

            migrationBuilder.DeleteData(
                table: "Modules",
                keyColumn: "Id",
                keyValue: 1332);

            migrationBuilder.DeleteData(
                table: "Modules",
                keyColumn: "Id",
                keyValue: 1333);

            migrationBuilder.DeleteData(
                table: "Modules",
                keyColumn: "Id",
                keyValue: 1334);

            migrationBuilder.DeleteData(
                table: "Modules",
                keyColumn: "Id",
                keyValue: 1411);

            migrationBuilder.DeleteData(
                table: "Modules",
                keyColumn: "Id",
                keyValue: 1412);

            migrationBuilder.DeleteData(
                table: "Modules",
                keyColumn: "Id",
                keyValue: 1413);

            migrationBuilder.DeleteData(
                table: "Modules",
                keyColumn: "Id",
                keyValue: 1414);

            migrationBuilder.DeleteData(
                table: "Modules",
                keyColumn: "Id",
                keyValue: 1421);

            migrationBuilder.DeleteData(
                table: "Modules",
                keyColumn: "Id",
                keyValue: 1422);

            migrationBuilder.DeleteData(
                table: "Modules",
                keyColumn: "Id",
                keyValue: 1423);

            migrationBuilder.DeleteData(
                table: "Modules",
                keyColumn: "Id",
                keyValue: 1424);

            migrationBuilder.DeleteData(
                table: "Modules",
                keyColumn: "Id",
                keyValue: 1431);

            migrationBuilder.DeleteData(
                table: "Modules",
                keyColumn: "Id",
                keyValue: 1432);

            migrationBuilder.DeleteData(
                table: "Modules",
                keyColumn: "Id",
                keyValue: 1441);

            migrationBuilder.DeleteData(
                table: "Modules",
                keyColumn: "Id",
                keyValue: 1442);

            migrationBuilder.DeleteData(
                table: "Modules",
                keyColumn: "Id",
                keyValue: 1443);

            migrationBuilder.DeleteData(
                table: "Modules",
                keyColumn: "Id",
                keyValue: 1444);

            migrationBuilder.DeleteData(
                table: "Modules",
                keyColumn: "Id",
                keyValue: 1511);

            migrationBuilder.DeleteData(
                table: "Modules",
                keyColumn: "Id",
                keyValue: 1512);

            migrationBuilder.DeleteData(
                table: "Modules",
                keyColumn: "Id",
                keyValue: 1513);

            migrationBuilder.DeleteData(
                table: "Modules",
                keyColumn: "Id",
                keyValue: 1514);

            migrationBuilder.DeleteData(
                table: "Modules",
                keyColumn: "Id",
                keyValue: 1521);

            migrationBuilder.DeleteData(
                table: "Modules",
                keyColumn: "Id",
                keyValue: 1522);

            migrationBuilder.DeleteData(
                table: "Modules",
                keyColumn: "Id",
                keyValue: 1523);

            migrationBuilder.DeleteData(
                table: "Modules",
                keyColumn: "Id",
                keyValue: 1524);

            migrationBuilder.DeleteData(
                table: "Modules",
                keyColumn: "Id",
                keyValue: 1531);

            migrationBuilder.DeleteData(
                table: "Modules",
                keyColumn: "Id",
                keyValue: 1532);

            migrationBuilder.DeleteData(
                table: "Modules",
                keyColumn: "Id",
                keyValue: 1533);

            migrationBuilder.DeleteData(
                table: "Modules",
                keyColumn: "Id",
                keyValue: 1534);

            migrationBuilder.DeleteData(
                table: "Modules",
                keyColumn: "Id",
                keyValue: 1611);

            migrationBuilder.DeleteData(
                table: "Modules",
                keyColumn: "Id",
                keyValue: 1612);

            migrationBuilder.DeleteData(
                table: "Modules",
                keyColumn: "Id",
                keyValue: 1613);

            migrationBuilder.DeleteData(
                table: "Modules",
                keyColumn: "Id",
                keyValue: 1614);

            migrationBuilder.DeleteData(
                table: "Modules",
                keyColumn: "Id",
                keyValue: 1621);

            migrationBuilder.DeleteData(
                table: "Modules",
                keyColumn: "Id",
                keyValue: 1622);

            migrationBuilder.DeleteData(
                table: "Modules",
                keyColumn: "Id",
                keyValue: 1623);

            migrationBuilder.DeleteData(
                table: "Modules",
                keyColumn: "Id",
                keyValue: 1624);

            migrationBuilder.DeleteData(
                table: "Modules",
                keyColumn: "Id",
                keyValue: 1631);

            migrationBuilder.DeleteData(
                table: "Modules",
                keyColumn: "Id",
                keyValue: 1641);

            migrationBuilder.DeleteData(
                table: "Modules",
                keyColumn: "Id",
                keyValue: 1642);

            migrationBuilder.DeleteData(
                table: "Modules",
                keyColumn: "Id",
                keyValue: 1643);

            migrationBuilder.DeleteData(
                table: "Modules",
                keyColumn: "Id",
                keyValue: 1711);

            migrationBuilder.DeleteData(
                table: "Modules",
                keyColumn: "Id",
                keyValue: 1712);

            migrationBuilder.DeleteData(
                table: "Modules",
                keyColumn: "Id",
                keyValue: 1713);

            migrationBuilder.DeleteData(
                table: "Modules",
                keyColumn: "Id",
                keyValue: 1714);

            migrationBuilder.DeleteData(
                table: "Modules",
                keyColumn: "Id",
                keyValue: 1721);

            migrationBuilder.DeleteData(
                table: "Modules",
                keyColumn: "Id",
                keyValue: 1722);

            migrationBuilder.DeleteData(
                table: "Modules",
                keyColumn: "Id",
                keyValue: 1723);

            migrationBuilder.DeleteData(
                table: "Modules",
                keyColumn: "Id",
                keyValue: 1724);

            migrationBuilder.DeleteData(
                table: "Modules",
                keyColumn: "Id",
                keyValue: 1731);

            migrationBuilder.DeleteData(
                table: "Modules",
                keyColumn: "Id",
                keyValue: 1732);

            migrationBuilder.DeleteData(
                table: "Modules",
                keyColumn: "Id",
                keyValue: 1733);

            migrationBuilder.DeleteData(
                table: "Modules",
                keyColumn: "Id",
                keyValue: 1734);

            migrationBuilder.DeleteData(
                table: "Modules",
                keyColumn: "Id",
                keyValue: 1811);

            migrationBuilder.DeleteData(
                table: "Modules",
                keyColumn: "Id",
                keyValue: 1812);

            migrationBuilder.DeleteData(
                table: "Modules",
                keyColumn: "Id",
                keyValue: 1813);

            migrationBuilder.DeleteData(
                table: "Modules",
                keyColumn: "Id",
                keyValue: 1814);

            migrationBuilder.DeleteData(
                table: "Modules",
                keyColumn: "Id",
                keyValue: 1821);

            migrationBuilder.DeleteData(
                table: "Modules",
                keyColumn: "Id",
                keyValue: 1822);

            migrationBuilder.DeleteData(
                table: "Modules",
                keyColumn: "Id",
                keyValue: 1823);

            migrationBuilder.DeleteData(
                table: "Modules",
                keyColumn: "Id",
                keyValue: 1831);

            migrationBuilder.DeleteData(
                table: "Modules",
                keyColumn: "Id",
                keyValue: 1832);

            migrationBuilder.DeleteData(
                table: "Modules",
                keyColumn: "Id",
                keyValue: 1833);

            migrationBuilder.DeleteData(
                table: "Modules",
                keyColumn: "Id",
                keyValue: 1834);

            migrationBuilder.DeleteData(
                table: "Modules",
                keyColumn: "Id",
                keyValue: 1911);

            migrationBuilder.DeleteData(
                table: "Modules",
                keyColumn: "Id",
                keyValue: 1912);

            migrationBuilder.DeleteData(
                table: "Modules",
                keyColumn: "Id",
                keyValue: 1913);

            migrationBuilder.DeleteData(
                table: "Modules",
                keyColumn: "Id",
                keyValue: 1914);

            migrationBuilder.DeleteData(
                table: "Modules",
                keyColumn: "Id",
                keyValue: 1921);

            migrationBuilder.DeleteData(
                table: "Modules",
                keyColumn: "Id",
                keyValue: 1922);

            migrationBuilder.DeleteData(
                table: "Modules",
                keyColumn: "Id",
                keyValue: 1923);

            migrationBuilder.DeleteData(
                table: "Modules",
                keyColumn: "Id",
                keyValue: 1931);

            migrationBuilder.DeleteData(
                table: "Modules",
                keyColumn: "Id",
                keyValue: 1941);

            migrationBuilder.DeleteData(
                table: "Modules",
                keyColumn: "Id",
                keyValue: 1942);

            migrationBuilder.DeleteData(
                table: "Modules",
                keyColumn: "Id",
                keyValue: 1943);

            migrationBuilder.DeleteData(
                table: "Modules",
                keyColumn: "Id",
                keyValue: 1944);

            migrationBuilder.DeleteData(
                table: "Modules",
                keyColumn: "Id",
                keyValue: 1945);

            migrationBuilder.DeleteData(
                table: "Modules",
                keyColumn: "Id",
                keyValue: 1946);

            migrationBuilder.DeleteData(
                table: "Modules",
                keyColumn: "Id",
                keyValue: 2011);

            migrationBuilder.DeleteData(
                table: "Modules",
                keyColumn: "Id",
                keyValue: 2012);

            migrationBuilder.DeleteData(
                table: "Modules",
                keyColumn: "Id",
                keyValue: 2013);

            migrationBuilder.DeleteData(
                table: "Modules",
                keyColumn: "Id",
                keyValue: 2014);

            migrationBuilder.DeleteData(
                table: "Modules",
                keyColumn: "Id",
                keyValue: 2021);

            migrationBuilder.DeleteData(
                table: "Modules",
                keyColumn: "Id",
                keyValue: 2022);

            migrationBuilder.DeleteData(
                table: "Modules",
                keyColumn: "Id",
                keyValue: 2023);

            migrationBuilder.DeleteData(
                table: "Modules",
                keyColumn: "Id",
                keyValue: 2024);

            migrationBuilder.DeleteData(
                table: "Modules",
                keyColumn: "Id",
                keyValue: 2031);

            migrationBuilder.DeleteData(
                table: "Modules",
                keyColumn: "Id",
                keyValue: 2032);

            migrationBuilder.DeleteData(
                table: "Modules",
                keyColumn: "Id",
                keyValue: 2033);

            migrationBuilder.DeleteData(
                table: "Modules",
                keyColumn: "Id",
                keyValue: 2034);

            migrationBuilder.DeleteData(
                table: "Modules",
                keyColumn: "Id",
                keyValue: 2111);

            migrationBuilder.DeleteData(
                table: "Modules",
                keyColumn: "Id",
                keyValue: 2112);

            migrationBuilder.DeleteData(
                table: "Modules",
                keyColumn: "Id",
                keyValue: 2113);

            migrationBuilder.DeleteData(
                table: "Modules",
                keyColumn: "Id",
                keyValue: 2114);

            migrationBuilder.DeleteData(
                table: "Modules",
                keyColumn: "Id",
                keyValue: 2121);

            migrationBuilder.DeleteData(
                table: "Modules",
                keyColumn: "Id",
                keyValue: 2122);

            migrationBuilder.DeleteData(
                table: "Modules",
                keyColumn: "Id",
                keyValue: 2123);

            migrationBuilder.DeleteData(
                table: "Modules",
                keyColumn: "Id",
                keyValue: 2131);

            migrationBuilder.DeleteData(
                table: "Modules",
                keyColumn: "Id",
                keyValue: 2132);

            migrationBuilder.DeleteData(
                table: "Modules",
                keyColumn: "Id",
                keyValue: 2133);

            migrationBuilder.DeleteData(
                table: "Modules",
                keyColumn: "Id",
                keyValue: 2134);

            migrationBuilder.DeleteData(
                table: "Modules",
                keyColumn: "Id",
                keyValue: 2211);

            migrationBuilder.DeleteData(
                table: "Modules",
                keyColumn: "Id",
                keyValue: 2212);

            migrationBuilder.DeleteData(
                table: "Modules",
                keyColumn: "Id",
                keyValue: 2213);

            migrationBuilder.DeleteData(
                table: "Modules",
                keyColumn: "Id",
                keyValue: 2214);

            migrationBuilder.DeleteData(
                table: "Modules",
                keyColumn: "Id",
                keyValue: 2221);

            migrationBuilder.DeleteData(
                table: "Modules",
                keyColumn: "Id",
                keyValue: 2222);

            migrationBuilder.DeleteData(
                table: "Modules",
                keyColumn: "Id",
                keyValue: 2223);

            migrationBuilder.DeleteData(
                table: "Modules",
                keyColumn: "Id",
                keyValue: 2224);

            migrationBuilder.DeleteData(
                table: "Modules",
                keyColumn: "Id",
                keyValue: 2231);

            migrationBuilder.DeleteData(
                table: "Modules",
                keyColumn: "Id",
                keyValue: 2232);

            migrationBuilder.DeleteData(
                table: "Modules",
                keyColumn: "Id",
                keyValue: 2233);

            migrationBuilder.DeleteData(
                table: "Modules",
                keyColumn: "Id",
                keyValue: 2234);

            migrationBuilder.DeleteData(
                table: "Modules",
                keyColumn: "Id",
                keyValue: 2311);

            migrationBuilder.DeleteData(
                table: "Modules",
                keyColumn: "Id",
                keyValue: 2312);

            migrationBuilder.DeleteData(
                table: "Modules",
                keyColumn: "Id",
                keyValue: 2313);

            migrationBuilder.DeleteData(
                table: "Modules",
                keyColumn: "Id",
                keyValue: 2314);

            migrationBuilder.DeleteData(
                table: "Modules",
                keyColumn: "Id",
                keyValue: 2321);

            migrationBuilder.DeleteData(
                table: "Modules",
                keyColumn: "Id",
                keyValue: 2322);

            migrationBuilder.DeleteData(
                table: "Modules",
                keyColumn: "Id",
                keyValue: 2323);

            migrationBuilder.DeleteData(
                table: "Modules",
                keyColumn: "Id",
                keyValue: 2324);

            migrationBuilder.DeleteData(
                table: "Modules",
                keyColumn: "Id",
                keyValue: 2331);

            migrationBuilder.DeleteData(
                table: "Modules",
                keyColumn: "Id",
                keyValue: 2332);

            migrationBuilder.DeleteData(
                table: "Modules",
                keyColumn: "Id",
                keyValue: 2333);

            migrationBuilder.DeleteData(
                table: "Modules",
                keyColumn: "Id",
                keyValue: 2334);

            migrationBuilder.DeleteData(
                table: "Modules",
                keyColumn: "Id",
                keyValue: 2411);

            migrationBuilder.DeleteData(
                table: "Modules",
                keyColumn: "Id",
                keyValue: 2412);

            migrationBuilder.DeleteData(
                table: "Modules",
                keyColumn: "Id",
                keyValue: 2413);

            migrationBuilder.DeleteData(
                table: "Modules",
                keyColumn: "Id",
                keyValue: 2414);

            migrationBuilder.DeleteData(
                table: "Modules",
                keyColumn: "Id",
                keyValue: 2421);

            migrationBuilder.DeleteData(
                table: "Modules",
                keyColumn: "Id",
                keyValue: 2422);

            migrationBuilder.DeleteData(
                table: "Modules",
                keyColumn: "Id",
                keyValue: 2423);

            migrationBuilder.DeleteData(
                table: "Modules",
                keyColumn: "Id",
                keyValue: 2424);

            migrationBuilder.DeleteData(
                table: "Modules",
                keyColumn: "Id",
                keyValue: 2431);

            migrationBuilder.DeleteData(
                table: "Modules",
                keyColumn: "Id",
                keyValue: 2432);

            migrationBuilder.DeleteData(
                table: "Modules",
                keyColumn: "Id",
                keyValue: 2433);

            migrationBuilder.DeleteData(
                table: "Modules",
                keyColumn: "Id",
                keyValue: 2434);

            migrationBuilder.DeleteData(
                table: "Modules",
                keyColumn: "Id",
                keyValue: 2511);

            migrationBuilder.DeleteData(
                table: "Modules",
                keyColumn: "Id",
                keyValue: 2512);

            migrationBuilder.DeleteData(
                table: "Modules",
                keyColumn: "Id",
                keyValue: 2513);

            migrationBuilder.DeleteData(
                table: "Modules",
                keyColumn: "Id",
                keyValue: 2514);

            migrationBuilder.DeleteData(
                table: "Modules",
                keyColumn: "Id",
                keyValue: 2521);

            migrationBuilder.DeleteData(
                table: "Modules",
                keyColumn: "Id",
                keyValue: 2522);

            migrationBuilder.DeleteData(
                table: "Modules",
                keyColumn: "Id",
                keyValue: 2523);

            migrationBuilder.DeleteData(
                table: "Modules",
                keyColumn: "Id",
                keyValue: 2524);

            migrationBuilder.DeleteData(
                table: "Modules",
                keyColumn: "Id",
                keyValue: 2531);

            migrationBuilder.DeleteData(
                table: "Modules",
                keyColumn: "Id",
                keyValue: 2541);

            migrationBuilder.DeleteData(
                table: "Modules",
                keyColumn: "Id",
                keyValue: 2542);

            migrationBuilder.DeleteData(
                table: "Modules",
                keyColumn: "Id",
                keyValue: 2543);

            migrationBuilder.DeleteData(
                table: "Modules",
                keyColumn: "Id",
                keyValue: 2611);

            migrationBuilder.DeleteData(
                table: "Modules",
                keyColumn: "Id",
                keyValue: 2612);

            migrationBuilder.DeleteData(
                table: "Modules",
                keyColumn: "Id",
                keyValue: 2613);

            migrationBuilder.DeleteData(
                table: "Modules",
                keyColumn: "Id",
                keyValue: 2614);

            migrationBuilder.DeleteData(
                table: "Modules",
                keyColumn: "Id",
                keyValue: 2621);

            migrationBuilder.DeleteData(
                table: "Modules",
                keyColumn: "Id",
                keyValue: 2622);

            migrationBuilder.DeleteData(
                table: "Modules",
                keyColumn: "Id",
                keyValue: 2623);

            migrationBuilder.DeleteData(
                table: "Modules",
                keyColumn: "Id",
                keyValue: 2624);

            migrationBuilder.DeleteData(
                table: "Modules",
                keyColumn: "Id",
                keyValue: 2631);

            migrationBuilder.DeleteData(
                table: "Modules",
                keyColumn: "Id",
                keyValue: 2632);

            migrationBuilder.DeleteData(
                table: "Modules",
                keyColumn: "Id",
                keyValue: 2633);

            migrationBuilder.DeleteData(
                table: "Modules",
                keyColumn: "Id",
                keyValue: 2634);

            migrationBuilder.DeleteData(
                table: "Modules",
                keyColumn: "Id",
                keyValue: 2711);

            migrationBuilder.DeleteData(
                table: "Modules",
                keyColumn: "Id",
                keyValue: 2712);

            migrationBuilder.DeleteData(
                table: "Modules",
                keyColumn: "Id",
                keyValue: 2713);

            migrationBuilder.DeleteData(
                table: "Modules",
                keyColumn: "Id",
                keyValue: 2714);

            migrationBuilder.DeleteData(
                table: "Modules",
                keyColumn: "Id",
                keyValue: 2721);

            migrationBuilder.DeleteData(
                table: "Modules",
                keyColumn: "Id",
                keyValue: 2722);

            migrationBuilder.DeleteData(
                table: "Modules",
                keyColumn: "Id",
                keyValue: 2723);

            migrationBuilder.DeleteData(
                table: "Modules",
                keyColumn: "Id",
                keyValue: 2724);

            migrationBuilder.DeleteData(
                table: "Modules",
                keyColumn: "Id",
                keyValue: 2731);

            migrationBuilder.DeleteData(
                table: "Modules",
                keyColumn: "Id",
                keyValue: 2732);

            migrationBuilder.DeleteData(
                table: "Modules",
                keyColumn: "Id",
                keyValue: 2733);

            migrationBuilder.DeleteData(
                table: "Modules",
                keyColumn: "Id",
                keyValue: 2734);

            migrationBuilder.DeleteData(
                table: "Modules",
                keyColumn: "Id",
                keyValue: 2811);

            migrationBuilder.DeleteData(
                table: "Modules",
                keyColumn: "Id",
                keyValue: 2812);

            migrationBuilder.DeleteData(
                table: "Modules",
                keyColumn: "Id",
                keyValue: 2813);

            migrationBuilder.DeleteData(
                table: "Modules",
                keyColumn: "Id",
                keyValue: 2814);

            migrationBuilder.DeleteData(
                table: "Modules",
                keyColumn: "Id",
                keyValue: 2821);

            migrationBuilder.DeleteData(
                table: "Modules",
                keyColumn: "Id",
                keyValue: 2822);

            migrationBuilder.DeleteData(
                table: "Modules",
                keyColumn: "Id",
                keyValue: 2823);

            migrationBuilder.DeleteData(
                table: "Modules",
                keyColumn: "Id",
                keyValue: 2824);

            migrationBuilder.DeleteData(
                table: "Modules",
                keyColumn: "Id",
                keyValue: 2831);

            migrationBuilder.DeleteData(
                table: "Modules",
                keyColumn: "Id",
                keyValue: 2832);

            migrationBuilder.DeleteData(
                table: "Modules",
                keyColumn: "Id",
                keyValue: 2833);

            migrationBuilder.DeleteData(
                table: "Modules",
                keyColumn: "Id",
                keyValue: 2834);

            migrationBuilder.DeleteData(
                table: "Modules",
                keyColumn: "Id",
                keyValue: 2911);

            migrationBuilder.DeleteData(
                table: "Modules",
                keyColumn: "Id",
                keyValue: 2912);

            migrationBuilder.DeleteData(
                table: "Modules",
                keyColumn: "Id",
                keyValue: 2913);

            migrationBuilder.DeleteData(
                table: "Modules",
                keyColumn: "Id",
                keyValue: 2914);

            migrationBuilder.DeleteData(
                table: "Modules",
                keyColumn: "Id",
                keyValue: 2921);

            migrationBuilder.DeleteData(
                table: "Modules",
                keyColumn: "Id",
                keyValue: 2922);

            migrationBuilder.DeleteData(
                table: "Modules",
                keyColumn: "Id",
                keyValue: 2923);

            migrationBuilder.DeleteData(
                table: "Modules",
                keyColumn: "Id",
                keyValue: 2924);

            migrationBuilder.DeleteData(
                table: "Modules",
                keyColumn: "Id",
                keyValue: 2931);

            migrationBuilder.DeleteData(
                table: "Modules",
                keyColumn: "Id",
                keyValue: 2932);

            migrationBuilder.DeleteData(
                table: "Modules",
                keyColumn: "Id",
                keyValue: 2933);

            migrationBuilder.DeleteData(
                table: "Modules",
                keyColumn: "Id",
                keyValue: 2934);

            migrationBuilder.DeleteData(
                table: "Modules",
                keyColumn: "Id",
                keyValue: 2935);

            migrationBuilder.DeleteData(
                table: "Modules",
                keyColumn: "Id",
                keyValue: 3011);

            migrationBuilder.DeleteData(
                table: "Modules",
                keyColumn: "Id",
                keyValue: 3012);

            migrationBuilder.DeleteData(
                table: "Modules",
                keyColumn: "Id",
                keyValue: 3013);

            migrationBuilder.DeleteData(
                table: "Modules",
                keyColumn: "Id",
                keyValue: 3014);

            migrationBuilder.DeleteData(
                table: "Modules",
                keyColumn: "Id",
                keyValue: 3021);

            migrationBuilder.DeleteData(
                table: "Modules",
                keyColumn: "Id",
                keyValue: 3022);

            migrationBuilder.DeleteData(
                table: "Modules",
                keyColumn: "Id",
                keyValue: 3023);

            migrationBuilder.DeleteData(
                table: "Modules",
                keyColumn: "Id",
                keyValue: 3024);

            migrationBuilder.DeleteData(
                table: "Modules",
                keyColumn: "Id",
                keyValue: 3031);

            migrationBuilder.DeleteData(
                table: "Modules",
                keyColumn: "Id",
                keyValue: 3032);

            migrationBuilder.DeleteData(
                table: "Modules",
                keyColumn: "Id",
                keyValue: 3111);

            migrationBuilder.DeleteData(
                table: "Modules",
                keyColumn: "Id",
                keyValue: 3112);

            migrationBuilder.DeleteData(
                table: "Modules",
                keyColumn: "Id",
                keyValue: 3113);

            migrationBuilder.DeleteData(
                table: "Modules",
                keyColumn: "Id",
                keyValue: 3114);

            migrationBuilder.DeleteData(
                table: "Modules",
                keyColumn: "Id",
                keyValue: 3121);

            migrationBuilder.DeleteData(
                table: "Modules",
                keyColumn: "Id",
                keyValue: 3122);

            migrationBuilder.DeleteData(
                table: "Modules",
                keyColumn: "Id",
                keyValue: 3123);

            migrationBuilder.DeleteData(
                table: "Modules",
                keyColumn: "Id",
                keyValue: 3124);

            migrationBuilder.DeleteData(
                table: "Modules",
                keyColumn: "Id",
                keyValue: 3131);

            migrationBuilder.DeleteData(
                table: "Modules",
                keyColumn: "Id",
                keyValue: 3132);

            migrationBuilder.DeleteData(
                table: "Modules",
                keyColumn: "Id",
                keyValue: 3133);

            migrationBuilder.DeleteData(
                table: "Modules",
                keyColumn: "Id",
                keyValue: 3134);

            migrationBuilder.DeleteData(
                table: "Modules",
                keyColumn: "Id",
                keyValue: 3211);

            migrationBuilder.DeleteData(
                table: "Modules",
                keyColumn: "Id",
                keyValue: 3212);

            migrationBuilder.DeleteData(
                table: "Modules",
                keyColumn: "Id",
                keyValue: 3213);

            migrationBuilder.DeleteData(
                table: "Modules",
                keyColumn: "Id",
                keyValue: 3214);

            migrationBuilder.DeleteData(
                table: "Modules",
                keyColumn: "Id",
                keyValue: 3221);

            migrationBuilder.DeleteData(
                table: "Modules",
                keyColumn: "Id",
                keyValue: 3222);

            migrationBuilder.DeleteData(
                table: "Modules",
                keyColumn: "Id",
                keyValue: 3223);

            migrationBuilder.DeleteData(
                table: "Modules",
                keyColumn: "Id",
                keyValue: 3224);

            migrationBuilder.DeleteData(
                table: "Modules",
                keyColumn: "Id",
                keyValue: 3231);

            migrationBuilder.DeleteData(
                table: "Modules",
                keyColumn: "Id",
                keyValue: 3232);

            migrationBuilder.DeleteData(
                table: "Modules",
                keyColumn: "Id",
                keyValue: 3233);

            migrationBuilder.DeleteData(
                table: "Modules",
                keyColumn: "Id",
                keyValue: 3234);

            migrationBuilder.DeleteData(
                table: "Modules",
                keyColumn: "Id",
                keyValue: 3311);

            migrationBuilder.DeleteData(
                table: "Modules",
                keyColumn: "Id",
                keyValue: 3312);

            migrationBuilder.DeleteData(
                table: "Modules",
                keyColumn: "Id",
                keyValue: 3313);

            migrationBuilder.DeleteData(
                table: "Modules",
                keyColumn: "Id",
                keyValue: 3314);

            migrationBuilder.DeleteData(
                table: "Modules",
                keyColumn: "Id",
                keyValue: 3321);

            migrationBuilder.DeleteData(
                table: "Modules",
                keyColumn: "Id",
                keyValue: 3322);

            migrationBuilder.DeleteData(
                table: "Modules",
                keyColumn: "Id",
                keyValue: 3323);

            migrationBuilder.DeleteData(
                table: "Modules",
                keyColumn: "Id",
                keyValue: 3324);

            migrationBuilder.DeleteData(
                table: "Modules",
                keyColumn: "Id",
                keyValue: 3331);

            migrationBuilder.DeleteData(
                table: "Modules",
                keyColumn: "Id",
                keyValue: 3332);

            migrationBuilder.DeleteData(
                table: "Modules",
                keyColumn: "Id",
                keyValue: 3341);

            migrationBuilder.DeleteData(
                table: "Modules",
                keyColumn: "Id",
                keyValue: 3342);

            migrationBuilder.DeleteData(
                table: "Modules",
                keyColumn: "Id",
                keyValue: 3343);

            migrationBuilder.DeleteData(
                table: "Modules",
                keyColumn: "Id",
                keyValue: 3344);

            migrationBuilder.DeleteData(
                table: "Modules",
                keyColumn: "Id",
                keyValue: 3411);

            migrationBuilder.DeleteData(
                table: "Modules",
                keyColumn: "Id",
                keyValue: 3412);

            migrationBuilder.DeleteData(
                table: "Modules",
                keyColumn: "Id",
                keyValue: 3413);

            migrationBuilder.DeleteData(
                table: "Modules",
                keyColumn: "Id",
                keyValue: 3414);

            migrationBuilder.DeleteData(
                table: "Modules",
                keyColumn: "Id",
                keyValue: 3421);

            migrationBuilder.DeleteData(
                table: "Modules",
                keyColumn: "Id",
                keyValue: 3422);

            migrationBuilder.DeleteData(
                table: "Modules",
                keyColumn: "Id",
                keyValue: 3423);

            migrationBuilder.DeleteData(
                table: "Modules",
                keyColumn: "Id",
                keyValue: 3424);

            migrationBuilder.DeleteData(
                table: "Modules",
                keyColumn: "Id",
                keyValue: 3431);

            migrationBuilder.DeleteData(
                table: "Modules",
                keyColumn: "Id",
                keyValue: 3432);

            migrationBuilder.DeleteData(
                table: "Modules",
                keyColumn: "Id",
                keyValue: 3511);

            migrationBuilder.DeleteData(
                table: "Modules",
                keyColumn: "Id",
                keyValue: 3512);

            migrationBuilder.DeleteData(
                table: "Modules",
                keyColumn: "Id",
                keyValue: 3513);

            migrationBuilder.DeleteData(
                table: "Modules",
                keyColumn: "Id",
                keyValue: 3514);

            migrationBuilder.DeleteData(
                table: "Modules",
                keyColumn: "Id",
                keyValue: 3521);

            migrationBuilder.DeleteData(
                table: "Modules",
                keyColumn: "Id",
                keyValue: 3522);

            migrationBuilder.DeleteData(
                table: "Modules",
                keyColumn: "Id",
                keyValue: 3523);

            migrationBuilder.DeleteData(
                table: "Modules",
                keyColumn: "Id",
                keyValue: 3524);

            migrationBuilder.DeleteData(
                table: "Modules",
                keyColumn: "Id",
                keyValue: 3531);

            migrationBuilder.DeleteData(
                table: "Modules",
                keyColumn: "Id",
                keyValue: 3532);

            migrationBuilder.DeleteData(
                table: "Modules",
                keyColumn: "Id",
                keyValue: 3533);

            migrationBuilder.DeleteData(
                table: "Modules",
                keyColumn: "Id",
                keyValue: 3534);

            migrationBuilder.DeleteData(
                table: "Modules",
                keyColumn: "Id",
                keyValue: 3611);

            migrationBuilder.DeleteData(
                table: "Modules",
                keyColumn: "Id",
                keyValue: 3612);

            migrationBuilder.DeleteData(
                table: "Modules",
                keyColumn: "Id",
                keyValue: 3613);

            migrationBuilder.DeleteData(
                table: "Modules",
                keyColumn: "Id",
                keyValue: 3614);

            migrationBuilder.DeleteData(
                table: "Modules",
                keyColumn: "Id",
                keyValue: 3621);

            migrationBuilder.DeleteData(
                table: "Modules",
                keyColumn: "Id",
                keyValue: 3622);

            migrationBuilder.DeleteData(
                table: "Modules",
                keyColumn: "Id",
                keyValue: 3623);

            migrationBuilder.DeleteData(
                table: "Modules",
                keyColumn: "Id",
                keyValue: 3631);

            migrationBuilder.DeleteData(
                table: "Modules",
                keyColumn: "Id",
                keyValue: 3632);

            migrationBuilder.DeleteData(
                table: "Modules",
                keyColumn: "Id",
                keyValue: 3633);

            migrationBuilder.DeleteData(
                table: "Modules",
                keyColumn: "Id",
                keyValue: 3634);

            migrationBuilder.DeleteData(
                table: "Modules",
                keyColumn: "Id",
                keyValue: 3711);

            migrationBuilder.DeleteData(
                table: "Modules",
                keyColumn: "Id",
                keyValue: 3712);

            migrationBuilder.DeleteData(
                table: "Modules",
                keyColumn: "Id",
                keyValue: 3713);

            migrationBuilder.DeleteData(
                table: "Modules",
                keyColumn: "Id",
                keyValue: 3714);

            migrationBuilder.DeleteData(
                table: "Modules",
                keyColumn: "Id",
                keyValue: 3721);

            migrationBuilder.DeleteData(
                table: "Modules",
                keyColumn: "Id",
                keyValue: 3722);

            migrationBuilder.DeleteData(
                table: "Modules",
                keyColumn: "Id",
                keyValue: 3723);

            migrationBuilder.DeleteData(
                table: "Modules",
                keyColumn: "Id",
                keyValue: 3724);

            migrationBuilder.DeleteData(
                table: "Modules",
                keyColumn: "Id",
                keyValue: 3731);

            migrationBuilder.DeleteData(
                table: "Modules",
                keyColumn: "Id",
                keyValue: 3732);

            migrationBuilder.DeleteData(
                table: "Modules",
                keyColumn: "Id",
                keyValue: 3733);

            migrationBuilder.DeleteData(
                table: "Modules",
                keyColumn: "Id",
                keyValue: 3734);

            migrationBuilder.DeleteData(
                table: "Modules",
                keyColumn: "Id",
                keyValue: 3811);

            migrationBuilder.DeleteData(
                table: "Modules",
                keyColumn: "Id",
                keyValue: 3812);

            migrationBuilder.DeleteData(
                table: "Modules",
                keyColumn: "Id",
                keyValue: 3813);

            migrationBuilder.DeleteData(
                table: "Modules",
                keyColumn: "Id",
                keyValue: 3814);

            migrationBuilder.DeleteData(
                table: "Modules",
                keyColumn: "Id",
                keyValue: 3821);

            migrationBuilder.DeleteData(
                table: "Modules",
                keyColumn: "Id",
                keyValue: 3822);

            migrationBuilder.DeleteData(
                table: "Modules",
                keyColumn: "Id",
                keyValue: 3823);

            migrationBuilder.DeleteData(
                table: "Modules",
                keyColumn: "Id",
                keyValue: 3824);

            migrationBuilder.DeleteData(
                table: "Modules",
                keyColumn: "Id",
                keyValue: 3831);

            migrationBuilder.DeleteData(
                table: "Modules",
                keyColumn: "Id",
                keyValue: 3832);

            migrationBuilder.DeleteData(
                table: "Modules",
                keyColumn: "Id",
                keyValue: 3833);

            migrationBuilder.DeleteData(
                table: "Modules",
                keyColumn: "Id",
                keyValue: 3834);

            migrationBuilder.DeleteData(
                table: "NearbyCourses",
                keyColumn: "Id",
                keyValue: 11);

            migrationBuilder.DeleteData(
                table: "NearbyCourses",
                keyColumn: "Id",
                keyValue: 12);

            migrationBuilder.DeleteData(
                table: "NearbyCourses",
                keyColumn: "Id",
                keyValue: 13);

            migrationBuilder.DeleteData(
                table: "NearbyCourses",
                keyColumn: "Id",
                keyValue: 21);

            migrationBuilder.DeleteData(
                table: "NearbyCourses",
                keyColumn: "Id",
                keyValue: 22);

            migrationBuilder.DeleteData(
                table: "NearbyCourses",
                keyColumn: "Id",
                keyValue: 23);

            migrationBuilder.DeleteData(
                table: "NearbyCourses",
                keyColumn: "Id",
                keyValue: 31);

            migrationBuilder.DeleteData(
                table: "NearbyCourses",
                keyColumn: "Id",
                keyValue: 32);

            migrationBuilder.DeleteData(
                table: "NearbyCourses",
                keyColumn: "Id",
                keyValue: 33);

            migrationBuilder.DeleteData(
                table: "NearbyCourses",
                keyColumn: "Id",
                keyValue: 41);

            migrationBuilder.DeleteData(
                table: "NearbyCourses",
                keyColumn: "Id",
                keyValue: 42);

            migrationBuilder.DeleteData(
                table: "NearbyCourses",
                keyColumn: "Id",
                keyValue: 43);

            migrationBuilder.DeleteData(
                table: "NearbyCourses",
                keyColumn: "Id",
                keyValue: 51);

            migrationBuilder.DeleteData(
                table: "NearbyCourses",
                keyColumn: "Id",
                keyValue: 52);

            migrationBuilder.DeleteData(
                table: "NearbyCourses",
                keyColumn: "Id",
                keyValue: 53);

            migrationBuilder.DeleteData(
                table: "NearbyCourses",
                keyColumn: "Id",
                keyValue: 61);

            migrationBuilder.DeleteData(
                table: "NearbyCourses",
                keyColumn: "Id",
                keyValue: 62);

            migrationBuilder.DeleteData(
                table: "NearbyCourses",
                keyColumn: "Id",
                keyValue: 63);

            migrationBuilder.DeleteData(
                table: "NearbyCourses",
                keyColumn: "Id",
                keyValue: 71);

            migrationBuilder.DeleteData(
                table: "NearbyCourses",
                keyColumn: "Id",
                keyValue: 72);

            migrationBuilder.DeleteData(
                table: "NearbyCourses",
                keyColumn: "Id",
                keyValue: 73);

            migrationBuilder.DeleteData(
                table: "NearbyCourses",
                keyColumn: "Id",
                keyValue: 81);

            migrationBuilder.DeleteData(
                table: "NearbyCourses",
                keyColumn: "Id",
                keyValue: 82);

            migrationBuilder.DeleteData(
                table: "NearbyCourses",
                keyColumn: "Id",
                keyValue: 83);

            migrationBuilder.DeleteData(
                table: "NearbyCourses",
                keyColumn: "Id",
                keyValue: 91);

            migrationBuilder.DeleteData(
                table: "NearbyCourses",
                keyColumn: "Id",
                keyValue: 92);

            migrationBuilder.DeleteData(
                table: "NearbyCourses",
                keyColumn: "Id",
                keyValue: 93);

            migrationBuilder.DeleteData(
                table: "NearbyCourses",
                keyColumn: "Id",
                keyValue: 101);

            migrationBuilder.DeleteData(
                table: "NearbyCourses",
                keyColumn: "Id",
                keyValue: 102);

            migrationBuilder.DeleteData(
                table: "NearbyCourses",
                keyColumn: "Id",
                keyValue: 103);

            migrationBuilder.DeleteData(
                table: "NearbyCourses",
                keyColumn: "Id",
                keyValue: 111);

            migrationBuilder.DeleteData(
                table: "NearbyCourses",
                keyColumn: "Id",
                keyValue: 112);

            migrationBuilder.DeleteData(
                table: "NearbyCourses",
                keyColumn: "Id",
                keyValue: 113);

            migrationBuilder.DeleteData(
                table: "NearbyCourses",
                keyColumn: "Id",
                keyValue: 121);

            migrationBuilder.DeleteData(
                table: "NearbyCourses",
                keyColumn: "Id",
                keyValue: 122);

            migrationBuilder.DeleteData(
                table: "NearbyCourses",
                keyColumn: "Id",
                keyValue: 123);

            migrationBuilder.DeleteData(
                table: "NearbyCourses",
                keyColumn: "Id",
                keyValue: 131);

            migrationBuilder.DeleteData(
                table: "NearbyCourses",
                keyColumn: "Id",
                keyValue: 132);

            migrationBuilder.DeleteData(
                table: "NearbyCourses",
                keyColumn: "Id",
                keyValue: 133);

            migrationBuilder.DeleteData(
                table: "NearbyCourses",
                keyColumn: "Id",
                keyValue: 141);

            migrationBuilder.DeleteData(
                table: "NearbyCourses",
                keyColumn: "Id",
                keyValue: 142);

            migrationBuilder.DeleteData(
                table: "NearbyCourses",
                keyColumn: "Id",
                keyValue: 143);

            migrationBuilder.DeleteData(
                table: "NearbyCourses",
                keyColumn: "Id",
                keyValue: 151);

            migrationBuilder.DeleteData(
                table: "NearbyCourses",
                keyColumn: "Id",
                keyValue: 152);

            migrationBuilder.DeleteData(
                table: "NearbyCourses",
                keyColumn: "Id",
                keyValue: 153);

            migrationBuilder.DeleteData(
                table: "NearbyCourses",
                keyColumn: "Id",
                keyValue: 161);

            migrationBuilder.DeleteData(
                table: "NearbyCourses",
                keyColumn: "Id",
                keyValue: 162);

            migrationBuilder.DeleteData(
                table: "NearbyCourses",
                keyColumn: "Id",
                keyValue: 163);

            migrationBuilder.DeleteData(
                table: "NearbyCourses",
                keyColumn: "Id",
                keyValue: 171);

            migrationBuilder.DeleteData(
                table: "NearbyCourses",
                keyColumn: "Id",
                keyValue: 172);

            migrationBuilder.DeleteData(
                table: "NearbyCourses",
                keyColumn: "Id",
                keyValue: 173);

            migrationBuilder.DeleteData(
                table: "NearbyCourses",
                keyColumn: "Id",
                keyValue: 181);

            migrationBuilder.DeleteData(
                table: "NearbyCourses",
                keyColumn: "Id",
                keyValue: 182);

            migrationBuilder.DeleteData(
                table: "NearbyCourses",
                keyColumn: "Id",
                keyValue: 183);

            migrationBuilder.DeleteData(
                table: "NearbyCourses",
                keyColumn: "Id",
                keyValue: 191);

            migrationBuilder.DeleteData(
                table: "NearbyCourses",
                keyColumn: "Id",
                keyValue: 192);

            migrationBuilder.DeleteData(
                table: "NearbyCourses",
                keyColumn: "Id",
                keyValue: 193);

            migrationBuilder.DeleteData(
                table: "NearbyCourses",
                keyColumn: "Id",
                keyValue: 201);

            migrationBuilder.DeleteData(
                table: "NearbyCourses",
                keyColumn: "Id",
                keyValue: 202);

            migrationBuilder.DeleteData(
                table: "NearbyCourses",
                keyColumn: "Id",
                keyValue: 203);

            migrationBuilder.DeleteData(
                table: "NearbyCourses",
                keyColumn: "Id",
                keyValue: 211);

            migrationBuilder.DeleteData(
                table: "NearbyCourses",
                keyColumn: "Id",
                keyValue: 212);

            migrationBuilder.DeleteData(
                table: "NearbyCourses",
                keyColumn: "Id",
                keyValue: 213);

            migrationBuilder.DeleteData(
                table: "NearbyCourses",
                keyColumn: "Id",
                keyValue: 221);

            migrationBuilder.DeleteData(
                table: "NearbyCourses",
                keyColumn: "Id",
                keyValue: 222);

            migrationBuilder.DeleteData(
                table: "NearbyCourses",
                keyColumn: "Id",
                keyValue: 223);

            migrationBuilder.DeleteData(
                table: "NearbyCourses",
                keyColumn: "Id",
                keyValue: 231);

            migrationBuilder.DeleteData(
                table: "NearbyCourses",
                keyColumn: "Id",
                keyValue: 232);

            migrationBuilder.DeleteData(
                table: "NearbyCourses",
                keyColumn: "Id",
                keyValue: 233);

            migrationBuilder.DeleteData(
                table: "NearbyCourses",
                keyColumn: "Id",
                keyValue: 241);

            migrationBuilder.DeleteData(
                table: "NearbyCourses",
                keyColumn: "Id",
                keyValue: 242);

            migrationBuilder.DeleteData(
                table: "NearbyCourses",
                keyColumn: "Id",
                keyValue: 243);

            migrationBuilder.DeleteData(
                table: "NearbyCourses",
                keyColumn: "Id",
                keyValue: 251);

            migrationBuilder.DeleteData(
                table: "NearbyCourses",
                keyColumn: "Id",
                keyValue: 252);

            migrationBuilder.DeleteData(
                table: "NearbyCourses",
                keyColumn: "Id",
                keyValue: 253);

            migrationBuilder.DeleteData(
                table: "NearbyCourses",
                keyColumn: "Id",
                keyValue: 261);

            migrationBuilder.DeleteData(
                table: "NearbyCourses",
                keyColumn: "Id",
                keyValue: 262);

            migrationBuilder.DeleteData(
                table: "NearbyCourses",
                keyColumn: "Id",
                keyValue: 263);

            migrationBuilder.DeleteData(
                table: "NearbyCourses",
                keyColumn: "Id",
                keyValue: 271);

            migrationBuilder.DeleteData(
                table: "NearbyCourses",
                keyColumn: "Id",
                keyValue: 272);

            migrationBuilder.DeleteData(
                table: "NearbyCourses",
                keyColumn: "Id",
                keyValue: 273);

            migrationBuilder.DeleteData(
                table: "NearbyCourses",
                keyColumn: "Id",
                keyValue: 281);

            migrationBuilder.DeleteData(
                table: "NearbyCourses",
                keyColumn: "Id",
                keyValue: 282);

            migrationBuilder.DeleteData(
                table: "NearbyCourses",
                keyColumn: "Id",
                keyValue: 283);

            migrationBuilder.DeleteData(
                table: "NearbyCourses",
                keyColumn: "Id",
                keyValue: 291);

            migrationBuilder.DeleteData(
                table: "NearbyCourses",
                keyColumn: "Id",
                keyValue: 292);

            migrationBuilder.DeleteData(
                table: "NearbyCourses",
                keyColumn: "Id",
                keyValue: 293);

            migrationBuilder.DeleteData(
                table: "NearbyCourses",
                keyColumn: "Id",
                keyValue: 301);

            migrationBuilder.DeleteData(
                table: "NearbyCourses",
                keyColumn: "Id",
                keyValue: 302);

            migrationBuilder.DeleteData(
                table: "NearbyCourses",
                keyColumn: "Id",
                keyValue: 303);

            migrationBuilder.DeleteData(
                table: "NearbyCourses",
                keyColumn: "Id",
                keyValue: 311);

            migrationBuilder.DeleteData(
                table: "NearbyCourses",
                keyColumn: "Id",
                keyValue: 312);

            migrationBuilder.DeleteData(
                table: "NearbyCourses",
                keyColumn: "Id",
                keyValue: 313);

            migrationBuilder.DeleteData(
                table: "NearbyCourses",
                keyColumn: "Id",
                keyValue: 321);

            migrationBuilder.DeleteData(
                table: "NearbyCourses",
                keyColumn: "Id",
                keyValue: 322);

            migrationBuilder.DeleteData(
                table: "NearbyCourses",
                keyColumn: "Id",
                keyValue: 323);

            migrationBuilder.DeleteData(
                table: "NearbyCourses",
                keyColumn: "Id",
                keyValue: 331);

            migrationBuilder.DeleteData(
                table: "NearbyCourses",
                keyColumn: "Id",
                keyValue: 332);

            migrationBuilder.DeleteData(
                table: "NearbyCourses",
                keyColumn: "Id",
                keyValue: 333);

            migrationBuilder.DeleteData(
                table: "NearbyCourses",
                keyColumn: "Id",
                keyValue: 341);

            migrationBuilder.DeleteData(
                table: "NearbyCourses",
                keyColumn: "Id",
                keyValue: 342);

            migrationBuilder.DeleteData(
                table: "NearbyCourses",
                keyColumn: "Id",
                keyValue: 343);

            migrationBuilder.DeleteData(
                table: "NearbyCourses",
                keyColumn: "Id",
                keyValue: 351);

            migrationBuilder.DeleteData(
                table: "NearbyCourses",
                keyColumn: "Id",
                keyValue: 352);

            migrationBuilder.DeleteData(
                table: "NearbyCourses",
                keyColumn: "Id",
                keyValue: 353);

            migrationBuilder.DeleteData(
                table: "NearbyCourses",
                keyColumn: "Id",
                keyValue: 361);

            migrationBuilder.DeleteData(
                table: "NearbyCourses",
                keyColumn: "Id",
                keyValue: 362);

            migrationBuilder.DeleteData(
                table: "NearbyCourses",
                keyColumn: "Id",
                keyValue: 363);

            migrationBuilder.DeleteData(
                table: "NearbyCourses",
                keyColumn: "Id",
                keyValue: 371);

            migrationBuilder.DeleteData(
                table: "NearbyCourses",
                keyColumn: "Id",
                keyValue: 372);

            migrationBuilder.DeleteData(
                table: "NearbyCourses",
                keyColumn: "Id",
                keyValue: 373);

            migrationBuilder.DeleteData(
                table: "NearbyCourses",
                keyColumn: "Id",
                keyValue: 381);

            migrationBuilder.DeleteData(
                table: "NearbyCourses",
                keyColumn: "Id",
                keyValue: 382);

            migrationBuilder.DeleteData(
                table: "NearbyCourses",
                keyColumn: "Id",
                keyValue: 383);

            migrationBuilder.DeleteData(
                table: "Offers",
                keyColumn: "Id",
                keyValue: 11);

            migrationBuilder.DeleteData(
                table: "Offers",
                keyColumn: "Id",
                keyValue: 12);

            migrationBuilder.DeleteData(
                table: "Offers",
                keyColumn: "Id",
                keyValue: 13);

            migrationBuilder.DeleteData(
                table: "Offers",
                keyColumn: "Id",
                keyValue: 14);

            migrationBuilder.DeleteData(
                table: "Offers",
                keyColumn: "Id",
                keyValue: 21);

            migrationBuilder.DeleteData(
                table: "Offers",
                keyColumn: "Id",
                keyValue: 22);

            migrationBuilder.DeleteData(
                table: "Offers",
                keyColumn: "Id",
                keyValue: 23);

            migrationBuilder.DeleteData(
                table: "Offers",
                keyColumn: "Id",
                keyValue: 24);

            migrationBuilder.DeleteData(
                table: "Offers",
                keyColumn: "Id",
                keyValue: 31);

            migrationBuilder.DeleteData(
                table: "Offers",
                keyColumn: "Id",
                keyValue: 32);

            migrationBuilder.DeleteData(
                table: "Offers",
                keyColumn: "Id",
                keyValue: 33);

            migrationBuilder.DeleteData(
                table: "Offers",
                keyColumn: "Id",
                keyValue: 34);

            migrationBuilder.DeleteData(
                table: "Offers",
                keyColumn: "Id",
                keyValue: 41);

            migrationBuilder.DeleteData(
                table: "Offers",
                keyColumn: "Id",
                keyValue: 42);

            migrationBuilder.DeleteData(
                table: "Offers",
                keyColumn: "Id",
                keyValue: 43);

            migrationBuilder.DeleteData(
                table: "Offers",
                keyColumn: "Id",
                keyValue: 44);

            migrationBuilder.DeleteData(
                table: "Offers",
                keyColumn: "Id",
                keyValue: 51);

            migrationBuilder.DeleteData(
                table: "Offers",
                keyColumn: "Id",
                keyValue: 52);

            migrationBuilder.DeleteData(
                table: "Offers",
                keyColumn: "Id",
                keyValue: 53);

            migrationBuilder.DeleteData(
                table: "Offers",
                keyColumn: "Id",
                keyValue: 54);

            migrationBuilder.DeleteData(
                table: "Offers",
                keyColumn: "Id",
                keyValue: 61);

            migrationBuilder.DeleteData(
                table: "Offers",
                keyColumn: "Id",
                keyValue: 62);

            migrationBuilder.DeleteData(
                table: "Offers",
                keyColumn: "Id",
                keyValue: 63);

            migrationBuilder.DeleteData(
                table: "Offers",
                keyColumn: "Id",
                keyValue: 64);

            migrationBuilder.DeleteData(
                table: "Offers",
                keyColumn: "Id",
                keyValue: 71);

            migrationBuilder.DeleteData(
                table: "Offers",
                keyColumn: "Id",
                keyValue: 72);

            migrationBuilder.DeleteData(
                table: "Offers",
                keyColumn: "Id",
                keyValue: 73);

            migrationBuilder.DeleteData(
                table: "Offers",
                keyColumn: "Id",
                keyValue: 74);

            migrationBuilder.DeleteData(
                table: "Offers",
                keyColumn: "Id",
                keyValue: 81);

            migrationBuilder.DeleteData(
                table: "Offers",
                keyColumn: "Id",
                keyValue: 82);

            migrationBuilder.DeleteData(
                table: "Offers",
                keyColumn: "Id",
                keyValue: 83);

            migrationBuilder.DeleteData(
                table: "Offers",
                keyColumn: "Id",
                keyValue: 84);

            migrationBuilder.DeleteData(
                table: "Offers",
                keyColumn: "Id",
                keyValue: 91);

            migrationBuilder.DeleteData(
                table: "Offers",
                keyColumn: "Id",
                keyValue: 92);

            migrationBuilder.DeleteData(
                table: "Offers",
                keyColumn: "Id",
                keyValue: 93);

            migrationBuilder.DeleteData(
                table: "Offers",
                keyColumn: "Id",
                keyValue: 94);

            migrationBuilder.DeleteData(
                table: "Offers",
                keyColumn: "Id",
                keyValue: 101);

            migrationBuilder.DeleteData(
                table: "Offers",
                keyColumn: "Id",
                keyValue: 102);

            migrationBuilder.DeleteData(
                table: "Offers",
                keyColumn: "Id",
                keyValue: 103);

            migrationBuilder.DeleteData(
                table: "Offers",
                keyColumn: "Id",
                keyValue: 104);

            migrationBuilder.DeleteData(
                table: "Offers",
                keyColumn: "Id",
                keyValue: 111);

            migrationBuilder.DeleteData(
                table: "Offers",
                keyColumn: "Id",
                keyValue: 112);

            migrationBuilder.DeleteData(
                table: "Offers",
                keyColumn: "Id",
                keyValue: 113);

            migrationBuilder.DeleteData(
                table: "Offers",
                keyColumn: "Id",
                keyValue: 114);

            migrationBuilder.DeleteData(
                table: "Offers",
                keyColumn: "Id",
                keyValue: 121);

            migrationBuilder.DeleteData(
                table: "Offers",
                keyColumn: "Id",
                keyValue: 122);

            migrationBuilder.DeleteData(
                table: "Offers",
                keyColumn: "Id",
                keyValue: 123);

            migrationBuilder.DeleteData(
                table: "Offers",
                keyColumn: "Id",
                keyValue: 124);

            migrationBuilder.DeleteData(
                table: "Offers",
                keyColumn: "Id",
                keyValue: 131);

            migrationBuilder.DeleteData(
                table: "Offers",
                keyColumn: "Id",
                keyValue: 132);

            migrationBuilder.DeleteData(
                table: "Offers",
                keyColumn: "Id",
                keyValue: 133);

            migrationBuilder.DeleteData(
                table: "Offers",
                keyColumn: "Id",
                keyValue: 134);

            migrationBuilder.DeleteData(
                table: "Offers",
                keyColumn: "Id",
                keyValue: 141);

            migrationBuilder.DeleteData(
                table: "Offers",
                keyColumn: "Id",
                keyValue: 142);

            migrationBuilder.DeleteData(
                table: "Offers",
                keyColumn: "Id",
                keyValue: 143);

            migrationBuilder.DeleteData(
                table: "Offers",
                keyColumn: "Id",
                keyValue: 144);

            migrationBuilder.DeleteData(
                table: "Offers",
                keyColumn: "Id",
                keyValue: 151);

            migrationBuilder.DeleteData(
                table: "Offers",
                keyColumn: "Id",
                keyValue: 152);

            migrationBuilder.DeleteData(
                table: "Offers",
                keyColumn: "Id",
                keyValue: 153);

            migrationBuilder.DeleteData(
                table: "Offers",
                keyColumn: "Id",
                keyValue: 154);

            migrationBuilder.DeleteData(
                table: "Offers",
                keyColumn: "Id",
                keyValue: 161);

            migrationBuilder.DeleteData(
                table: "Offers",
                keyColumn: "Id",
                keyValue: 162);

            migrationBuilder.DeleteData(
                table: "Offers",
                keyColumn: "Id",
                keyValue: 163);

            migrationBuilder.DeleteData(
                table: "Offers",
                keyColumn: "Id",
                keyValue: 164);

            migrationBuilder.DeleteData(
                table: "Offers",
                keyColumn: "Id",
                keyValue: 171);

            migrationBuilder.DeleteData(
                table: "Offers",
                keyColumn: "Id",
                keyValue: 172);

            migrationBuilder.DeleteData(
                table: "Offers",
                keyColumn: "Id",
                keyValue: 173);

            migrationBuilder.DeleteData(
                table: "Offers",
                keyColumn: "Id",
                keyValue: 174);

            migrationBuilder.DeleteData(
                table: "Offers",
                keyColumn: "Id",
                keyValue: 181);

            migrationBuilder.DeleteData(
                table: "Offers",
                keyColumn: "Id",
                keyValue: 182);

            migrationBuilder.DeleteData(
                table: "Offers",
                keyColumn: "Id",
                keyValue: 183);

            migrationBuilder.DeleteData(
                table: "Offers",
                keyColumn: "Id",
                keyValue: 184);

            migrationBuilder.DeleteData(
                table: "Offers",
                keyColumn: "Id",
                keyValue: 191);

            migrationBuilder.DeleteData(
                table: "Offers",
                keyColumn: "Id",
                keyValue: 192);

            migrationBuilder.DeleteData(
                table: "Offers",
                keyColumn: "Id",
                keyValue: 193);

            migrationBuilder.DeleteData(
                table: "Offers",
                keyColumn: "Id",
                keyValue: 194);

            migrationBuilder.DeleteData(
                table: "Offers",
                keyColumn: "Id",
                keyValue: 201);

            migrationBuilder.DeleteData(
                table: "Offers",
                keyColumn: "Id",
                keyValue: 202);

            migrationBuilder.DeleteData(
                table: "Offers",
                keyColumn: "Id",
                keyValue: 203);

            migrationBuilder.DeleteData(
                table: "Offers",
                keyColumn: "Id",
                keyValue: 204);

            migrationBuilder.DeleteData(
                table: "Offers",
                keyColumn: "Id",
                keyValue: 211);

            migrationBuilder.DeleteData(
                table: "Offers",
                keyColumn: "Id",
                keyValue: 212);

            migrationBuilder.DeleteData(
                table: "Offers",
                keyColumn: "Id",
                keyValue: 213);

            migrationBuilder.DeleteData(
                table: "Offers",
                keyColumn: "Id",
                keyValue: 214);

            migrationBuilder.DeleteData(
                table: "Offers",
                keyColumn: "Id",
                keyValue: 221);

            migrationBuilder.DeleteData(
                table: "Offers",
                keyColumn: "Id",
                keyValue: 222);

            migrationBuilder.DeleteData(
                table: "Offers",
                keyColumn: "Id",
                keyValue: 223);

            migrationBuilder.DeleteData(
                table: "Offers",
                keyColumn: "Id",
                keyValue: 224);

            migrationBuilder.DeleteData(
                table: "Offers",
                keyColumn: "Id",
                keyValue: 231);

            migrationBuilder.DeleteData(
                table: "Offers",
                keyColumn: "Id",
                keyValue: 232);

            migrationBuilder.DeleteData(
                table: "Offers",
                keyColumn: "Id",
                keyValue: 233);

            migrationBuilder.DeleteData(
                table: "Offers",
                keyColumn: "Id",
                keyValue: 234);

            migrationBuilder.DeleteData(
                table: "Offers",
                keyColumn: "Id",
                keyValue: 241);

            migrationBuilder.DeleteData(
                table: "Offers",
                keyColumn: "Id",
                keyValue: 242);

            migrationBuilder.DeleteData(
                table: "Offers",
                keyColumn: "Id",
                keyValue: 243);

            migrationBuilder.DeleteData(
                table: "Offers",
                keyColumn: "Id",
                keyValue: 244);

            migrationBuilder.DeleteData(
                table: "Offers",
                keyColumn: "Id",
                keyValue: 251);

            migrationBuilder.DeleteData(
                table: "Offers",
                keyColumn: "Id",
                keyValue: 252);

            migrationBuilder.DeleteData(
                table: "Offers",
                keyColumn: "Id",
                keyValue: 253);

            migrationBuilder.DeleteData(
                table: "Offers",
                keyColumn: "Id",
                keyValue: 254);

            migrationBuilder.DeleteData(
                table: "Offers",
                keyColumn: "Id",
                keyValue: 261);

            migrationBuilder.DeleteData(
                table: "Offers",
                keyColumn: "Id",
                keyValue: 262);

            migrationBuilder.DeleteData(
                table: "Offers",
                keyColumn: "Id",
                keyValue: 263);

            migrationBuilder.DeleteData(
                table: "Offers",
                keyColumn: "Id",
                keyValue: 264);

            migrationBuilder.DeleteData(
                table: "Offers",
                keyColumn: "Id",
                keyValue: 271);

            migrationBuilder.DeleteData(
                table: "Offers",
                keyColumn: "Id",
                keyValue: 272);

            migrationBuilder.DeleteData(
                table: "Offers",
                keyColumn: "Id",
                keyValue: 273);

            migrationBuilder.DeleteData(
                table: "Offers",
                keyColumn: "Id",
                keyValue: 274);

            migrationBuilder.DeleteData(
                table: "Offers",
                keyColumn: "Id",
                keyValue: 281);

            migrationBuilder.DeleteData(
                table: "Offers",
                keyColumn: "Id",
                keyValue: 282);

            migrationBuilder.DeleteData(
                table: "Offers",
                keyColumn: "Id",
                keyValue: 283);

            migrationBuilder.DeleteData(
                table: "Offers",
                keyColumn: "Id",
                keyValue: 284);

            migrationBuilder.DeleteData(
                table: "Offers",
                keyColumn: "Id",
                keyValue: 291);

            migrationBuilder.DeleteData(
                table: "Offers",
                keyColumn: "Id",
                keyValue: 292);

            migrationBuilder.DeleteData(
                table: "Offers",
                keyColumn: "Id",
                keyValue: 293);

            migrationBuilder.DeleteData(
                table: "Offers",
                keyColumn: "Id",
                keyValue: 294);

            migrationBuilder.DeleteData(
                table: "Offers",
                keyColumn: "Id",
                keyValue: 301);

            migrationBuilder.DeleteData(
                table: "Offers",
                keyColumn: "Id",
                keyValue: 302);

            migrationBuilder.DeleteData(
                table: "Offers",
                keyColumn: "Id",
                keyValue: 303);

            migrationBuilder.DeleteData(
                table: "Offers",
                keyColumn: "Id",
                keyValue: 304);

            migrationBuilder.DeleteData(
                table: "Offers",
                keyColumn: "Id",
                keyValue: 311);

            migrationBuilder.DeleteData(
                table: "Offers",
                keyColumn: "Id",
                keyValue: 312);

            migrationBuilder.DeleteData(
                table: "Offers",
                keyColumn: "Id",
                keyValue: 313);

            migrationBuilder.DeleteData(
                table: "Offers",
                keyColumn: "Id",
                keyValue: 314);

            migrationBuilder.DeleteData(
                table: "Offers",
                keyColumn: "Id",
                keyValue: 321);

            migrationBuilder.DeleteData(
                table: "Offers",
                keyColumn: "Id",
                keyValue: 322);

            migrationBuilder.DeleteData(
                table: "Offers",
                keyColumn: "Id",
                keyValue: 323);

            migrationBuilder.DeleteData(
                table: "Offers",
                keyColumn: "Id",
                keyValue: 324);

            migrationBuilder.DeleteData(
                table: "Offers",
                keyColumn: "Id",
                keyValue: 331);

            migrationBuilder.DeleteData(
                table: "Offers",
                keyColumn: "Id",
                keyValue: 332);

            migrationBuilder.DeleteData(
                table: "Offers",
                keyColumn: "Id",
                keyValue: 333);

            migrationBuilder.DeleteData(
                table: "Offers",
                keyColumn: "Id",
                keyValue: 334);

            migrationBuilder.DeleteData(
                table: "Offers",
                keyColumn: "Id",
                keyValue: 341);

            migrationBuilder.DeleteData(
                table: "Offers",
                keyColumn: "Id",
                keyValue: 342);

            migrationBuilder.DeleteData(
                table: "Offers",
                keyColumn: "Id",
                keyValue: 343);

            migrationBuilder.DeleteData(
                table: "Offers",
                keyColumn: "Id",
                keyValue: 344);

            migrationBuilder.DeleteData(
                table: "Offers",
                keyColumn: "Id",
                keyValue: 351);

            migrationBuilder.DeleteData(
                table: "Offers",
                keyColumn: "Id",
                keyValue: 352);

            migrationBuilder.DeleteData(
                table: "Offers",
                keyColumn: "Id",
                keyValue: 353);

            migrationBuilder.DeleteData(
                table: "Offers",
                keyColumn: "Id",
                keyValue: 354);

            migrationBuilder.DeleteData(
                table: "Offers",
                keyColumn: "Id",
                keyValue: 361);

            migrationBuilder.DeleteData(
                table: "Offers",
                keyColumn: "Id",
                keyValue: 362);

            migrationBuilder.DeleteData(
                table: "Offers",
                keyColumn: "Id",
                keyValue: 363);

            migrationBuilder.DeleteData(
                table: "Offers",
                keyColumn: "Id",
                keyValue: 364);

            migrationBuilder.DeleteData(
                table: "Offers",
                keyColumn: "Id",
                keyValue: 371);

            migrationBuilder.DeleteData(
                table: "Offers",
                keyColumn: "Id",
                keyValue: 372);

            migrationBuilder.DeleteData(
                table: "Offers",
                keyColumn: "Id",
                keyValue: 373);

            migrationBuilder.DeleteData(
                table: "Offers",
                keyColumn: "Id",
                keyValue: 374);

            migrationBuilder.DeleteData(
                table: "Offers",
                keyColumn: "Id",
                keyValue: 381);

            migrationBuilder.DeleteData(
                table: "Offers",
                keyColumn: "Id",
                keyValue: 382);

            migrationBuilder.DeleteData(
                table: "Offers",
                keyColumn: "Id",
                keyValue: 383);

            migrationBuilder.DeleteData(
                table: "Offers",
                keyColumn: "Id",
                keyValue: 384);

            migrationBuilder.DeleteData(
                table: "StudyYears",
                keyColumn: "Id",
                keyValue: 11);

            migrationBuilder.DeleteData(
                table: "StudyYears",
                keyColumn: "Id",
                keyValue: 12);

            migrationBuilder.DeleteData(
                table: "StudyYears",
                keyColumn: "Id",
                keyValue: 13);

            migrationBuilder.DeleteData(
                table: "StudyYears",
                keyColumn: "Id",
                keyValue: 21);

            migrationBuilder.DeleteData(
                table: "StudyYears",
                keyColumn: "Id",
                keyValue: 22);

            migrationBuilder.DeleteData(
                table: "StudyYears",
                keyColumn: "Id",
                keyValue: 23);

            migrationBuilder.DeleteData(
                table: "StudyYears",
                keyColumn: "Id",
                keyValue: 31);

            migrationBuilder.DeleteData(
                table: "StudyYears",
                keyColumn: "Id",
                keyValue: 32);

            migrationBuilder.DeleteData(
                table: "StudyYears",
                keyColumn: "Id",
                keyValue: 33);

            migrationBuilder.DeleteData(
                table: "StudyYears",
                keyColumn: "Id",
                keyValue: 41);

            migrationBuilder.DeleteData(
                table: "StudyYears",
                keyColumn: "Id",
                keyValue: 42);

            migrationBuilder.DeleteData(
                table: "StudyYears",
                keyColumn: "Id",
                keyValue: 43);

            migrationBuilder.DeleteData(
                table: "StudyYears",
                keyColumn: "Id",
                keyValue: 51);

            migrationBuilder.DeleteData(
                table: "StudyYears",
                keyColumn: "Id",
                keyValue: 52);

            migrationBuilder.DeleteData(
                table: "StudyYears",
                keyColumn: "Id",
                keyValue: 53);

            migrationBuilder.DeleteData(
                table: "StudyYears",
                keyColumn: "Id",
                keyValue: 61);

            migrationBuilder.DeleteData(
                table: "StudyYears",
                keyColumn: "Id",
                keyValue: 62);

            migrationBuilder.DeleteData(
                table: "StudyYears",
                keyColumn: "Id",
                keyValue: 63);

            migrationBuilder.DeleteData(
                table: "StudyYears",
                keyColumn: "Id",
                keyValue: 71);

            migrationBuilder.DeleteData(
                table: "StudyYears",
                keyColumn: "Id",
                keyValue: 72);

            migrationBuilder.DeleteData(
                table: "StudyYears",
                keyColumn: "Id",
                keyValue: 73);

            migrationBuilder.DeleteData(
                table: "StudyYears",
                keyColumn: "Id",
                keyValue: 81);

            migrationBuilder.DeleteData(
                table: "StudyYears",
                keyColumn: "Id",
                keyValue: 82);

            migrationBuilder.DeleteData(
                table: "StudyYears",
                keyColumn: "Id",
                keyValue: 83);

            migrationBuilder.DeleteData(
                table: "StudyYears",
                keyColumn: "Id",
                keyValue: 91);

            migrationBuilder.DeleteData(
                table: "StudyYears",
                keyColumn: "Id",
                keyValue: 92);

            migrationBuilder.DeleteData(
                table: "StudyYears",
                keyColumn: "Id",
                keyValue: 93);

            migrationBuilder.DeleteData(
                table: "StudyYears",
                keyColumn: "Id",
                keyValue: 101);

            migrationBuilder.DeleteData(
                table: "StudyYears",
                keyColumn: "Id",
                keyValue: 102);

            migrationBuilder.DeleteData(
                table: "StudyYears",
                keyColumn: "Id",
                keyValue: 103);

            migrationBuilder.DeleteData(
                table: "StudyYears",
                keyColumn: "Id",
                keyValue: 104);

            migrationBuilder.DeleteData(
                table: "StudyYears",
                keyColumn: "Id",
                keyValue: 111);

            migrationBuilder.DeleteData(
                table: "StudyYears",
                keyColumn: "Id",
                keyValue: 112);

            migrationBuilder.DeleteData(
                table: "StudyYears",
                keyColumn: "Id",
                keyValue: 113);

            migrationBuilder.DeleteData(
                table: "StudyYears",
                keyColumn: "Id",
                keyValue: 121);

            migrationBuilder.DeleteData(
                table: "StudyYears",
                keyColumn: "Id",
                keyValue: 122);

            migrationBuilder.DeleteData(
                table: "StudyYears",
                keyColumn: "Id",
                keyValue: 123);

            migrationBuilder.DeleteData(
                table: "StudyYears",
                keyColumn: "Id",
                keyValue: 131);

            migrationBuilder.DeleteData(
                table: "StudyYears",
                keyColumn: "Id",
                keyValue: 132);

            migrationBuilder.DeleteData(
                table: "StudyYears",
                keyColumn: "Id",
                keyValue: 133);

            migrationBuilder.DeleteData(
                table: "StudyYears",
                keyColumn: "Id",
                keyValue: 141);

            migrationBuilder.DeleteData(
                table: "StudyYears",
                keyColumn: "Id",
                keyValue: 142);

            migrationBuilder.DeleteData(
                table: "StudyYears",
                keyColumn: "Id",
                keyValue: 143);

            migrationBuilder.DeleteData(
                table: "StudyYears",
                keyColumn: "Id",
                keyValue: 144);

            migrationBuilder.DeleteData(
                table: "StudyYears",
                keyColumn: "Id",
                keyValue: 151);

            migrationBuilder.DeleteData(
                table: "StudyYears",
                keyColumn: "Id",
                keyValue: 152);

            migrationBuilder.DeleteData(
                table: "StudyYears",
                keyColumn: "Id",
                keyValue: 153);

            migrationBuilder.DeleteData(
                table: "StudyYears",
                keyColumn: "Id",
                keyValue: 161);

            migrationBuilder.DeleteData(
                table: "StudyYears",
                keyColumn: "Id",
                keyValue: 162);

            migrationBuilder.DeleteData(
                table: "StudyYears",
                keyColumn: "Id",
                keyValue: 163);

            migrationBuilder.DeleteData(
                table: "StudyYears",
                keyColumn: "Id",
                keyValue: 164);

            migrationBuilder.DeleteData(
                table: "StudyYears",
                keyColumn: "Id",
                keyValue: 171);

            migrationBuilder.DeleteData(
                table: "StudyYears",
                keyColumn: "Id",
                keyValue: 172);

            migrationBuilder.DeleteData(
                table: "StudyYears",
                keyColumn: "Id",
                keyValue: 173);

            migrationBuilder.DeleteData(
                table: "StudyYears",
                keyColumn: "Id",
                keyValue: 181);

            migrationBuilder.DeleteData(
                table: "StudyYears",
                keyColumn: "Id",
                keyValue: 182);

            migrationBuilder.DeleteData(
                table: "StudyYears",
                keyColumn: "Id",
                keyValue: 183);

            migrationBuilder.DeleteData(
                table: "StudyYears",
                keyColumn: "Id",
                keyValue: 191);

            migrationBuilder.DeleteData(
                table: "StudyYears",
                keyColumn: "Id",
                keyValue: 192);

            migrationBuilder.DeleteData(
                table: "StudyYears",
                keyColumn: "Id",
                keyValue: 193);

            migrationBuilder.DeleteData(
                table: "StudyYears",
                keyColumn: "Id",
                keyValue: 194);

            migrationBuilder.DeleteData(
                table: "StudyYears",
                keyColumn: "Id",
                keyValue: 201);

            migrationBuilder.DeleteData(
                table: "StudyYears",
                keyColumn: "Id",
                keyValue: 202);

            migrationBuilder.DeleteData(
                table: "StudyYears",
                keyColumn: "Id",
                keyValue: 203);

            migrationBuilder.DeleteData(
                table: "StudyYears",
                keyColumn: "Id",
                keyValue: 211);

            migrationBuilder.DeleteData(
                table: "StudyYears",
                keyColumn: "Id",
                keyValue: 212);

            migrationBuilder.DeleteData(
                table: "StudyYears",
                keyColumn: "Id",
                keyValue: 213);

            migrationBuilder.DeleteData(
                table: "StudyYears",
                keyColumn: "Id",
                keyValue: 221);

            migrationBuilder.DeleteData(
                table: "StudyYears",
                keyColumn: "Id",
                keyValue: 222);

            migrationBuilder.DeleteData(
                table: "StudyYears",
                keyColumn: "Id",
                keyValue: 223);

            migrationBuilder.DeleteData(
                table: "StudyYears",
                keyColumn: "Id",
                keyValue: 231);

            migrationBuilder.DeleteData(
                table: "StudyYears",
                keyColumn: "Id",
                keyValue: 232);

            migrationBuilder.DeleteData(
                table: "StudyYears",
                keyColumn: "Id",
                keyValue: 233);

            migrationBuilder.DeleteData(
                table: "StudyYears",
                keyColumn: "Id",
                keyValue: 241);

            migrationBuilder.DeleteData(
                table: "StudyYears",
                keyColumn: "Id",
                keyValue: 242);

            migrationBuilder.DeleteData(
                table: "StudyYears",
                keyColumn: "Id",
                keyValue: 243);

            migrationBuilder.DeleteData(
                table: "StudyYears",
                keyColumn: "Id",
                keyValue: 251);

            migrationBuilder.DeleteData(
                table: "StudyYears",
                keyColumn: "Id",
                keyValue: 252);

            migrationBuilder.DeleteData(
                table: "StudyYears",
                keyColumn: "Id",
                keyValue: 253);

            migrationBuilder.DeleteData(
                table: "StudyYears",
                keyColumn: "Id",
                keyValue: 254);

            migrationBuilder.DeleteData(
                table: "StudyYears",
                keyColumn: "Id",
                keyValue: 261);

            migrationBuilder.DeleteData(
                table: "StudyYears",
                keyColumn: "Id",
                keyValue: 262);

            migrationBuilder.DeleteData(
                table: "StudyYears",
                keyColumn: "Id",
                keyValue: 263);

            migrationBuilder.DeleteData(
                table: "StudyYears",
                keyColumn: "Id",
                keyValue: 271);

            migrationBuilder.DeleteData(
                table: "StudyYears",
                keyColumn: "Id",
                keyValue: 272);

            migrationBuilder.DeleteData(
                table: "StudyYears",
                keyColumn: "Id",
                keyValue: 273);

            migrationBuilder.DeleteData(
                table: "StudyYears",
                keyColumn: "Id",
                keyValue: 281);

            migrationBuilder.DeleteData(
                table: "StudyYears",
                keyColumn: "Id",
                keyValue: 282);

            migrationBuilder.DeleteData(
                table: "StudyYears",
                keyColumn: "Id",
                keyValue: 283);

            migrationBuilder.DeleteData(
                table: "StudyYears",
                keyColumn: "Id",
                keyValue: 291);

            migrationBuilder.DeleteData(
                table: "StudyYears",
                keyColumn: "Id",
                keyValue: 292);

            migrationBuilder.DeleteData(
                table: "StudyYears",
                keyColumn: "Id",
                keyValue: 293);

            migrationBuilder.DeleteData(
                table: "StudyYears",
                keyColumn: "Id",
                keyValue: 301);

            migrationBuilder.DeleteData(
                table: "StudyYears",
                keyColumn: "Id",
                keyValue: 302);

            migrationBuilder.DeleteData(
                table: "StudyYears",
                keyColumn: "Id",
                keyValue: 303);

            migrationBuilder.DeleteData(
                table: "StudyYears",
                keyColumn: "Id",
                keyValue: 311);

            migrationBuilder.DeleteData(
                table: "StudyYears",
                keyColumn: "Id",
                keyValue: 312);

            migrationBuilder.DeleteData(
                table: "StudyYears",
                keyColumn: "Id",
                keyValue: 313);

            migrationBuilder.DeleteData(
                table: "StudyYears",
                keyColumn: "Id",
                keyValue: 321);

            migrationBuilder.DeleteData(
                table: "StudyYears",
                keyColumn: "Id",
                keyValue: 322);

            migrationBuilder.DeleteData(
                table: "StudyYears",
                keyColumn: "Id",
                keyValue: 323);

            migrationBuilder.DeleteData(
                table: "StudyYears",
                keyColumn: "Id",
                keyValue: 331);

            migrationBuilder.DeleteData(
                table: "StudyYears",
                keyColumn: "Id",
                keyValue: 332);

            migrationBuilder.DeleteData(
                table: "StudyYears",
                keyColumn: "Id",
                keyValue: 333);

            migrationBuilder.DeleteData(
                table: "StudyYears",
                keyColumn: "Id",
                keyValue: 334);

            migrationBuilder.DeleteData(
                table: "StudyYears",
                keyColumn: "Id",
                keyValue: 341);

            migrationBuilder.DeleteData(
                table: "StudyYears",
                keyColumn: "Id",
                keyValue: 342);

            migrationBuilder.DeleteData(
                table: "StudyYears",
                keyColumn: "Id",
                keyValue: 343);

            migrationBuilder.DeleteData(
                table: "StudyYears",
                keyColumn: "Id",
                keyValue: 351);

            migrationBuilder.DeleteData(
                table: "StudyYears",
                keyColumn: "Id",
                keyValue: 352);

            migrationBuilder.DeleteData(
                table: "StudyYears",
                keyColumn: "Id",
                keyValue: 353);

            migrationBuilder.DeleteData(
                table: "StudyYears",
                keyColumn: "Id",
                keyValue: 361);

            migrationBuilder.DeleteData(
                table: "StudyYears",
                keyColumn: "Id",
                keyValue: 362);

            migrationBuilder.DeleteData(
                table: "StudyYears",
                keyColumn: "Id",
                keyValue: 363);

            migrationBuilder.DeleteData(
                table: "StudyYears",
                keyColumn: "Id",
                keyValue: 371);

            migrationBuilder.DeleteData(
                table: "StudyYears",
                keyColumn: "Id",
                keyValue: 372);

            migrationBuilder.DeleteData(
                table: "StudyYears",
                keyColumn: "Id",
                keyValue: 373);

            migrationBuilder.DeleteData(
                table: "StudyYears",
                keyColumn: "Id",
                keyValue: 381);

            migrationBuilder.DeleteData(
                table: "StudyYears",
                keyColumn: "Id",
                keyValue: 382);

            migrationBuilder.DeleteData(
                table: "StudyYears",
                keyColumn: "Id",
                keyValue: 383);

            migrationBuilder.DeleteData(
                table: "Courses",
                keyColumn: "Id",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "Courses",
                keyColumn: "Id",
                keyValue: 3);

            migrationBuilder.DeleteData(
                table: "Courses",
                keyColumn: "Id",
                keyValue: 4);

            migrationBuilder.DeleteData(
                table: "Courses",
                keyColumn: "Id",
                keyValue: 5);

            migrationBuilder.DeleteData(
                table: "Courses",
                keyColumn: "Id",
                keyValue: 6);

            migrationBuilder.DeleteData(
                table: "Courses",
                keyColumn: "Id",
                keyValue: 7);

            migrationBuilder.DeleteData(
                table: "Courses",
                keyColumn: "Id",
                keyValue: 8);

            migrationBuilder.DeleteData(
                table: "Courses",
                keyColumn: "Id",
                keyValue: 9);

            migrationBuilder.DeleteData(
                table: "Courses",
                keyColumn: "Id",
                keyValue: 10);

            migrationBuilder.DeleteData(
                table: "Courses",
                keyColumn: "Id",
                keyValue: 11);

            migrationBuilder.DeleteData(
                table: "Courses",
                keyColumn: "Id",
                keyValue: 12);

            migrationBuilder.DeleteData(
                table: "Courses",
                keyColumn: "Id",
                keyValue: 13);

            migrationBuilder.DeleteData(
                table: "Courses",
                keyColumn: "Id",
                keyValue: 14);

            migrationBuilder.DeleteData(
                table: "Courses",
                keyColumn: "Id",
                keyValue: 15);

            migrationBuilder.DeleteData(
                table: "Courses",
                keyColumn: "Id",
                keyValue: 16);

            migrationBuilder.DeleteData(
                table: "Courses",
                keyColumn: "Id",
                keyValue: 17);

            migrationBuilder.DeleteData(
                table: "Courses",
                keyColumn: "Id",
                keyValue: 18);

            migrationBuilder.DeleteData(
                table: "Courses",
                keyColumn: "Id",
                keyValue: 19);

            migrationBuilder.DeleteData(
                table: "Courses",
                keyColumn: "Id",
                keyValue: 20);

            migrationBuilder.DeleteData(
                table: "Courses",
                keyColumn: "Id",
                keyValue: 21);

            migrationBuilder.DeleteData(
                table: "Courses",
                keyColumn: "Id",
                keyValue: 22);

            migrationBuilder.DeleteData(
                table: "Courses",
                keyColumn: "Id",
                keyValue: 23);

            migrationBuilder.DeleteData(
                table: "Courses",
                keyColumn: "Id",
                keyValue: 24);

            migrationBuilder.DeleteData(
                table: "Courses",
                keyColumn: "Id",
                keyValue: 25);

            migrationBuilder.DeleteData(
                table: "Courses",
                keyColumn: "Id",
                keyValue: 26);

            migrationBuilder.DeleteData(
                table: "Courses",
                keyColumn: "Id",
                keyValue: 27);

            migrationBuilder.DeleteData(
                table: "Courses",
                keyColumn: "Id",
                keyValue: 28);

            migrationBuilder.DeleteData(
                table: "Courses",
                keyColumn: "Id",
                keyValue: 29);

            migrationBuilder.DeleteData(
                table: "Courses",
                keyColumn: "Id",
                keyValue: 30);

            migrationBuilder.DeleteData(
                table: "Courses",
                keyColumn: "Id",
                keyValue: 31);

            migrationBuilder.DeleteData(
                table: "Courses",
                keyColumn: "Id",
                keyValue: 32);

            migrationBuilder.DeleteData(
                table: "Courses",
                keyColumn: "Id",
                keyValue: 33);

            migrationBuilder.DeleteData(
                table: "Courses",
                keyColumn: "Id",
                keyValue: 34);

            migrationBuilder.DeleteData(
                table: "Courses",
                keyColumn: "Id",
                keyValue: 35);

            migrationBuilder.DeleteData(
                table: "Courses",
                keyColumn: "Id",
                keyValue: 36);

            migrationBuilder.DeleteData(
                table: "Courses",
                keyColumn: "Id",
                keyValue: 37);

            migrationBuilder.DeleteData(
                table: "Courses",
                keyColumn: "Id",
                keyValue: 38);

            migrationBuilder.DropColumn(
                name: "Subject",
                table: "Courses");

            migrationBuilder.RenameColumn(
                name: "NearbyId",
                table: "NearbyCourses",
                newName: "LengthInYears");

            migrationBuilder.AddColumn<string>(
                name: "Name",
                table: "NearbyCourses",
                type: "nvarchar(300)",
                maxLength: 300,
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "Slug",
                table: "NearbyCourses",
                type: "nvarchar(300)",
                maxLength: 300,
                nullable: false,
                defaultValue: "");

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
        }
    }
}
