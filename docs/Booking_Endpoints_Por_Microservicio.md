# Contrato Booking V2 — Reparto por microservicio (RedCar V2)

**Fuente de verdad de rutas:** `docs/Contrato_API_Vehiculos_Rentix_V2.md` (`/api/v2/booking/...`).  
**Arquitectura de referencia:** Bus orquestador (STATELESS) → microservicios con **base de datos por servicio**; Booking externo consume típicamente **solo el Bus**, y el Bus delega en cada MS.

---

## MS.Seguridad (`RedCar_SeguridadDB`)

| Rol | Detalle |
|-----|---------|
| **En el contrato** | No hay rutas REST de negocio bajo `/api/v2/booking/...`. |
| **Responsabilidad** | Emisión y validación de **JWT** (p. ej. `POST /auth/login`, refresh, etc.). Las operaciones Booking usan **Bearer** según el contrato. |

---

## MS.Catálogo (`RedCar_CatalogoDB`)

Dueño de: vehículos, categorías, marcas, extras (tablas de catálogo).

| # Contrato | Método | Ruta | Notas |
|------------|--------|------|--------|
| **1** | `GET` | `/api/v2/booking/vehiculos` | Búsqueda paginada, filtros de catálogo, precio base. |
| **2** | `GET` | `/api/v2/booking/vehiculos/{idVehiculo}` | Detalle vehículo, marca, categoría. |
| **6** | `GET` | `/api/v2/booking/categorias` | Catálogo de categorías. |
| **7** | `GET` | `/api/v2/booking/extras` | Catálogo de extras. |

**Nota:** Si la respuesta debe incluir datos ricos de sucursal (`nombre`, `direccion`, etc.) y Catálogo solo guarda `id` de localización, el **Bus** puede **enriquecer** llamando a **MS.Localizaciones** (Catálogo no duplica BD de geo).

**Sobre `disponible` en listados (E1):** si implica **no solapar con reservas**, la regla fuerte vive en **MS.Reservas**; Catálogo aporta estado del vehículo / sede actual; el Bus puede combinar ambos.

---

## MS.Localizaciones (`RedCar_LocalizacionesDB`)

Dueño de: países, ciudades, localizaciones.

| # Contrato | Método | Ruta |
|------------|--------|------|
| **4** | `GET` | `/api/v2/booking/localizaciones` |
| **5** | `GET` | `/api/v2/booking/localizaciones/{idLocalizacion}` |

---

## MS.Clientes (`RedCar_ClientesDB`)

| # Contrato | Método | Ruta en el documento |
|------------|--------|----------------------|
| — | *(ninguna ruta propia en consultas §2–3)* | El **cliente** y **conductores** van en el **body** del **POST reserva** (E8). |

**Responsabilidad:** persistencia / upsert de cliente y conductores (según acuerdos tipo `ObtenerOCrearCliente`, `ObtenerOCrearConductor` en gRPC del diagrama de arquitectura), invocados desde el **Bus** durante el flujo de creación de reserva, no como endpoints Booking separados en este contrato.

---

## MS.Reservas + Facturación (`RedCar_ReservasDB`)

Dueño de: reservas, líneas con extras, facturación asociada al flujo de reserva.

| # Contrato | Método | Ruta | Notas |
|------------|--------|------|--------|
| **3** | `GET` | `/api/v2/booking/reservas/{idVehiculo}/disponibilidad` | Disponibilidad “en tiempo real” (solapes / reglas de renta). La URL lleva `reservas` pero el dominio es **reservas/disponibilidad**. |
| **8** | `POST` | `/api/v2/booking/reservas` | Crear reserva, código `RC-…`, totales. |
| **9** | `GET` | `/api/v2/booking/reservas/{codigoReserva}` | Consulta por código. |

**Enlaces en respuesta (E9):** `_links.factura`, `_links.cancelar` → mismo bounded context **Reservas + Facturación** (operaciones adicionales cuando estén definidas en contrato/API interna).

---

## Bus / Orquestador (STATELESS, sin BD propia)

| Rol | Detalle |
|-----|---------|
| **Hacia el cliente Booking** | Puede exponer la **misma superficie** `/api/v2/booking/...` como **API pública única**. |
| **Hacia los MS** | Descompone cada operación en llamadas **REST** (CRUD simple) y/o **gRPC** (flujos transaccionales / upsert / confirmación con facturación), según el diseño del equipo. |

---

## Tabla resumen (quién implementa qué del contrato)

| Microservicio | Endpoints (# según contrato) |
|---------------|------------------------------|
| **MS.Catálogo** | 1, 2, 6, 7 |
| **MS.Localizaciones** | 4, 5 |
| **MS.Clientes** | Sin path booking listado; participa en **8** (body + upsert vía Bus) |
| **MS.Reservas + Facturación** | 3, 8, 9 (+ factura/cancelar vinculados al dominio de reserva) |
| **MS.Seguridad** | Autenticación; sin rutas booking del documento |

---

## Verificación — repositorio `Rentix.Catalogo` (este microservicio)

Código bajo `Rentix.Catalogo.API/Controllers/Api/V2/Booking/` y `BookingCatalogoService`.

| # Contrato | Ruta | ¿Debe estar en Catálogo? | Estado en este repo |
|------------|------|----------------------------|------------------------|
| **1** | `GET /api/v2/booking/vehiculos` | Sí | Implementado (`BookingVehiculosController.Buscar`). |
| **2** | `GET /api/v2/booking/vehiculos/{idVehiculo}` | Sí | Implementado (`BookingVehiculosController.Detalle`). |
| **3** | `GET /api/v2/booking/reservas/{idVehiculo}/disponibilidad` | No → **Reservas** (ruta pública la expone el **Bus** hacia MS.Reservas) | **No implementado** en este repo (eliminado a propósito: sin tabla de reservas no aplica la semántica completa del contrato). Los `_links.disponibilidad` en respuestas de vehículos siguen apuntando a la URL del contrato para que el cliente la consuma vía Bus. |
| **4** | `GET /api/v2/booking/localizaciones` | No → **Localizaciones** | No implementado (correcto). |
| **5** | `GET /api/v2/booking/localizaciones/{id}` | No → **Localizaciones** | No implementado (correcto). |
| **6** | `GET /api/v2/booking/categorias` | Sí | Implementado (`BookingCategoriasController`). |
| **7** | `GET /api/v2/booking/extras` | Sí | Implementado (`BookingExtrasController`). |
| **8** | `POST /api/v2/booking/reservas` | No → **Reservas** | No implementado (correcto). |
| **9** | `GET /api/v2/booking/reservas/{codigoReserva}` | No → **Reservas** | No implementado (correcto). |

**Conclusión:** En Catálogo quedan solo **1, 2, 6 y 7**. **3** lo atiende el **Bus → MS.Reservas** (no este microservicio). **4, 5, 8 y 9** tampoco están en Catálogo (correcto).

---

*Documento de reparto lógico; las URLs públicas pueden estar solo en el Bus mientras los MS sigan siendo accesibles en red interna.*
