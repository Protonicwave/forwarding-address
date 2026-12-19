namespace Aldermouth.Web.Data;

/// <summary>The old site's departments and courses, worded and abbreviated as its staff left them.</summary>
public static class OldCatalogueContent
{
    public static readonly OldDepartment[] Departments =
    [
        new() { Code = "ART", Name = "Department of Art and Design", Site = "Ferry Bank" },
        new() { Code = "BIOL", Name = "School of Biological Sciences", Site = "Quayside" },
        new() { Code = "BUSE", Name = "Department of Business and Economics", Site = "Old Town" },
        new() { Code = "CSIS", Name = "Department of Computer Science and Information Systems", Site = "Quayside" },
        new() { Code = "ENGL", Name = "Department of English and Modern Languages", Site = "Old Town" },
        new() { Code = "ENGN", Name = "Department of Engineering", Site = "Quayside" },
        new() { Code = "GEOG", Name = "Department of Geography and Oceanography", Site = "Ferry Bank" },
        new() { Code = "HIST", Name = "Department of History and Politics", Site = "Old Town" },
        new() { Code = "LAW", Name = "Faculty of Law", Site = "Old Town" },
        new() { Code = "MATH", Name = "Department of Mathematics and Physics", Site = "Quayside" },
        new() { Code = "NURS", Name = "School of Nursing and Health Studies", Site = "Quayside" },
        new() { Code = "PSYC", Name = "Department of Psychology", Site = "Quayside" },
    ];

    public static readonly OldCourse[] Courses =
    [
        new()
        {
            Id = 110, Slug = "mathematics", DepartmentCode = "MATH",
            Degree = "B.Sc. (Hons.)", Title = "Mathematics",
            LengthInYears = 3, Grades = "AAA", RequiredSubject = "Mathematics",
            Year1Units = "MA101 Calc., MA102 Lin. Alg., ST101 Prob. & Stats.",
            Year2Units = "MA201 Analysis, MA202 Groups, MA203 Diff. Eqns.",
            Year3Units = "MA300 Proj., plus options (see handbook)",
            LastModified = new DateTime(2006, 9, 19, 15, 58, 33),
        },
        new()
        {
            Id = 112, Slug = "mathematics-and-computer-science", DepartmentCode = "MATH",
            Degree = "B.Sc. (Hons.)", Title = "Mathematics and Computer Science",
            LengthInYears = 3, Grades = "AAA", RequiredSubject = "Mathematics",
            Year1Units = "MA101 Calc., MA110 Disc. Maths, CS101 Prog.",
            Year2Units = "MA202 Groups, CS102 Alg. & D.S., CS201 DB",
            Year3Units = "MA300 Proj., plus options (see handbook)",
            LastModified = new DateTime(2006, 9, 19, 16, 7, 10),
        },
        new()
        {
            Id = 113, Slug = "physics", DepartmentCode = "MATH",
            Degree = "B.Sc. (Hons.)", Title = "Physics",
            LengthInYears = 3, Grades = "AAB", RequiredSubject = "Mathematics and Physics",
            Year1Units = "PH101 Mech., PH102 Elec. & Mag., MA101 Calc.",
            Year2Units = "PH201 Quantum, PH202 Thermo., PH210 Lab.",
            Year3Units = "PH300 Proj., plus options (see handbook)",
            LastModified = new DateTime(2006, 9, 19, 16, 20, 39),
        },
        new()
        {
            Id = 114, Slug = "physics-with-astronomy", DepartmentCode = "MATH",
            Degree = "M.Phys. (Hons.)", Title = "Physics with Astronomy",
            LengthInYears = 4, Grades = "AAA", RequiredSubject = "Mathematics and Physics",
            Year1Units = "PH101 Mech., PH103 Intro. Astron., MA101 Calc.",
            Year2Units = "PH201 Quantum, PH220 Stars, PH210 Lab.",
            Year3Units = "PH320 Cosmology, PH321 Observing",
            Year4Units = "PH400 Proj., plus options (see handbook)",
            LastModified = new DateTime(2006, 9, 19, 16, 24, 15),
        },
        new()
        {
            Id = 120, Slug = "biology", DepartmentCode = "BIOL",
            Degree = "B.Sc. (Hons.)", Title = "Biology",
            LengthInYears = 3, Grades = "ABB", RequiredSubject = "Biology",
            Year1Units = "BI101 Cells, BI102 Genetics, BI103 Ecology",
            Year2Units = "BI201 Evol., BI202 Physiol., BI210 Lab. Skills",
            Year3Units = "BI300 Res. Proj., plus options (see handbook)",
            LastModified = new DateTime(2006, 8, 30, 9, 12, 33),
        },
        new()
        {
            Id = 121, Slug = "biochemistry", DepartmentCode = "BIOL",
            Degree = "B.Sc. (Hons.)", Title = "Biochemistry",
            LengthInYears = 3, Grades = "AAB", RequiredSubject = "Chemistry",
            Year1Units = "BI101 Cells, BI104 Biol. Chem., CH101 Org. Chem.",
            Year2Units = "BI204 Enzymes, BI205 Metab., BI210 Lab. Skills",
            Year3Units = "BI300 Res. Proj., plus options (see handbook)",
            LastModified = new DateTime(2006, 8, 30, 9, 30, 54),
        },
        new()
        {
            Id = 122, Slug = "marine-biology", DepartmentCode = "BIOL",
            Degree = "B.Sc. (Hons.)", Title = "Marine Biology",
            LengthInYears = 3, Grades = "ABB", RequiredSubject = "Biology",
            Year1Units = "BI101 Cells, BI103 Ecology, OC101 Tides",
            Year2Units = "BI220 Marine Invert., BI221 Fisheries, BI210 Lab. Skills",
            Year3Units = "BI300 Res. Proj., plus options (see handbook)",
            LastModified = new DateTime(2006, 8, 30, 9, 47, 25),
        },
        new()
        {
            Id = 130, Slug = "history", DepartmentCode = "HIST",
            Degree = "B.A. (Hons.)", Title = "History",
            LengthInYears = 3, Grades = "ABB", RequiredSubject = "History",
            Year1Units = "HI101 Med. Europe, HI102 Mod. Britain, HI103 Sources",
            Year2Units = "HI201 Empire, HI202 Local Hist., HI203 Cold War",
            Year3Units = "HI300 Diss., plus options (see handbook)",
            LastModified = new DateTime(2006, 6, 2, 10, 18, 52),
        },
        new()
        {
            Id = 131, Slug = "history-and-politics", DepartmentCode = "HIST",
            Degree = "B.A. (Hons.)", Title = "History and Politics",
            LengthInYears = 3, Grades = "ABB", RequiredSubject = "History",
            Year1Units = "HI102 Mod. Britain, HI103 Sources, PO101 Govt.",
            Year2Units = "HI203 Cold War, PO201 Pol. Theory, PO202 Elections",
            Year3Units = "HI300 Diss., plus options (see handbook)",
            LastModified = new DateTime(2006, 6, 2, 10, 25, 14),
        },
        new()
        {
            Id = 132, Slug = "politics-and-international-relations", DepartmentCode = "HIST",
            Degree = "B.A. (Hons.)", Title = "Politics and International Relations",
            LengthInYears = 3, Grades = "ABB",
            Year1Units = "PO101 Govt., PO102 World Pol., HI102 Mod. Britain",
            Year2Units = "PO201 Pol. Theory, PO203 Diplomacy, PO204 E.U.",
            Year3Units = "PO300 Diss., plus options (see handbook)",
            LastModified = new DateTime(2006, 6, 2, 10, 31, 49),
        },
        new()
        {
            Id = 140, Slug = "economics", DepartmentCode = "BUSE",
            Degree = "B.Sc. (Hons.)", Title = "Economics",
            LengthInYears = 3, Grades = "AAB", RequiredSubject = "Mathematics",
            Year1Units = "EC101 Micro, EC102 Macro, EC103 Quant. Meths.",
            Year2Units = "EC201 Micro 2, EC202 Macro 2, EC210 Econometrics",
            Year3Units = "EC300 Diss., plus options (see handbook)",
            LastModified = new DateTime(2006, 9, 12, 10, 40, 36),
        },
        new()
        {
            Id = 141, Slug = "business-management", DepartmentCode = "BUSE",
            Degree = "B.Sc. (Hons.)", Title = "Business Management",
            LengthInYears = 3, Grades = "ABB",
            Year1Units = "BM101 Orgs., BM102 Marketing, AF101 Fin. Acc.",
            Year2Units = "BM201 H.R.M., BM202 Ops. Mgt., BM203 Bus. Law",
            Year3Units = "BM300 Diss., BM301 Strategy",
            LastModified = new DateTime(2007, 1, 19, 14, 8, 27),
        },
        new()
        {
            Id = 142, Slug = "accounting-and-finance", DepartmentCode = "BUSE",
            Degree = "B.Sc. (Hons.)", Title = "Accounting and Finance",
            LengthInYears = 3, Grades = "ABB", RequiredSubject = "Mathematics",
            Year1Units = "AF101 Fin. Acc., AF102 Man. Acc., EC101 Micro",
            Year2Units = "AF201 Audit, AF202 Tax, AF210 Corp. Fin.",
            Year3Units = "AF300 Diss., plus options (see handbook)",
            LastModified = new DateTime(2006, 9, 12, 10, 2, 11),
        },
        new()
        {
            Id = 150, Slug = "geography", DepartmentCode = "GEOG",
            Degree = "B.A. (Hons.)", Title = "Geography",
            LengthInYears = 3, Grades = "ABB", RequiredSubject = "Geography",
            Year1Units = "GE101 Earth Sys., GE102 Human Geog., GE104 Maps",
            Year2Units = "GE202 G.I.S., GE203 Cities, GE210 Field Course",
            Year3Units = "GE300 Diss., plus options (see handbook)",
            LastModified = new DateTime(2006, 7, 18, 14, 29, 6),
        },
        new()
        {
            Id = 152, Slug = "environmental-science", DepartmentCode = "GEOG",
            Degree = "B.Sc. (Hons.)", Title = "Environmental Science",
            LengthInYears = 3, Grades = "BBB",
            Year1Units = "GE101 Earth Sys., GE103 Climate, BI103 Ecology",
            Year2Units = "GE201 Pollution, GE202 G.I.S., GE210 Field Course",
            Year3Units = "GE300 Diss., plus options (see handbook)",
            LastModified = new DateTime(2007, 3, 8, 9, 55, 20),
        },
        new()
        {
            Id = 153, Slug = "ocean-science", DepartmentCode = "GEOG",
            Degree = "B.Sc. (Hons.)", Title = "Ocean Science",
            LengthInYears = 3, Grades = "ABB", RequiredSubject = "Mathematics or Physics",
            Year1Units = "OC101 Tides, OC102 Sea Water, GE103 Climate",
            Year2Units = "OC201 Waves, OC202 Sediments, OC210 Boat Work",
            Year3Units = "OC300 Diss., plus options (see handbook)",
            LastModified = new DateTime(2006, 7, 18, 14, 52, 47),
        },
        new()
        {
            Id = 160, Slug = "english-literature", DepartmentCode = "ENGL",
            Degree = "B.A. (Hons.)", Title = "English Literature",
            LengthInYears = 3, Grades = "ABB", RequiredSubject = "English Literature",
            Year1Units = "EL101 Poetry, EL102 The Novel, EL103 Drama",
            Year2Units = "EL201 Renaiss., EL202 Romantics, EL203 Victorians",
            Year3Units = "EL300 Diss., plus options (see handbook)",
            LastModified = new DateTime(2005, 10, 4, 11, 11, 57),
        },
        new()
        {
            Id = 162, Slug = "french-and-spanish", DepartmentCode = "ENGL",
            Degree = "B.A. (Hons.)", Title = "French and Spanish",
            LengthInYears = 4, Grades = "BBB", RequiredSubject = "French or Spanish",
            Year1Units = "ML111 French 1, ML121 Spanish 1, ML130 Ling.",
            Year2Units = "ML211 French 2, ML221 Spanish 2",
            Year3Units = "Year abroad (see Year Abroad Officer)",
            Year4Units = "ML311 French 3, ML321 Spanish 3, ML300 Diss.",
            LastModified = new DateTime(2005, 10, 4, 11, 38, 19),
        },
        new()
        {
            Id = 164, Slug = "english-literature-and-creative-writing-with-modern-languages-and-a-year-abroad", DepartmentCode = "ENGL",
            Degree = "B.A. (Hons.)", Title = "English Literature and Creative Writing with Modern Languages and a Year Abroad",
            LengthInYears = 4, Grades = "ABB", RequiredSubject = "English Literature",
            Year1Units = "EL101 Poetry, EL110 Writing Wkshp., ML101 Lang. 1",
            Year2Units = "EL202 Romantics, EL210 Writing Wkshp. 2, ML201 Lang. 2",
            Year3Units = "Year abroad (see Year Abroad Officer)",
            Year4Units = "EL300 Diss., EL310 Portfolio, ML301 Lang. 3",
            LastModified = new DateTime(2008, 6, 25, 16, 44, 3),
        },
        new()
        {
            Id = 170, Slug = "mechanical-engineering", DepartmentCode = "ENGN",
            Degree = "B.Eng. (Hons.)", Title = "Mechanical Engineering",
            LengthInYears = 3, Grades = "AAB", RequiredSubject = "Mathematics",
            Year1Units = "EN101 Eng. Maths, EN102 Mech. of Mats., ME101 Thermo.",
            Year2Units = "ME201 Dynamics, ME202 Fluids, ME203 Manuf.",
            Year3Units = "EN300 Indiv. Proj., EN310 Design Proj.",
            LastModified = new DateTime(2006, 9, 21, 16, 31, 58),
        },
        new()
        {
            Id = 171, Slug = "civil-engineering", DepartmentCode = "ENGN",
            Degree = "B.Eng. (Hons.)", Title = "Civil Engineering",
            LengthInYears = 3, Grades = "ABB", RequiredSubject = "Mathematics",
            Year1Units = "EN101 Eng. Maths, EN102 Mech. of Mats., EN103 Surveying",
            Year2Units = "EN201 Structures, EN202 Soil Mech., EN203 Hydraul.",
            Year3Units = "EN300 Indiv. Proj., EN310 Design Proj.",
            LastModified = new DateTime(2006, 9, 21, 16, 50, 12),
        },
        new()
        {
            Id = 172, Slug = "electrical-and-electronic-engineering", DepartmentCode = "ENGN",
            Degree = "M.Eng. (Hons.)", Title = "Electrical and Electronic Engineering",
            LengthInYears = 4, Grades = "AAB", RequiredSubject = "Mathematics",
            Year1Units = "EN101 Eng. Maths, EE101 Circuits, EE102 Dig. Logic",
            Year2Units = "EE201 Signals, EE202 Power, EE203 Control",
            Year3Units = "EE300 Indiv. Proj., EE301 Comms.",
            Year4Units = "EE400 Group Proj., plus options (see handbook)",
            LastModified = new DateTime(2006, 9, 21, 17, 2, 29),
        },
        new()
        {
            Id = 174, Slug = "coastal-and-flood-engineering", DepartmentCode = "ENGN",
            Degree = "B.Eng. (Hons.)", Title = "Coastal and Flood Engineering",
            LengthInYears = 3, Grades = "ABB", RequiredSubject = "Mathematics",
            Year1Units = "EN101 Eng. Maths, EN102 Mech. of Mats., OC101 Tides",
            Year2Units = "EN203 Hydraul., EN220 Sed. Trans., EN221 Flood Risk",
            Year3Units = "EN300 Indiv. Proj., EN320 Coastal Design",
            LastModified = new DateTime(2014, 11, 6, 13, 17, 45),
        },
        new()
        {
            Id = 180, Slug = "fine-art", DepartmentCode = "ART",
            Degree = "B.A. (Hons.)", Title = "Fine Art",
            LengthInYears = 3, Grades = "BBC",
            Year1Units = "AD101 Drawing, AD102 Painting, AD103 Hist. of Art",
            Year2Units = "AD201 Studio 2, AD202 Printmaking",
            Year3Units = "AD300 Final Show, AD310 Essay",
            LastModified = new DateTime(2005, 5, 17, 12, 2, 44),
        },
        new()
        {
            Id = 181, Slug = "graphic-design", DepartmentCode = "ART",
            Degree = "B.A. (Hons.)", Title = "Graphic Design",
            LengthInYears = 3, Grades = "BBC",
            Year1Units = "AD101 Drawing, AD110 Type, AD111 Image",
            Year2Units = "AD210 Layout, AD211 Screen Design",
            Year3Units = "AD300 Final Show, AD310 Essay",
            LastModified = new DateTime(2005, 5, 17, 12, 13, 30),
        },
        new()
        {
            Id = 182, Slug = "product-design", DepartmentCode = "ART",
            Degree = "B.A. (Hons.)", Title = "Product Design",
            LengthInYears = 3, Grades = "BBC",
            Year1Units = "AD101 Drawing, AD130 Materials, AD131 Workshop",
            Year2Units = "AD230 Furniture, AD231 C.A.D.",
            Year3Units = "AD300 Final Show, AD310 Essay",
            LastModified = new DateTime(2005, 5, 17, 12, 19, 55),
        },
        new()
        {
            Id = 187, Slug = "ceramics", DepartmentCode = "ART",
            Degree = "B.A. (Hons.)", Title = "Ceramics",
            LengthInYears = 3, Grades = "BBC",
            Year1Units = "AD101 Drawing, AD120 Hand Building, AD121 Glazes",
            Year2Units = "AD220 Throwing, AD221 Kiln Tech.",
            Year3Units = "AD300 Final Show, AD310 Essay",
            LastModified = new DateTime(2005, 5, 17, 12, 26, 8),
        },
        new()
        {
            Id = 201, Slug = "law", DepartmentCode = "LAW",
            Degree = "LL.B. (Hons.)", Title = "Law",
            LengthInYears = 3, Grades = "AAB",
            Year1Units = "LA101 Contract, LA102 Criminal, LA103 Legal Sys.",
            Year2Units = "LA201 Tort, LA202 Land, LA203 E.U. Law",
            Year3Units = "LA301 Equity & Trusts, plus options (see handbook)",
            LastModified = new DateTime(2006, 9, 5, 13, 36, 41),
        },
        new()
        {
            Id = 202, Slug = "law-with-french", DepartmentCode = "LAW",
            Degree = "LL.B. (Hons.)", Title = "Law with French",
            LengthInYears = 4, Grades = "AAB", RequiredSubject = "French",
            Year1Units = "LA101 Contract, LA103 Legal Sys., ML111 French 1",
            Year2Units = "LA201 Tort, LA202 Land, ML211 French 2",
            Year3Units = "Year abroad (see Year Abroad Officer)",
            Year4Units = "LA301 Equity & Trusts, LA203 E.U. Law, ML311 French 3",
            LastModified = new DateTime(2006, 9, 5, 13, 41, 7),
        },
        new()
        {
            Id = 214, Slug = "computer-science", DepartmentCode = "CSIS",
            Degree = "B.Sc. (Hons.)", Title = "Computer Science",
            LengthInYears = 3, Grades = "AAB", RequiredSubject = "Mathematics",
            Year1Units = "CS101 Prog., CS102 Alg. & D.S., CS103 Comp. Sys., MA110 Disc. Maths",
            Year2Units = "CS201 DB, CS202 Networks, CS210 S.E. Group Proj.",
            Year3Units = "CS300 Diss., plus options (see handbook)",
            LastModified = new DateTime(2006, 9, 14, 9, 14, 2),
        },
        new()
        {
            Id = 215, Slug = "computer-science-with-a-year-in-industry", DepartmentCode = "CSIS",
            Degree = "B.Sc. (Hons.)", Title = "Computer Science with a Year in Industry",
            LengthInYears = 4, Grades = "AAB", RequiredSubject = "Mathematics",
            Year1Units = "CS101 Prog., CS102 Alg. & D.S., CS103 Comp. Sys., MA110 Disc. Maths",
            Year2Units = "CS201 DB, CS202 Networks, CS210 S.E. Group Proj.",
            Year3Units = "Industrial placement (see Placements Tutor)",
            Year4Units = "CS300 Diss., plus options (see handbook)",
            LastModified = new DateTime(2006, 9, 14, 9, 20, 48),
        },
        new()
        {
            Id = 218, Slug = "cyber-security", DepartmentCode = "CSIS",
            Degree = "B.Sc. (Hons.)", Title = "Cyber Security",
            LengthInYears = 3, Grades = "ABB",
            Year1Units = "CS101 Prog., CS103 Comp. Sys., CS106 Intro. Sec.",
            Year2Units = "CS202 Networks, CS230 Crypt., CS210 S.E. Group Proj.",
            Year3Units = "CS300 Diss., CS330 Forensics",
            LastModified = new DateTime(2017, 9, 28, 10, 33, 51),
        },
        new()
        {
            Id = 219, Slug = "artificial-intelligence", DepartmentCode = "CSIS",
            Degree = "B.Sc. (Hons.)", Title = "Artificial Intelligence",
            LengthInYears = 3, Grades = "AAA", RequiredSubject = "Mathematics",
            Year1Units = "CS101 Prog., CS105 Intro. A.I., MA110 Disc. Maths",
            Year2Units = "CS220 Mach. Learn., CS221 Logic, CS210 S.E. Group Proj.",
            Year3Units = "CS300 Diss., plus options (see handbook)",
            LastModified = new DateTime(2018, 10, 1, 11, 45, 9),
        },
        new()
        {
            Id = 220, Slug = "data-science", DepartmentCode = "CSIS",
            Degree = "B.Sc. (Hons.)", Title = "Data Science",
            LengthInYears = 3, Grades = "AAB", RequiredSubject = "Mathematics",
            Year1Units = "CS101 Prog., ST101 Prob. & Stats., MA110 Disc. Maths",
            Year2Units = "CS201 DB, CS220 Mach. Learn., ST201 Lin. Models",
            Year3Units = "CS300 Diss., plus options (see handbook)",
            LastModified = new DateTime(2019, 2, 11, 15, 5, 16),
        },
        new()
        {
            Id = 230, Slug = "psychology", DepartmentCode = "PSYC",
            Degree = "B.Sc. (Hons.)", Title = "Psychology",
            LengthInYears = 3, Grades = "AAB",
            Year1Units = "PS101 Intro. Psych., PS102 Res. Meths., PS103 Stats.",
            Year2Units = "PS201 Memory, PS202 Social, PS203 Child Dev.",
            Year3Units = "PS300 Diss., plus options (see handbook)",
            LastModified = new DateTime(2006, 9, 8, 9, 3, 17),
        },
        new()
        {
            Id = 231, Slug = "psychology-with-criminology", DepartmentCode = "PSYC",
            Degree = "B.Sc. (Hons.)", Title = "Psychology with Criminology",
            LengthInYears = 3, Grades = "ABB",
            Year1Units = "PS101 Intro. Psych., PS102 Res. Meths., CR101 Crime",
            Year2Units = "PS202 Social, CR201 Victims, CR202 Policing",
            Year3Units = "PS300 Diss., plus options (see handbook)",
            LastModified = new DateTime(2011, 8, 15, 14, 40, 31),
        },
        new()
        {
            Id = 243, Slug = "adult-nursing", DepartmentCode = "NURS",
            Degree = "B.Sc. (Hons.)", Title = "Adult Nursing",
            LengthInYears = 3, Grades = "BBB",
            Year1Units = "NU101 Anat. & Phys., NU102 Care Skills, NU110 Placement 1",
            Year2Units = "NU201 Pharm., NU202 Acute Care, NU210 Placement 2",
            Year3Units = "NU301 Mgt. of Care, NU310 Placement 3",
            LastModified = new DateTime(2009, 7, 3, 15, 21, 40),
        },
        new()
        {
            Id = 244, Slug = "mental-health-nursing", DepartmentCode = "NURS",
            Degree = "B.Sc. (Hons.)", Title = "Mental Health Nursing",
            LengthInYears = 3, Grades = "BBB",
            Year1Units = "NU101 Anat. & Phys., NU105 Comm. Skills, NU110 Placement 1",
            Year2Units = "NU220 Ment. Hlth. Law, NU221 Therapies, NU210 Placement 2",
            Year3Units = "NU301 Mgt. of Care, NU310 Placement 3",
            LastModified = new DateTime(2009, 7, 3, 15, 34, 2),
        },
        new()
        {
            Id = 245, Slug = "physiotherapy", DepartmentCode = "NURS",
            Degree = "B.Sc. (Hons.)", Title = "Physiotherapy",
            LengthInYears = 3, Grades = "AAB", RequiredSubject = "Biology",
            Year1Units = "NU101 Anat. & Phys., PT101 Movement, PT110 Placement 1",
            Year2Units = "PT201 Neuro., PT202 Cardio-resp., PT210 Placement 2",
            Year3Units = "PT300 Diss., PT310 Placement 3",
            LastModified = new DateTime(2010, 1, 22, 11, 9, 28),
        },
    ];
}
