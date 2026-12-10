# E-Commerce Flux Analyzer

Console application (C# / .NET 8) that collects data from several regional warehouses (Paris, Lyon, Bordeaux, Lille), a central product catalog and a carrier directory, then analyzes it with LINQ.

Remote services are simulated with random delays and failures to practice resilient asynchronous programming.

## Features (planned)

- Parallel data collection with `async`/`await` and `Task.WhenAll`
- Global timeout and manual cancellation from the keyboard (`CancellationTokenSource`)
- Isolation and logging of failing sources (unavailable service, corrupted data, inconsistent stock)
- LINQ analyses: enriched orders, combinable filters, sorting, statistics, top products, anomalies
- Batch order processing with business validation
- Carrier race with `Task.WhenAny` (first valid quote wins)

## Project structure

| Folder | Content |
|---|---|
| `Models/` | Domain entities (`Order`, `Product`, `Warehouse`, `Carrier`) |
| `Models/ViewModels/` | Display and analysis models (enriched order, statistics, filters...) |
| `Exceptions/` | Custom network and business exceptions |
| `Data/` | Source interfaces and simulated remote services |
| `Services/` | Collection, analysis and processing logic |
| `UI/` | Console display and interactive menu |
| `docs/` | AI usage log and experience report |

## Run

Requires the [.NET 8 SDK](https://dotnet.microsoft.com/download/dotnet/8.0).

```bash
dotnet build
dotnet run
```

## AI usage

AI assistance is documented in [docs/AI_LOG.md](docs/AI_LOG.md).
