# Search scores

A search scores a point when its first result is a course the person wanted. The queries are in `tools/SearchScores/Queries.cs`. AI wrote them, so they are a guess at what applicants type, not a record of it.

Measured on 19 December 2026:

| Search | Practice queries | Held-back queries |
|---|---|---|
| Old site | 3 of 40 | 3 of 40 |
| New site, before tuning | 34 of 40 | 33 of 40 |
| New site, after tuning | 40 of 40 | 33 of 40 |

Tuning added short names for the practice queries that failed. It did not help the held-back ones, so 33 of 40 is the fair figure for the new site. The gain over the old site comes from correcting typing mistakes, matching part of a name, and the first list of short names.

To measure again, with the old site running:

```
dotnet run --project tools/SearchScores
```
