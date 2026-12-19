# Forwarding Address

Replacing an old university website without breaking its links.

The university is invented. Work has just started, and AI is helping to design and build it. So far there is the old site, in PHP with deliberate faults, and one page of the new site, in C#. Both read the same SQL Server database.

## Run it

You need the .NET 10 SDK and Docker. The tests also need Chrome.

```
docker compose up -d --build --wait
dotnet tool restore
dotnet ef database update --project src/Aldermouth.Web
dotnet run --project src/Aldermouth.Web
```

The old site is at http://localhost:5272 and the new page at http://localhost:5271/courses/computer-science. Run the tests with `dotnet test`.

The main choices are in [docs/decisions.md](docs/decisions.md).
