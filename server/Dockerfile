FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS base
WORKDIR /app
EXPOSE 8080

FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src
COPY server/OpsDesk.sln ./
COPY server/OpsDesk.Domain/OpsDesk.Domain.csproj OpsDesk.Domain/
COPY server/OpsDesk.Application/OpsDesk.Application.csproj OpsDesk.Application/
COPY server/OpsDesk.Infrastructure/OpsDesk.Infrastructure.csproj OpsDesk.Infrastructure/
COPY server/OpsDesk.Api/OpsDesk.Api.csproj OpsDesk.Api/
RUN dotnet restore OpsDesk.Api/OpsDesk.Api.csproj
COPY server/ .
WORKDIR /src/OpsDesk.Api
RUN dotnet publish -c Release -o /app/publish /p:UseAppHost=false

FROM base AS final
WORKDIR /app
COPY --from=build /app/publish .
ENV ASPNETCORE_URLS=http://+:8080
ENTRYPOINT ["dotnet", "OpsDesk.Api.dll"]
