FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src

COPY Directory.Packages.props ./
COPY src/MiniCommerce.Domain/MiniCommerce.Domain.csproj src/MiniCommerce.Domain/
COPY src/MiniCommerce.Application/MiniCommerce.Application.csproj src/MiniCommerce.Application/
COPY src/MiniCommerce.Infrastructure/MiniCommerce.Infrastructure.csproj src/MiniCommerce.Infrastructure/
COPY src/MiniCommerce.Api/MiniCommerce.Api.csproj src/MiniCommerce.Api/

RUN dotnet restore src/MiniCommerce.Api/MiniCommerce.Api.csproj

COPY src/ src/

RUN dotnet publish src/MiniCommerce.Api/MiniCommerce.Api.csproj \
    -c Release \
    -o /app/publish \
    --no-restore


FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS runtime
WORKDIR /app

COPY --from=build /app/publish .

EXPOSE 8080

ENTRYPOINT ["dotnet", "MiniCommerce.Api.dll"]
