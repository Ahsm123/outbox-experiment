FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src
COPY src/OutboxExperiment.InventoryApi/OutboxExperiment.InventoryApi.csproj src/OutboxExperiment.InventoryApi/
COPY Directory.Build.props ./
COPY src/OutboxExperiment.Contracts/OutboxExperiment.Contracts.csproj src/OutboxExperiment.Contracts/
COPY src/OutboxExperiment.ServiceDefaults/OutboxExperiment.ServiceDefaults.csproj src/OutboxExperiment.ServiceDefaults/
RUN dotnet restore src/OutboxExperiment.InventoryApi/OutboxExperiment.InventoryApi.csproj
COPY src/OutboxExperiment.InventoryApi/ src/OutboxExperiment.InventoryApi/
COPY src/OutboxExperiment.Contracts/ src/OutboxExperiment.Contracts/
COPY src/OutboxExperiment.ServiceDefaults/ src/OutboxExperiment.ServiceDefaults/
RUN dotnet publish src/OutboxExperiment.InventoryApi/OutboxExperiment.InventoryApi.csproj -c Release -o /app

FROM mcr.microsoft.com/dotnet/aspnet:10.0
WORKDIR /app
COPY --from=build /app .
EXPOSE 8080
ENTRYPOINT ["dotnet", "OutboxExperiment.InventoryApi.dll"]
