FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src

COPY ["LudotekV2/LudotekV2.csproj", "LudotekV2/"]
COPY ["Ludotek.Services/Ludotek.Services.csproj", "Ludotek.Services/"]
COPY ["Ludotek.Repositories/Ludotek.Repositories.csproj", "Ludotek.Repositories/"]
RUN dotnet restore "LudotekV2/LudotekV2.csproj"

COPY . .
WORKDIR /src/LudotekV2
RUN dotnet publish "LudotekV2.csproj" --configuration Release --output /app/publish /p:UseAppHost=false

FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS final
WORKDIR /app
ENV ASPNETCORE_HTTP_PORTS=8080
EXPOSE 8080

COPY --from=build /app/publish .
ENTRYPOINT ["dotnet", "LudotekV2.dll"]
