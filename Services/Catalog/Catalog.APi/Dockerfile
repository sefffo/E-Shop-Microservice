FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS base
USER $APP_UID
WORKDIR /app
EXPOSE 8080
EXPOSE 8081

FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
ARG BUILD_CONFIGURATION=Release
WORKDIR /src
COPY ["Services/Catalog/Catalog.APi/Catalog.APi.csproj", "Services/Catalog/Catalog.APi/"]
COPY ["BuldingBlocks/Building-Blocks/Building-Blocks.csproj", "BuldingBlocks/Building-Blocks/"]
RUN dotnet restore "Services/Catalog/Catalog.APi/Catalog.APi.csproj"
COPY . .
WORKDIR "/src/Services/Catalog/Catalog.APi"
RUN dotnet build "./Catalog.APi.csproj" -c $BUILD_CONFIGURATION -o /app/build

FROM build AS publish
ARG BUILD_CONFIGURATION=Release
RUN dotnet publish "./Catalog.APi.csproj" -c $BUILD_CONFIGURATION -o /app/publish /p:UseAppHost=false

FROM base AS final
WORKDIR /app
COPY --from=publish /app/publish .
ENTRYPOINT ["dotnet", "Catalog.APi.dll"]
