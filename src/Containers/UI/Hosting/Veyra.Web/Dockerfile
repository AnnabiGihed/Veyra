# syntax=docker/dockerfile:1
FROM mcr.microsoft.com/dotnet/sdk:11.0.101 AS build
WORKDIR /workspace
COPY global.json Directory.Build.props Directory.Packages.props nuget.config .editorconfig stylecop.json ./
COPY src/Containers/UI/Hosting/Veyra.Web/Veyra.Web.csproj src/Containers/UI/Hosting/Veyra.Web/
COPY src/Containers/Aspire/Defaults/Veyra.ServiceDefaults/Veyra.ServiceDefaults.csproj src/Containers/Aspire/Defaults/Veyra.ServiceDefaults/
COPY src/Containers/UI/Core/Veyra.ViewModels/Veyra.ViewModels.csproj src/Containers/UI/Core/Veyra.ViewModels/
COPY src/Containers/UI/Core/Veyra.Shared/Veyra.Shared.csproj src/Containers/UI/Core/Veyra.Shared/
RUN dotnet restore "src/Containers/UI/Hosting/Veyra.Web/Veyra.Web.csproj"
COPY src/ src/
RUN dotnet publish "src/Containers/UI/Hosting/Veyra.Web/Veyra.Web.csproj" \
    --configuration Release --no-restore \
    --output /app/publish /p:UseAppHost=false

FROM mcr.microsoft.com/dotnet/aspnet:11.0.1
WORKDIR /app
COPY --from=build /app/publish .
USER $APP_UID
EXPOSE 8080
ENTRYPOINT ["dotnet", "Veyra.Web.dll"]
