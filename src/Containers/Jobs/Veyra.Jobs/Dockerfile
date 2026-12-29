# syntax=docker/dockerfile:1
FROM mcr.microsoft.com/dotnet/sdk:11.0.101 AS build
WORKDIR /workspace
COPY global.json Directory.Build.props Directory.Packages.props nuget.config .editorconfig stylecop.json ./
COPY src/Containers/Jobs/Veyra.Jobs/Veyra.Jobs.csproj src/Containers/Jobs/Veyra.Jobs/
COPY src/Containers/Aspire/Defaults/Veyra.ServiceDefaults/Veyra.ServiceDefaults.csproj src/Containers/Aspire/Defaults/Veyra.ServiceDefaults/
COPY src/Core/Veyra.Application/Veyra.Application.csproj src/Core/Veyra.Application/
COPY src/Core/Veyra.Domain/Veyra.Domain.csproj src/Core/Veyra.Domain/
COPY src/Core/Veyra.IntegrationEvents/Veyra.IntegrationEvents.csproj src/Core/Veyra.IntegrationEvents/
COPY src/Infrastructure/Veyra.Infrastructure/Veyra.Infrastructure.csproj src/Infrastructure/Veyra.Infrastructure/
COPY src/Infrastructure/Veyra.Persistence.EntityFrameworkCore/Veyra.Persistence.EntityFrameworkCore.csproj src/Infrastructure/Veyra.Persistence.EntityFrameworkCore/
RUN --mount=type=secret,id=pivot_credentials,env=NuGetPackageSourceCredentials_pivot \
    dotnet restore "src/Containers/Jobs/Veyra.Jobs/Veyra.Jobs.csproj"
COPY src/ src/
RUN dotnet publish "src/Containers/Jobs/Veyra.Jobs/Veyra.Jobs.csproj" \
    --configuration Release --no-restore \
    --output /app/publish /p:UseAppHost=false

FROM mcr.microsoft.com/dotnet/aspnet:11.0.1
WORKDIR /app
COPY --from=build /app/publish .
USER $APP_UID
ENTRYPOINT ["dotnet", "Veyra.Jobs.dll"]
