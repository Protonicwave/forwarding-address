# Decisions

| Date | Decision | Why |
|---|---|---|
| 19 December 2026 | Razor Pages, not React | Each page needs its own HTML, title and description before any script runs, because the migration checks compare them |
| 19 December 2026 | SQL Server in Docker, tested for real | Tests against a stand-in database could pass while SQL Server fails |
| 19 December 2026 | Course content lives in C# and reaches the database through migrations | Every change to the content is in the git history |
| 19 December 2026 | The database password is in the repository | It only opens an invented catalogue on a port that other machines cannot reach. A hosted database will need a secret one |
| 19 December 2026 | Links to unbuilt pages use their final addresses | They return 404 until the page exists, then work with no edit |
| 19 December 2026 | The old site has its own tables in the shared database | They hold the abbreviated wording of 2006. A course joins the new tables when it moves, and the old ones go when the old site does |
| 19 December 2026 | Each old course answers at two addresses, `/course.php?id=214` and `/courses/computer-science` | The move has to keep the good address and forward the ugly one |
| 19 December 2026 | The old site's faults are in its design, not its security | Queries use parameters and output is escaped, because the site will be public |
| 19 December 2026 | `old-site/baseline.json` records every old address before anything moves | A check written from the new site cannot notice a page that nobody listed. It also records headings, because 78 pages share the title "Course Details" |
| 19 December 2026 | The baseline is made by `dotnet run --project tools/Baseline` and only changes when the old site does | Recording it again to make a failing check pass would hide the loss it exists to show |
| 19 December 2026 | The new app sits in front and passes on whatever it has no page for, using YARP's forwarder | One address serves both sites, so a page can move without its visitors noticing. YARP's route files are not needed for a single old site |
| 19 December 2026 | Every course page moved together | The section is then finished, and all the numbered addresses forward. A test checks that names, lengths and grades match the old site |
| 19 December 2026 | Ceramics is a page of its own, not a row in `Courses` | It is the only closed course, and has no offer or modules to show |
| 19 December 2026 | Search reads all the courses and scores them in C# | There are only 38, and typing mistakes are easier to score and test in C# than in SQL |
| 19 December 2026 | Search is scored on two sets of queries, and only one may be used to improve it | A score on queries the search was tuned for would flatter it. The results are in [search-scores.md](search-scores.md) |
| 19 December 2026 | Old department pages forward to the course list for their subject | The department pages only listed courses |
| 19 December 2026 | The subject menu has a Show button instead of acting on every change | On Windows, arrow keys change a closed menu one step at a time, so a keyboard user would be sent to the first subject they passed |
| 20 December 2026 | The old site stays running after its last page moved | It answers for addresses the new site does not know |
| 20 December 2026 | The home page does not yet say that bad releases are stopped | The release checks are not built, so it would not be true |
