# syntax=docker/dockerfile:1
# mcr.microsoft.com/dotnet/sdk:11.0.101
FROM mcr.microsoft.com/dotnet/sdk@sha256:6a14ece77c00a311b43289dd63ba7ae5aec70242374648fb9c32e629a1434f7d AS build
WORKDIR /workspace
COPY global.json Directory.Build.props Directory.Packages.props nuget.config .editorconfig stylecop.json ./
COPY src/Containers/UI/Hosting/Veyra.Web/Veyra.Web.csproj src/Containers/UI/Hosting/Veyra.Web/
COPY src/Containers/Aspire/Defaults/Veyra.ServiceDefaults/Veyra.ServiceDefaults.csproj src/Containers/Aspire/Defaults/Veyra.ServiceDefaults/
COPY src/Containers/UI/Core/Veyra.ViewModels/Veyra.ViewModels.csproj src/Containers/UI/Core/Veyra.ViewModels/
COPY src/Containers/UI/Core/Veyra.Shared/Veyra.Shared.csproj src/Containers/UI/Core/Veyra.Shared/
RUN --mount=type=secret,id=pivot_credentials,env=NuGetPackageSourceCredentials_pivot \
    dotnet restore "src/Containers/UI/Hosting/Veyra.Web/Veyra.Web.csproj"
COPY src/ src/
RUN dotnet publish "src/Containers/UI/Hosting/Veyra.Web/Veyra.Web.csproj" \
    --configuration Release --no-restore \
    --output /app/publish /p:UseAppHost=false
# A new named volume copies the owner of the image folder, so the app user can write its keys there.
RUN mkdir /keys

# mcr.microsoft.com/dotnet/aspnet:11.0.1-resolute-chiseled-extra (ICU and time-zone data, no shell, no package manager)
FROM mcr.microsoft.com/dotnet/aspnet@sha256:d593c0a912867bbc887bc558ac2dce9bee7d78a37d9be693bec77e45a8a00d33
WORKDIR /app
COPY --from=build /app/publish .
COPY --from=build --chown=1654:1654 /keys /keys
# The non-root "app" user of the image (uid 1654); the secret files belong to it.
USER 1654
EXPOSE 8080
ENTRYPOINT ["dotnet", "Veyra.Web.dll"]
