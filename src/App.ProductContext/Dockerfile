FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS base
WORKDIR /app
EXPOSE 80

FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src
COPY ["App.ProductContext.csproj", "."]
RUN dotnet restore "App.ProductContext.csproj"
COPY . .
RUN dotnet build "App.ProductContext.csproj" -c Release -o /app/build

FROM build AS publish
RUN dotnet publish "App.ProductContext.csproj" -c Release -o /app/publish

FROM base AS final
WORKDIR /app
COPY --from=publish /app/publish .
ENTRYPOINT ["dotnet", "App.ProductContext.dll"]
