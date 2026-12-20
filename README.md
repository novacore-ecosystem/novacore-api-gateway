# novacore-api-gateway

API gateway implementations of NovaCore. Each implementation is a project under `src/`.

## Place in NovaCore
**Serves:** the single entry point for all frontends and public widgets: routing by prefix, token validation, CORS, realtime hubs and one documentation page.
**Does not own:** any business logic; services own their data and rules.
**Used by:** every frontend app.

| Project | What |
|---|---|
| `src/NovaCore.Gateway.Yarp` | YARP reverse proxy: prefix routing, token validation, CORS, hubs, one documentation page |

Run locally: `dotnet run --project src/NovaCore.Gateway.Yarp` (port 5000, `/swagger` lists every service).
Services are configured in `appsettings.json` under `Gateway:Services`; adding one needs no code.

## Pointing at real services
`appsettings.Development.json` (tracked) targets `localhost` ports. To reach services that run elsewhere (for example on the VPS) put `Gateway:Services:<name>:Url` overrides in the git-ignored `appsettings.Development.secret.json`; they win over the tracked file. Nothing machine-specific belongs in tracked files.

## Tasks
Open and done work is tracked in `Tasks/README.md`.
