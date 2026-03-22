# Stage 1: Build
FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src

COPY FinanceDash.sln ./
COPY FinanceDash.API/FinanceDash.API.csproj FinanceDash.API/
COPY FinanceDash.Application/FinanceDash.Application.csproj FinanceDash.Application/
COPY FinanceDash.Core/FinanceDash.Core.csproj FinanceDash.Core/
COPY FinanceDash.Infrastructure/FinanceDash.Infrastructure.csproj FinanceDash.Infrastructure/
RUN dotnet restore

COPY . .
RUN dotnet publish FinanceDash.API/FinanceDash.API.csproj -c Release -o /app/publish --no-restore

# Stage 2: Runtime
FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS runtime
WORKDIR /app

ENV ASPNETCORE_URLS=http://+:5013
EXPOSE 5013

COPY --from=build /app/publish .
ENTRYPOINT ["dotnet", "FinanceDash.API.dll"]
