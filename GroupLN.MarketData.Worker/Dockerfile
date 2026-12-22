# ── Build ────────────────────────────────────────────────────────────────
FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src

COPY GroupLN.MarketData.Worker/GroupLN.MarketData.Worker.csproj GroupLN.MarketData.Worker/
COPY GroupLN.MarketData.Core/GroupLN.MarketData.Core.csproj GroupLN.MarketData.Core/
COPY GroupLN.MarketData.Infrastructure/GroupLN.MarketData.Infrastructure.csproj GroupLN.MarketData.Infrastructure/
COPY GroupLN.MarketData.Persistence/GroupLN.MarketData.Persistence.csproj GroupLN.MarketData.Persistence/
RUN dotnet restore GroupLN.MarketData.Worker/GroupLN.MarketData.Worker.csproj -r linux-x64

COPY GroupLN.MarketData.Worker/ GroupLN.MarketData.Worker/
COPY GroupLN.MarketData.Core/ GroupLN.MarketData.Core/
COPY GroupLN.MarketData.Infrastructure/ GroupLN.MarketData.Infrastructure/
COPY GroupLN.MarketData.Persistence/ GroupLN.MarketData.Persistence/

RUN dotnet publish GroupLN.MarketData.Worker/GroupLN.MarketData.Worker.csproj -c Release -r linux-x64 --self-contained true -o /app --no-restore

# ── Runtime — Playwright-image met Chromium + alle Linux-dependencies ────
# Tag moet overeenkomen met de Microsoft.Playwright NuGet-versie (1.49.0).
FROM mcr.microsoft.com/playwright/dotnet:v1.49.0-noble AS final
WORKDIR /app
COPY --from=build /app .

ENV ASPNETCORE_ENVIRONMENT=Production
ENV ASPNETCORE_URLS=http://+:8080
EXPOSE 8080

# Self-contained: de .NET-runtime zit in /app, los van de .NET-versie in het Playwright-image.
ENTRYPOINT ["./GroupLN.MarketData.Worker"]
