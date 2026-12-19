namespace Aldermouth.Web.Data;

public static partial class CatalogueContent
{
    public static readonly Offer[] Offers =
    [
        // Computer Science
        new()
        {
            Id = 11, CourseId = 1, Exam = "A levels", ShortExam = "A levels",
            Grades = "AAB, with an A in Maths",
            Note = "If you live in a priority area, or have been in care, the offer is ABB, still with an A in Maths.",
        },
        new()
        {
            Id = 12, CourseId = 1, Exam = "BTEC", ShortExam = "BTEC",
            Grades = "DD, plus an A in A level Maths",
            Note = "We take the National Diploma in Computing, Engineering or IT.",
        },
        new()
        {
            Id = 13, CourseId = 1, Exam = "International Baccalaureate", ShortExam = "IB",
            Grades = "34 points, with 6 in Higher Level Maths",
            Note = "Either Maths course is fine, as long as it is at Higher Level.",
        },
        new()
        {
            Id = 14, CourseId = 1, Exam = "Scottish Highers", ShortExam = "Scottish Highers",
            Grades = "AAAAB, with Advanced Higher Maths at A",
            Note = "You can take your Highers over two years.",
        },
        // Accounting and Finance
        new()
        {
            Id = 21, CourseId = 2, Exam = "A levels", ShortExam = "A levels",
            Grades = "ABB, with a B in Maths",
            Note = "If you live in a priority area, or have been in care, the offer is BBB, still with a B in Maths.",
        },
        new()
        {
            Id = 22, CourseId = 2, Exam = "BTEC", ShortExam = "BTEC",
            Grades = "DD, plus a B in A level Maths",
            Note = "We take the National Diploma in Business.",
        },
        new()
        {
            Id = 23, CourseId = 2, Exam = "International Baccalaureate", ShortExam = "IB",
            Grades = "32 points, with 5 in Higher Level Maths",
            Note = "Either Maths course is fine, as long as it is at Higher Level.",
        },
        new()
        {
            Id = 24, CourseId = 2, Exam = "Scottish Highers", ShortExam = "Scottish Highers",
            Grades = "AAABB, with Advanced Higher Maths at B",
            Note = "You can take your Highers over two years.",
        },
        // Adult Nursing
        new()
        {
            Id = 31, CourseId = 3, Exam = "A levels", ShortExam = "A levels",
            Grades = "BBB",
            Note = "If you live in a priority area, or have been in care, the offer is BBC.",
        },
        new()
        {
            Id = 32, CourseId = 3, Exam = "BTEC", ShortExam = "BTEC",
            Grades = "DMM",
            Note = "We take the National Extended Diploma in Health and Social Care or Applied Science.",
        },
        new()
        {
            Id = 33, CourseId = 3, Exam = "International Baccalaureate", ShortExam = "IB",
            Grades = "30 points",
            Note = "Any subjects count, as long as three are at Higher Level.",
        },
        new()
        {
            Id = 34, CourseId = 3, Exam = "Scottish Highers", ShortExam = "Scottish Highers",
            Grades = "AABBB",
            Note = "You can take your Highers over two years.",
        },
        // Artificial Intelligence
        new()
        {
            Id = 41, CourseId = 4, Exam = "A levels", ShortExam = "A levels",
            Grades = "AAA, with an A in Maths",
            Note = "If you live in a priority area, or have been in care, the offer is AAB, still with an A in Maths.",
        },
        new()
        {
            Id = 42, CourseId = 4, Exam = "BTEC", ShortExam = "BTEC",
            Grades = "D*D, plus an A in A level Maths",
            Note = "We take the National Diploma in Computing, Engineering or IT.",
        },
        new()
        {
            Id = 43, CourseId = 4, Exam = "International Baccalaureate", ShortExam = "IB",
            Grades = "36 points, with 6 in Higher Level Maths",
            Note = "Either Maths course is fine, as long as it is at Higher Level.",
        },
        new()
        {
            Id = 44, CourseId = 4, Exam = "Scottish Highers", ShortExam = "Scottish Highers",
            Grades = "AAAAA, with Advanced Higher Maths at A",
            Note = "You can take your Highers over two years.",
        },
        // Biochemistry
        new()
        {
            Id = 51, CourseId = 5, Exam = "A levels", ShortExam = "A levels",
            Grades = "AAB, with an A in Chemistry",
            Note = "If you live in a priority area, or have been in care, the offer is ABB, still with an A in Chemistry.",
        },
        new()
        {
            Id = 52, CourseId = 5, Exam = "BTEC", ShortExam = "BTEC",
            Grades = "DD, plus an A in A level Chemistry",
            Note = "We take the National Diploma in Applied Science.",
        },
        new()
        {
            Id = 53, CourseId = 5, Exam = "International Baccalaureate", ShortExam = "IB",
            Grades = "34 points, with 6 in Higher Level Chemistry",
            Note = "Your other two Higher Level subjects can be anything.",
        },
        new()
        {
            Id = 54, CourseId = 5, Exam = "Scottish Highers", ShortExam = "Scottish Highers",
            Grades = "AAAAB, with Advanced Higher Chemistry at A",
            Note = "You can take your Highers over two years.",
        },
        // Biology
        new()
        {
            Id = 61, CourseId = 6, Exam = "A levels", ShortExam = "A levels",
            Grades = "ABB, with a B in Biology",
            Note = "If you live in a priority area, or have been in care, the offer is BBB, still with a B in Biology.",
        },
        new()
        {
            Id = 62, CourseId = 6, Exam = "BTEC", ShortExam = "BTEC",
            Grades = "DD, plus a B in A level Biology",
            Note = "We take the National Diploma in Applied Science.",
        },
        new()
        {
            Id = 63, CourseId = 6, Exam = "International Baccalaureate", ShortExam = "IB",
            Grades = "32 points, with 5 in Higher Level Biology",
            Note = "Your other two Higher Level subjects can be anything.",
        },
        new()
        {
            Id = 64, CourseId = 6, Exam = "Scottish Highers", ShortExam = "Scottish Highers",
            Grades = "AAABB, with Advanced Higher Biology at B",
            Note = "You can take your Highers over two years.",
        },
        // Business Management
        new()
        {
            Id = 71, CourseId = 7, Exam = "A levels", ShortExam = "A levels",
            Grades = "ABB",
            Note = "If you live in a priority area, or have been in care, the offer is BBB.",
        },
        new()
        {
            Id = 72, CourseId = 7, Exam = "BTEC", ShortExam = "BTEC",
            Grades = "DDM",
            Note = "We take the National Extended Diploma in Business.",
        },
        new()
        {
            Id = 73, CourseId = 7, Exam = "International Baccalaureate", ShortExam = "IB",
            Grades = "32 points",
            Note = "Any subjects count, as long as three are at Higher Level.",
        },
        new()
        {
            Id = 74, CourseId = 7, Exam = "Scottish Highers", ShortExam = "Scottish Highers",
            Grades = "AAABB",
            Note = "You can take your Highers over two years.",
        },
        // Civil Engineering
        new()
        {
            Id = 81, CourseId = 8, Exam = "A levels", ShortExam = "A levels",
            Grades = "ABB, with a B in Maths",
            Note = "If you live in a priority area, or have been in care, the offer is BBB, still with a B in Maths.",
        },
        new()
        {
            Id = 82, CourseId = 8, Exam = "BTEC", ShortExam = "BTEC",
            Grades = "DD, plus a B in A level Maths",
            Note = "We take the National Diploma in Engineering.",
        },
        new()
        {
            Id = 83, CourseId = 8, Exam = "International Baccalaureate", ShortExam = "IB",
            Grades = "32 points, with 5 in Higher Level Maths",
            Note = "Either Maths course is fine, as long as it is at Higher Level.",
        },
        new()
        {
            Id = 84, CourseId = 8, Exam = "Scottish Highers", ShortExam = "Scottish Highers",
            Grades = "AAABB, with Advanced Higher Maths at B",
            Note = "You can take your Highers over two years.",
        },
        // Coastal and Flood Engineering
        new()
        {
            Id = 91, CourseId = 9, Exam = "A levels", ShortExam = "A levels",
            Grades = "ABB, with a B in Maths",
            Note = "If you live in a priority area, or have been in care, the offer is BBB, still with a B in Maths.",
        },
        new()
        {
            Id = 92, CourseId = 9, Exam = "BTEC", ShortExam = "BTEC",
            Grades = "DD, plus a B in A level Maths",
            Note = "We take the National Diploma in Engineering.",
        },
        new()
        {
            Id = 93, CourseId = 9, Exam = "International Baccalaureate", ShortExam = "IB",
            Grades = "32 points, with 5 in Higher Level Maths",
            Note = "Either Maths course is fine, as long as it is at Higher Level.",
        },
        new()
        {
            Id = 94, CourseId = 9, Exam = "Scottish Highers", ShortExam = "Scottish Highers",
            Grades = "AAABB, with Advanced Higher Maths at B",
            Note = "You can take your Highers over two years.",
        },
        // Computer Science with a Year in Industry
        new()
        {
            Id = 101, CourseId = 10, Exam = "A levels", ShortExam = "A levels",
            Grades = "AAB, with an A in Maths",
            Note = "If you live in a priority area, or have been in care, the offer is ABB, still with an A in Maths.",
        },
        new()
        {
            Id = 102, CourseId = 10, Exam = "BTEC", ShortExam = "BTEC",
            Grades = "DD, plus an A in A level Maths",
            Note = "We take the National Diploma in Computing, Engineering or IT.",
        },
        new()
        {
            Id = 103, CourseId = 10, Exam = "International Baccalaureate", ShortExam = "IB",
            Grades = "34 points, with 6 in Higher Level Maths",
            Note = "Either Maths course is fine, as long as it is at Higher Level.",
        },
        new()
        {
            Id = 104, CourseId = 10, Exam = "Scottish Highers", ShortExam = "Scottish Highers",
            Grades = "AAAAB, with Advanced Higher Maths at A",
            Note = "You can take your Highers over two years.",
        },
        // Cyber Security
        new()
        {
            Id = 111, CourseId = 11, Exam = "A levels", ShortExam = "A levels",
            Grades = "ABB",
            Note = "If you live in a priority area, or have been in care, the offer is BBB.",
        },
        new()
        {
            Id = 112, CourseId = 11, Exam = "BTEC", ShortExam = "BTEC",
            Grades = "DDM",
            Note = "We take the National Extended Diploma in Computing, Engineering or IT.",
        },
        new()
        {
            Id = 113, CourseId = 11, Exam = "International Baccalaureate", ShortExam = "IB",
            Grades = "32 points",
            Note = "Any subjects count, as long as three are at Higher Level.",
        },
        new()
        {
            Id = 114, CourseId = 11, Exam = "Scottish Highers", ShortExam = "Scottish Highers",
            Grades = "AAABB",
            Note = "You can take your Highers over two years.",
        },
        // Data Science
        new()
        {
            Id = 121, CourseId = 12, Exam = "A levels", ShortExam = "A levels",
            Grades = "AAB, with an A in Maths",
            Note = "If you live in a priority area, or have been in care, the offer is ABB, still with an A in Maths.",
        },
        new()
        {
            Id = 122, CourseId = 12, Exam = "BTEC", ShortExam = "BTEC",
            Grades = "DD, plus an A in A level Maths",
            Note = "We take the National Diploma in Computing, Engineering or IT.",
        },
        new()
        {
            Id = 123, CourseId = 12, Exam = "International Baccalaureate", ShortExam = "IB",
            Grades = "34 points, with 6 in Higher Level Maths",
            Note = "Either Maths course is fine, as long as it is at Higher Level.",
        },
        new()
        {
            Id = 124, CourseId = 12, Exam = "Scottish Highers", ShortExam = "Scottish Highers",
            Grades = "AAAAB, with Advanced Higher Maths at A",
            Note = "You can take your Highers over two years.",
        },
        // Economics
        new()
        {
            Id = 131, CourseId = 13, Exam = "A levels", ShortExam = "A levels",
            Grades = "AAB, with an A in Maths",
            Note = "If you live in a priority area, or have been in care, the offer is ABB, still with an A in Maths.",
        },
        new()
        {
            Id = 132, CourseId = 13, Exam = "BTEC", ShortExam = "BTEC",
            Grades = "DD, plus an A in A level Maths",
            Note = "We take the National Diploma in Business.",
        },
        new()
        {
            Id = 133, CourseId = 13, Exam = "International Baccalaureate", ShortExam = "IB",
            Grades = "34 points, with 6 in Higher Level Maths",
            Note = "Either Maths course is fine, as long as it is at Higher Level.",
        },
        new()
        {
            Id = 134, CourseId = 13, Exam = "Scottish Highers", ShortExam = "Scottish Highers",
            Grades = "AAAAB, with Advanced Higher Maths at A",
            Note = "You can take your Highers over two years.",
        },
        // Electrical and Electronic Engineering
        new()
        {
            Id = 141, CourseId = 14, Exam = "A levels", ShortExam = "A levels",
            Grades = "AAB, with an A in Maths",
            Note = "If you live in a priority area, or have been in care, the offer is ABB, still with an A in Maths.",
        },
        new()
        {
            Id = 142, CourseId = 14, Exam = "BTEC", ShortExam = "BTEC",
            Grades = "DD, plus an A in A level Maths",
            Note = "We take the National Diploma in Engineering.",
        },
        new()
        {
            Id = 143, CourseId = 14, Exam = "International Baccalaureate", ShortExam = "IB",
            Grades = "34 points, with 6 in Higher Level Maths",
            Note = "Either Maths course is fine, as long as it is at Higher Level.",
        },
        new()
        {
            Id = 144, CourseId = 14, Exam = "Scottish Highers", ShortExam = "Scottish Highers",
            Grades = "AAAAB, with Advanced Higher Maths at A",
            Note = "You can take your Highers over two years.",
        },
        // English Literature
        new()
        {
            Id = 151, CourseId = 15, Exam = "A levels", ShortExam = "A levels",
            Grades = "ABB, with a B in English Literature",
            Note = "If you live in a priority area, or have been in care, the offer is BBB, still with a B in English Literature.",
        },
        new()
        {
            Id = 152, CourseId = 15, Exam = "BTEC", ShortExam = "BTEC",
            Grades = "DD, plus a B in A level English Literature",
            Note = "We take the National Diploma in any subject.",
        },
        new()
        {
            Id = 153, CourseId = 15, Exam = "International Baccalaureate", ShortExam = "IB",
            Grades = "32 points, with 5 in Higher Level English",
            Note = "Your other two Higher Level subjects can be anything.",
        },
        new()
        {
            Id = 154, CourseId = 15, Exam = "Scottish Highers", ShortExam = "Scottish Highers",
            Grades = "AAABB, with Advanced Higher English at B",
            Note = "You can take your Highers over two years.",
        },
        // English Literature and Creative Writing with Modern Languages and a Year Abroad
        new()
        {
            Id = 161, CourseId = 16, Exam = "A levels", ShortExam = "A levels",
            Grades = "ABB, with a B in English Literature",
            Note = "If you live in a priority area, or have been in care, the offer is BBB, still with a B in English Literature.",
        },
        new()
        {
            Id = 162, CourseId = 16, Exam = "BTEC", ShortExam = "BTEC",
            Grades = "DD, plus a B in A level English Literature",
            Note = "We take the National Diploma in any subject.",
        },
        new()
        {
            Id = 163, CourseId = 16, Exam = "International Baccalaureate", ShortExam = "IB",
            Grades = "32 points, with 5 in Higher Level English",
            Note = "Your other two Higher Level subjects can be anything.",
        },
        new()
        {
            Id = 164, CourseId = 16, Exam = "Scottish Highers", ShortExam = "Scottish Highers",
            Grades = "AAABB, with Advanced Higher English at B",
            Note = "You can take your Highers over two years.",
        },
        // Environmental Science
        new()
        {
            Id = 171, CourseId = 17, Exam = "A levels", ShortExam = "A levels",
            Grades = "BBB",
            Note = "If you live in a priority area, or have been in care, the offer is BBC.",
        },
        new()
        {
            Id = 172, CourseId = 17, Exam = "BTEC", ShortExam = "BTEC",
            Grades = "DMM",
            Note = "We take the National Extended Diploma in Applied Science.",
        },
        new()
        {
            Id = 173, CourseId = 17, Exam = "International Baccalaureate", ShortExam = "IB",
            Grades = "30 points",
            Note = "Any subjects count, as long as three are at Higher Level.",
        },
        new()
        {
            Id = 174, CourseId = 17, Exam = "Scottish Highers", ShortExam = "Scottish Highers",
            Grades = "AABBB",
            Note = "You can take your Highers over two years.",
        },
        // Fine Art
        new()
        {
            Id = 181, CourseId = 18, Exam = "A levels", ShortExam = "A levels",
            Grades = "BBC",
            Note = "If you live in a priority area, or have been in care, the offer is BCC.",
        },
        new()
        {
            Id = 182, CourseId = 18, Exam = "BTEC", ShortExam = "BTEC",
            Grades = "MMM",
            Note = "We take the National Extended Diploma in Art and Design.",
        },
        new()
        {
            Id = 183, CourseId = 18, Exam = "International Baccalaureate", ShortExam = "IB",
            Grades = "28 points",
            Note = "Any subjects count, as long as three are at Higher Level.",
        },
        new()
        {
            Id = 184, CourseId = 18, Exam = "Scottish Highers", ShortExam = "Scottish Highers",
            Grades = "ABBBB",
            Note = "You can take your Highers over two years.",
        },
        // French and Spanish
        new()
        {
            Id = 191, CourseId = 19, Exam = "A levels", ShortExam = "A levels",
            Grades = "BBB, with a B in French or Spanish",
            Note = "If you live in a priority area, or have been in care, the offer is BBC, still with a B in French or Spanish.",
        },
        new()
        {
            Id = 192, CourseId = 19, Exam = "BTEC", ShortExam = "BTEC",
            Grades = "DM, plus a B in A level French or Spanish",
            Note = "We take the National Diploma in any subject.",
        },
        new()
        {
            Id = 193, CourseId = 19, Exam = "International Baccalaureate", ShortExam = "IB",
            Grades = "30 points, with 5 in Higher Level French or Spanish",
            Note = "Your other two Higher Level subjects can be anything.",
        },
        new()
        {
            Id = 194, CourseId = 19, Exam = "Scottish Highers", ShortExam = "Scottish Highers",
            Grades = "AABBB, with Advanced Higher French or Spanish at B",
            Note = "You can take your Highers over two years.",
        },
        // Geography
        new()
        {
            Id = 201, CourseId = 20, Exam = "A levels", ShortExam = "A levels",
            Grades = "ABB, with a B in Geography",
            Note = "If you live in a priority area, or have been in care, the offer is BBB, still with a B in Geography.",
        },
        new()
        {
            Id = 202, CourseId = 20, Exam = "BTEC", ShortExam = "BTEC",
            Grades = "DD, plus a B in A level Geography",
            Note = "We take the National Diploma in Applied Science.",
        },
        new()
        {
            Id = 203, CourseId = 20, Exam = "International Baccalaureate", ShortExam = "IB",
            Grades = "32 points, with 5 in Higher Level Geography",
            Note = "Your other two Higher Level subjects can be anything.",
        },
        new()
        {
            Id = 204, CourseId = 20, Exam = "Scottish Highers", ShortExam = "Scottish Highers",
            Grades = "AAABB, with Advanced Higher Geography at B",
            Note = "You can take your Highers over two years.",
        },
        // Graphic Design
        new()
        {
            Id = 211, CourseId = 21, Exam = "A levels", ShortExam = "A levels",
            Grades = "BBC",
            Note = "If you live in a priority area, or have been in care, the offer is BCC.",
        },
        new()
        {
            Id = 212, CourseId = 21, Exam = "BTEC", ShortExam = "BTEC",
            Grades = "MMM",
            Note = "We take the National Extended Diploma in Art and Design.",
        },
        new()
        {
            Id = 213, CourseId = 21, Exam = "International Baccalaureate", ShortExam = "IB",
            Grades = "28 points",
            Note = "Any subjects count, as long as three are at Higher Level.",
        },
        new()
        {
            Id = 214, CourseId = 21, Exam = "Scottish Highers", ShortExam = "Scottish Highers",
            Grades = "ABBBB",
            Note = "You can take your Highers over two years.",
        },
        // History
        new()
        {
            Id = 221, CourseId = 22, Exam = "A levels", ShortExam = "A levels",
            Grades = "ABB, with a B in History",
            Note = "If you live in a priority area, or have been in care, the offer is BBB, still with a B in History.",
        },
        new()
        {
            Id = 222, CourseId = 22, Exam = "BTEC", ShortExam = "BTEC",
            Grades = "DD, plus a B in A level History",
            Note = "We take the National Diploma in any subject.",
        },
        new()
        {
            Id = 223, CourseId = 22, Exam = "International Baccalaureate", ShortExam = "IB",
            Grades = "32 points, with 5 in Higher Level History",
            Note = "Your other two Higher Level subjects can be anything.",
        },
        new()
        {
            Id = 224, CourseId = 22, Exam = "Scottish Highers", ShortExam = "Scottish Highers",
            Grades = "AAABB, with Advanced Higher History at B",
            Note = "You can take your Highers over two years.",
        },
        // History and Politics
        new()
        {
            Id = 231, CourseId = 23, Exam = "A levels", ShortExam = "A levels",
            Grades = "ABB, with a B in History",
            Note = "If you live in a priority area, or have been in care, the offer is BBB, still with a B in History.",
        },
        new()
        {
            Id = 232, CourseId = 23, Exam = "BTEC", ShortExam = "BTEC",
            Grades = "DD, plus a B in A level History",
            Note = "We take the National Diploma in any subject.",
        },
        new()
        {
            Id = 233, CourseId = 23, Exam = "International Baccalaureate", ShortExam = "IB",
            Grades = "32 points, with 5 in Higher Level History",
            Note = "Your other two Higher Level subjects can be anything.",
        },
        new()
        {
            Id = 234, CourseId = 23, Exam = "Scottish Highers", ShortExam = "Scottish Highers",
            Grades = "AAABB, with Advanced Higher History at B",
            Note = "You can take your Highers over two years.",
        },
        // Law
        new()
        {
            Id = 241, CourseId = 24, Exam = "A levels", ShortExam = "A levels",
            Grades = "AAB",
            Note = "If you live in a priority area, or have been in care, the offer is ABB.",
        },
        new()
        {
            Id = 242, CourseId = 24, Exam = "BTEC", ShortExam = "BTEC",
            Grades = "DDD",
            Note = "We take the National Extended Diploma in any subject.",
        },
        new()
        {
            Id = 243, CourseId = 24, Exam = "International Baccalaureate", ShortExam = "IB",
            Grades = "34 points",
            Note = "Any subjects count, as long as three are at Higher Level.",
        },
        new()
        {
            Id = 244, CourseId = 24, Exam = "Scottish Highers", ShortExam = "Scottish Highers",
            Grades = "AAAAB",
            Note = "You can take your Highers over two years.",
        },
        // Law with French
        new()
        {
            Id = 251, CourseId = 25, Exam = "A levels", ShortExam = "A levels",
            Grades = "AAB, with an A in French",
            Note = "If you live in a priority area, or have been in care, the offer is ABB, still with an A in French.",
        },
        new()
        {
            Id = 252, CourseId = 25, Exam = "BTEC", ShortExam = "BTEC",
            Grades = "DD, plus an A in A level French",
            Note = "We take the National Diploma in any subject.",
        },
        new()
        {
            Id = 253, CourseId = 25, Exam = "International Baccalaureate", ShortExam = "IB",
            Grades = "34 points, with 6 in Higher Level French",
            Note = "Your other two Higher Level subjects can be anything.",
        },
        new()
        {
            Id = 254, CourseId = 25, Exam = "Scottish Highers", ShortExam = "Scottish Highers",
            Grades = "AAAAB, with Advanced Higher French at A",
            Note = "You can take your Highers over two years.",
        },
        // Marine Biology
        new()
        {
            Id = 261, CourseId = 26, Exam = "A levels", ShortExam = "A levels",
            Grades = "ABB, with a B in Biology",
            Note = "If you live in a priority area, or have been in care, the offer is BBB, still with a B in Biology.",
        },
        new()
        {
            Id = 262, CourseId = 26, Exam = "BTEC", ShortExam = "BTEC",
            Grades = "DD, plus a B in A level Biology",
            Note = "We take the National Diploma in Applied Science.",
        },
        new()
        {
            Id = 263, CourseId = 26, Exam = "International Baccalaureate", ShortExam = "IB",
            Grades = "32 points, with 5 in Higher Level Biology",
            Note = "Your other two Higher Level subjects can be anything.",
        },
        new()
        {
            Id = 264, CourseId = 26, Exam = "Scottish Highers", ShortExam = "Scottish Highers",
            Grades = "AAABB, with Advanced Higher Biology at B",
            Note = "You can take your Highers over two years.",
        },
        // Mathematics
        new()
        {
            Id = 271, CourseId = 27, Exam = "A levels", ShortExam = "A levels",
            Grades = "AAA, with an A in Maths",
            Note = "If you live in a priority area, or have been in care, the offer is AAB, still with an A in Maths.",
        },
        new()
        {
            Id = 272, CourseId = 27, Exam = "BTEC", ShortExam = "BTEC",
            Grades = "D*D, plus an A in A level Maths",
            Note = "We take the National Diploma in Engineering or Applied Science.",
        },
        new()
        {
            Id = 273, CourseId = 27, Exam = "International Baccalaureate", ShortExam = "IB",
            Grades = "36 points, with 6 in Higher Level Maths",
            Note = "Either Maths course is fine, as long as it is at Higher Level.",
        },
        new()
        {
            Id = 274, CourseId = 27, Exam = "Scottish Highers", ShortExam = "Scottish Highers",
            Grades = "AAAAA, with Advanced Higher Maths at A",
            Note = "You can take your Highers over two years.",
        },
        // Mathematics and Computer Science
        new()
        {
            Id = 281, CourseId = 28, Exam = "A levels", ShortExam = "A levels",
            Grades = "AAA, with an A in Maths",
            Note = "If you live in a priority area, or have been in care, the offer is AAB, still with an A in Maths.",
        },
        new()
        {
            Id = 282, CourseId = 28, Exam = "BTEC", ShortExam = "BTEC",
            Grades = "D*D, plus an A in A level Maths",
            Note = "We take the National Diploma in Engineering or Applied Science.",
        },
        new()
        {
            Id = 283, CourseId = 28, Exam = "International Baccalaureate", ShortExam = "IB",
            Grades = "36 points, with 6 in Higher Level Maths",
            Note = "Either Maths course is fine, as long as it is at Higher Level.",
        },
        new()
        {
            Id = 284, CourseId = 28, Exam = "Scottish Highers", ShortExam = "Scottish Highers",
            Grades = "AAAAA, with Advanced Higher Maths at A",
            Note = "You can take your Highers over two years.",
        },
        // Mechanical Engineering
        new()
        {
            Id = 291, CourseId = 29, Exam = "A levels", ShortExam = "A levels",
            Grades = "AAB, with an A in Maths",
            Note = "If you live in a priority area, or have been in care, the offer is ABB, still with an A in Maths.",
        },
        new()
        {
            Id = 292, CourseId = 29, Exam = "BTEC", ShortExam = "BTEC",
            Grades = "DD, plus an A in A level Maths",
            Note = "We take the National Diploma in Engineering.",
        },
        new()
        {
            Id = 293, CourseId = 29, Exam = "International Baccalaureate", ShortExam = "IB",
            Grades = "34 points, with 6 in Higher Level Maths",
            Note = "Either Maths course is fine, as long as it is at Higher Level.",
        },
        new()
        {
            Id = 294, CourseId = 29, Exam = "Scottish Highers", ShortExam = "Scottish Highers",
            Grades = "AAAAB, with Advanced Higher Maths at A",
            Note = "You can take your Highers over two years.",
        },
        // Mental Health Nursing
        new()
        {
            Id = 301, CourseId = 30, Exam = "A levels", ShortExam = "A levels",
            Grades = "BBB",
            Note = "If you live in a priority area, or have been in care, the offer is BBC.",
        },
        new()
        {
            Id = 302, CourseId = 30, Exam = "BTEC", ShortExam = "BTEC",
            Grades = "DMM",
            Note = "We take the National Extended Diploma in Health and Social Care or Applied Science.",
        },
        new()
        {
            Id = 303, CourseId = 30, Exam = "International Baccalaureate", ShortExam = "IB",
            Grades = "30 points",
            Note = "Any subjects count, as long as three are at Higher Level.",
        },
        new()
        {
            Id = 304, CourseId = 30, Exam = "Scottish Highers", ShortExam = "Scottish Highers",
            Grades = "AABBB",
            Note = "You can take your Highers over two years.",
        },
        // Ocean Science
        new()
        {
            Id = 311, CourseId = 31, Exam = "A levels", ShortExam = "A levels",
            Grades = "ABB, with a B in Maths or Physics",
            Note = "If you live in a priority area, or have been in care, the offer is BBB, still with a B in Maths or Physics.",
        },
        new()
        {
            Id = 312, CourseId = 31, Exam = "BTEC", ShortExam = "BTEC",
            Grades = "DD, plus a B in A level Maths or Physics",
            Note = "We take the National Diploma in Applied Science.",
        },
        new()
        {
            Id = 313, CourseId = 31, Exam = "International Baccalaureate", ShortExam = "IB",
            Grades = "32 points, with 5 in Higher Level Maths or Physics",
            Note = "Your other two Higher Level subjects can be anything.",
        },
        new()
        {
            Id = 314, CourseId = 31, Exam = "Scottish Highers", ShortExam = "Scottish Highers",
            Grades = "AAABB, with Advanced Higher Maths or Physics at B",
            Note = "You can take your Highers over two years.",
        },
        // Physics
        new()
        {
            Id = 321, CourseId = 32, Exam = "A levels", ShortExam = "A levels",
            Grades = "AAB, with an A in Maths and in Physics",
            Note = "If you live in a priority area, or have been in care, the offer is ABB, with an A in either Maths or Physics.",
        },
        new()
        {
            Id = 322, CourseId = 32, Exam = "BTEC", ShortExam = "BTEC",
            Grades = "D, plus an A in A level Maths and A level Physics",
            Note = "We take the National Extended Certificate in Engineering or Applied Science.",
        },
        new()
        {
            Id = 323, CourseId = 32, Exam = "International Baccalaureate", ShortExam = "IB",
            Grades = "34 points, with 6 in Higher Level Maths and Physics",
            Note = "Your third Higher Level subject can be anything.",
        },
        new()
        {
            Id = 324, CourseId = 32, Exam = "Scottish Highers", ShortExam = "Scottish Highers",
            Grades = "AAAAB, with Advanced Higher Maths and Physics at A",
            Note = "You can take your Highers over two years.",
        },
        // Physics with Astronomy
        new()
        {
            Id = 331, CourseId = 33, Exam = "A levels", ShortExam = "A levels",
            Grades = "AAA, with an A in Maths and in Physics",
            Note = "If you live in a priority area, or have been in care, the offer is AAB, still with an A in Maths and in Physics.",
        },
        new()
        {
            Id = 332, CourseId = 33, Exam = "BTEC", ShortExam = "BTEC",
            Grades = "D, plus an A in A level Maths and A level Physics",
            Note = "We take the National Extended Certificate in Engineering or Applied Science.",
        },
        new()
        {
            Id = 333, CourseId = 33, Exam = "International Baccalaureate", ShortExam = "IB",
            Grades = "36 points, with 6 in Higher Level Maths and Physics",
            Note = "Your third Higher Level subject can be anything.",
        },
        new()
        {
            Id = 334, CourseId = 33, Exam = "Scottish Highers", ShortExam = "Scottish Highers",
            Grades = "AAAAA, with Advanced Higher Maths and Physics at A",
            Note = "You can take your Highers over two years.",
        },
        // Physiotherapy
        new()
        {
            Id = 341, CourseId = 34, Exam = "A levels", ShortExam = "A levels",
            Grades = "AAB, with an A in Biology",
            Note = "If you live in a priority area, or have been in care, the offer is ABB, still with an A in Biology.",
        },
        new()
        {
            Id = 342, CourseId = 34, Exam = "BTEC", ShortExam = "BTEC",
            Grades = "DD, plus an A in A level Biology",
            Note = "We take the National Diploma in Health and Social Care or Applied Science.",
        },
        new()
        {
            Id = 343, CourseId = 34, Exam = "International Baccalaureate", ShortExam = "IB",
            Grades = "34 points, with 6 in Higher Level Biology",
            Note = "Your other two Higher Level subjects can be anything.",
        },
        new()
        {
            Id = 344, CourseId = 34, Exam = "Scottish Highers", ShortExam = "Scottish Highers",
            Grades = "AAAAB, with Advanced Higher Biology at A",
            Note = "You can take your Highers over two years.",
        },
        // Politics and International Relations
        new()
        {
            Id = 351, CourseId = 35, Exam = "A levels", ShortExam = "A levels",
            Grades = "ABB",
            Note = "If you live in a priority area, or have been in care, the offer is BBB.",
        },
        new()
        {
            Id = 352, CourseId = 35, Exam = "BTEC", ShortExam = "BTEC",
            Grades = "DDM",
            Note = "We take the National Extended Diploma in any subject.",
        },
        new()
        {
            Id = 353, CourseId = 35, Exam = "International Baccalaureate", ShortExam = "IB",
            Grades = "32 points",
            Note = "Any subjects count, as long as three are at Higher Level.",
        },
        new()
        {
            Id = 354, CourseId = 35, Exam = "Scottish Highers", ShortExam = "Scottish Highers",
            Grades = "AAABB",
            Note = "You can take your Highers over two years.",
        },
        // Product Design
        new()
        {
            Id = 361, CourseId = 36, Exam = "A levels", ShortExam = "A levels",
            Grades = "BBC",
            Note = "If you live in a priority area, or have been in care, the offer is BCC.",
        },
        new()
        {
            Id = 362, CourseId = 36, Exam = "BTEC", ShortExam = "BTEC",
            Grades = "MMM",
            Note = "We take the National Extended Diploma in Art and Design.",
        },
        new()
        {
            Id = 363, CourseId = 36, Exam = "International Baccalaureate", ShortExam = "IB",
            Grades = "28 points",
            Note = "Any subjects count, as long as three are at Higher Level.",
        },
        new()
        {
            Id = 364, CourseId = 36, Exam = "Scottish Highers", ShortExam = "Scottish Highers",
            Grades = "ABBBB",
            Note = "You can take your Highers over two years.",
        },
        // Psychology
        new()
        {
            Id = 371, CourseId = 37, Exam = "A levels", ShortExam = "A levels",
            Grades = "AAB",
            Note = "If you live in a priority area, or have been in care, the offer is ABB.",
        },
        new()
        {
            Id = 372, CourseId = 37, Exam = "BTEC", ShortExam = "BTEC",
            Grades = "DDD",
            Note = "We take the National Extended Diploma in any subject.",
        },
        new()
        {
            Id = 373, CourseId = 37, Exam = "International Baccalaureate", ShortExam = "IB",
            Grades = "34 points",
            Note = "Any subjects count, as long as three are at Higher Level.",
        },
        new()
        {
            Id = 374, CourseId = 37, Exam = "Scottish Highers", ShortExam = "Scottish Highers",
            Grades = "AAAAB",
            Note = "You can take your Highers over two years.",
        },
        // Psychology with Criminology
        new()
        {
            Id = 381, CourseId = 38, Exam = "A levels", ShortExam = "A levels",
            Grades = "ABB",
            Note = "If you live in a priority area, or have been in care, the offer is BBB.",
        },
        new()
        {
            Id = 382, CourseId = 38, Exam = "BTEC", ShortExam = "BTEC",
            Grades = "DDM",
            Note = "We take the National Extended Diploma in any subject.",
        },
        new()
        {
            Id = 383, CourseId = 38, Exam = "International Baccalaureate", ShortExam = "IB",
            Grades = "32 points",
            Note = "Any subjects count, as long as three are at Higher Level.",
        },
        new()
        {
            Id = 384, CourseId = 38, Exam = "Scottish Highers", ShortExam = "Scottish Highers",
            Grades = "AAABB",
            Note = "You can take your Highers over two years.",
        },
    ];
}
