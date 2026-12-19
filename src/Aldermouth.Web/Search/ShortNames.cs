namespace Aldermouth.Web.Search;

/// <summary>What people type, and what it stands for.</summary>
public static class ShortNames
{
    /// <summary>Phrases come before single words, so "comp sci" is read whole.</summary>
    public static readonly (string Short, string Full)[] All =
    [
        ("computer sci", "computer science"),
        ("comp science", "computer science"),
        ("comp sci", "computer science"),
        ("mech eng", "mechanical engineering"),
        ("civ eng", "civil engineering"),
        ("eng lit", "english literature"),
        ("pol sci", "politics"),
        ("software engineering", "programming"),
        ("software engineer", "programming"),
        ("criminal psychology", "psychology criminology"),
        ("compsci", "computer science"),
        ("cs", "computer science"),
        ("coding", "programming"),
        ("coder", "programming"),
        ("programmer", "programming"),
        ("developer", "programming"),
        ("engineer", "engineering"),
        ("eee", "electrical electronic engineering"),
        ("ai", "artificial intelligence"),
        ("ml", "machine learning"),
        ("maths", "mathematics"),
        ("math", "mathematics"),
        ("physio", "physiotherapy"),
        ("nurse", "nursing"),
        ("lawyer", "law"),
        ("solicitor", "law"),
        ("accountant", "accounting"),
        ("hacking", "cyber security"),
        ("hacker", "cyber security"),
        ("flooding", "flood"),
    ];
}
