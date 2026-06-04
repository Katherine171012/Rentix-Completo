# Informe Técnico Integral
## Integración de Middleware, Frontend y Microservicios (Rentix)

Fecha: 2026-05-27  
Proyecto: Rentix Autos  
Alcance: `rentixautos-front`, `Middleware.Rentix`, `Middleware.Rentix.Interno`, `Microservicio Reservas`, `Microservicio Clientes`, `Microservicio Seguridad` (incidencias relacionadas)

---

## 1) Resumen ejecutivo

Durante el ciclo de estabilización se corrigieron problemas de integración entre canales Booking e Interno, configuración de URLs por entorno, validaciones de negocio en reservas y comportamiento de fallback entre gRPC y REST.

Resultados clave:

- Se eliminó comportamiento erróneo de consumo del frontend hacia sí mismo o hacia `localhost` en producción.
- Se restauró la generación del código de reserva al formato `RC-YYYY-00000`.
- Se alineó la validación de disponibilidad entre Booking e Interno para evitar reservas duplicadas por canal.
- Se mantuvo el fallback REST en middleware interno cuando gRPC falla por protocolo.
- Se dejó trazabilidad de configuración en cliente front para validar env vars en Render.

---

## 2) Contexto y problema original

Se detectaron, en distintos momentos, estos síntomas:

1. El frontend en producción llegó a llamar rutas relativas del propio dominio (`/vehiculos/consulta`, `/localizaciones/consulta`) y también `localhost`.
2. El middleware interno mostraba errores gRPC:
   - `StatusCode="Internal", Detail="Request protocol 'HTTP/1.1' is not supported."`
3. Reservas creadas desde flujo interno no devolvían conflicto de disponibilidad en algunos escenarios donde Booking sí devolvía `409`.
4. El código de reserva se generaba como GUID (`R-...`) en lugar del formato esperado (`RC-YYYY-00000`).

---

## 3) Arquitectura de flujos involucrados

### 3.1 Booking público

Cliente externo -> `Middleware.Rentix` -> `MS Reservas` (principalmente contrato Booking / gRPC + fallback según configuración)

Endpoint principal:

- `POST /api/v2/booking/reservas`

### 3.2 Flujo interno / panel / front

Front SPA -> `Middleware.Rentix.Interno` -> `MS Reservas`

- Intenta gRPC de Interno para reservas.
- Si falla gRPC y `FallbackToRest=true`, reenvía por REST.

Endpoint principal:

- `POST /api/v1/reservas`

### 3.3 Links oficiales y definición de componentes

#### Frontend (SPA)

- Producción: [https://alquiler-rentix.onrender.com](https://alquiler-rentix.onrender.com)
- Repositorio/código local: `rentixautos-front`

**Qué es**  
Aplicación web que consume APIs del middleware para el flujo de cliente (catálogo, selección de fechas, extras, conductores, pago y confirmación de reserva).

**Por qué existe**  
Para separar la experiencia de usuario de la lógica de orquestación backend y permitir despliegue independiente de la capa visual.

**Qué hace**  
- Gestiona autenticación y sesión de usuario.
- Construye el flujo de reserva por pasos.
- Consume endpoints internos y generales vía `VITE_API_BASE_URL` y `VITE_INTERNOS_BASE_URL`.
- Muestra validaciones tempranas (ej. disponibilidad antes de avanzar a extras).

#### Middleware público (Booking) — `Middleware.Rentix`

- Endpoint base (producción): [https://rentix-middleware-api-e2cmb4f2h6hfb8ca.chilecentral-01.azurewebsites.net](https://rentix-middleware-api-e2cmb4f2h6hfb8ca.chilecentral-01.azurewebsites.net)
- Ruta Booking principal: `/api/v2/booking/*`

**Qué es**  
Capa de orquestación para el canal público Booking.

**Por qué existe**  
Para exponer un contrato unificado de Booking y ocultar complejidad de múltiples microservicios (Reservas, Catálogo, Localizaciones, Clientes).

**Qué hace**  
- Valida fechas/horas del contrato Booking.
- Orquesta verificaciones de disponibilidad.
- Coordina alta/resolución de cliente y conductores.
- Crea/consulta reservas en microservicios.
- Maneja gRPC hacia Reservas cuando aplica, con fallback controlado.

#### Middleware interno — `Middleware.Rentix.Interno`

- Endpoint base (producción): [https://rentix-middleware-interno-api-c0f5g8djhnbkejcs.chilecentral-01.azurewebsites.net](https://rentix-middleware-interno-api-c0f5g8djhnbkejcs.chilecentral-01.azurewebsites.net)
- Rutas internas: `/api/v1/interno/*`
- Rutas de reservas/facturas: `/api/v1/reservas*`, `/api/v1/facturas*`

**Qué es**  
Gateway interno para panel/admin y front integrado.

**Por qué existe**  
Para centralizar seguridad técnica interna (`X-Internal-Service-Key`), enrutamiento y resiliencia entre servicios.

**Qué hace**  
- Proxy de endpoints hacia Catálogo, Localizaciones, Clientes, Seguridad y Reservas.
- Intenta gRPC para operaciones internas de reservas.
- Aplica fallback REST si gRPC falla.
- Estandariza encabezados, timeouts y reintentos entre microservicios.

#### Microservicio Reservas

- Endpoint base (producción): [https://rentix-reservas-api-c3huefetazbqcney.chilecentral-01.azurewebsites.net](https://rentix-reservas-api-c3huefetazbqcney.chilecentral-01.azurewebsites.net)

**Qué es**  
Servicio de dominio de reservas (core de disponibilidad, creación, confirmación, cancelación, facturación y estado).

**Por qué existe**  
Para concentrar reglas de negocio críticas de reserva en un solo bounded context.

**Qué hace**  
- Verifica solape/disponibilidad de vehículo por rango de fechas.
- Crea reservas y genera código `RC-YYYY-00000`.
- Maneja estados (`PEN`, `CON`, `CAN`, `FIN`, etc.).
- Expone endpoints REST V1 y servicios gRPC para canales externos/internos.

#### Microservicio Clientes

- Endpoint base (producción): [https://rentix-clientes-api-a3d7f0efe6hbaccb.chilecentral-01.azurewebsites.net](https://rentix-clientes-api-a3d7f0efe6hbaccb.chilecentral-01.azurewebsites.net)

**Qué es**  
Servicio de identidad de cliente y conductores.

**Por qué existe**  
Para desacoplar datos personales/relacionales del dominio de reservas.

**Qué hace**  
- Alta y consulta de clientes.
- Alta y consulta de conductores.
- Endpoints internos para resolver/crear entidades desde Booking/Interno.

#### Microservicio Seguridad

- Endpoint base (producción): [https://rentix-seguridad-api-fsdmb5cxfjcjehf4.chilecentral-01.azurewebsites.net](https://rentix-seguridad-api-fsdmb5cxfjcjehf4.chilecentral-01.azurewebsites.net)

**Qué es**  
Servicio de autenticación/autorización.

**Por qué existe**  
Para centralizar control de acceso, usuarios, roles y emisión de tokens.

**Qué hace**  
- Login/registro.
- Gestión de usuarios y roles.
- Emisión/validación de JWT para consumo de APIs.

#### Microservicio Catálogo

- Endpoint base (producción): [https://rentix-catalogo-api-btbne8g0hqcwftbe.chilecentral-01.azurewebsites.net](https://rentix-catalogo-api-btbne8g0hqcwftbe.chilecentral-01.azurewebsites.net)

**Qué es**  
Servicio de inventario funcional de vehículos y extras.

**Por qué existe**  
Para separar datos y operaciones comerciales del dominio de reservas.

**Qué hace**  
- Gestión de vehículos, marcas, categorías y extras.
- Consulta de disponibilidad operativa/catalogal.

#### Microservicio Localizaciones

- Endpoint base (producción): [https://rentix-localizaciones-api-afaaercwbfdzh6ht.chilecentral-01.azurewebsites.net](https://rentix-localizaciones-api-afaaercwbfdzh6ht.chilecentral-01.azurewebsites.net)

**Qué es**  
Servicio geográfico de países, ciudades y puntos de retiro/devolución.

**Por qué existe**  
Para desacoplar catálogos geográficos del resto del negocio y reutilizarlos en múltiples flujos.

**Qué hace**  
- Consulta de países y ciudades.
- Consulta y gestión de localizaciones.
- Soporte para origen/destino de reservas.

---

## 4) Cambios aplicados por componente

## 4.1 Frontend (`rentixautos-front`)

### 4.1.1 Centralización de URLs y separación de bases

Se consolidó el consumo HTTP usando variables Vite:

- `VITE_API_BASE_URL` -> base general (`.../api/v1`)
- `VITE_INTERNOS_BASE_URL` -> base interna (`.../api/v1/interno`)

Se separó correctamente el cliente interno para evitar rutas mal resueltas.

### 4.1.2 Endurecimiento de configuración por entorno

Se evitó que producción herede `localhost` desde `.env` y se definió uso de variables de entorno del proveedor de hosting/build.

También se agregaron logs de diagnóstico en runtime del front para verificar:

- valor recibido de variables Vite
- base final resuelta para API general
- base final resuelta para API interna

### 4.1.3 Flujo de reserva en front

Se añadió validación de disponibilidad antes de avanzar al paso de extras:

- al presionar “Continuar” en paso de datos
- consulta disponibilidad
- si no hay disponibilidad, se bloquea avance y se muestra mensaje

Objetivo: evitar que el usuario llegue a extras/conductores con una reserva que terminará en conflicto.

---

## 4.2 Middleware público (`Middleware.Rentix`)

Se mantuvo la lógica de Booking con validaciones y orquestación:

- validación de fechas/horas
- verificación de disponibilidad antes de crear
- respuesta `409` cuando hay solape
- resolución de cliente/conductores/extras antes de confirmar

No se rompieron endpoints ni contratos de Booking.

---

## 4.3 Middleware interno (`Middleware.Rentix.Interno`)

Se confirmó y documentó configuración correcta por secciones:

- `RentixInternoServices__*`
- `RentixInternoGrpc__*`
- `InternalServiceKey`

Comportamiento validado:

- intenta gRPC para reservas internas
- si falla por protocolo/infra, cae a REST por fallback

Se preservó explícitamente el fallback REST.

---

## 4.4 Microservicio Reservas

### 4.4.1 Formato de código de reserva

Se corrigió la generación para retornar al formato de negocio:

- `RC-YYYY-00000`

en lugar de GUID con prefijo `R-...`.

### 4.4.2 Validación de disponibilidad en flujo V1 interno

Se alineó el flujo interno (`ReservaService.CrearReservaAsync`) con la validación usada por Booking:

- verifica disponibilidad de vehículo antes de crear
- si no disponible, lanza conflicto -> `409`

Con esto se evita inserción de reservas duplicadas por canal interno.

### 4.4.3 Validaciones de creación en Reservas (V1)

Reglas relevantes:

- `ResIdCliente > 0`
- `ResIdVehiculo > 0`
- `ResFechaInicio` y `ResFechaFin` obligatorias
- `ResFechaFin > ResFechaInicio`
- `ResFechaInicio` no puede estar en pasado UTC
- `ResPrecioPorDia` si viene, debe ser `> 0`
- `ResCreadoPorUsuario` obligatorio
- longitud máxima de observación

---

## 4.5 Microservicio Clientes

Se consolidaron correcciones previas de estabilidad en endpoints internos de clientes/conductores que impactaban el flujo de reservas y autenticación de usuario cliente.

---

## 4.6 Microservicio Seguridad

Se realizó ajuste de resiliencia de transacciones con estrategia de ejecución de EF/Npgsql para evitar errores en escenarios de retry al registrar usuarios.

---

## 5) Hallazgos técnicos y causa raíz

## 5.1 404 en rutas internas

Causa:

- rutas internas llamadas sin el segmento `/interno`.

Corrección:

- base interna separada y consistente (`/api/v1/interno`).

## 5.2 Front consumiéndose a sí mismo / localhost en producción

Causa:

- resolución de base URL incorrecta o variables equivocadas para build.

Corrección:

- centralización con Vite env vars y normalización de clientes axios.

## 5.3 Error gRPC `HTTP/1.1 is not supported`

Causa:

- gRPC requiere HTTP/2 end-to-end; en App Service no siempre queda habilitado correctamente.

Corrección operativa:

- mantener fallback REST (activo)
- habilitar HTTP/2 en Reservas (`WEBSITE_HTTP20_ENABLED=1`).

## 5.4 Reservas duplicadas desde canal interno

Causa raíz:

- divergencia de negocio: Booking validaba disponibilidad antes de crear; flujo V1 interno no lo hacía.

Corrección:

- agregar validación de disponibilidad también en V1 interno.

---

## 6) Comparación Booking vs Interno (estado final)

| Aspecto | Booking (`/api/v2/booking/reservas`) | Interno (`/api/v1/reservas`) |
|---|---|---|
| Valida fechas/horas | Sí | Sí |
| Verifica disponibilidad antes de crear | Sí | Sí (alineado) |
| Conflicto por solape | 409 | 409 |
| Código reserva | RC-YYYY-00000 | RC-YYYY-00000 |
| gRPC requerido para operar | No (puede fallback) | No (fallback REST activo) |

---

## 7) Variables de entorno recomendadas

## 7.1 Frontend (Render)

- `VITE_API_BASE_URL=https://rentix-middleware-interno-api-<...>/api/v1`
- `VITE_INTERNOS_BASE_URL=https://rentix-middleware-interno-api-<...>/api/v1/interno`

Opcionales:

- `VITE_CLOUDINARY_CLOUD_NAME`
- `VITE_CLOUDINARY_UPLOAD_PRESET`

## 7.2 Middleware Interno (Azure/App Service)

- `ASPNETCORE_ENVIRONMENT=Production`
- `InternalServiceKey=<misma clave en todos los MS>`
- `RentixInternoServices__SeguridadBaseUrl=<https://...>`
- `RentixInternoServices__CatalogoBaseUrl=<https://...>`
- `RentixInternoServices__LocalizacionesBaseUrl=<https://...>`
- `RentixInternoServices__ClientesBaseUrl=<https://...>`
- `RentixInternoServices__ReservasBaseUrl=<https://...>`
- `RentixInternoServices__HttpTimeoutSeconds=120`
- `RentixInternoServices__HttpRetryCount=1`
- `RentixInternoServices__HttpRetryDelayMilliseconds=500`
- `RentixInternoGrpc__Enabled=true`
- `RentixInternoGrpc__ReservasAddress=<https://...reservas...>`
- `RentixInternoGrpc__FallbackToRest=true`
- `RentixInternoGrpc__DeadlineSeconds=90`
- `RentixInternoGrpc__ConnectTimeoutSeconds=20`

## 7.3 Reservas (Azure/App Service)

- `ConnectionStrings__DefaultConnection=<cadena válida>`
- `InternalServiceKey=<misma clave compartida>`
- `WEBSITE_HTTP20_ENABLED=1` (si se espera gRPC real en Azure)

---

## 8) Riesgos residuales

1. Dependencia de fallback REST mientras gRPC no esté estable sobre HTTP/2.
2. Latencias variables inter-servicio observadas en algunos periodos.
3. Riesgo de errores por timezone si front envía fecha sin hora en escenarios cercanos a cambio de día UTC.
4. Riesgos de seguridad del cliente final (se detectaron trazas de script de terceros tipo keylogger en consola durante pruebas manuales).

---

## 9) Checklist de verificación post-deploy

- [ ] Front imprime en consola las bases correctas (`VITE_API_BASE_URL`, `VITE_INTERNOS_BASE_URL`)
- [ ] No hay llamadas a `localhost` en producción
- [ ] No hay 404 por rutas internas sin `/interno`
- [ ] Crear reserva ocupada desde Booking devuelve `409`
- [ ] Crear reserva ocupada desde Interno devuelve `409`
- [ ] Código de reserva sale en formato `RC-YYYY-00000`
- [ ] Login/registro cliente operativos en flujo completo
- [ ] gRPC en interno: o funciona por HTTP/2 o cae a REST sin romper UX
- [ ] Health checks de servicios y DB operativos

---

## 10) Lecciones aprendidas

1. En front SPA, la prioridad/env de build debe diseñarse explícitamente para evitar contaminación de desarrollo.
2. En sistemas multicanal, la validación crítica (disponibilidad) debe existir en todas las entradas.
3. gRPC en cloud administrado requiere validar transporte real (HTTP/2) y no asumir paridad con local.
4. El fallback controlado permite continuidad operativa mientras se corrige infraestructura.
5. Documentar variables por componente evita mezclas de prefijos (`RentixServices` vs `RentixInternoServices`).

---

## 11) Estado final esperado

Con los cambios aplicados:

- el frontend consume correctamente middleware interno en producción
- el flujo interno ya no permite crear reservas duplicadas por solape
- Booking e Interno devuelven conflicto consistente ante indisponibilidad
- se mantiene continuidad por fallback REST mientras se optimiza gRPC en Azure

---

### Anexo A: Payload ejemplo válido (Booking)

```json
{
  "idVehiculo": 16,
  "idLocalizacionRecogida": 1,
  "idLocalizacionDevolucion": 1,
  "fechaInicio": "2026-12-01",
  "fechaFin": "2026-12-04",
  "horaInicio": "08:00",
  "horaFin": "10:00",
  "cliente": {
    "nombres": "Alfonso Steven",
    "apellidos": "Zapata Condoy",
    "tipoIdentificacion": "CEDULA",
    "numeroIdentificacion": "1727390615",
    "correo": "alfonso@hotmail.com",
    "telefono": "+593993281908"
  },
  "conductores": [
    {
      "nombres": "Alfonso Steven",
      "apellidos": "Zapata Condoy",
      "tipoIdentificacion": "CEDULA",
      "numeroIdentificacion": "1727390615",
      "fechaVencimientoLicencia": "2027-05-30",
      "edadConductor": 26,
      "correo": "alfonso@hotmail.com",
      "telefono": "+593993281908",
      "esPrincipal": true
    }
  ],
  "extras": [
    {
      "idExtra": 15,
      "cantidad": 1
    }
  ]
}
```

Nota: `fechaVencimientoLicencia` debe ser posterior a `fechaFin`.

