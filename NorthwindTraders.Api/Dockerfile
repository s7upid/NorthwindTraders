# Build from the repository root (so NorthwindTraders.Data is available):
#   docker compose build
FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src

COPY NorthwindTraders.Data/ NorthwindTraders.Data/
COPY NorthwindTraders.Api/ NorthwindTraders.Api/
COPY Database/ Database/

RUN dotnet restore NorthwindTraders.Api/NorthwindTraders.Api.csproj \
    && dotnet publish NorthwindTraders.Api/NorthwindTraders.Api.csproj -c Release -o /app/publish

FROM mcr.microsoft.com/dotnet/aspnet:10.0
WORKDIR /app
COPY --from=build /app/publish .
ENV ASPNETCORE_URLS=http://0.0.0.0:5249
EXPOSE 5249
ENTRYPOINT ["dotnet", "NorthwindTraders.Api.dll"]
