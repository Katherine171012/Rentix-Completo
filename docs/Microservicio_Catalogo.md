# Microservicio Rentix.Catalogo

Referencia de la implementación en este repositorio: catálogo de **categorías de vehículo**, **marcas**, **extras** y **vehículos** con API HTTP interna **v1**, capas separadas, EF Core sobre **PostgreSQL** y base **`Rentix_CatalogoDB`** (según `docs/Rentix_CatalogoDB.sql`).

Sigue la arquitectura del backend de referencia (`Referencia Backend anterior/MicroservicioAutos`): DTOs, servicios de negocio, `UnitOfWork`, repositorios, validadores, `ApiResponse` / `ApiErrorResponse`, middleware de excepciones y JWT con los mismos roles que en Localizaciones.

## Proyectos (capas)

| Proyecto | Rol |
|----------|-----|
| `Rentix.Catalogo.API` | Controllers internos v1, **Booking v2**, Swagger **v1 + v2**, JWT, middleware global, DI |
| `Rentix.Catalogo.Business` | Servicios, interfaces, DTOs, validadores, mappers DTO ↔ data model, excepciones de dominio |
| `Rentix.Catalogo.DataManagement` | `UnitOfWork`, data services, modelos de persistencia, mappers entidad ↔ data model |
| `Rentix.Catalogo.DataAccess` | EF Core `RentixCatalogoDbContext`, entidades, Fluent API, repositorios |

Referencias de proyecto: **API** → Business, DataAccess, DataManagement; **Business** → DataAccess, DataManagement; **DataManagement** → DataAccess.

## Base de datos

- Script canónico: `docs/Rentix_CatalogoDB.sql` (PostgreSQL / Supabase).
- Nombre lógico de base: **`Rentix_CatalogoDB`** (ajustar en la cadena de conexión si el host usa otro nombre).
- Tablas: `categoria_vehiculos`, `marca_vehiculos`, `extras`, `vehiculos` (esquema `public`).
- `row_version` se mapea como `bigint` con token de concurrencia; en actualización se incrementa en aplicación (no es `rowversion` de SQL Server).

Cadena de conexión en `Rentix.Catalogo.API/appsettings.json`:

- Clave: `ConnectionStrings:DefaultConnection`
- Ejemplo: `Host=...;Database=Rentix_CatalogoDB;Username=...;Password=...`

## API HTTP (solo interno v1)

Prefijo: **`/api/v1/interno/`** (`Asp.Versioning`, segmento `v{version}` en la URL, versión por defecto **1.0**).

### Categorías de vehículo — `.../interno/categorias-vehiculo`

| Método | Ruta | Auth | Descripción |
|--------|------|------|-------------|
| GET | `/` | Anónimo | Listar (`soloActivos`) |
| GET | `/{id}` | Anónimo | Por id |
| POST | `/` | Admin o vendedor | Crear (incluye **código** único, alineado al script SQL) |
| PUT | `/{id}` | Admin o vendedor | Actualizar |
| POST | `/{id}/inactivar?forzar=` | Admin o vendedor | Inactivar; sin `forzar=true` bloquea si hay vehículos no INA asociados |

### Marcas de vehículo — `.../interno/marcas-vehiculo`

| Método | Ruta | Auth | Descripción |
|--------|------|------|-------------|
| GET | `/` | Anónimo | Listar |
| GET | `/{id}` | Anónimo | Por id |
| POST | `/` | Admin o vendedor | Crear (código + nombre) |
| PUT | `/{id}` | Admin o vendedor | Actualizar |
| POST | `/{id}/inactivar?forzar=` | Admin o vendedor | Inactivar; sin `forzar` bloquea si hay vehículos no INA |

### Extras — `.../interno/extras`

| Método | Ruta | Auth | Descripción |
|--------|------|------|-------------|
| GET | `/` | Anónimo | Listar |
| GET | `/{id}` | Anónimo | Por id |
| POST | `/` | Admin o vendedor | Crear |
| PUT | `/{id}` | Admin o vendedor | Actualizar |
| POST | `/{id}/inactivar` | Admin o vendedor | Baja lógica (`es_eliminado` + estado INA) |

### Vehículos — `.../interno/vehiculos`

| Método | Ruta | Auth | Descripción |
|--------|------|------|-------------|
| GET | `/` | Anónimo | Listar (`soloActivos`, `inactivosAlFinal`) |
| GET | `/consulta` | Anónimo | Búsqueda paginada por query (`VehiculoFiltroRequest`) |
| GET | `/catalogo` | Anónimo | Solo activos (equivalente a listar con filtros de catálogo) |
| GET | `/{id}` | Anónimo | Por id (404 si no existe) |
| POST | `/` | Admin o vendedor | Crear |
| PUT | `/{id}?forzarCambioLocalizacion=` | Admin o vendedor | Actualizar |
| POST | `/buscar` | Anónimo | Búsqueda paginada por body |
| POST | `/{id}/inactivar` | Admin o vendedor | Inactivar / baja lógica |
| POST | `/{id}/activar` | Admin o vendedor | Reactivar |

Roles JWT: `Rentix.Catalogo.API/Constants/RolesAplicacion.cs` — `ADMINISTRADOR`, `ADMIN`, `VENDEDOR` (CSV en `[Authorize(Roles = ...)]`).

## API HTTP — Booking V2 (canal externo)

Prefijo: **`/api/v2/booking/`** (misma versionación por URL `v2`, contrato en `docs/Contrato_API_Vehiculos_Rentix_V2.md`). Respuestas en envelope JSON: `status`, `mensaje`, `data` (y `errors` opcional en error); errores en rutas bajo `/api/v2/booking/` usan el mismo envelope. Controladores en `Rentix.Catalogo.API/Controllers/Api/V2/Booking/`. Lógica en `IBookingCatalogoService` / `BookingCatalogoService` reutilizando `IVehiculoService`, `ICategoriaVehiculoService`, `IMarcaVehiculoService`, `IExtraService` (sin acceso a repositorios desde la capa API Booking).

| Método | Ruta | Descripción |
|--------|------|-------------|
| GET | `/api/v2/booking/vehiculos` | Búsqueda paginada (query: `idLocalizacion`, `fechaRecogida`, `fechaDevolucion`, opcionales `nombreCategoria`, `nombreMarca`, `transmision`, `sort`, `page`, `limit`). |
| GET | `/api/v2/booking/vehiculos/{idVehiculo}` | Detalle de vehículo (marca/categoría anidados, `_links`). |
| GET | `/api/v2/booking/categorias` | Listado paginado de categorías activas. |
| GET | `/api/v2/booking/extras` | Listado paginado de extras activos. |

**No expuesto en Catálogo (contrato / otros MS / Bus):** `GET /api/v2/booking/reservas/{idVehiculo}/disponibilidad` (MS.Reservas o fachada Bus), `GET /api/v2/booking/localizaciones`, `GET /api/v2/booking/localizaciones/{id}`, `POST/GET /api/v2/booking/reservas` (crear y consultar por código), cancelaciones, factura, etc. Los `_links` de vehículos pueden seguir referenciando esas URLs para consumo vía Bus.

**No implementado en esta fase** (otros alcances): gRPC y bus / eventos.

## Diferencias respecto al monolito (decisiones de dominio)

1. **`localizacion_actual` en `vehiculos`**  
   En el script es un `int` obligatorio **sin FK** a `localizaciones`. Este microservicio **no** replica la tabla de localizaciones ni valida existencia o estado de la sede contra `Rentix.Localizaciones`. Solo se valida que el valor sea mayor que cero. La comprobación cruzada debe vivir en **BFF / Localizaciones / orquestación** o integrarse después (HTTP, gRPC, bus). El query string `forzarCambioLocalizacion` se mantiene por compatibilidad de contrato con el monolito; **aquí no aplica lógica de reservas** (ver siguiente punto).

2. **Reservas y cambio de sede / inactivar vehículo**  
   En el monolito se consultaban reservas para bloquear cambios de localización o inactivación. **No hay tabla de reservas** en `Rentix_CatalogoDB`; esas reglas siguen en **Reservas / Autos / BFF** o en integración futura. Este servicio no las reproduce.

3. **Inactivar categoría / marca**  
   En el monolito se contaban “vehículos operativos” con más matices de estado. Aquí se cuenta vehículos con `estado_vehiculo` distinto de **INA** (y visibles según filtro EF). El parámetro `forzar` conserva el contrato de la API.

4. **Código de categoría y marca**  
   El script PostgreSQL exige `codigo_*` único; los DTO de creación/actualización incluyen código (el monolito histórico podía no exponerlo en todos los flujos).

5. **Nombre de imagen**  
   Columna SQL `imagen_referencial_url`; en la API se expone como `imagenVehiculo` en JSON (camelCase) para alinear con el monolito.

## Respuestas y errores

- Éxito API interna v1: `ApiResponse<T>` (`Success`, `Message`, `Data`, `Errors`).
- Éxito y error API Booking v2 (`/api/v2/booking/...`): envelope `status`, `mensaje`, `data` (y `errors` en validación), gestionado en controladores y `ExceptionHandlingMiddleware` para excepciones de dominio.
- Errores: `ExceptionHandlingMiddleware` (validación 404/409/400, concurrencia EF, 422 en Booking cuando aplica, etc.).
- JWT: `JwtSettings` en `appsettings.json`; sustituir `SecretKey` en producción.

## Cómo ejecutar

1. Crear base y tablas con `docs/Rentix_CatalogoDB.sql`.
2. Ajustar `DefaultConnection` y JWT.
3. Ejecutar `Rentix.Catalogo.API`.
4. Swagger: documentos **v1** y **v2** en `/swagger` (JSON `/swagger/v1/swagger.json`, `/swagger/v2/swagger.json`).

## Solución Visual Studio

`Microservicio Catálogo Rentix.sln` — cuatro proyectos anteriores.

## Checklist para el siguiente microservicio

- [ ] Misma separación API / Business / DataManagement / DataAccess
- [ ] `DbContext` solo con entidades del dominio de ese servicio
- [ ] `IUnitOfWork` + repositorios por agregado
- [ ] Data services + `SaveChangesAsync`
- [ ] Business: interfaces, servicios, validadores, mappers
- [ ] API: controllers `api/v1/interno/...`, `api/v2/booking/...`, `ApiResponse`, middleware, Swagger, JWT
- [ ] Reglas que dependan de otro dominio: no duplicar tablas; documentar e integrar después

---

*Última actualización: API interna v1 y capa Booking v2 del microservicio Rentix.Catalogo.*
