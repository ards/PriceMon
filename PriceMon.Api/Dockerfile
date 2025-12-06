FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS base
WORKDIR /app
EXPOSE 80
EXPOSE 443

FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src
COPY ["PriceMon.Api/PriceMon.Api.csproj", "PriceMon.Api/"]
COPY ["PriceMon.Core/PriceMon.Core.csproj", "PriceMon.Core/"]
COPY ["PriceMon.Infrastructure/PriceMon.Infrastructure.csproj", "PriceMon.Infrastructure/"]
RUN dotnet restore "PriceMon.Api/PriceMon.Api.csproj"
COPY . .
WORKDIR "/src/PriceMon.Api"
RUN dotnet build "PriceMon.Api.csproj" -c Release -o /app/build

FROM build AS publish
RUN dotnet publish "PriceMon.Api.csproj" -c Release -o /app/publish

FROM base AS final
WORKDIR /app
COPY --from=publish /app/publish .
ENTRYPOINT ["dotnet", "PriceMon.Api.dll"]
