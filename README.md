# Forwarding Address

Replacing an old university website without breaking its links.

The university is invented. Work has just started, and AI is helping to design and build it. So far there is the old site, in PHP with deliberate faults, and the new site's home, search and course pages, in C#. Both read the same SQL Server database.

## Run it

You need the .NET 10 SDK and Docker. The tests also need Chrome.

```
docker compose up -d --build --wait
dotnet tool restore
dotnet ef database update --project src/Aldermouth.Web
dotnet run --project src/Aldermouth.Web
```

Open http://localhost:5271. Every page of the old site has now moved. The new app passes any address it does not know to the old site, which is at http://localhost:5272. Run the tests with `dotnet test`.

The main choices are in [docs/decisions.md](docs/decisions.md), and how well search works is in [docs/search-scores.md](docs/search-scores.md).
