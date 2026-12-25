FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /app
COPY Directory.Build.props ./
COPY src/Herzz.Model/Herzz.Model.csproj src/Herzz.Model/
COPY src/Herzz.Worker/Herzz.Worker.csproj src/Herzz.Worker/
RUN dotnet restore src/Herzz.Worker/Herzz.Worker.csproj
COPY src/Herzz.Model/ src/Herzz.Model/
COPY src/Herzz.Worker/ src/Herzz.Worker/
RUN dotnet publish src/Herzz.Worker/Herzz.Worker.csproj -c Release -o /publish --no-restore

FROM mcr.microsoft.com/dotnet/runtime:10.0
WORKDIR /app
COPY --from=build /publish .
USER $APP_UID
ENTRYPOINT ["dotnet", "Herzz.Worker.dll"]
