FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src
COPY ["AdeelTechZone.Mvc/AdeelTechZone.Mvc.csproj", "AdeelTechZone.Mvc/"]
RUN dotnet restore "AdeelTechZone.Mvc/AdeelTechZone.Mvc.csproj"
COPY . .
WORKDIR /src/AdeelTechZone.Mvc
RUN dotnet publish "AdeelTechZone.Mvc.csproj" -c Release -o /app/publish /p:UseAppHost=false
FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS final
WORKDIR /app
EXPOSE 8080
ENV ASPNETCORE_URLS=http://+:8080
COPY --from=build /app/publish .
COPY --from=build /src/public/images/ ./wwwroot/images/
ENTRYPOINT ["dotnet", "AdeelTechZone.Mvc.dll"]