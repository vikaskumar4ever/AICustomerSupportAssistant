# AI Customer Support Assistant

Day 3: .NET 10, Clean Architecture and Azure OpenAI tool calling.

## Architecture
```mermaid
flowchart TD
 W[Web API] --> A[Application ports]
 W --> I[Infrastructure]
 I --> A
 A --> D[Domain]
 I --> O[Azure OpenAI]
 I --> S[Demo support data]
```

## Tool calling flow
```mermaid
sequenceDiagram
 Client->>API: Question and demo API key
 API->>Azure: Messages and tool schemas
 Azure->>API: Tool call
 API->>Data: Customer-scoped lookup
 Data-->>API: Record or not found
 API->>Azure: Tool result
 Azure-->>API: Final answer
 API-->>Client: JSON response
```

## Setup
Install .NET 10. Configure environment variables AzureOpenAI__ChatUrl (full chat completions URL including deployment and API version), AzureOpenAI__Key and Support__DemoKey. Never commit secrets.

```sh
dotnet run --project WebApi --urls http://localhost:5000
dotnet test Tests/Tests.csproj
curl http://localhost:5000/api/support/ask -H "Content-Type: application/json" -H "X-Api-Key: $Support__DemoKey" -d '{"question":"Where is order ORD-100?"}'
```

Demo customer: demo; order ORD-100 (Shipped); booking BK-100 (Confirmed). Tools: get_customer, get_order, get_booking.

## Sample response
![Illustrative response](docs/images/sample-response.svg)

This is a mock image, not a live execution.

## Limitations
Demo API-key authentication uses a single synthetic customer. Production needs JWT identity mapping, tenant authorization, rate limiting, persistent storage, telemetry and stronger tool argument validation. Tool calls are limited to five rounds. Unit tests cover demo data access. CI configuration is included; build, tests and live Azure integration are not verified here.

## Swagger UI
Run locally with `ASPNETCORE_ENVIRONMENT=Development dotnet run --project WebApi --urls http://localhost:5000` and open http://localhost:5000/swagger. Swagger is enabled only in Development.
Use Authorize to enter the configured demo X-Api-Key. JWT is not yet implemented.
