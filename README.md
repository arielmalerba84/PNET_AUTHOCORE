# Gestor de Autenticación - Backend

Este repositorio contiene la configuración y las instrucciones para levantar los entornos del backend del **Gestor de Autenticación** utilizando Docker.

---

## DNS

### Ambiente STG

| Nombre | Zona | URL | Tipo | Nombre o IP |
|--------|------|-----|------|-------------|
| stg-gestorautenticacion-backend | provincianet.com.ar | stg-gestorautenticacion-backend.provincianet.com.ar | CNAME | stg-lbbe-mit.provincianet.com.ar |

### Ambiente TST

| Nombre | Zona | URL | Tipo | Nombre o IP |
|--------|------|-----|------|-------------|
| tst-gestorautenticacion-backend | provincianet.com.ar | tst-gestorautenticacion-backend.provincianet.com.ar | CNAME | tst-lbbe-mit.provincianet.com.ar |

### Ambiente DEV

| Nombre | Zona | URL | Tipo | Nombre o IP |
|--------|------|-----|------|-------------|
| dev-gestorautenticacion-backend | provincianet.com.ar | dev-gestorautenticacion-backend.provincianet.com.ar | CNAME | dev-lbbe-mit.provincianet.com.ar |

---

## Archivos por entorno (override)

| Entorno | Archivo Docker Compose |
|---------|------------------------|
| Local | `docker-compose.local.yml` |
| Desarrollo | `docker-compose.develop.yml` |


---

## ConnectionStrings

### server MITWDDAW03 (Desarrollo)

Para Docker:
"PrimaryDbConnection": "Server=host.docker.internal,1433;Database=AuthoCore;User Id=userautho;Password=ee$QbzF4;TrustServerCertificate=True;"

Para Local apuntando a MITWDDAW03
"PrimaryDbConnection": "Server=MITWDDAW03;Database=AuthoCore;User Id=userautho;Password=ee$QbzF4;TrustServerCertificate=True;"

### Usuario de la base AuthoCore
User: userautho
Pass: ee$QbzF4

---

## Crear y subir imagen local

### Construir la imagen

Parate en la raíz del repositorio (`PNet/`), donde se encuentran las carpetas `pnet-authcore-service-be` y `pnet-framework-be`:

```bash
# Ejemplo Windows
cd C:\Repos\PNet

docker build -t apiauthocore -f pnet-authcore-service-be/src/PNetAuthCoreService.Api/Dockerfile .

docker build -t apiauthocore -f pnet-authcore-service-be/src/PNetAuthCoreService.Api/Dockerfile --build-arg BUILD_CONFIGURATION=Release .


### Utilizando YML local

Levantar en local
docker compose -f pnet-authcore-service-be/docker-compose.yml -f pnet-authcore-service-be/docker-compose.local.yml up --build


👉 La regla es que docker-compose.local.yml sobrescribe valores del docker-compose.yml base.
Así podés tener:

docker-compose.override.yml (se aplica automáticamente si está al lado del base).

O varios archivos (local, test, prod, etc.) y combinarlos con -f.


---

### Ejecutar la imagen local

Ejemplo mapeando el puerto 6001 para HTTPS:

docker run -d -p 6000:80 -p 6001:443 --name authcore_api apiauthocore:latest


Luego probás en el navegador o Postman:
👉 http://localhost:6001


## Crear y subir imagen al repositorio

1. Loguearse en el registry de GitLab:

docker login gitlab.provincianet.com.ar:5050

Te pedirá usuario y contraseña de AD.

2. Verificar la ruta de tu proyecto en GitLab:
	
	https://gitlab.provincianet.com.ar/devnet/pnet-authcore-service-be/container_registry

3. Crear la imagen a partir del Dockerfile (desde la carpeta donde está el .sln):

# Desarrollo
docker build -t apiauthocore:dev-1.0 -f -f pnet-authcore-service-be/src/PNetAuthCoreService.Api/Dockerfile .

# Testing
docker build -t apiauthocore:tst-1.0 -f src/services/Formula/Formula.Api/Dockerfile --build-arg BUILD_CONFIGURATION=Release .
