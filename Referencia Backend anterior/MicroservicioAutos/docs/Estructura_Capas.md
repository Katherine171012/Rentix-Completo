# Estructura de capas (archivos por proyecto)

Vista de carpetas y archivos de **código fuente** por capa. Se omiten `bin/`, `obj/` y artefactos de compilación.

## Flujo entre capas

1. **MicroservicioAutosApi** — Presentación (HTTP, middleware, DI de arranque).
2. **MicroservicioAutosBussines** — Reglas de negocio, DTOs, validación, mapeos de negocio.
3. **MicroservicioAutosDataManagement** — Orquestación de acceso a datos, modelos de datos para la capa de negocio, `UnitOfWork`.
4. **MicroservicioAutosDataAccess** — EF Core: contexto, entidades, repositorios, configuraciones.

---

## 1. Capa de presentación — `MicroservicioAutosApi`

```
MicroservicioAutosApi/
├── Program.cs
├── MicroservicioAutosApi.csproj
├── appsettings.json
├── appsettings.Development.json
├── Properties/
│   └── launchSettings.json
├── Auditing/
│   └── AuditoriaEjecucionContext.cs
├── Controllers/
│   └── V1/
│       ├── AuthController.cs
│       ├── AuditoriaController.cs
│       ├── CategoriaVehiculoController.cs
│       ├── CiudadController.cs
│       ├── ClienteController.cs
│       ├── ConductorController.cs
│       ├── ExtraController.cs
│       ├── FacturaController.cs
│       ├── LocalizacionController.cs
│       ├── MarcaVehiculoController.cs
│       ├── PaisController.cs
│       ├── ReservaController.cs
│       ├── ReservaConductorController.cs
│       ├── ReservaExtraController.cs
│       ├── RolController.cs
│       ├── UsuarioController.cs
│       ├── UsuarioRolController.cs
│       └── VehiculoController.cs
├── Extensions/
│   ├── ApiVersioningExtensions.cs
│   ├── AuthenticationExtensions.cs
│   ├── CorsExtensions.cs
│   ├── ServiceCollectionExtensions.cs
│   └── SwaggerExtensions.cs
├── Middleware/
│   ├── AuditoriaEjecucionMiddleware.cs
│   └── ExceptionHandlingMiddleware.cs
└── Models/
    ├── Common/
    │   ├── ApiErrorResponse.cs
    │   └── ApiResponse.cs
    └── Settings/
        └── JwtSettings.cs
```

*Nota:* pueden existir `Properties/PublishProfiles/` u otros archivos de publicación; no forman parte del modelo de capas de aplicación.

---

## 2. Capa de negocio — `MicroservicioAutosBussines`

```
MicroservicioAutosBussines/
├── Class1.cs
├── MicroservicioAutosBussines.csproj
├── Common/
│   ├── BusinessPagedResult.cs
│   ├── DataOperationResult.cs
│   └── OperationResult.cs
├── Exceptions/
│   ├── BusinessException.cs
│   ├── ConflictException.cs
│   ├── ForbiddenBusinessException.cs
│   ├── NotFoundException.cs
│   ├── UnauthorizedBusinessException.cs
│   └── ValidationException.cs
├── Helpers/
│   └── ReservaPrecioHelper.cs
├── Interfaces/
│   (contratos I*Service, IPasswordHasherService, etc.)
├── Models/
│   └── Settings/
│       ├── CommerceReservaSettings.cs
│       └── JwtSettings.cs
├── Services/
│   (implementaciones *Service.cs)
├── Mappers/
│   (*BusinessMapper.cs)
├── Validators/
│   (*Validator.cs)
└── DTOs/
    ├── Auditoria/
    │   ├── Filters/
    │   │   └── AuditoriaFiltroRequest.cs
    │   └── Responses/
    │       └── AuditoriaResponse.cs
    ├── Auth/
    │   ├── Requests/
    │   │   ├── LoginRequest.cs
    │   │   └── RegisterClienteRequest.cs
    │   └── Responses/
    │       ├── LoginResponse.cs
    │       └── RegisterClienteResponse.cs
    ├── CategoriaVehiculo/
    │   ├── Requests/
    │   │   ├── ActualizarCategoriaVehiculoRequest.cs
    │   │   └── CrearCategoriaVehiculoRequest.cs
    │   └── Responses/
    │       └── CategoriaVehiculoResponse.cs
    ├── Ciudad/
    │   ├── Filters/
    │   │   └── CiudadFiltroRequest.cs
    │   ├── Requests/
    │   │   ├── ActualizarCiudadRequest.cs
    │   │   └── CrearCiudadRequest.cs
    │   └── Responses/
    │       └── CiudadResponse.cs
    ├── Cliente/
    │   ├── Filters/
    │   │   └── ClienteFiltroRequest.cs
    │   ├── Requests/
    │   │   ├── ActualizarClienteRequest.cs
    │   │   └── CrearClienteRequest.cs
    │   └── Responses/
    │       └── ClienteResponse.cs
    ├── Conductor/
    │   ├── Filters/
    │   │   └── ConductorFiltroRequest.cs
    │   ├── Requests/
    │   │   ├── ActualizarConductorRequest.cs
    │   │   └── CrearConductorRequest.cs
    │   └── Responses/
    │       └── ConductorResponse.cs
    ├── Extra/
    │   ├── Requests/
    │   │   ├── ActualizarExtraRequest.cs
    │   │   └── CrearExtraRequest.cs
    │   └── Responses/
    │       └── ExtraResponse.cs
    ├── Factura/
    │   ├── Filters/
    │   │   └── FacturaFiltroRequest.cs
    │   ├── Requests/
    │   │   └── GenerarFacturaRequest.cs
    │   └── Responses/
    │       └── FacturaResponse.cs
    ├── Localizacion/
    │   ├── Filters/
    │   │   └── LocalizacionFiltroRequest.cs
    │   ├── Requests/
    │   │   ├── ActualizarLocalizacionRequest.cs
    │   │   └── CrearLocalizacionRequest.cs
    │   └── Responses/
    │       └── LocalizacionResponse.cs
    ├── MarcaVehiculo/
    │   ├── Requests/
    │   │   ├── ActualizarMarcaVehiculoRequest.cs
    │   │   └── CrearMarcaVehiculoRequest.cs
    │   └── Responses/
    │       └── MarcaVehiculoResponse.cs
    ├── Pais/
    │   ├── Requests/
    │   │   ├── ActualizarPaisRequest.cs
    │   │   └── CrearPaisRequest.cs
    │   └── Responses/
    │       └── PaisResponse.cs
    ├── Reserva/
    │   ├── Filters/
    │   │   └── ReservaFiltroRequest.cs
    │   ├── Requests/
    │   │   ├── ActualizarReservaRequest.cs
    │   │   ├── BuscarVehiculosDisponiblesRequest.cs
    │   │   ├── CrearReservaRequest.cs
    │   │   └── ReprogramarReservaRequest.cs
    │   └── Responses/
    │       ├── ConfirmarReservaOutcome.cs
    │       ├── ReservaResponse.cs
    │       └── VehiculoDisponibleCommerceItemResponse.cs
    ├── ReservaConductor/
    │   ├── Requests/
    │   │   └── AsignarReservaConductorRequest.cs
    │   └── Responses/
    │       └── ReservaConductorResponse.cs
    ├── ReservaExtra/
    │   ├── Requests/
    │   │   └── AgregarReservaExtraRequest.cs
    │   └── Responses/
    │       └── ReservaExtraResponse.cs
    ├── Rol/
    │   ├── Requests/
    │   │   ├── ActualizarRolRequest.cs
    │   │   └── CrearRolRequest.cs
    │   └── Responses/
    │       └── RolResponse.cs
    ├── Usuario/
    │   ├── Filters/
    │   │   └── UsuarioFiltroRequest.cs
    │   ├── Requests/
    │   │   ├── ActualizarUsuarioRequest.cs
    │   │   ├── CambiarClaveUsuarioRequest.cs
    │   │   └── CrearUsuarioRequest.cs
    │   └── Responses/
    │       └── UsuarioResponse.cs
    ├── UsuarioRol/
    │   ├── Requests/
    │   │   └── AsignarRolUsuarioRequest.cs
    │   └── Responses/
    │       └── UsuarioRolResponse.cs
    └── Vehiculo/
        ├── Filters/
        │   └── VehiculoFiltroRequest.cs
        ├── Requests/
        │   ├── ActualizarVehiculoRequest.cs
        │   ├── BuscarVehiculoDisponibleRequest.cs
        │   ├── CrearVehiculoRequest.cs
        │   └── VerificarDisponibilidadVehiculoRequest.cs
        └── Responses/
            └── VehiculoResponse.cs
```

En `Interfaces/`, `Services/` y `Mappers/` hay tipos alineados con cada agregado (Auth, Cliente, Reserva, Factura, etc.).

---

## 3. Capa de orquestación de datos — `MicroservicioAutosDataManagement`

```
MicroservicioAutosDataManagement/
├── Class1.cs
├── MicroservicioAutosDataManagement.csproj
├── Common/
│   └── DataPagedResult.cs
├── Interfaces/
│   I*DataService.cs, IUnitOfWork.cs
├── Mappers/
│   *DataMapper.cs
├── Models/
│   *DataModel.cs, *FiltroDataModel.cs, LoginDataModel.cs
└── Services/
    *DataService.cs
    UnitOfWork.cs
```

Ejemplos de servicios: `AuditoriaDataService`, `ClienteDataService`, `ReservaDataService`, `VehiculoDataService`, y sus interfaces y mappers/modelos homólogos.

---

## 4. Capa de persistencia — `MicroservicioAutosDataAccess`

```
MicroservicioAutosDataAccess/
├── MicroservicioAutosDataAccess.csproj
├── Auditing/
│   └── IAuditoriaEjecucionContext.cs
├── Common/
│   └── PagedResults.cs
├── Constants/
│   CatalogoEstados.cs
│   ClienteEstados.cs
│   ClienteTiposIdentificacion.cs
│   FacturaEstados.cs
│   ReservaEstados.cs
│   RolesAplicacion.cs
│   UsuarioEstados.cs
│   UsuarioRolEstados.cs
│   VehiculoEstados.cs
├── Context/
│   └── MicroservicioAutosDbContext.cs
├── Configurations/
│   *Configuration.cs
├── Entities/
│   *Entity.cs
├── Interceptors/
│   └── AuditoriaSaveChangesInterceptor.cs
├── Queries/
│   └── MicroservicioAutosQueryRepository.cs
└── Repositories/
    ├── Interfaces/
    │   I*Repository.cs
    └── *Repository.cs
```

---

## Referencia cruzada

| Capa | Proyecto | Rol principal |
|------|----------|----------------|
| Presentación | `MicroservicioAutosApi` | Controllers, middleware, extensiones de host |
| Negocio | `MicroservicioAutosBussines` | Servicios, DTOs, validadores, excepciones de dominio de aplicación |
| Datos (aplicación) | `MicroservicioAutosDataManagement` | Abstracción sobre repositorios, modelos de datos para negocio |
| Datos (infraestructura) | `MicroservicioAutosDataAccess` | EF Core, entidades persistentes, repositorios concretos |

*Documento generado como referencia de estructura; si se mueven o renombran archivos, conviene actualizar este listado.*
