FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src
COPY ["PriceMon.Web/PriceMon.Web.csproj", "PriceMon.Web/"]
COPY ["PriceMon.Core/PriceMon.Core.csproj", "PriceMon.Core/"]
RUN dotnet restore "PriceMon.Web/PriceMon.Web.csproj"
COPY . .
WORKDIR "/src/PriceMon.Web"
RUN dotnet build "PriceMon.Web.csproj" -c Release -o /app/build

FROM build AS publish
RUN dotnet publish "PriceMon.Web.csproj" -c Release -o /app/publish

FROM nginx:alpine AS final
WORKDIR /usr/share/nginx/html
COPY --from=publish /app/publish/wwwroot .
COPY PriceMon.Web/nginx.conf /etc/nginx/conf.d/default.conf
