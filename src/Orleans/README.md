# Orleans Hosting Extensions

[![NuGet Version](https://img.shields.io/nuget/v/Escendit.Extensions.Hosting.Orleans.svg)](https://www.nuget.org/packages/Escendit.Extensions.Hosting.Orleans)

Simplified hosting extensions for [Microsoft Orleans](https://learn.microsoft.com/en-us/dotnet/orleans/).

## Features

- **Silo & Client configuration** with opinionated defaults.
- **Clustering:** ADO.NET, Redis, and Kubernetes.
- **Persistence:** ADO.NET.
- **Reminders:** ADO.NET, Redis.
- **Streaming:** NATS.
- **Event Sourcing** defaults.
- **Telemetry:** Automatic OpenTelemetry integration for Orleans.

## Usage

```csharp
var builder = Host.CreateApplicationBuilder(args);

builder.AddOrleansServerRuntime(); // Configures Silo with defaults
// OR
builder.AddOrleansClientRuntime(); // Configures Client with defaults

var app = builder.Build();
app.Run();
```

## Configuration

- `Hosting`: Set to `Kubernetes` for Kubernetes hosting.
- `ClusterOptions`: Binds to `ClusterOptions` for Orleans.

### ADO.NET connection validation

The ADO.NET extensions (`AddAdoNetServerClustering`, `AddAdoNetClientClustering`, `AddAdoNetReminders`,
`AddAdoNetStorage`, `AddAdoNetStorageAsDefault`) read their connection strings from the `ConnectionStrings`
section and validate them using `Microsoft.Extensions.Options` (data annotations plus a connection string
format check) with `ValidateOnStart()`. A missing, empty or malformed connection string, or an empty provider
invariant, causes an `OptionsValidationException` when the host starts, instead of a failure at first use.
