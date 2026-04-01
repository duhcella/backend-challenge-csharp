FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src

COPY ["src/BackendChallenge.Api/BackendChallenge.Api.csproj", "src/BackendChallenge.Api/"]
RUN dotnet restore "src/BackendChallenge.Api/BackendChallenge.Api.csproj"

COPY . .
WORKDIR "/src/src/BackendChallenge.Api"
RUN dotnet publish "BackendChallenge.Api.csproj" -c Release -o /app/publish /p:UseAppHost=false

FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS final
WORKDIR /app
ENV ASPNETCORE_URLS=http://+:8080
EXPOSE 8080

COPY --from=build /app/publish .
ENTRYPOINT ["dotnet", "BackendChallenge.Api.dll"]
