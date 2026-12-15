# novacore-api-gateway

API gateway implementations of NovaCore. Each implementation is a project under `src/`.

| Project | What |
|---|---|
| `src/NovaCore.Gateway.Yarp` | YARP reverse proxy: prefix routing, token validation, CORS, hubs, one documentation page |

Run locally: `dotnet run --project src/NovaCore.Gateway.Yarp` (port 5000, `/swagger` lists every service).
Services are configured in `appsettings.json` under `Gateway:Services`; adding one needs no code.
