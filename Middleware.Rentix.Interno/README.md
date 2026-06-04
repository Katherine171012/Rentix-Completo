# Middleware.Rentix.Interno

API interna (backoffice) — **separada** de `Middleware.Rentix` (solo Booking).

## Qué hace

- Mismas rutas, request y response que cada microservicio (`api/v1.0/interno/...`).
- Usa los **mismos DTOs** (`Rentix.*.Business`) en los controladores.
- Devuelve el **JSON idéntico** del microservicio (pass-through).
- En local solo corre **este** proyecto; los MS se llaman en **Azure** (URLs de Production).

## Estructura (igual que los microservicios)

```
Api/Controllers/Api/V1/Interno/
  VehiculoInternoController.cs      → MS Catálogo
  LocalizacionController.cs         → MS Localizaciones
  ClienteController.cs              → MS Clientes
  UsuarioController.cs              → MS Seguridad
  ...

Business/Clients/
  Catalogo/CatalogoInternoRestClient.cs
  Localizaciones/...
  Clientes/...
  Seguridad/...
```

## Puertos

| Servicio | URL desarrollo |
|----------|----------------|
| Middleware Booking | http://localhost:5200 |
| **Middleware Interno** | **http://localhost:5201** |

## Configuración

`appsettings.Development.json` → `RentixInternoServices` con URLs Azure (mismas que `Middleware.Rentix` Production).

`InternalServiceKey` debe coincidir con la de cada microservicio en Azure.

Para endpoints con rol (crear, inactivar, seguridad), envíe header `Authorization: Bearer {JWT}`.

## Ejecutar

```bash
cd Middleware.Rentix.Interno
dotnet run --project src/Middleware.Rentix.Interno.Api
```

Swagger: http://localhost:5201/swagger

## Ejemplo

```http
GET http://localhost:5201/api/v1.0/interno/vehiculos?soloActivos=true
X-Internal-Service-Key: {tu clave}
```

Respuesta: mismo `ApiResponse` que el microservicio de Catálogo en la nube.
