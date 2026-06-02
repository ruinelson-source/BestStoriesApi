# BestStoriesApi

Simple ASP.NET Core Web API for retrieve the details of the best
'n' stories from the Hacker News API.

Run:

```bash
dotnet run --project BestStoriesApi.csproj
```

Call example (after app starts):

```bash
curl "http://localhost:5000/api/beststoriesdetails?n=5"
```

Browser (copy and paste url):

```bash
"http://localhost:5000/api/beststoriesdetails?n=5"
```

## Future Enhancements or Changes

* Implement resilience using Polly
* Unit Tests
* Review of log information to improve performance and safe resources