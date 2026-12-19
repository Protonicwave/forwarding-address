# Forwarding Address

Replacing an old university website without breaking its links.

The university is invented. Work has just started, and AI is helping to design and build it. So far there is the old site, in PHP with deliberate faults, and the new site's search and course pages, in C#. Both read the same SQL Server database.

## Run it

You need the .NET 10 SDK and Docker. The tests also need Chrome.

```
docker compose up -d --build --wait
dotnet tool restore
dotnet ef database update --project src/Aldermouth.Web
dotnet run --project src/Aldermouth.Web
```

Open http://localhost:5271. The new app answers for the pages that have moved, such as http://localhost:5271/courses, and passes everything else to the old site. Run the tests with `dotnet test`.

The main choices are in [docs/decisions.md](docs/decisions.md), and how well search works is in [docs/search-scores.md](docs/search-scores.md).
