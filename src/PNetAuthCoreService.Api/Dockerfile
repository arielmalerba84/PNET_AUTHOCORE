# ==========================
# Etapa 1: Build
# ==========================
FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build

# Installing ping - telnet
RUN apt-get update && apt-get install  -y iputils-ping 
RUN apt update && apt install -y telnet

# Argumento de configuración (con valor por defecto)
ARG BUILD_CONFIGURATION=Release


WORKDIR /src

# Copiamos solución y props compartidos
COPY pnet-authcore-service-be/*.sln ./pnet-authcore-service-be/
COPY pnet-authcore-service-be/Directory.Build.props ./pnet-authcore-service-be/
COPY pnet-authcore-service-be/Directory.Packages.props ./pnet-authcore-service-be/

# Copiamos solo los csproj de cada proyecto para aprovechar caching en restore
COPY pnet-authcore-service-be/src/PNetAuthCoreService.Api/*.csproj ./pnet-authcore-service-be/src/PNetAuthCoreService.Api/
COPY pnet-authcore-service-be/src/PNetAuthCoreService.Application/*.csproj ./pnet-authcore-service-be/src/PNetAuthCoreService.Application/
COPY pnet-authcore-service-be/src/PNetAuthCoreService.Domain/*.csproj ./pnet-authcore-service-be/src/PNetAuthCoreService.Domain/
COPY pnet-authcore-service-be/src/PNetAuthCoreService.Infrastructure/*.csproj ./pnet-authcore-service-be/src/PNetAuthCoreService.Infrastructure/


# Framework adicional si depende
COPY pnet-framework-be/ ./pnet-framework-be/

WORKDIR /src/pnet-authcore-service-be
RUN dotnet restore ./src/PNetAuthCoreService.Api/PNetAuthCoreService.Api.csproj

# -------------------------
# Copiamos todo el código del proyecto después del restore
COPY pnet-authcore-service-be/src/PNetAuthCoreService.Api/ ./src/PNetAuthCoreService.Api/
COPY pnet-authcore-service-be/src/PNetAuthCoreService.Application/ ./src/PNetAuthCoreService.Application/
COPY pnet-authcore-service-be/src/PNetAuthCoreService.Domain/ ./src/PNetAuthCoreService.Domain/
COPY pnet-authcore-service-be/src/PNetAuthCoreService.Infrastructure/ ./src/PNetAuthCoreService.Infrastructure/
COPY pnet-framework-be/ ./pnet-framework-be/

# Listamos archivos para confirmar que Program.cs está presente
RUN ls -la ./src/PNetAuthCoreService.Api

# Build y publish explícito del proyecto API
WORKDIR /src/pnet-authcore-service-be/src/PNetAuthCoreService.Api
RUN dotnet build PNetAuthCoreService.Api.csproj -c $BUILD_CONFIGURATION -o /app/build
RUN dotnet publish PNetAuthCoreService.Api.csproj -c $BUILD_CONFIGURATION -o /app/publish

# ==========================
# Etapa 2: Runtime
# ==========================
FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS final
WORKDIR /app

# Copiamos la salida publicada
COPY --from=build /app/publish .

# Exponemos puertos de la API
EXPOSE 80
EXPOSE 443

# EntryPoint
ENTRYPOINT ["dotnet", "PNetAuthCoreService.Api.dll"]
