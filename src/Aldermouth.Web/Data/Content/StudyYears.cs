namespace Aldermouth.Web.Data;

public static partial class CatalogueContent
{
    public static readonly StudyYear[] StudyYears =
    [
        // Computer Science
        new() { Id = 11, CourseId = 1, Number = 1, Theme = "the foundations" },
        new() { Id = 12, CourseId = 1, Number = 2, Theme = "working with others" },
        new() { Id = 13, CourseId = 1, Number = 3, Theme = "your own question" },
        // Accounting and Finance
        new() { Id = 21, CourseId = 2, Number = 1, Theme = "keeping the books" },
        new() { Id = 22, CourseId = 2, Number = 2, Theme = "advice and judgement" },
        new() { Id = 23, CourseId = 2, Number = 3, Theme = "your own question" },
        // Adult Nursing
        new() { Id = 31, CourseId = 3, Number = 1, Theme = "the basics of care" },
        new() { Id = 32, CourseId = 3, Number = 2, Theme = "on the wards" },
        new() { Id = 33, CourseId = 3, Number = 3, Theme = "ready to register" },
        // Artificial Intelligence
        new() { Id = 41, CourseId = 4, Number = 1, Theme = "the foundations" },
        new() { Id = 42, CourseId = 4, Number = 2, Theme = "machines that learn" },
        new() { Id = 43, CourseId = 4, Number = 3, Theme = "your own question" },
        // Biochemistry
        new() { Id = 51, CourseId = 5, Number = 1, Theme = "the chemistry of life" },
        new() { Id = 52, CourseId = 5, Number = 2, Theme = "inside the cell" },
        new() { Id = 53, CourseId = 5, Number = 3, Theme = "your own experiment" },
        // Biology
        new() { Id = 61, CourseId = 6, Number = 1, Theme = "the living world" },
        new() { Id = 62, CourseId = 6, Number = 2, Theme = "how bodies work" },
        new() { Id = 63, CourseId = 6, Number = 3, Theme = "your own experiment" },
        // Business Management
        new() { Id = 71, CourseId = 7, Number = 1, Theme = "how business works" },
        new() { Id = 72, CourseId = 7, Number = 2, Theme = "making it run" },
        new() { Id = 73, CourseId = 7, Number = 3, Theme = "making it last" },
        // Civil Engineering
        new() { Id = 81, CourseId = 8, Number = 1, Theme = "forces and materials" },
        new() { Id = 82, CourseId = 8, Number = 2, Theme = "ground, water and structures" },
        new() { Id = 83, CourseId = 8, Number = 3, Theme = "a design of your own" },
        // Coastal and Flood Engineering
        new() { Id = 91, CourseId = 9, Number = 1, Theme = "forces and tides" },
        new() { Id = 92, CourseId = 9, Number = 2, Theme = "rivers, sand and risk" },
        new() { Id = 93, CourseId = 9, Number = 3, Theme = "a design of your own" },
        // Computer Science with a Year in Industry
        new() { Id = 101, CourseId = 10, Number = 1, Theme = "the foundations" },
        new() { Id = 102, CourseId = 10, Number = 2, Theme = "working with others" },
        new() { Id = 103, CourseId = 10, Number = 3, Theme = "in industry" },
        new() { Id = 104, CourseId = 10, Number = 4, Theme = "your own question" },
        // Cyber Security
        new() { Id = 111, CourseId = 11, Number = 1, Theme = "how systems work" },
        new() { Id = 112, CourseId = 11, Number = 2, Theme = "how systems fail" },
        new() { Id = 113, CourseId = 11, Number = 3, Theme = "an investigation of your own" },
        // Data Science
        new() { Id = 121, CourseId = 12, Number = 1, Theme = "numbers and code" },
        new() { Id = 122, CourseId = 12, Number = 2, Theme = "patterns and models" },
        new() { Id = 123, CourseId = 12, Number = 3, Theme = "your own question" },
        // Economics
        new() { Id = 131, CourseId = 13, Number = 1, Theme = "how economies work" },
        new() { Id = 132, CourseId = 13, Number = 2, Theme = "testing ideas" },
        new() { Id = 133, CourseId = 13, Number = 3, Theme = "your own question" },
        // Electrical and Electronic Engineering
        new() { Id = 141, CourseId = 14, Number = 1, Theme = "circuits and logic" },
        new() { Id = 142, CourseId = 14, Number = 2, Theme = "signals and power" },
        new() { Id = 143, CourseId = 14, Number = 3, Theme = "a project of your own" },
        new() { Id = 144, CourseId = 14, Number = 4, Theme = "engineering in a team" },
        // English Literature
        new() { Id = 151, CourseId = 15, Number = 1, Theme = "ways of reading" },
        new() { Id = 152, CourseId = 15, Number = 2, Theme = "writers in their time" },
        new() { Id = 153, CourseId = 15, Number = 3, Theme = "your own question" },
        // English Literature and Creative Writing with Modern Languages and a Year Abroad
        new() { Id = 161, CourseId = 16, Number = 1, Theme = "reading and writing" },
        new() { Id = 162, CourseId = 16, Number = 2, Theme = "finding a voice" },
        new() { Id = 163, CourseId = 16, Number = 3, Theme = "abroad" },
        new() { Id = 164, CourseId = 16, Number = 4, Theme = "your own book" },
        // Environmental Science
        new() { Id = 171, CourseId = 17, Number = 1, Theme = "air, land and water" },
        new() { Id = 172, CourseId = 17, Number = 2, Theme = "damage and repair" },
        new() { Id = 173, CourseId = 17, Number = 3, Theme = "your own question" },
        // Fine Art
        new() { Id = 181, CourseId = 18, Number = 1, Theme = "trying everything" },
        new() { Id = 182, CourseId = 18, Number = 2, Theme = "finding your subject" },
        new() { Id = 183, CourseId = 18, Number = 3, Theme = "your own show" },
        // French and Spanish
        new() { Id = 191, CourseId = 19, Number = 1, Theme = "building fluency" },
        new() { Id = 192, CourseId = 19, Number = 2, Theme = "language in use" },
        new() { Id = 193, CourseId = 19, Number = 3, Theme = "abroad" },
        new() { Id = 194, CourseId = 19, Number = 4, Theme = "working between languages" },
        // Geography
        new() { Id = 201, CourseId = 20, Number = 1, Theme = "people and places" },
        new() { Id = 202, CourseId = 20, Number = 2, Theme = "measuring the world" },
        new() { Id = 203, CourseId = 20, Number = 3, Theme = "your own question" },
        // Graphic Design
        new() { Id = 211, CourseId = 21, Number = 1, Theme = "type and image" },
        new() { Id = 212, CourseId = 21, Number = 2, Theme = "page and screen" },
        new() { Id = 213, CourseId = 21, Number = 3, Theme = "your own show" },
        // History
        new() { Id = 221, CourseId = 22, Number = 1, Theme = "reading the past" },
        new() { Id = 222, CourseId = 22, Number = 2, Theme = "whose history" },
        new() { Id = 223, CourseId = 22, Number = 3, Theme = "your own question" },
        // History and Politics
        new() { Id = 231, CourseId = 23, Number = 1, Theme = "past and present" },
        new() { Id = 232, CourseId = 23, Number = 2, Theme = "power and ideas" },
        new() { Id = 233, CourseId = 23, Number = 3, Theme = "your own question" },
        // Law
        new() { Id = 241, CourseId = 24, Number = 1, Theme = "how law is made" },
        new() { Id = 242, CourseId = 24, Number = 2, Theme = "rights and duties" },
        new() { Id = 243, CourseId = 24, Number = 3, Theme = "law in practice" },
        // Law with French
        new() { Id = 251, CourseId = 25, Number = 1, Theme = "two legal systems" },
        new() { Id = 252, CourseId = 25, Number = 2, Theme = "rights and duties" },
        new() { Id = 253, CourseId = 25, Number = 3, Theme = "abroad" },
        new() { Id = 254, CourseId = 25, Number = 4, Theme = "law in practice" },
        // Marine Biology
        new() { Id = 261, CourseId = 26, Number = 1, Theme = "life and water" },
        new() { Id = 262, CourseId = 26, Number = 2, Theme = "the living coast" },
        new() { Id = 263, CourseId = 26, Number = 3, Theme = "your own experiment" },
        // Mathematics
        new() { Id = 271, CourseId = 27, Number = 1, Theme = "the foundations" },
        new() { Id = 272, CourseId = 27, Number = 2, Theme = "proof and change" },
        new() { Id = 273, CourseId = 27, Number = 3, Theme = "your own problem" },
        // Mathematics and Computer Science
        new() { Id = 281, CourseId = 28, Number = 1, Theme = "proof and programs" },
        new() { Id = 282, CourseId = 28, Number = 2, Theme = "structure and speed" },
        new() { Id = 283, CourseId = 28, Number = 3, Theme = "your own problem" },
        // Mechanical Engineering
        new() { Id = 291, CourseId = 29, Number = 1, Theme = "forces and heat" },
        new() { Id = 292, CourseId = 29, Number = 2, Theme = "making things move" },
        new() { Id = 293, CourseId = 29, Number = 3, Theme = "a design of your own" },
        // Mental Health Nursing
        new() { Id = 301, CourseId = 30, Number = 1, Theme = "listening and learning" },
        new() { Id = 302, CourseId = 30, Number = 2, Theme = "care in the community" },
        new() { Id = 303, CourseId = 30, Number = 3, Theme = "ready to register" },
        // Ocean Science
        new() { Id = 311, CourseId = 31, Number = 1, Theme = "how the sea works" },
        new() { Id = 312, CourseId = 31, Number = 2, Theme = "measuring the sea" },
        new() { Id = 313, CourseId = 31, Number = 3, Theme = "your own question" },
        // Physics
        new() { Id = 321, CourseId = 32, Number = 1, Theme = "matter and motion" },
        new() { Id = 322, CourseId = 32, Number = 2, Theme = "the very small" },
        new() { Id = 323, CourseId = 32, Number = 3, Theme = "your own project" },
        // Physics with Astronomy
        new() { Id = 331, CourseId = 33, Number = 1, Theme = "matter and motion" },
        new() { Id = 332, CourseId = 33, Number = 2, Theme = "light and stars" },
        new() { Id = 333, CourseId = 33, Number = 3, Theme = "the wider universe" },
        new() { Id = 334, CourseId = 33, Number = 4, Theme = "your own project" },
        // Physiotherapy
        new() { Id = 341, CourseId = 34, Number = 1, Theme = "how bodies move" },
        new() { Id = 342, CourseId = 34, Number = 2, Theme = "helping people recover" },
        new() { Id = 343, CourseId = 34, Number = 3, Theme = "ready to register" },
        // Politics and International Relations
        new() { Id = 351, CourseId = 35, Number = 1, Theme = "who decides" },
        new() { Id = 352, CourseId = 35, Number = 2, Theme = "ideas and nations" },
        new() { Id = 353, CourseId = 35, Number = 3, Theme = "your own question" },
        // Product Design
        new() { Id = 361, CourseId = 36, Number = 1, Theme = "making and breaking" },
        new() { Id = 362, CourseId = 36, Number = 2, Theme = "from idea to object" },
        new() { Id = 363, CourseId = 36, Number = 3, Theme = "your own show" },
        // Psychology
        new() { Id = 371, CourseId = 37, Number = 1, Theme = "minds and methods" },
        new() { Id = 372, CourseId = 37, Number = 2, Theme = "people and their lives" },
        new() { Id = 373, CourseId = 37, Number = 3, Theme = "your own study" },
        // Psychology with Criminology
        new() { Id = 381, CourseId = 38, Number = 1, Theme = "minds and methods" },
        new() { Id = 382, CourseId = 38, Number = 2, Theme = "crime and its effects" },
        new() { Id = 383, CourseId = 38, Number = 3, Theme = "your own study" },
    ];
}
