namespace Aldermouth.Web.Data;

public static partial class CatalogueContent
{
    public static readonly NearbyCourse[] NearbyCourses =
    [
        // Computer Science
        new() { Id = 11, CourseId = 1, NearbyId = 10 }, // Computer Science with a Year in Industry
        new() { Id = 12, CourseId = 1, NearbyId = 12 }, // Data Science
        new() { Id = 13, CourseId = 1, NearbyId = 28 }, // Mathematics and Computer Science
        // Accounting and Finance
        new() { Id = 21, CourseId = 2, NearbyId = 13 }, // Economics
        new() { Id = 22, CourseId = 2, NearbyId = 7 }, // Business Management
        new() { Id = 23, CourseId = 2, NearbyId = 27 }, // Mathematics
        // Adult Nursing
        new() { Id = 31, CourseId = 3, NearbyId = 30 }, // Mental Health Nursing
        new() { Id = 32, CourseId = 3, NearbyId = 34 }, // Physiotherapy
        new() { Id = 33, CourseId = 3, NearbyId = 37 }, // Psychology
        // Artificial Intelligence
        new() { Id = 41, CourseId = 4, NearbyId = 1 }, // Computer Science
        new() { Id = 42, CourseId = 4, NearbyId = 12 }, // Data Science
        new() { Id = 43, CourseId = 4, NearbyId = 28 }, // Mathematics and Computer Science
        // Biochemistry
        new() { Id = 51, CourseId = 5, NearbyId = 6 }, // Biology
        new() { Id = 52, CourseId = 5, NearbyId = 26 }, // Marine Biology
        new() { Id = 53, CourseId = 5, NearbyId = 34 }, // Physiotherapy
        // Biology
        new() { Id = 61, CourseId = 6, NearbyId = 26 }, // Marine Biology
        new() { Id = 62, CourseId = 6, NearbyId = 5 }, // Biochemistry
        new() { Id = 63, CourseId = 6, NearbyId = 17 }, // Environmental Science
        // Business Management
        new() { Id = 71, CourseId = 7, NearbyId = 2 }, // Accounting and Finance
        new() { Id = 72, CourseId = 7, NearbyId = 13 }, // Economics
        new() { Id = 73, CourseId = 7, NearbyId = 35 }, // Politics and International Relations
        // Civil Engineering
        new() { Id = 81, CourseId = 8, NearbyId = 9 }, // Coastal and Flood Engineering
        new() { Id = 82, CourseId = 8, NearbyId = 29 }, // Mechanical Engineering
        new() { Id = 83, CourseId = 8, NearbyId = 20 }, // Geography
        // Coastal and Flood Engineering
        new() { Id = 91, CourseId = 9, NearbyId = 8 }, // Civil Engineering
        new() { Id = 92, CourseId = 9, NearbyId = 31 }, // Ocean Science
        new() { Id = 93, CourseId = 9, NearbyId = 17 }, // Environmental Science
        // Computer Science with a Year in Industry
        new() { Id = 101, CourseId = 10, NearbyId = 1 }, // Computer Science
        new() { Id = 102, CourseId = 10, NearbyId = 11 }, // Cyber Security
        new() { Id = 103, CourseId = 10, NearbyId = 12 }, // Data Science
        // Cyber Security
        new() { Id = 111, CourseId = 11, NearbyId = 1 }, // Computer Science
        new() { Id = 112, CourseId = 11, NearbyId = 10 }, // Computer Science with a Year in Industry
        new() { Id = 113, CourseId = 11, NearbyId = 38 }, // Psychology with Criminology
        // Data Science
        new() { Id = 121, CourseId = 12, NearbyId = 1 }, // Computer Science
        new() { Id = 122, CourseId = 12, NearbyId = 27 }, // Mathematics
        new() { Id = 123, CourseId = 12, NearbyId = 4 }, // Artificial Intelligence
        // Economics
        new() { Id = 131, CourseId = 13, NearbyId = 2 }, // Accounting and Finance
        new() { Id = 132, CourseId = 13, NearbyId = 35 }, // Politics and International Relations
        new() { Id = 133, CourseId = 13, NearbyId = 27 }, // Mathematics
        // Electrical and Electronic Engineering
        new() { Id = 141, CourseId = 14, NearbyId = 29 }, // Mechanical Engineering
        new() { Id = 142, CourseId = 14, NearbyId = 1 }, // Computer Science
        new() { Id = 143, CourseId = 14, NearbyId = 32 }, // Physics
        // English Literature
        new() { Id = 151, CourseId = 15, NearbyId = 16 }, // English Literature and Creative Writing with Modern Languages and a Year Abroad
        new() { Id = 152, CourseId = 15, NearbyId = 22 }, // History
        new() { Id = 153, CourseId = 15, NearbyId = 19 }, // French and Spanish
        // English Literature and Creative Writing with Modern Languages and a Year Abroad
        new() { Id = 161, CourseId = 16, NearbyId = 15 }, // English Literature
        new() { Id = 162, CourseId = 16, NearbyId = 19 }, // French and Spanish
        new() { Id = 163, CourseId = 16, NearbyId = 22 }, // History
        // Environmental Science
        new() { Id = 171, CourseId = 17, NearbyId = 20 }, // Geography
        new() { Id = 172, CourseId = 17, NearbyId = 31 }, // Ocean Science
        new() { Id = 173, CourseId = 17, NearbyId = 6 }, // Biology
        // Fine Art
        new() { Id = 181, CourseId = 18, NearbyId = 21 }, // Graphic Design
        new() { Id = 182, CourseId = 18, NearbyId = 36 }, // Product Design
        new() { Id = 183, CourseId = 18, NearbyId = 15 }, // English Literature
        // French and Spanish
        new() { Id = 191, CourseId = 19, NearbyId = 15 }, // English Literature
        new() { Id = 192, CourseId = 19, NearbyId = 25 }, // Law with French
        new() { Id = 193, CourseId = 19, NearbyId = 35 }, // Politics and International Relations
        // Geography
        new() { Id = 201, CourseId = 20, NearbyId = 17 }, // Environmental Science
        new() { Id = 202, CourseId = 20, NearbyId = 31 }, // Ocean Science
        new() { Id = 203, CourseId = 20, NearbyId = 22 }, // History
        // Graphic Design
        new() { Id = 211, CourseId = 21, NearbyId = 18 }, // Fine Art
        new() { Id = 212, CourseId = 21, NearbyId = 36 }, // Product Design
        new() { Id = 213, CourseId = 21, NearbyId = 1 }, // Computer Science
        // History
        new() { Id = 221, CourseId = 22, NearbyId = 23 }, // History and Politics
        new() { Id = 222, CourseId = 22, NearbyId = 15 }, // English Literature
        new() { Id = 223, CourseId = 22, NearbyId = 35 }, // Politics and International Relations
        // History and Politics
        new() { Id = 231, CourseId = 23, NearbyId = 22 }, // History
        new() { Id = 232, CourseId = 23, NearbyId = 35 }, // Politics and International Relations
        new() { Id = 233, CourseId = 23, NearbyId = 24 }, // Law
        // Law
        new() { Id = 241, CourseId = 24, NearbyId = 25 }, // Law with French
        new() { Id = 242, CourseId = 24, NearbyId = 23 }, // History and Politics
        new() { Id = 243, CourseId = 24, NearbyId = 35 }, // Politics and International Relations
        // Law with French
        new() { Id = 251, CourseId = 25, NearbyId = 24 }, // Law
        new() { Id = 252, CourseId = 25, NearbyId = 19 }, // French and Spanish
        new() { Id = 253, CourseId = 25, NearbyId = 35 }, // Politics and International Relations
        // Marine Biology
        new() { Id = 261, CourseId = 26, NearbyId = 6 }, // Biology
        new() { Id = 262, CourseId = 26, NearbyId = 31 }, // Ocean Science
        new() { Id = 263, CourseId = 26, NearbyId = 17 }, // Environmental Science
        // Mathematics
        new() { Id = 271, CourseId = 27, NearbyId = 28 }, // Mathematics and Computer Science
        new() { Id = 272, CourseId = 27, NearbyId = 32 }, // Physics
        new() { Id = 273, CourseId = 27, NearbyId = 12 }, // Data Science
        // Mathematics and Computer Science
        new() { Id = 281, CourseId = 28, NearbyId = 1 }, // Computer Science
        new() { Id = 282, CourseId = 28, NearbyId = 27 }, // Mathematics
        new() { Id = 283, CourseId = 28, NearbyId = 12 }, // Data Science
        // Mechanical Engineering
        new() { Id = 291, CourseId = 29, NearbyId = 14 }, // Electrical and Electronic Engineering
        new() { Id = 292, CourseId = 29, NearbyId = 8 }, // Civil Engineering
        new() { Id = 293, CourseId = 29, NearbyId = 36 }, // Product Design
        // Mental Health Nursing
        new() { Id = 301, CourseId = 30, NearbyId = 3 }, // Adult Nursing
        new() { Id = 302, CourseId = 30, NearbyId = 37 }, // Psychology
        new() { Id = 303, CourseId = 30, NearbyId = 34 }, // Physiotherapy
        // Ocean Science
        new() { Id = 311, CourseId = 31, NearbyId = 26 }, // Marine Biology
        new() { Id = 312, CourseId = 31, NearbyId = 17 }, // Environmental Science
        new() { Id = 313, CourseId = 31, NearbyId = 9 }, // Coastal and Flood Engineering
        // Physics
        new() { Id = 321, CourseId = 32, NearbyId = 33 }, // Physics with Astronomy
        new() { Id = 322, CourseId = 32, NearbyId = 27 }, // Mathematics
        new() { Id = 323, CourseId = 32, NearbyId = 14 }, // Electrical and Electronic Engineering
        // Physics with Astronomy
        new() { Id = 331, CourseId = 33, NearbyId = 32 }, // Physics
        new() { Id = 332, CourseId = 33, NearbyId = 27 }, // Mathematics
        new() { Id = 333, CourseId = 33, NearbyId = 31 }, // Ocean Science
        // Physiotherapy
        new() { Id = 341, CourseId = 34, NearbyId = 3 }, // Adult Nursing
        new() { Id = 342, CourseId = 34, NearbyId = 37 }, // Psychology
        new() { Id = 343, CourseId = 34, NearbyId = 6 }, // Biology
        // Politics and International Relations
        new() { Id = 351, CourseId = 35, NearbyId = 23 }, // History and Politics
        new() { Id = 352, CourseId = 35, NearbyId = 13 }, // Economics
        new() { Id = 353, CourseId = 35, NearbyId = 24 }, // Law
        // Product Design
        new() { Id = 361, CourseId = 36, NearbyId = 18 }, // Fine Art
        new() { Id = 362, CourseId = 36, NearbyId = 21 }, // Graphic Design
        new() { Id = 363, CourseId = 36, NearbyId = 29 }, // Mechanical Engineering
        // Psychology
        new() { Id = 371, CourseId = 37, NearbyId = 38 }, // Psychology with Criminology
        new() { Id = 372, CourseId = 37, NearbyId = 30 }, // Mental Health Nursing
        new() { Id = 373, CourseId = 37, NearbyId = 6 }, // Biology
        // Psychology with Criminology
        new() { Id = 381, CourseId = 38, NearbyId = 37 }, // Psychology
        new() { Id = 382, CourseId = 38, NearbyId = 24 }, // Law
        new() { Id = 383, CourseId = 38, NearbyId = 35 }, // Politics and International Relations
    ];
}
