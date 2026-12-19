using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace Aldermouth.Web.Data.Migrations
{
    /// <inheritdoc />
    public partial class AddOldSite : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "OldDepartments",
                columns: table => new
                {
                    Code = table.Column<string>(type: "nvarchar(300)", maxLength: 300, nullable: false),
                    Name = table.Column<string>(type: "nvarchar(300)", maxLength: 300, nullable: false),
                    Site = table.Column<string>(type: "nvarchar(300)", maxLength: 300, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_OldDepartments", x => x.Code);
                });

            migrationBuilder.CreateTable(
                name: "OldCourses",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Slug = table.Column<string>(type: "nvarchar(300)", maxLength: 300, nullable: false),
                    DepartmentCode = table.Column<string>(type: "nvarchar(300)", maxLength: 300, nullable: false),
                    Degree = table.Column<string>(type: "nvarchar(300)", maxLength: 300, nullable: false),
                    Title = table.Column<string>(type: "nvarchar(300)", maxLength: 300, nullable: false),
                    LengthInYears = table.Column<int>(type: "int", nullable: false),
                    Grades = table.Column<string>(type: "nvarchar(300)", maxLength: 300, nullable: false),
                    RequiredSubject = table.Column<string>(type: "nvarchar(300)", maxLength: 300, nullable: true),
                    Year1Units = table.Column<string>(type: "nvarchar(300)", maxLength: 300, nullable: false),
                    Year2Units = table.Column<string>(type: "nvarchar(300)", maxLength: 300, nullable: false),
                    Year3Units = table.Column<string>(type: "nvarchar(300)", maxLength: 300, nullable: false),
                    Year4Units = table.Column<string>(type: "nvarchar(300)", maxLength: 300, nullable: true),
                    LastModified = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_OldCourses", x => x.Id);
                    table.ForeignKey(
                        name: "FK_OldCourses_OldDepartments_DepartmentCode",
                        column: x => x.DepartmentCode,
                        principalTable: "OldDepartments",
                        principalColumn: "Code",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.InsertData(
                table: "OldDepartments",
                columns: new[] { "Code", "Name", "Site" },
                values: new object[,]
                {
                    { "ART", "Department of Art and Design", "Ferry Bank" },
                    { "BIOL", "School of Biological Sciences", "Quayside" },
                    { "BUSE", "Department of Business and Economics", "Old Town" },
                    { "CSIS", "Department of Computer Science and Information Systems", "Quayside" },
                    { "ENGL", "Department of English and Modern Languages", "Old Town" },
                    { "ENGN", "Department of Engineering", "Quayside" },
                    { "GEOG", "Department of Geography and Oceanography", "Ferry Bank" },
                    { "HIST", "Department of History and Politics", "Old Town" },
                    { "LAW", "Faculty of Law", "Old Town" },
                    { "MATH", "Department of Mathematics and Physics", "Quayside" },
                    { "NURS", "School of Nursing and Health Studies", "Quayside" },
                    { "PSYC", "Department of Psychology", "Quayside" }
                });

            migrationBuilder.InsertData(
                table: "OldCourses",
                columns: new[] { "Id", "Degree", "DepartmentCode", "Grades", "LastModified", "LengthInYears", "RequiredSubject", "Slug", "Title", "Year1Units", "Year2Units", "Year3Units", "Year4Units" },
                values: new object[,]
                {
                    { 110, "B.Sc. (Hons.)", "MATH", "AAA", new DateTime(2006, 9, 19, 15, 58, 33, 0, DateTimeKind.Unspecified), 3, "Mathematics", "mathematics", "Mathematics", "MA101 Calc., MA102 Lin. Alg., ST101 Prob. & Stats.", "MA201 Analysis, MA202 Groups, MA203 Diff. Eqns.", "MA300 Proj., plus options (see handbook)", null },
                    { 112, "B.Sc. (Hons.)", "MATH", "AAA", new DateTime(2006, 9, 19, 16, 7, 10, 0, DateTimeKind.Unspecified), 3, "Mathematics", "mathematics-and-computer-science", "Mathematics and Computer Science", "MA101 Calc., MA110 Disc. Maths, CS101 Prog.", "MA202 Groups, CS102 Alg. & D.S., CS201 DB", "MA300 Proj., plus options (see handbook)", null },
                    { 113, "B.Sc. (Hons.)", "MATH", "AAB", new DateTime(2006, 9, 19, 16, 20, 39, 0, DateTimeKind.Unspecified), 3, "Mathematics and Physics", "physics", "Physics", "PH101 Mech., PH102 Elec. & Mag., MA101 Calc.", "PH201 Quantum, PH202 Thermo., PH210 Lab.", "PH300 Proj., plus options (see handbook)", null },
                    { 114, "M.Phys. (Hons.)", "MATH", "AAA", new DateTime(2006, 9, 19, 16, 24, 15, 0, DateTimeKind.Unspecified), 4, "Mathematics and Physics", "physics-with-astronomy", "Physics with Astronomy", "PH101 Mech., PH103 Intro. Astron., MA101 Calc.", "PH201 Quantum, PH220 Stars, PH210 Lab.", "PH320 Cosmology, PH321 Observing", "PH400 Proj., plus options (see handbook)" },
                    { 120, "B.Sc. (Hons.)", "BIOL", "ABB", new DateTime(2006, 8, 30, 9, 12, 33, 0, DateTimeKind.Unspecified), 3, "Biology", "biology", "Biology", "BI101 Cells, BI102 Genetics, BI103 Ecology", "BI201 Evol., BI202 Physiol., BI210 Lab. Skills", "BI300 Res. Proj., plus options (see handbook)", null },
                    { 121, "B.Sc. (Hons.)", "BIOL", "AAB", new DateTime(2006, 8, 30, 9, 30, 54, 0, DateTimeKind.Unspecified), 3, "Chemistry", "biochemistry", "Biochemistry", "BI101 Cells, BI104 Biol. Chem., CH101 Org. Chem.", "BI204 Enzymes, BI205 Metab., BI210 Lab. Skills", "BI300 Res. Proj., plus options (see handbook)", null },
                    { 122, "B.Sc. (Hons.)", "BIOL", "ABB", new DateTime(2006, 8, 30, 9, 47, 25, 0, DateTimeKind.Unspecified), 3, "Biology", "marine-biology", "Marine Biology", "BI101 Cells, BI103 Ecology, OC101 Tides", "BI220 Marine Invert., BI221 Fisheries, BI210 Lab. Skills", "BI300 Res. Proj., plus options (see handbook)", null },
                    { 130, "B.A. (Hons.)", "HIST", "ABB", new DateTime(2006, 6, 2, 10, 18, 52, 0, DateTimeKind.Unspecified), 3, "History", "history", "History", "HI101 Med. Europe, HI102 Mod. Britain, HI103 Sources", "HI201 Empire, HI202 Local Hist., HI203 Cold War", "HI300 Diss., plus options (see handbook)", null },
                    { 131, "B.A. (Hons.)", "HIST", "ABB", new DateTime(2006, 6, 2, 10, 25, 14, 0, DateTimeKind.Unspecified), 3, "History", "history-and-politics", "History and Politics", "HI102 Mod. Britain, HI103 Sources, PO101 Govt.", "HI203 Cold War, PO201 Pol. Theory, PO202 Elections", "HI300 Diss., plus options (see handbook)", null },
                    { 132, "B.A. (Hons.)", "HIST", "ABB", new DateTime(2006, 6, 2, 10, 31, 49, 0, DateTimeKind.Unspecified), 3, null, "politics-and-international-relations", "Politics and International Relations", "PO101 Govt., PO102 World Pol., HI102 Mod. Britain", "PO201 Pol. Theory, PO203 Diplomacy, PO204 E.U.", "PO300 Diss., plus options (see handbook)", null },
                    { 140, "B.Sc. (Hons.)", "BUSE", "AAB", new DateTime(2006, 9, 12, 10, 40, 36, 0, DateTimeKind.Unspecified), 3, "Mathematics", "economics", "Economics", "EC101 Micro, EC102 Macro, EC103 Quant. Meths.", "EC201 Micro 2, EC202 Macro 2, EC210 Econometrics", "EC300 Diss., plus options (see handbook)", null },
                    { 141, "B.Sc. (Hons.)", "BUSE", "ABB", new DateTime(2007, 1, 19, 14, 8, 27, 0, DateTimeKind.Unspecified), 3, null, "business-management", "Business Management", "BM101 Orgs., BM102 Marketing, AF101 Fin. Acc.", "BM201 H.R.M., BM202 Ops. Mgt., BM203 Bus. Law", "BM300 Diss., BM301 Strategy", null },
                    { 142, "B.Sc. (Hons.)", "BUSE", "ABB", new DateTime(2006, 9, 12, 10, 2, 11, 0, DateTimeKind.Unspecified), 3, "Mathematics", "accounting-and-finance", "Accounting and Finance", "AF101 Fin. Acc., AF102 Man. Acc., EC101 Micro", "AF201 Audit, AF202 Tax, AF210 Corp. Fin.", "AF300 Diss., plus options (see handbook)", null },
                    { 150, "B.A. (Hons.)", "GEOG", "ABB", new DateTime(2006, 7, 18, 14, 29, 6, 0, DateTimeKind.Unspecified), 3, "Geography", "geography", "Geography", "GE101 Earth Sys., GE102 Human Geog., GE104 Maps", "GE202 G.I.S., GE203 Cities, GE210 Field Course", "GE300 Diss., plus options (see handbook)", null },
                    { 152, "B.Sc. (Hons.)", "GEOG", "BBB", new DateTime(2007, 3, 8, 9, 55, 20, 0, DateTimeKind.Unspecified), 3, null, "environmental-science", "Environmental Science", "GE101 Earth Sys., GE103 Climate, BI103 Ecology", "GE201 Pollution, GE202 G.I.S., GE210 Field Course", "GE300 Diss., plus options (see handbook)", null },
                    { 153, "B.Sc. (Hons.)", "GEOG", "ABB", new DateTime(2006, 7, 18, 14, 52, 47, 0, DateTimeKind.Unspecified), 3, "Mathematics or Physics", "ocean-science", "Ocean Science", "OC101 Tides, OC102 Sea Water, GE103 Climate", "OC201 Waves, OC202 Sediments, OC210 Boat Work", "OC300 Diss., plus options (see handbook)", null },
                    { 160, "B.A. (Hons.)", "ENGL", "ABB", new DateTime(2005, 10, 4, 11, 11, 57, 0, DateTimeKind.Unspecified), 3, "English Literature", "english-literature", "English Literature", "EL101 Poetry, EL102 The Novel, EL103 Drama", "EL201 Renaiss., EL202 Romantics, EL203 Victorians", "EL300 Diss., plus options (see handbook)", null },
                    { 162, "B.A. (Hons.)", "ENGL", "BBB", new DateTime(2005, 10, 4, 11, 38, 19, 0, DateTimeKind.Unspecified), 4, "French or Spanish", "french-and-spanish", "French and Spanish", "ML111 French 1, ML121 Spanish 1, ML130 Ling.", "ML211 French 2, ML221 Spanish 2", "Year abroad (see Year Abroad Officer)", "ML311 French 3, ML321 Spanish 3, ML300 Diss." },
                    { 164, "B.A. (Hons.)", "ENGL", "ABB", new DateTime(2008, 6, 25, 16, 44, 3, 0, DateTimeKind.Unspecified), 4, "English Literature", "english-literature-and-creative-writing-with-modern-languages-and-a-year-abroad", "English Literature and Creative Writing with Modern Languages and a Year Abroad", "EL101 Poetry, EL110 Writing Wkshp., ML101 Lang. 1", "EL202 Romantics, EL210 Writing Wkshp. 2, ML201 Lang. 2", "Year abroad (see Year Abroad Officer)", "EL300 Diss., EL310 Portfolio, ML301 Lang. 3" },
                    { 170, "B.Eng. (Hons.)", "ENGN", "AAB", new DateTime(2006, 9, 21, 16, 31, 58, 0, DateTimeKind.Unspecified), 3, "Mathematics", "mechanical-engineering", "Mechanical Engineering", "EN101 Eng. Maths, EN102 Mech. of Mats., ME101 Thermo.", "ME201 Dynamics, ME202 Fluids, ME203 Manuf.", "EN300 Indiv. Proj., EN310 Design Proj.", null },
                    { 171, "B.Eng. (Hons.)", "ENGN", "ABB", new DateTime(2006, 9, 21, 16, 50, 12, 0, DateTimeKind.Unspecified), 3, "Mathematics", "civil-engineering", "Civil Engineering", "EN101 Eng. Maths, EN102 Mech. of Mats., EN103 Surveying", "EN201 Structures, EN202 Soil Mech., EN203 Hydraul.", "EN300 Indiv. Proj., EN310 Design Proj.", null },
                    { 172, "M.Eng. (Hons.)", "ENGN", "AAB", new DateTime(2006, 9, 21, 17, 2, 29, 0, DateTimeKind.Unspecified), 4, "Mathematics", "electrical-and-electronic-engineering", "Electrical and Electronic Engineering", "EN101 Eng. Maths, EE101 Circuits, EE102 Dig. Logic", "EE201 Signals, EE202 Power, EE203 Control", "EE300 Indiv. Proj., EE301 Comms.", "EE400 Group Proj., plus options (see handbook)" },
                    { 174, "B.Eng. (Hons.)", "ENGN", "ABB", new DateTime(2014, 11, 6, 13, 17, 45, 0, DateTimeKind.Unspecified), 3, "Mathematics", "coastal-and-flood-engineering", "Coastal and Flood Engineering", "EN101 Eng. Maths, EN102 Mech. of Mats., OC101 Tides", "EN203 Hydraul., EN220 Sed. Trans., EN221 Flood Risk", "EN300 Indiv. Proj., EN320 Coastal Design", null },
                    { 180, "B.A. (Hons.)", "ART", "BBC", new DateTime(2005, 5, 17, 12, 2, 44, 0, DateTimeKind.Unspecified), 3, null, "fine-art", "Fine Art", "AD101 Drawing, AD102 Painting, AD103 Hist. of Art", "AD201 Studio 2, AD202 Printmaking", "AD300 Final Show, AD310 Essay", null },
                    { 181, "B.A. (Hons.)", "ART", "BBC", new DateTime(2005, 5, 17, 12, 13, 30, 0, DateTimeKind.Unspecified), 3, null, "graphic-design", "Graphic Design", "AD101 Drawing, AD110 Type, AD111 Image", "AD210 Layout, AD211 Screen Design", "AD300 Final Show, AD310 Essay", null },
                    { 182, "B.A. (Hons.)", "ART", "BBC", new DateTime(2005, 5, 17, 12, 19, 55, 0, DateTimeKind.Unspecified), 3, null, "product-design", "Product Design", "AD101 Drawing, AD130 Materials, AD131 Workshop", "AD230 Furniture, AD231 C.A.D.", "AD300 Final Show, AD310 Essay", null },
                    { 187, "B.A. (Hons.)", "ART", "BBC", new DateTime(2005, 5, 17, 12, 26, 8, 0, DateTimeKind.Unspecified), 3, null, "ceramics", "Ceramics", "AD101 Drawing, AD120 Hand Building, AD121 Glazes", "AD220 Throwing, AD221 Kiln Tech.", "AD300 Final Show, AD310 Essay", null },
                    { 201, "LL.B. (Hons.)", "LAW", "AAB", new DateTime(2006, 9, 5, 13, 36, 41, 0, DateTimeKind.Unspecified), 3, null, "law", "Law", "LA101 Contract, LA102 Criminal, LA103 Legal Sys.", "LA201 Tort, LA202 Land, LA203 E.U. Law", "LA301 Equity & Trusts, plus options (see handbook)", null },
                    { 202, "LL.B. (Hons.)", "LAW", "AAB", new DateTime(2006, 9, 5, 13, 41, 7, 0, DateTimeKind.Unspecified), 4, "French", "law-with-french", "Law with French", "LA101 Contract, LA103 Legal Sys., ML111 French 1", "LA201 Tort, LA202 Land, ML211 French 2", "Year abroad (see Year Abroad Officer)", "LA301 Equity & Trusts, LA203 E.U. Law, ML311 French 3" },
                    { 214, "B.Sc. (Hons.)", "CSIS", "AAB", new DateTime(2006, 9, 14, 9, 14, 2, 0, DateTimeKind.Unspecified), 3, "Mathematics", "computer-science", "Computer Science", "CS101 Prog., CS102 Alg. & D.S., CS103 Comp. Sys., MA110 Disc. Maths", "CS201 DB, CS202 Networks, CS210 S.E. Group Proj.", "CS300 Diss., plus options (see handbook)", null },
                    { 215, "B.Sc. (Hons.)", "CSIS", "AAB", new DateTime(2006, 9, 14, 9, 20, 48, 0, DateTimeKind.Unspecified), 4, "Mathematics", "computer-science-with-a-year-in-industry", "Computer Science with a Year in Industry", "CS101 Prog., CS102 Alg. & D.S., CS103 Comp. Sys., MA110 Disc. Maths", "CS201 DB, CS202 Networks, CS210 S.E. Group Proj.", "Industrial placement (see Placements Tutor)", "CS300 Diss., plus options (see handbook)" },
                    { 218, "B.Sc. (Hons.)", "CSIS", "ABB", new DateTime(2017, 9, 28, 10, 33, 51, 0, DateTimeKind.Unspecified), 3, null, "cyber-security", "Cyber Security", "CS101 Prog., CS103 Comp. Sys., CS106 Intro. Sec.", "CS202 Networks, CS230 Crypt., CS210 S.E. Group Proj.", "CS300 Diss., CS330 Forensics", null },
                    { 219, "B.Sc. (Hons.)", "CSIS", "AAA", new DateTime(2018, 10, 1, 11, 45, 9, 0, DateTimeKind.Unspecified), 3, "Mathematics", "artificial-intelligence", "Artificial Intelligence", "CS101 Prog., CS105 Intro. A.I., MA110 Disc. Maths", "CS220 Mach. Learn., CS221 Logic, CS210 S.E. Group Proj.", "CS300 Diss., plus options (see handbook)", null },
                    { 220, "B.Sc. (Hons.)", "CSIS", "AAB", new DateTime(2019, 2, 11, 15, 5, 16, 0, DateTimeKind.Unspecified), 3, "Mathematics", "data-science", "Data Science", "CS101 Prog., ST101 Prob. & Stats., MA110 Disc. Maths", "CS201 DB, CS220 Mach. Learn., ST201 Lin. Models", "CS300 Diss., plus options (see handbook)", null },
                    { 230, "B.Sc. (Hons.)", "PSYC", "AAB", new DateTime(2006, 9, 8, 9, 3, 17, 0, DateTimeKind.Unspecified), 3, null, "psychology", "Psychology", "PS101 Intro. Psych., PS102 Res. Meths., PS103 Stats.", "PS201 Memory, PS202 Social, PS203 Child Dev.", "PS300 Diss., plus options (see handbook)", null },
                    { 231, "B.Sc. (Hons.)", "PSYC", "ABB", new DateTime(2011, 8, 15, 14, 40, 31, 0, DateTimeKind.Unspecified), 3, null, "psychology-with-criminology", "Psychology with Criminology", "PS101 Intro. Psych., PS102 Res. Meths., CR101 Crime", "PS202 Social, CR201 Victims, CR202 Policing", "PS300 Diss., plus options (see handbook)", null },
                    { 243, "B.Sc. (Hons.)", "NURS", "BBB", new DateTime(2009, 7, 3, 15, 21, 40, 0, DateTimeKind.Unspecified), 3, null, "adult-nursing", "Adult Nursing", "NU101 Anat. & Phys., NU102 Care Skills, NU110 Placement 1", "NU201 Pharm., NU202 Acute Care, NU210 Placement 2", "NU301 Mgt. of Care, NU310 Placement 3", null },
                    { 244, "B.Sc. (Hons.)", "NURS", "BBB", new DateTime(2009, 7, 3, 15, 34, 2, 0, DateTimeKind.Unspecified), 3, null, "mental-health-nursing", "Mental Health Nursing", "NU101 Anat. & Phys., NU105 Comm. Skills, NU110 Placement 1", "NU220 Ment. Hlth. Law, NU221 Therapies, NU210 Placement 2", "NU301 Mgt. of Care, NU310 Placement 3", null },
                    { 245, "B.Sc. (Hons.)", "NURS", "AAB", new DateTime(2010, 1, 22, 11, 9, 28, 0, DateTimeKind.Unspecified), 3, "Biology", "physiotherapy", "Physiotherapy", "NU101 Anat. & Phys., PT101 Movement, PT110 Placement 1", "PT201 Neuro., PT202 Cardio-resp., PT210 Placement 2", "PT300 Diss., PT310 Placement 3", null }
                });

            migrationBuilder.CreateIndex(
                name: "IX_OldCourses_DepartmentCode",
                table: "OldCourses",
                column: "DepartmentCode");

            migrationBuilder.CreateIndex(
                name: "IX_OldCourses_Slug",
                table: "OldCourses",
                column: "Slug",
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "OldCourses");

            migrationBuilder.DropTable(
                name: "OldDepartments");
        }
    }
}
