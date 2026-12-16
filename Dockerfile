# Steg 1: bygg appen med .NET SDK
FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src
COPY SimpleAuctions/SimpleAuctions.csproj SimpleAuctions/
RUN dotnet restore SimpleAuctions/SimpleAuctions.csproj
COPY SimpleAuctions/ SimpleAuctions/
RUN dotnet publish SimpleAuctions/SimpleAuctions.csproj -c Release -o /app --no-restore

# Steg 2: kör appen i en mindre image utan SDK
FROM mcr.microsoft.com/dotnet/aspnet:10.0
WORKDIR /app
COPY --from=build /app .
ENV ASPNETCORE_HTTP_PORTS=8080
EXPOSE 8080
USER $APP_UID
ENTRYPOINT ["dotnet", "SimpleAuctions.dll"]