# Build context: solution root.  docker build -f src/SalesInventory.Web/Dockerfile -t salesinventory-web .

# ---- Stage 1: build & publish ----
FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src
COPY src/SalesInventory.Web/SalesInventory.Web.csproj src/SalesInventory.Web/
RUN dotnet restore src/SalesInventory.Web/SalesInventory.Web.csproj
COPY src/SalesInventory.Web/ src/SalesInventory.Web/
RUN dotnet publish src/SalesInventory.Web/SalesInventory.Web.csproj -c Release -o /app/publish --no-restore /p:UseAppHost=false

# ---- Stage 2: runtime only ----
FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS final
WORKDIR /app
COPY --from=build /app/publish .
USER $APP_UID
ENV ASPNETCORE_URLS=http://+:8080 \
    ASPNETCORE_ENVIRONMENT=Production
EXPOSE 8080
ENTRYPOINT ["dotnet", "SalesInventory.Web.dll"]
