# Build from the repository root:
#   docker build -f src/NovaCore.Gateway.Yarp/Dockerfile --secret id=nuget_token,env=NUGET_TOKEN .
FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /app

COPY ["Directory.Build.props", "Directory.Packages.props", "global.json", "nuget.config", "./"]
COPY ["src/NovaCore.Gateway.Yarp/NovaCore.Gateway.Yarp.csproj", "src/NovaCore.Gateway.Yarp/"]

# The feed credential only exists during this step and is never stored in a layer
RUN --mount=type=secret,id=nuget_token \
    env "NuGetPackageSourceCredentials_github-nova=Username=docker;Password=$(cat /run/secrets/nuget_token)" \
    dotnet restore "src/NovaCore.Gateway.Yarp/NovaCore.Gateway.Yarp.csproj"

COPY src/ src/

RUN dotnet publish "src/NovaCore.Gateway.Yarp/NovaCore.Gateway.Yarp.csproj" -c Release -o /app/publish --no-restore

FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS runtime
WORKDIR /app

COPY --from=build /app/publish .

USER $APP_UID

EXPOSE 8080

ENTRYPOINT ["dotnet", "NovaCore.Gateway.Yarp.dll"]
