FROM mcr.microsoft.com/dotnet/sdk:9.0 AS build
WORKDIR /src

COPY EncodeChallenge.sln ./
COPY Directory.Build.props ./
COPY src/Core/Domain/Domain.csproj src/Core/Domain/
COPY src/Core/Application/Application.csproj src/Core/Application/
COPY src/Infrastructure/Persistence/Persistence.csproj src/Infrastructure/Persistence/
COPY src/Infrastructure/Identity/Identity.csproj src/Infrastructure/Identity/
COPY src/Presentation/WebApi/WebApi.csproj src/Presentation/WebApi/
COPY tests/Application.Tests/Application.Tests.csproj tests/Application.Tests/
COPY tests/IntegrationTests/IntegrationTests.csproj tests/IntegrationTests/

RUN dotnet restore EncodeChallenge.sln

COPY . .
RUN dotnet publish src/Presentation/WebApi/WebApi.csproj -c Release -o /app/publish --no-restore

FROM mcr.microsoft.com/dotnet/aspnet:9.0 AS runtime
WORKDIR /app
COPY --from=build /app/publish .
EXPOSE 8080
ENTRYPOINT ["dotnet", "WebApi.dll"]
