# Vehicles

Aplicación ASP.NET Core (MVC + Web API) para gestionar un taller de vehículos: usuarios, vehículos, fotos, historiales de servicio y los detalles (procedimientos) de cada historial.

- **Portal web (MVC)**: administración con vistas Razor, autenticación por cookie e Identity.
- **API REST** (`/api/...`): consumida por clientes externos (p. ej. app móvil), autenticación JWT Bearer.

## Stack

- .NET 9 (`net9.0`), ASP.NET Core MVC + Web API
- Entity Framework Core 9 + SQL Server
- ASP.NET Core Identity (usuarios, roles, confirmación de correo)
- JWT Bearer para la API
- Azure Blob Storage para imágenes (contenedores `users` y `vehicles`)
- MailKit (SMTP) para correos de confirmación y recuperación de contraseña

## Estructura

```
Vehicles.sln
global.json                 # versión del SDK (.NET 10 SDK, rollForward latestFeature)
nuget.config                # fuente única: nuget.org
Vehicles.Common/            # librería compartida (enums y modelos de respuesta)
  Enums/UserType.cs         # Admin, User
  Models/Response.cs        # { IsSuccess, Message, Result }
Vehicles.API/               # proyecto web (MVC + API)
  Controllers/              # controladores MVC (vistas Razor)
  Controllers/API/          # controladores REST (JWT)
  Data/                     # DataContext, SeedDb, Entities/
  Helpers/                  # Interfaces/ + Implementations/ (Blob, Combos, Converter, Mail, User)
  Migrations/               # migraciones EF Core
  Models/                   # ViewModels y Requests/ (DTOs de la API)
  Views/                    # vistas Razor
  wwwroot/                  # estáticos (css, js, lib)
```

## Modelo de datos

| Entidad | Campos principales |
|---|---|
| `User` (Identity) | FirstName, LastName, DocumentType, Document, Address, ImageId, UserType, Vehicles |
| `Vehicle` | VehicleType, Brand, Model, Plaque (única), Line, Color, User, Remarks, VehiclePhotos, Histories |
| `VehiclePhoto` | Vehicle, ImageId |
| `History` | Vehicle, Date, Mileage, Remarks, User (opcional), Details |
| `Detail` | History, Procedure, LaborPrice, SparePartsPrice, Remarks |
| `Procedure` | Description (única), Price |
| `Brand`, `VehicleType`, `DocumentType` | Description (única) |

## Requisitos

- .NET SDK 10.x (ver `global.json`; compila el target `net9.0`)
- SQL Server (LocalDB o instancia)
- Cuenta de Azure Storage (opcional en local, necesaria para subir imágenes)
- Cuenta SMTP (p. ej. Gmail con contraseña de aplicación)

## Configuración

Los secretos **no** se guardan en `appsettings.json`; usa User Secrets:

```bash
cd Vehicles.API
dotnet user-secrets set "ConnectionStrings:DefaultConnection" "Server=(localdb)\\MSSQLLocalDB;Database=Vehicles;Trusted_Connection=True;MultipleActiveResultSets=true"
dotnet user-secrets set "Blob:ConnectionString" "<cadena de Azure Storage>"
dotnet user-secrets set "Mail:Password" "<contraseña SMTP>"
dotnet user-secrets set "Tokens:Key" "<clave larga y aleatoria para firmar JWT>"
```

Otras claves en `appsettings.json`: `Mail:From`, `Mail:Smtp`, `Mail:Port`, `Tokens:Issuer`, `Tokens:Audience`.

## Ejecutar

```bash
dotnet restore
dotnet build
dotnet run --project Vehicles.API
```

URLs por defecto: `https://localhost:5001` y `http://localhost:5000`.

Al arrancar, `SeedDb` aplica las migraciones pendientes y crea datos iniciales: tipos de vehículo, marcas, tipos de documento, procedimientos, roles (`Admin`, `User`) y usuarios de prueba con contraseña `123456`:

| Correo | Rol |
|---|---|
| luis@yopmail.com | Admin |
| maria@yopmail.com | Admin |
| marcelo@yopmail.com | User |
| julia@yopmail.com | User |

## Migraciones

```bash
dotnet tool restore
cd Vehicles.API
dotnet ef migrations add <Nombre>
dotnet ef database update
```

## API

Todos los endpoints requieren `Authorization: Bearer <token>`, excepto la creación del token.

| Recurso | Endpoints |
|---|---|
| Token | `POST /api/Account/CreateToken` (body `{ "username", "password" }`) |
| Brands, DocumentTypes, Procedures, VehicleTypes | `GET`, `GET /{id}`, `POST`, `PUT /{id}`, `DELETE /{id}` |
| Users | `GET`, `GET /{id}`, `POST`, `PUT /{id}`, `DELETE /{id}` |
| Vehicles, Histories | `GET /{id}`, `POST`, `PUT /{id}`, `DELETE /{id}` |
| Details | `POST`, `PUT /{id}`, `DELETE /{id}` |
| VehiclePhotoes | `POST`, `DELETE /{id}` |

## Portal web

Las secciones de administración (Brands, DocumentTypes, Procedures, VehicleTypes, Users) requieren rol `Admin`. Los usuarios nuevos deben confirmar su correo antes de iniciar sesión.
