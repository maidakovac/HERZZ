FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /app
COPY Directory.Build.props ./
COPY src/Herzz.Model/Herzz.Model.csproj src/Herzz.Model/
COPY src/Herzz.Services/Herzz.Services.csproj src/Herzz.Services/
COPY src/Herzz.API/Herzz.API.csproj src/Herzz.API/
RUN dotnet restore src/Herzz.API/Herzz.API.csproj
COPY src/Herzz.Model/ src/Herzz.Model/
COPY src/Herzz.Services/ src/Herzz.Services/
COPY src/Herzz.API/ src/Herzz.API/
RUN dotnet publish src/Herzz.API/Herzz.API.csproj -c Release -o /publish --no-restore

FROM mcr.microsoft.com/dotnet/aspnet:10.0
WORKDIR /app
COPY --from=build /publish .
USER $APP_UID
ENTRYPOINT ["dotnet", "Herzz.API.dll"]
