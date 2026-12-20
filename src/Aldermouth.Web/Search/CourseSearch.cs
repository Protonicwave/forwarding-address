using System.Text.RegularExpressions;
using Aldermouth.Web.Data;

namespace Aldermouth.Web.Search;

/// <summary>Finds courses by name, subject or search term, allowing for short names and typing mistakes.</summary>
public partial class CourseSearch
{
    private static readonly HashSet<string> Ignored =
        [.. "a an and the of in with for to degree degrees course courses ba bsc beng meng mphys llb hons".Split(' ')];

    private readonly List<Entry> entries;
    private readonly HashSet<string> vocabulary;

    /// <summary>Every word a typing mistake could have been meant as.</summary>
    private readonly List<string> correctWords;

    public CourseSearch(IEnumerable<Course> courses, IEnumerable<Subject> subjects)
    {
        var subjectNames = subjects.ToDictionary(subject => subject.Id, subject => subject.Name);
        entries =
        [
            .. courses.Select(course =>
            {
                var name = Meaningful(course.Name);
                return new Entry(course, name, [.. name, .. Meaningful(subjectNames[course.Subject]), .. Words(course.SearchTerms)]);
            }),
        ];
        vocabulary = [.. entries.SelectMany(entry => entry.Words)];
        correctWords = [.. vocabulary, .. ShortNames.All.Select(name => name.Short).Where(name => !name.Contains(' '))];
    }

    /// <param name="exactly">Search for the words as typed, with no short names or corrections.</param>
    public SearchResult Find(string query, bool exactly)
    {
        var typed = Words(query);
        var leftOut = new List<string>();
        var read = Meaningful(query);

        if (!exactly)
        {
            var corrected = new List<string>();
            foreach (var word in WithFullNames(typed))
            {
                if (Correct(word) is { } correct)
                {
                    corrected.Add(correct);
                }
                else
                {
                    leftOut.Add(word);
                }
            }

            // A corrected word can itself be a short name, as when "compsi" becomes "compsci".
            read = WithFullNames(corrected);
        }

        read = [.. read.Distinct()];
        var found = entries
            .Where(entry => read.Count > 0 && read.All(word => Matches(word, entry.Words)))
            .OrderByDescending(entry => read.Count(word => Matches(word, entry.Name)))
            .ThenBy(entry => entry.Name.Count)
            .ThenBy(entry => entry.Course.Name, StringComparer.Ordinal)
            .Select(entry => entry.Course)
            .ToList();
        var asTyped = Meaningful(query).Except(leftOut);
        return new SearchResult(found, string.Join(' ', read), !read.SequenceEqual(asTyped), leftOut);
    }

    private static List<string> Words(string text) =>
        [.. Word().Matches(text.ToLowerInvariant()).Select(match => match.Value)];

    private static List<string> Meaningful(string text) =>
        [.. Words(text).Where(word => !Ignored.Contains(word))];

    private static List<string> WithFullNames(IEnumerable<string> words)
    {
        // The spaces at each end let a short name match whole words only.
        var text = $" {string.Join(' ', words)} ";
        foreach (var (shortName, full) in ShortNames.All)
        {
            text = text.Replace($" {shortName} ", $" {full} ");
        }

        return Meaningful(text);
    }

    /// <summary>A whole word beats the start of one, so "art" does not find "artificial".</summary>
    private bool Matches(string word, IReadOnlyCollection<string> words) =>
        words.Contains(word)
        || (!vocabulary.Contains(word) && word.Length > 2 && words.Any(other => other.StartsWith(word, StringComparison.Ordinal)));

    private string? Correct(string word)
    {
        if (Matches(word, vocabulary))
        {
            return word;
        }

        var allowed = word.Length switch { > 6 => 2, > 3 => 1, _ => 0 };
        return correctWords
            .Where(correct => Math.Abs(correct.Length - word.Length) <= allowed)
            .Select(correct => (Word: correct, Slips: Slips(word, correct)))
            .Where(candidate => candidate.Slips <= allowed)
            .OrderBy(candidate => candidate.Slips)
            .Select(candidate => candidate.Word)
            .FirstOrDefault();
    }

    /// <summary>How many letters must be added, dropped, changed or swapped with a neighbour to turn one word into the other.</summary>
    private static int Slips(string from, string to)
    {
        // slips[i, j] compares the first i letters of one word with the first j of the other.
        var slips = new int[from.Length + 1, to.Length + 1];
        for (var i = 0; i <= from.Length; i++)
        {
            for (var j = 0; j <= to.Length; j++)
            {
                if (i == 0 || j == 0)
                {
                    slips[i, j] = i + j;
                    continue;
                }

                var changed = from[i - 1] == to[j - 1] ? 0 : 1;
                slips[i, j] = Math.Min(Math.Min(slips[i - 1, j], slips[i, j - 1]) + 1, slips[i - 1, j - 1] + changed);
                if (i > 1 && j > 1 && from[i - 1] == to[j - 2] && from[i - 2] == to[j - 1])
                {
                    slips[i, j] = Math.Min(slips[i, j], slips[i - 2, j - 2] + 1);
                }
            }
        }

        return slips[from.Length, to.Length];
    }

    [GeneratedRegex("[a-z0-9]+")]
    private static partial Regex Word();

    private record Entry(Course Course, List<string> Name, List<string> Words);
}
