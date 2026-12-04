# Build context: solution root.  docker build -f src/SalesInventory.API/Dockerfile -t salesinventory-api .

# ---- Stage 1: build & publish with the full SDK ----
FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src
# Restore first (cached layer as long as project files do not change).
COPY src/SalesInventory.Domain/SalesInventory.Domain.csproj src/SalesInventory.Domain/
COPY src/SalesInventory.Application/SalesInventory.Application.csproj src/SalesInventory.Application/
COPY src/SalesInventory.Infrastructure/SalesInventory.Infrastructure.csproj src/SalesInventory.Infrastructure/
COPY src/SalesInventory.API/SalesInventory.API.csproj src/SalesInventory.API/
RUN dotnet restore src/SalesInventory.API/SalesInventory.API.csproj
# Then the sources of the four API-side projects only.
COPY src/SalesInventory.Domain/ src/SalesInventory.Domain/
COPY src/SalesInventory.Application/ src/SalesInventory.Application/
COPY src/SalesInventory.Infrastructure/ src/SalesInventory.Infrastructure/
COPY src/SalesInventory.API/ src/SalesInventory.API/
RUN dotnet publish src/SalesInventory.API/SalesInventory.API.csproj -c Release -o /app/publish --no-restore /p:UseAppHost=false

# ---- Stage 2: small runtime image (no SDK, no source code) ----
FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS final
WORKDIR /app
COPY --from=build /app/publish .
# Writable folders for the non-root user: uploaded images and log files.
RUN mkdir -p /app/wwwroot/uploads/products /app/logs && chown -R $APP_UID /app/wwwroot/uploads /app/logs
USER $APP_UID
ENV ASPNETCORE_URLS=http://+:8080 \
    ASPNETCORE_ENVIRONMENT=Production
EXPOSE 8080
ENTRYPOINT ["dotnet", "SalesInventory.API.dll"]
