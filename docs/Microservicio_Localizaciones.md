# Microservicio Rentix.Localizaciones

Documento de referencia de lo implementado en este repositorio. Útil como guía al crear otros microservicios Rentix con el mismo patrón de capas.

## Objetivo

Exponer el catálogo **países**, **ciudades** y **localizaciones** con API HTTP versionada (**v1**), capas separadas, EF Core sobre **PostgreSQL** y base de datos **`Rentix_LocalizacionesDB`**.

El diseño sigue la arquitectura del backend de referencia (`Referencia Backend anterior/MicroservicioAutos`): DTOs, servicios de negocio, `UnitOfWork`, repositorios, validadores, `ApiResponse` / `ApiErrorResponse`, middleware de excepciones y JWT.

## Proyectos (capas)

| Proyecto | Rol |
|----------|-----|
| `Rentix.Localizaciones.API` | Controllers, Swagger, autenticación JWT, middleware global, DI |
| `Rentix.Localizaciones.Business` | Servicios, interfaces, DTOs, validadores, mappers de negocio, excepciones de dominio |
| `Rentix.Localizaciones.DataManagement` | `UnitOfWork`, data services, modelos de datos para persistencia, mappers entidad ↔ data model |
| `Rentix.Localizaciones.DataAccess` | EF Core `DbContext`, entidades, configuraciones Fluent API, repositorios |

Referencias de proyecto: **API** → Business, DataAccess, DataManagement; **Business** → DataAccess, DataManagement; **DataManagement** → DataAccess.

## Base de datos

- Script canónico: `docs/Rentix_LocalizacionesDB.sql` (PostgreSQL / Supabase).
- Tablas usadas por este servicio: **`paises`**, **`ciudades`**, **`localizaciones`** (nombres en minúsculas, esquema `public` por defecto).
- Campos relevantes mapeados en entidades: auditoría (`creado_por_usuario`, `modificado_por_usuario`, fechas), `origen_registro`, `row_version` como `bigint`, estados `ACT` / `INA`, soft delete con `es_eliminado` y filtros globales en EF.

Cadena de conexión en `Rentix.Localizaciones.API/appsettings.json`:

- Clave: `ConnectionStrings:DefaultConnection`
- Ejemplo: `Host=...;Database=Rentix_LocalizacionesDB;Username=...;Password=...`

## API HTTP (solo interno v1)

Prefijo de ruta: **`/api/v1/interno/`** (versionado con `Asp.Versioning` y segmento de URL `v{version}`).

### Países — `.../interno/paises`

| Método | Ruta | Auth | Descripción |
|--------|------|------|-------------|
| GET | `/` | Anónimo | Listar (`soloActivos` query) |
| GET | `/{id}` | Anónimo | Por id (404 si no existe) |
| POST | `/` | Admin | Crear |
| PUT | `/{id}` | Admin o vendedor | Actualizar |
| POST | `/{id}/inactivar?forzar=` | Admin o vendedor | Inactivar; sin `forzar=true` bloquea si hay ciudades activas del país |

Roles: constantes en `Rentix.Localizaciones.API/Constants/RolesAplicacion.cs` (mismo criterio que el monolito: `ADMINISTRADOR`, `ADMIN`, `VENDEDOR`).

### Ciudades — `.../interno/ciudades`

| Método | Ruta | Auth | Descripción |
|--------|------|------|-------------|
| GET | `/` | Anónimo | Listar |
| GET | `/pais/{idPais}` | Anónimo | Por país |
| GET | `/{id}` | Anónimo | Por id |
| POST | `/` | Admin o vendedor | Crear |
| PUT | `/{id}` | Admin o vendedor | Actualizar |
| POST | `/buscar` | Anónimo | Paginado (body `CiudadFiltroRequest`) |
| POST | `/{id}/inactivar?forzar=` | Admin o vendedor | Inactivar; sin `forzar` bloquea si hay localizaciones activas en la ciudad |

### Localizaciones — `.../interno/localizaciones`

| Método | Ruta | Auth | Descripción |
|--------|------|------|-------------|
| GET | `/` | Anónimo | Listar |
| GET | `/consulta` | Anónimo | Mismo criterio de búsqueda paginada por query (`LocalizacionFiltroRequest`) |
| GET | `/{id}` | Anónimo | Por id |
| POST | `/` | Admin o vendedor | Crear (código generado en servidor si va vacío) |
| PUT | `/{id}` | Admin o vendedor | Actualizar |
| POST | `/buscar` | Anónimo | Paginado por body |
| POST | `/{id}/inactivar?forzar=` | Admin o vendedor | Baja lógica (estado INA + `es_eliminado`) |

**No implementado en esta fase** (estructura reservada para más adelante):

- `Controllers/Api/V1/Booking/` y `BookingLocalizacionesController`
- gRPC
- Bus / eventos

## Diferencias respecto al monolito (importante)

1. **Inactivar localización y vehículos**  
   En el backend anterior se contaban vehículos operativos en la misma base antes de permitir inactivar (salvo `forzar=true`). En este microservicio **no existe** la tabla de vehículos: esa regla debe vivir en **Autos / Reservas / BFF** o integrarse por **gRPC / bus / read model** cuando exista. El parámetro `forzar` se mantiene en la API para no romper el contrato; la lógica cruzada se añade fuera de este dominio.

2. **Solo tablas de localizaciones**  
   No se copiaron entidades de otros dominios (reservas, vehículos, usuarios, etc.).

3. **Motor**  
   PostgreSQL + Npgsql en lugar de SQL Server del proyecto de referencia.

## Respuestas y errores

- Éxito: `ApiResponse<T>` (`Success`, `Message`, `Data`, `Errors`).
- Errores tratados en `ExceptionHandlingMiddleware`: validación (400), no encontrado (404), conflicto (409), concurrencia EF, etc.
- JWT: `JwtSettings` en `appsettings.json`; en entornos reales sustituir `SecretKey` por un secreto seguro.

## Cómo ejecutar y probar

1. Crear base y tablas con `docs/Rentix_LocalizacionesDB.sql` (o migraciones EF si las añades después).
2. Ajustar `DefaultConnection` y JWT en `appsettings.json` / `appsettings.Development.json`.
3. Ejecutar el proyecto `Rentix.Localizaciones.API`.
4. Swagger: documento **v1** (rutas con prefijo `/api/v1/...`).
5. Archivo de ejemplo HTTP: `Rentix.Localizaciones.API/Rentix.Localizaciones.API.http`.

## Solución Visual Studio

Archivo: `Microservicio Localizaciones Rentix.sln` — incluye los cuatro proyectos listados arriba.

## Checklist para clonar el patrón en otro microservicio

- [ ] Misma separación API / Business / DataManagement / DataAccess
- [ ] `DbContext` solo con entidades del dominio de ese servicio
- [ ] `IUnitOfWork` + repositorios por agregado/tablas necesarias
- [ ] Data services que orquestan repositorios y `SaveChangesAsync`
- [ ] Business: interfaces de servicio, implementación, validadores, mappers DTO ↔ data model
- [ ] API: controllers versionados, `ApiResponse`, middleware de excepciones, Swagger, JWT si aplica
- [ ] Reglas que dependan de **otro** dominio: no duplicar tablas; integrar después (HTTP/gRPC/bus) o documentar la decisión como aquí

---

*Última actualización: alineado con la implementación actual del repositorio Rentix.Localizaciones.*
