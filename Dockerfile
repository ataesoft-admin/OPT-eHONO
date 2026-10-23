# Utilise l'image SDK .NET 10 pour la construction
FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build-env
WORKDIR /app

# Copie les fichiers de projet et restaure les dépendances
COPY *.csproj ./
RUN dotnet restore

# Copie tout le code source et publie l'application
COPY . ./
RUN dotnet publish -c Release -o out

# Utilise l'image runtime ASP.NET Core 10 pour l'exécution
FROM mcr.microsoft.com/dotnet/aspnet:10.0

# Installation du CA personnalisé dans le runtime
COPY ca_opt.crt /usr/local/share/ca-certificates/ca_opt.crt
RUN apt-get update \
 && apt-get install -y ca-certificates \
 && update-ca-certificates

WORKDIR /app
COPY --from=build-env /app/out .

# Port HTTP uniquement (HTTPS géré par le reverse proxy)
EXPOSE 8080
ENV ASPNETCORE_ENVIRONMENT=Production
ENV HTTP_PORTS=8080

# Volume pour persister les clés DataProtection entre redémarrages
VOLUME ["/root/.aspnet/DataProtection-Keys"]

ENTRYPOINT ["dotnet", "eHONO.dll"]
