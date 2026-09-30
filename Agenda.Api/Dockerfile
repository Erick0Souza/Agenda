FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src

COPY ["Agenda.Api/Agenda.Api.csproj", "Agenda.Api/"]
RUN dotnet restore "Agenda.Api/Agenda.Api.csproj"

COPY . .
WORKDIR "/src/Agenda.Api"
RUN dotnet publish "Agenda.Api.csproj" -c Release -o /app/publish /p:UseAppHost=false

FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS final
WORKDIR /app
COPY --from=build /app/publish .
EXPOSE 8080
ENTRYPOINT ["dotnet", "Agenda.Api.dll"]
