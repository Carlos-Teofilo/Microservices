FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS base
WORKDIR /app
EXPOSE 80

FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src
COPY ["App.UserContext.csproj", "."]
RUN dotnet restore "App.UserContext.csproj"
COPY . .
RUN dotnet build "App.UserContext.csproj" -c Release -o /app/build

FROM build AS publish
RUN dotnet publish "App.UserContext.csproj" -c Release -o /app/publish

FROM base AS final
WORKDIR /app
COPY --from=publish /app/publish .
ENTRYPOINT ["dotnet", "App.UserContext.dll"]
