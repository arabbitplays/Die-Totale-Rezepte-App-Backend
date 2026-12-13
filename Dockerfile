# syntax=docker/dockerfile:1

FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src

COPY src/DtraBackend/DtraBackend.csproj src/DtraBackend/
RUN dotnet restore src/DtraBackend/DtraBackend.csproj

COPY src/DtraBackend/ src/DtraBackend/
RUN dotnet publish src/DtraBackend/DtraBackend.csproj \
    --configuration Release \
    --output /app/publish \
    --no-restore \
    /p:UseAppHost=false

FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS final
WORKDIR /app

COPY --from=build /app/publish .

ENV ASPNETCORE_URLS=http://+:8081
EXPOSE 8081

USER $APP_UID
ENTRYPOINT ["dotnet", "DtraBackend.dll"]
