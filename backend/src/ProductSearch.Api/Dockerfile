FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src

COPY src/ProductSearch.Domain/*.csproj src/ProductSearch.Domain/
COPY src/ProductSearch.Application/*.csproj src/ProductSearch.Application/
COPY src/ProductSearch.Infrastructure/*.csproj src/ProductSearch.Infrastructure/
COPY src/ProductSearch.Api/*.csproj src/ProductSearch.Api/
COPY tests/ProductSearch.UnitTests/*.csproj tests/ProductSearch.UnitTests/
COPY tests/ProductSearch.IntegrationTests/*.csproj tests/ProductSearch.IntegrationTests/
RUN dotnet restore src/ProductSearch.Api/ProductSearch.Api.csproj

COPY src/ src/
RUN dotnet publish src/ProductSearch.Api/ProductSearch.Api.csproj -c Release -o /app --no-restore

FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS runtime
WORKDIR /app
COPY --from=build /app .

ENV ASPNETCORE_URLS=http://+:8080
EXPOSE 8080

ENTRYPOINT ["dotnet", "ProductSearch.Api.dll"]
