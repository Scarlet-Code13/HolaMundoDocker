FROM mcr.microsoft.com/dotnet/sdk:9.0 AS build
WORKDIR /app

COPY HolaMundoDocker.csproj ./
RUN dotnet restore HolaMundoDocker.csproj

COPY . ./
RUN dotnet publish HolaMundoDocker.csproj -c Release --no-restore -o out

FROM mcr.microsoft.com/dotnet/aspnet:9.0
WORKDIR /app

COPY --from=build /app/out .

EXPOSE 8080

ENV ASPNETCORE_URLS=http://+:8080

ENTRYPOINT ["dotnet", "HolaMundoDocker.dll"]