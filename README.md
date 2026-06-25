# VendorAuditManagementAPI

## What This API Is

VendorAuditManagementAPI is a small AI-assisted Vendor Audit Management API.

It helps auditors:
1. View seeded vendors and findings.
2. Open a specific vendor and review findings.
3. Generate an AI summary with key findings, suggested risk rating (Low/Medium/High), and reasoning grounded in vendor data.

## What It Is Built With

1. .NET 8 ASP.NET Core Web API
2. JWT bearer authentication (HS256, symmetric key)
3. Local JSON file storage (no database install required)
4. Swagger (OpenAPI) for interactive API testing
5. Ollama local LLM integration with fallback heuristic output

## Local Setup

### Prerequisites

1. .NET 8 SDK
2. Optional for real LLM output: Ollama

### Run From Fresh Clone

1. Clone and open the repo root.
2. Restore and build:

```powershell
dotnet restore src/VendorAuditManagementAPI/VendorAuditManagementAPI.csproj
dotnet build src/VendorAuditManagementAPI/VendorAuditManagementAPI.csproj
```

3. Run the API:

```powershell
dotnet run --project src/VendorAuditManagementAPI/VendorAuditManagementAPI.csproj --urls http://localhost:5080
```

4. Open Swagger:

http://localhost:5080/swagger

### Local Data Behavior

On first run, the app creates and seeds:

`src/VendorAuditManagementAPI/App_Data/vendors.json`

## Ollama Setup (Optional)

1. Install Ollama: https://ollama.com/download
2. Verify install:

```powershell
ollama --version
```

3. Pull model:

```powershell
ollama pull llama3.2:1b
```

4. Confirm model:

```powershell
ollama list
```

Default app config in `src/VendorAuditManagementAPI/appsettings.json`:

```json
"Ollama": {
  "BaseUrl": "http://localhost:11434",
  "Model": "llama3.2:1b"
}
```

If Ollama is unavailable, the API returns deterministic fallback summaries.

## Authentication

All API endpoints require JWT Bearer token.

Required token values:
1. `iss = VendorAuditManagementAPIDemo`
2. `aud = VendorUi`
3. Signed with HS256 using key from `src/VendorAuditManagementAPI/appsettings.json`

## Endpoint List

Base URL: `http://localhost:5080`

1. `GET /api/vendors`
Purpose: List vendors with counts and latest finding date.

2. `GET /api/vendors/{id}`
Purpose: Open one vendor with full findings.

3. `POST /api/vendors`
Purpose: Create a vendor.
Body:

```json
{
  "name": "Skyline Robotics",
  "industry": "Manufacturing",
  "country": "US"
}
```

4. `GET /api/vendors/{id}/ai-summary`
Purpose: Generate summary, key findings, risk rating, and reasoning.

## Quick E2E Flow

1. Call `GET /api/vendors`
2. Pick a vendor `id`
3. Call `GET /api/vendors/{id}`
4. Call `GET /api/vendors/{id}/ai-summary`

## Notes

1. `.gitignore` excludes build output, IDE files, and runtime local data.
2. JSON storage is used for zero-install local execution.
