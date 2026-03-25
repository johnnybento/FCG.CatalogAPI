FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src
COPY ["src/FGC.CatalogAPI.Domain/FGC.CatalogAPI.Domain.csproj", "src/FGC.CatalogAPI.Domain/"]
COPY ["src/FGC.CatalogAPI.Application/FGC.CatalogAPI.Application.csproj", "src/FGC.CatalogAPI.Application/"]
COPY ["src/FGC.CatalogAPI.Infrastructure/FGC.CatalogAPI.Infrastructure.csproj", "src/FGC.CatalogAPI.Infrastructure/"]
COPY ["src/FGC.CatalogAPI.API/FGC.CatalogAPI.API.csproj", "src/FGC.CatalogAPI.API/"]
RUN dotnet restore "src/FGC.CatalogAPI.API/FGC.CatalogAPI.API.csproj"
COPY src/ ./src/
RUN dotnet publish "src/FGC.CatalogAPI.API/FGC.CatalogAPI.API.csproj" -c Release -o /app/publish --no-restore /p:UseAppHost=false

FROM mcr.microsoft.com/dotnet/aspnet:8.0
WORKDIR /app
EXPOSE 8080
ENV ASPNETCORE_URLS=http://+:8080
COPY --from=build /app/publish .
ENTRYPOINT ["dotnet", "FGC.CatalogAPI.API.dll"]
