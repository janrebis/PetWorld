# ---- Etap budowania ----
FROM mcr.microsoft.com/dotnet/sdk:9.0 AS build
WORKDIR /source

# Kopiujemy najpierw pliki projektów, aby wykorzystać cache warstwy restore.
COPY src/PetWorld.Domain/PetWorld.Domain.csproj          src/PetWorld.Domain/
COPY src/PetWorld.Application/PetWorld.Application.csproj  src/PetWorld.Application/
COPY src/PetWorld.Infrastructure/PetWorld.Infrastructure.csproj src/PetWorld.Infrastructure/
COPY src/PetWorld.Web/PetWorld.Web.csproj                 src/PetWorld.Web/

# Restore pociąga cały graf zależności przez referencje projektów.
RUN dotnet restore src/PetWorld.Web/PetWorld.Web.csproj

# Kopiujemy resztę źródeł i publikujemy.
COPY . .
RUN dotnet publish src/PetWorld.Web/PetWorld.Web.csproj \
    -c Release \
    -o /app/publish \
    --no-restore \
    /p:UseAppHost=false

# ---- Etap uruchomieniowy ----
FROM mcr.microsoft.com/dotnet/aspnet:9.0 AS final
WORKDIR /app
COPY --from=build /app/publish .

# Aplikacja nasłuchuje na porcie 8080 wewnątrz kontenera.
ENV ASPNETCORE_HTTP_PORTS=8080
EXPOSE 8080

ENTRYPOINT ["dotnet", "PetWorld.Web.dll"]
