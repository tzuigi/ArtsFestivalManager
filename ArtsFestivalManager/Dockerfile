FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src

COPY ["ArtsFestivalManager.csproj", "./"]
RUN dotnet restore "ArtsFestivalManager.csproj"

COPY . .
RUN dotnet publish "ArtsFestivalManager.csproj" -c Release -o /app/publish /p:UseAppHost=false

FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS final
WORKDIR /app
EXPOSE 8080
COPY --from=build /app/publish .
USER $APP_UID
ENTRYPOINT ["dotnet", "ArtsFestivalManager.dll"]
