# Decisions

| Date | Decision | Why |
|---|---|---|
| 19 December 2026 | Razor Pages, not React | Each page needs its own HTML, title and description before any script runs, because the migration checks compare them |
| 19 December 2026 | SQL Server in Docker, tested for real | Tests against a stand-in database could pass while SQL Server fails |
| 19 December 2026 | Course content lives in C# and reaches the database through migrations | Every change to the content is in the git history |
| 19 December 2026 | The database password is in the repository | It only opens an invented catalogue on a port that other machines cannot reach. A hosted database will need a secret one |
| 19 December 2026 | Links to unbuilt pages use their final addresses | They return 404 until the page exists, then work with no edit |
