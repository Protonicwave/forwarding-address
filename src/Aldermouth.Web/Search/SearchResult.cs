using Aldermouth.Web.Data;

namespace Aldermouth.Web.Search;

/// <param name="Found">The courses, best match first.</param>
/// <param name="Read">The words that were searched for.</param>
/// <param name="Changed">Whether those differ from what was typed, not counting words left out.</param>
/// <param name="LeftOut">Words that no course mentions, even allowing for a typing mistake.</param>
public record SearchResult(List<Course> Found, string Read, bool Changed, List<string> LeftOut);
