# AGENTS.md

Guía para agentes de código que trabajan en este repositorio. Documentación general en `README.md`.

## Proyecto

ASP.NET Core (.NET 9) MVC + Web API para gestión de vehículos de un taller. Solución `Vehicles.sln`:

- `Vehicles.API/`: web app (controladores MVC en `Controllers/`, REST en `Controllers/API/`), EF Core, Identity, helpers.
- `Vehicles.Common/`: tipos compartidos (`UserType`, `Response`).

## Comandos

```bash
dotnet restore
dotnet build Vehicles.sln
dotnet run --project Vehicles.API
dotnet tool restore                              # dotnet-ef
dotnet ef migrations add <Nombre> --project Vehicles.API
dotnet ef database update --project Vehicles.API
```

No hay proyecto de pruebas. Verifica los cambios con `dotnet build` sin errores nuevos.

## Convenciones

- Código, comentarios y mensajes de UI en español; identificadores en inglés.
- Inyección de dependencias: interfaz en `Helpers/Interfaces/`, implementación en `Helpers/Implementations/`, registro en `Program.cs`.
- Controladores API: `[Route("api/[controller]")]` y `[Authorize(AuthenticationSchemes = JwtBearerDefaults.AuthenticationScheme)]`.
- Controladores MVC de catálogos y usuarios: `[Authorize(Roles = "Admin")]`.
- DTOs de la API en `Models/Requests/`; ViewModels en `Models/`. Conversión entidad/ViewModel en `ConverterHelper`.
- Imágenes: `IBlobHelper` con contenedores `users` y `vehicles`; se guarda solo el `Guid` (`ImageId`).
- Índices únicos y relaciones se configuran en `DataContext.OnModelCreating`.
- Serialización JSON con `ReferenceHandler.IgnoreCycles` (las entidades tienen referencias circulares).

## Reglas

- Nunca escribas secretos en `appsettings*.json`. Usa User Secrets (`ConnectionStrings:DefaultConnection`, `Blob:ConnectionString`, `Mail:Password`, `Tokens:Key`).
- Cambios de modelo: agrega una migración nueva; no edites migraciones ya aplicadas.
- `Histories.UserId` es opcional y sin cascada a propósito (evita múltiples rutas de cascada en SQL Server). No lo cambies sin migración y revisión.
- `SeedDb` corre en cada arranque y aplica migraciones: mantenlo idempotente.
- Mantén el SDK según `global.json` y la fuente de paquetes según `nuget.config`.
