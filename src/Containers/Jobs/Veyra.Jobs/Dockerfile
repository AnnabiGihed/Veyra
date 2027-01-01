# syntax=docker/dockerfile:1
# mcr.microsoft.com/dotnet/sdk:11.0.101
FROM mcr.microsoft.com/dotnet/sdk@sha256:6a14ece77c00a311b43289dd63ba7ae5aec70242374648fb9c32e629a1434f7d AS build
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

# mcr.microsoft.com/dotnet/aspnet:11.0.1-resolute-chiseled-extra (ICU and time-zone data, no shell, no package manager)
FROM mcr.microsoft.com/dotnet/aspnet@sha256:d593c0a912867bbc887bc558ac2dce9bee7d78a37d9be693bec77e45a8a00d33
WORKDIR /app
COPY --from=build /app/publish .
# The non-root "app" user of the image (uid 1654); the secret files belong to it.
USER 1654
ENTRYPOINT ["dotnet", "Veyra.Jobs.dll"]
