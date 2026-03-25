# ZombieBacked

Backend de la aplicación **Zombie Defense** construido con .NET 10 y Clean Architecture.

## Repositorios del proyecto

| Repositorio | Descripción | URL |
|---|---|---|
| **ZombieFronted** | Frontend Angular 19 | https://github.com/Sebastian2759/ZombieFronted- |
| **ZombieBacked** | Backend .NET 10 | https://github.com/Sebastian2759/ZombieBacked |
| **ZombieRecursos** | Scripts SQL | https://github.com/Sebastian2759/ZombieRecursos |

## Ambientes

### Local (Development)
| Recurso | URL |
|---|---|
| API | https://localhost:7777/api/v1 |
| Documentación (Scalar) | https://localhost:7777/scalar/v1 |
| Base de datos | `Server=LORE\SQLEXPRESS;Database=ZombiesDefense` |

### Producción (Azure)
| Recurso | URL |
|---|---|
| API | https://zombie-defense-win-api.azurewebsites.net/api/v1 |
| SQL Server | `zombie-sql-srv-2026.database.windows.net,1433` |
| Base de datos | `ZombiesDefense` |
| Resource Group | `zombie-defense-rg` (West US 3) |

## Stack

- .NET 10
- Clean Architecture (Domain / Application / Infrastructure / API)
- CQRS + MediatR
- Entity Framework Core
- FluentValidation
- JWT Bearer + API Key
- Azure App Service (Windows, B1)
- Azure SQL Database (Serverless)

## Estructura del proyecto

```
Api/                    # Capa de presentación (controllers, middlewares)
Core/
  Application/          # Casos de uso (commands, queries, handlers)
  Domain/               # Entidades y contratos
Infraestructure/
  Adapters/
  Infraestructure/
  Persistence/          # EF Core, repositorios, DbContext
```

## Instalación local

```bash
# Restaurar paquetes
dotnet restore

# Correr la API
dotnet run --project Api/Api/Api.csproj
```

## Autenticación

La API soporta dos esquemas:

| Esquema | Header | Descripción |
|---|---|---|
| JWT Bearer | `Authorization: Bearer <token>` | Usuarios (login via `/api/v1/auth/token`) |
| API Key | `X-Api-Key: <key>` | Integraciones máquina a máquina |

## Usuarios de prueba

| Email | Password | Rol |
|---|---|---|
| admin@zombiedefense.com | Admin@123 | Admin |
| maria@zombiedefense.com | Maria@456 | Defensor |
| juan@zombiedefense.com | Juan@789 | Defensor |

## Deploy a producción

```bash
dotnet publish Api/Api/Api.csproj -c Release -r win-x64 --self-contained true -o ./publish
# Comprimir ./publish y subir via Azure CLI o portal
```
