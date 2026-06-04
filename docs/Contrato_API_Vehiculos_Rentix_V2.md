# CONTRATO API
## Microservicio de Vehículos – Rentix
**V2.0.0 | Equipo de Catálogo de Vehículos**  
**Mayo 2026**

---

## 1. Información General

| **Campo** | Valor |
| --- | --- |
| **Nombre de la API** | API de Vehículos – RedCar |
| **Versión** | V2.0.0 |
| **Estado** | Producción |
| **Dueño** | Equipo de Catálogo de Vehículos |
| **Endpoint base** | `/api/v2` |
| **Métodos HTTP** | GET, POST, PATCH |
| **Formato de respuesta** | JSON |
| **Estrategia de integración** | Consumo síncrono (REST/HTTP) |
| **Autenticación** | Bearer Token (Authorization header) |
| **Descripción** | Permite consultar vehículos, localizaciones, categorías, extras, y gestionar reservas desde el canal de booking externo. |

> **Nota:** El campo `origen_canal_reserva` se usa para identificar que la reserva provino del canal de booking externo. Siempre enviar el valor `"BOOKING"` en ese campo al crear una reserva.

---

## 2. Endpoints GET — Consulta y Búsqueda

Estos 7 endpoints permiten al equipo de booking consultar disponibilidad, catálogos y detalles antes de que el cliente confirme una reserva.

---

### Endpoint 1: Búsqueda de vehículos

| **Atributo** | Detalle |
| --- | --- |
| **Método HTTP** | GET |
| **URL** | `/api/v2/booking/vehiculos` |
| **Descripción** | Retorna la lista paginada de vehículos según: localización, fechas, categoría, marca y transmisión. |

#### Parámetros de entrada

| **Parámetro** | **Tipo** | **Requerido** | **Descripción** |
| --- | --- | --- | --- |
| `idLocalizacion` | integer | Sí | ID de la localización de recogida. Ej: `1` |
| `fechaRecogida` | string (date-time ISO 8601 con Z) | Sí | Fecha y hora de recogida ISO 8601. Ej: `2026-04-15T08:00:00` |
| `fechaDevolucion` | string (date-time ISO 8601 con Z) | Sí | Fecha y hora de devolución ISO 8601. Ej: `2026-04-18T10:00:00` |
| `nombreCategoria` | string | No | Filtra por categoría de vehículo. Ej: `"SUV"` |
| `nombreMarca` | string | No | Filtra por marca. Ej: `"Suzuki"` |
| `transmision` | string | No | `AUTOMATICA` o `MANUAL` |
| `sort` | string | No | `precio_asc` o `precio_desc`. Default: `precio_asc` |
| `page` | integer | No | Número de página (base 1). Default: `1` |
| `limit` | integer | No | Cantidad de resultados. Default: `20`, Máx: `100` |

#### Ejemplo de llamada

```
GET /api/v2/booking/vehiculos?idLocalizacion=1&fechaRecogida=2026-04-15T08:00:00Z&fechaDevolucion=2026-04-18T10:00:00Z&nombreCategoria=SUV&nombreMarca=Suzuki&transmision=AUTOMATICA&page=1&limit=20
```

#### Response 200 OK

```json
{
  "status": 200,
  "mensaje": "Operación exitosa",
  "data": {
    "vehiculos": [
      {
        "idVehiculo": 5,
        "codigoInterno": "VEH-004",
        "marca": "Suzuki",
        "modelo": "Grand Vitara",
        "anio": 2022,
        "color": "Gris",
        "imagenUrl": "https://res.cloudinary.com/.../grand_vitara.avif",
        "transmision": "AUTOMATICA",
        "combustible": "GASOLINA",
        "capacidadPasajeros": 5,
        "capacidadMaletas": 3,
        "numeroPuertas": 4,
        "aireAcondicionado": true,
        "estado": "ACT",
        "localizacion": {
          "idLocalizacion": 1,
          "nombre": "Aeropuerto Quito",
          "direccion": "Tababela, Quito"
        },
        "disponibilidad": {
          "fechaRecogida": "2026-04-15T08:00:00Z",
          "fechaDevolucion": "2026-04-18T10:00:00Z",
          "cantidadDias": 3,
          "disponible": true
        },
        "precio": {
          "precioBaseDia": 38.00,
          "subtotalVehiculo": 114.00,
          "iva": 17.10,
          "total": 131.10
        },
        "_links": {
          "self": { "href": "/api/v2/booking/vehiculos/5" },
          "disponibilidad": { "href": "/api/v2/booking/vehiculos/5/disponibilidad" }
        }
      }
    ],
    "paginacion": {
      "paginaActual": 1,
      "totalPaginas": 10,
      "totalElementos": 195,
      "elementosPorPagina": 20
    },
    "_links": {
      "self": { "href": "/api/v2/booking/vehiculos?page=1&limit=20" },
      "next": { "href": "/api/v2/booking/vehiculos?page=2&limit=20" }
    }
  }
}
```

#### Códigos de error

| **Código** | **Descripción** |
| --- | --- |
| **400** | Parámetros inválidos o faltantes |
| **404** | No se encontraron vehículos con esos criterios |
| **500** | Error interno del servidor |

---

### Endpoint 2: Detalle de un vehículo

| **Atributo** | Detalle |
| --- | --- |
| **Método HTTP** | GET |
| **URL** | `/api/v2/booking/vehiculos/{idVehiculo}` |
| **Descripción** | Retorna el detalle completo de un vehículo específico incluyendo categoría, marca, extras y precio base. |

#### Parámetros de entrada

| **Parámetro** | **Tipo** | **Requerido** | **Descripción** |
| --- | --- | --- | --- |
| `idVehiculo` | integer | Sí | ID único del vehículo. Ej: `1` |

#### Ejemplo de llamada

```
GET /api/v2/booking/vehiculos/5
```

#### Response 200 OK

```json
{
  "status": 200,
  "mensaje": "Operación exitosa",
  "data": {
    "vehiculo": {
      "idVehiculo": 5,
      "codigoInterno": "VEH-004",
      "marca": {
        "idMarca": 8,
        "nombre": "Volkswagen"
      },
      "categoria": {
        "idCategoria": 1,
        "codigo": "ECO",
        "nombre": "Económico"
      },
      "modelo": "Polo",
      "anio": 2023,
      "color": "Gris",
      "imagenUrl": "https://res.cloudinary.com/.../ABC-0404.avif",
      "transmision": "AUTOMATICA",
      "combustible": "GASOLINA",
      "capacidadPasajeros": 5,
      "capacidadMaletas": 2,
      "numeroPuertas": 4,
      "aireAcondicionado": true,
      "estado": "ACT",
      "localizacion": {
        "idLocalizacion": 4,
        "codigo": "LOC-004",
        "nombre": "Aeropuerto Quito",
        "direccion": "Tababela, Quito"
      },
      "_links": {
        "self": { "href": "/api/v2/booking/vehiculos/5" },
        "disponibilidad": { "href": "/api/v2/booking/vehiculos/5/disponibilidad" }
      }
    }
  }
}
```

#### Códigos de error

| **Código** | **Descripción** |
| --- | --- |
| **404** | Vehículo no encontrado |
| **500** | Error interno del servidor |

---

### Endpoint 3: Verificar disponibilidad en tiempo real

| **Atributo** | Detalle |
| --- | --- |
| **Método HTTP** | GET |
| **URL** | `/api/v2/booking/reservas/{idVehiculo}/disponibilidad` |
| **Descripción** | Verifica si un vehículo sigue disponible para las fechas solicitadas. Se invoca justo antes de confirmar la reserva. |

#### Parámetros de entrada

| **Parámetro** | **Tipo** | **Requerido** | **Descripción** |
| --- | --- | --- | --- |
| `idVehiculo` | integer | Sí | ID único del vehículo |
| `fechaRecogida` | string (date-time ISO 8601 con Z) | Sí | Fecha y hora de recogida ISO 8601 |
| `fechaDevolucion` | string (date-time ISO 8601 con Z) | Sí | Fecha y hora de devolución ISO 8601 |
| `idLocalizacion` | integer | Sí | ID de la localización |

#### Ejemplo de llamada

```
GET /api/v2/booking/reservas/5/disponibilidad
    ?fechaRecogida=2026-04-15T08:00:00Z
    &fechaDevolucion=2026-04-18T10:00:00Z
    &idLocalizacion=1
```

#### Response 200 OK — Disponible

```json
{
  "status": 200,
  "mensaje": "Operación exitosa",
  "data": {
    "idVehiculo": 5,
    "idLocalizacion": 1,
    "disponibilidad": {
      "fechaRecogida": "2026-04-15T08:00:00Z",
      "fechaDevolucion": "2026-04-18T10:00:00Z",
      "disponible": true
    }
  }
}
```

#### Response 200 OK — No Disponible

```json
{
  "status": 200,
  "mensaje": "Operación exitosa",
  "data": {
    "idVehiculo": 5,
    "idLocalizacion": 1,
    "disponibilidad": {
      "fechaRecogida": "2026-04-15T08:00:00Z",
      "fechaDevolucion": "2026-04-18T10:00:00Z",
      "disponible": false
    }
  }
}
```

#### Códigos de error

| **Código** | **Descripción** |
| --- | --- |
| **400** | Parámetros de fecha inválidos |
| **422** | Fechas Inválidas |
| **500** | Error interno del servidor |

---

### Endpoint 4: Listar localizaciones

| **Atributo** | Detalle |
| --- | --- |
| **Método HTTP** | GET |
| **URL** | `/api/v2/booking/localizaciones` |
| **Descripción** | Retorna la lista de sucursales disponibles para recogida y devolución de vehículos. |

#### Parámetros de entrada

| **Parámetro** | **Tipo** | **Requerido** | **Descripción** |
| --- | --- | --- | --- |
| `idCiudad` | integer | No | Filtra por ciudad. Ej: `1` |
| `page` | integer | No | Número de página. Default: `1` |
| `limit` | integer | No | Resultados por página. Default: `20` |

#### Ejemplo de llamada

```
GET /api/v2/booking/localizaciones?idCiudad=1&page=1&limit=20
```

#### Response 200 OK

```json
{
  "status": 200,
  "mensaje": "Operación exitosa",
  "data": {
    "localizaciones": [
      {
        "idLocalizacion": 1,
        "codigo": "LOC-001",
        "nombre": "Aeropuerto Quito",
        "direccion": "Av. Interoceánica S/N",
        "telefono": "02-395-1000",
        "correo": "quito.aeropuerto@redcar.com",
        "horarioAtencion": "Lunes a Domingo 06:00 - 22:00",
        "zonaHoraria": "America/Guayaquil",
        "estado": "ACT",
        "ciudad": {
          "idCiudad": 1,
          "nombre": "Quito"
        },
        "_links": {
          "self": { "href": "/api/v2/booking/localizaciones/1" }
        }
      }
    ],
    "paginacion": {
      "paginaActual": 1,
      "totalPaginas": 3,
      "totalElementos": 45,
      "elementosPorPagina": 20
    },
    "_links": {
      "self": { "href": "/api/v2/booking/localizaciones?page=1&limit=20" },
      "next": { "href": "/api/v2/booking/localizaciones?page=2&limit=20" }
    }
  }
}
```

#### Códigos de error

| **Código** | **Descripción** |
| --- | --- |
| **400** | Parámetros de filtro o paginación inválidos |
| **404** | No se encontraron localizaciones |
| **500** | Error interno del servidor |

---

### Endpoint 5: Detalle de una localización

| **Atributo** | Detalle |
| --- | --- |
| **Método HTTP** | GET |
| **URL** | `/api/v2/booking/localizaciones/{idLocalizacion}` |
| **Descripción** | Retorna el detalle completo de una sucursal específica. |

#### Parámetros de entrada

| **Parámetro** | **Tipo** | **Requerido** | **Descripción** |
| --- | --- | --- | --- |
| `idLocalizacion` | integer | Sí | ID único de la localización |

#### Ejemplo de llamada

```
GET /api/v2/booking/localizaciones/1
```

#### Response 200 OK

```json
{
  "status": 200,
  "mensaje": "Operación exitosa",
  "data": {
    "localizacion": {
      "idLocalizacion": 1,
      "codigo": "LOC-001",
      "nombre": "Aeropuerto Quito",
      "direccion": "Av. Interoceánica S/N",
      "telefono": "02-395-1000",
      "correo": "quito.aeropuerto@redcar.com",
      "horarioAtencion": "Lunes a Domingo 06:00 - 22:00",
      "zonaHoraria": "America/Guayaquil",
      "estado": "ACT",
      "ciudad": {
        "idCiudad": 1,
        "nombre": "Quito"
      },
      "_links": {
        "self": { "href": "/api/v2/booking/localizaciones/1" }
      }
    }
  }
}
```

#### Códigos de error

| **Código** | **Descripción** |
| --- | --- |
| **400** | Parámetro `idLocalizacion` inválido |
| **404** | Localización no encontrada |
| **500** | Error interno del servidor |

---

### Endpoint 6: Listar categorías de vehículos

| **Atributo** | Detalle |
| --- | --- |
| **Método HTTP** | GET |
| **URL** | `/api/v2/booking/categorias` |
| **Descripción** | Retorna el catálogo de categorías de vehículos. Se usa para poblar los filtros del buscador. |

#### Parámetros de entrada

| **Parámetro** | **Tipo** | **Requerido** | **Descripción** |
| --- | --- | --- | --- |
| `page` | integer | No | Número de página (base 1). Default: `1` |
| `limit` | integer | No | Cantidad de resultados. Default: `50`, máximo `100` |

#### Ejemplo de llamada

```
GET /api/v2/booking/categorias?page=1&limit=20
```

#### Response 200 OK

```json
{
  "status": 200,
  "mensaje": "Operación exitosa",
  "data": {
    "categorias": [
      {
        "idCategoria": 1,
        "codigo": "ECO",
        "nombre": "Económico",
        "descripcion": "Vehículos compactos ideales para ciudad",
        "estado": "ACT"
      },
      {
        "idCategoria": 2,
        "codigo": "SUV",
        "nombre": "SUV",
        "descripcion": "Vehículos todo terreno para familia",
        "estado": "ACT"
      }
    ],
    "paginacion": {
      "paginaActual": 1,
      "totalPaginas": 1,
      "totalElementos": 8,
      "elementosPorPagina": 20
    },
    "_links": {
      "self": { "href": "/api/v2/booking/categorias?page=1&limit=20" },
      "next": { "href": "/api/v2/booking/categorias?page=2&limit=20" }
    }
  }
}
```

#### Códigos de error

| **Código** | **Descripción** |
| --- | --- |
| **400** | Parámetros de Paginación Inválidos |
| **500** | Error interno del servidor |

---

### Endpoint 7: Listar extras disponibles

| **Atributo** | Detalle |
| --- | --- |
| **Método HTTP** | GET |
| **URL** | `/api/v2/booking/extras` |
| **Descripción** | Retorna el catálogo de extras que el cliente puede agregar a su reserva con su precio fijo por unidad. |

#### Parámetros de entrada

| **Parámetro** | **Tipo** | **Requerido** | **Descripción** |
| --- | --- | --- | --- |
| `page` | integer | No | Número de página (base 1). Default: `1` |
| `limit` | integer | No | Cantidad de resultados. Default: `50`, máximo `100` |

#### Ejemplo de llamada

```
GET /api/v2/booking/extras?page=1&limit=20
```

#### Response 200 OK

```json
{
  "status": 200,
  "mensaje": "Operación exitosa",
  "data": {
    "extras": [
      {
        "idExtra": 1,
        "codigo": "GPS",
        "nombre": "GPS",
        "descripcion": "Navegador GPS incluido",
        "valorFijo": 5.00,
        "estado": "ACT"
      },
      {
        "idExtra": 2,
        "codigo": "SILLA-BEBE",
        "nombre": "Silla de bebé",
        "descripcion": "Silla de seguridad para niños hasta 18 kg",
        "valorFijo": 7.50,
        "estado": "ACT"
      }
    ],
    "paginacion": {
      "paginaActual": 1,
      "totalPaginas": 1,
      "totalElementos": 5,
      "elementosPorPagina": 20
    },
    "_links": {
      "self": { "href": "/api/v2/booking/extras?page=1&limit=20" }
    }
  }
}
```

#### Códigos de error

| **Código** | **Descripción** |
| --- | --- |
| **400** | Parámetros de Paginación Inválidos |
| **500** | Error interno del servidor |

---

## 3. Endpoints Externos — Gestión de Reservas

Estos 4 endpoints permiten al equipo de booking crear y gestionar reservas en el sistema de RedCar. Son los contratos que se activan cuando un cliente confirma, consulta o cancela una reserva desde la plataforma de booking.

---

### Endpoint 8: Crear reserva

| **Atributo** | Detalle |
| --- | --- |
| **Método HTTP** | POST |
| **URL** | `/api/v2/booking/reservas` |
| **Descripción** | Crea una nueva reserva en el sistema RedCar. Booking envía todos los datos del cliente, vehículo, fechas, conductores y extras seleccionados. RedCar devuelve el código de reserva generado. |

#### Body de entrada (JSON)

```json
{
  "idVehiculo": 5,
  "idLocalizacionRecogida": 1,
  "idLocalizacionDevolucion": 1,
  "fechaInicio": "2026-04-15",
  "fechaFin": "2026-04-18",
  "horaInicio": "08:00:00",
  "horaFin": "10:00:00",
  "observaciones": "Por favor entregar con tanque lleno",
  "cliente": {
    "nombres": "Juan Carlos",
    "apellidos": "Pérez Gómez",
    "tipoIdentificacion": "CEDULA",
    "numeroIdentificacion": "1712345678",
    "correo": "juan.perez@email.com",
    "telefono": "0991234567"
  },
  "conductores": [
    {
      "nombres": "Juan Carlos",
      "apellidos": "Pérez Gómez",
      "tipoIdentificacion": "CEDULA",
      "numeroIdentificacion": "1712345678",
      "fechaVencimientoLicencia": "2030-05-15",
      "edadConductor": 35,
      "correo": "juan.perez@email.com",
      "telefono": "0991234567",
      "esPrincipal": true
    },
    {
      "nombres": "María José",
      "apellidos": "López Herrera",
      "tipoIdentificacion": "PASAPORTE",
      "numeroIdentificacion": "AB123456",
      "fechaVencimientoLicencia": "2028-08-20",
      "edadConductor": 29,
      "correo": "maria.lopez@email.com",
      "telefono": "0987654321",
      "esPrincipal": false
    }
  ],
  "extras": [
    { "idExtra": 1, "cantidad": 1 },
    { "idExtra": 2, "cantidad": 2 }
  ]
}
```

#### Campos del body

##### Campos Raíz

| **Campo** | **Tipo** | **Requerido** | **Descripción** |
| --- | --- | --- | --- |
| `idVehiculo` | integer | Sí | ID del vehículo a reservar |
| `idLocalizacionRecogida` | integer | Sí | ID de la sucursal de recogida |
| `idLocalizacionDevolucion` | integer | Sí | ID de la sucursal de entrega |
| `fechaInicio` | string (date) | Sí | Fecha de inicio de la renta. Formato: `YYYY-MM-DD` |
| `fechaFin` | string (date) | Sí | Fecha de fin de la renta. Formato: `YYYY-MM-DD` |
| `horaInicio` | string (time) | Sí | Hora de recogida. Formato: `HH:MM:SS` |
| `horaFin` | string (time) | Sí | Hora de entrega. Formato: `HH:MM:SS` |
| `observaciones` | string | No | Comentarios libres del cliente (máx. 300 caracteres) |
| `cliente` | object | Sí | Datos del cliente que realiza la reserva |
| `conductores` | object | Sí | Datos del conductor principal |
| `extras` | array | No | Lista de extras seleccionados con su cantidad |

##### Objeto `cliente`

| **Campo** | **Tipo** | **Requerido** | **Descripción** |
| --- | --- | --- | --- |
| `nombres` | string | Sí | Nombres completos (máx. 160). Internamente RedCar los parte en `nombre1` (primera palabra) y `nombre2` (resto) |
| `apellidos` | string | Sí | Apellidos completos (máx. 160). Mismo parsing que nombres |
| `tipoIdentificacion` | string | Sí | `"CEDULA"`, `"PASAPORTE"` o `"RUC"` |
| `numeroIdentificacion` | string | Sí | Número del documento |
| `correo` | string | Sí | Correo válido |
| `teléfono` | string | Sí | Teléfono no vacío (sin validación de formato) |

##### Objeto `conductores[]`

| **Campo** | **Tipo** | **Requerido** | **Descripción** |
| --- | --- | --- | --- |
| `nombres` | string | Sí | Nombres completos del conductor |
| `apellidos` | string | Sí | Apellidos completos del conductor |
| `tipoIdentificacion` | string | Sí | `"CEDULA"`, `"PASAPORTE"` o `"RUC"` |
| `numeroIdentificacion` | string | Sí | RedCar lo usa internamente también como número de licencia |
| `fechaVencimientoLicencia` | string (date) | Sí | Formato `YYYY-MM-DD`. No puede ser anterior a `fechaFin` |
| `edadConductor` | integer | Sí | Edad del conductor. Mínimo 18 años |
| `correo` | string | Sí | Correo del conductor |
| `telefono` | string | Sí | Teléfono no vacío |
| `esPrincipal` | boolean | Sí | `true` solo en uno del array; `false` en el resto |

##### Objeto `extras[]`

| **Campo** | **Tipo** | **Requerido** | **Descripción** |
| --- | --- | --- | --- |
| `idExtra` | integer | Sí | ID del extra del catálogo |
| `cantidad` | integer | Sí | Cantidad solicitada (mínimo 1) |

#### Response 201 Created

```json
{
  "status": 201,
  "mensaje": "Reserva creada exitosamente",
  "data": {
    "codigoReserva": "RC-2026-00123",
    "estadoReserva": "CON",
    "fechaReservaUtc": "2026-04-10T14:30:00Z",
    "vehiculo": {
      "idVehiculo": 5,
      "codigoInterno": "VEH-004",
      "marca": "Suzuki",
      "modelo": "Grand Vitara"
    },
    "fechaInicio": "2026-04-15",
    "fechaFin": "2026-04-18",
    "horaInicio": "08:00:00",
    "horaFin": "10:00:00",
    "cantidadDias": 3,
    "subtotalVehiculo": 114.00,
    "subtotalExtras": 20.00,
    "subtotal": 134.00,
    "iva": 20.10,
    "total": 154.10,
    "_links": {
      "self": { "href": "/api/v2/booking/reservas/RC-2026-00123" },
      "cancelar": { "href": "/api/v2/booking/reservas/RC-2026-00123/cancelar" }
    }
  }
}
```

#### Códigos de error

| **Código** | **Descripción** |
| --- | --- |
| **400** | Datos del body inválidos o faltantes |
| **409** | El vehículo ya no está disponible para esas fechas |
| **422** | Error de validación de negocio (ej: fecha fin menor a fecha inicio) |
| **500** | Error interno del servidor |

---

### Endpoint 9: Consultar una reserva

| **Atributo** | Detalle |
| --- | --- |
| **Método HTTP** | GET |
| **URL** | `/api/v2/booking/reservas/{codigoReserva}` |
| **Descripción** | Consulta el estado y detalle completo de una reserva existente usando el código de reserva generado por RedCar. |

#### Parámetros de entrada

| **Parámetro** | **Tipo** | **Requerido** | **Descripción** |
| --- | --- | --- | --- |
| `codigoReserva` | string | Sí | Código único de reserva generado por RedCar. Ej: `RC-2026-00123` |

#### Ejemplo de llamada

```
GET /api/v2/booking/reservas/RC-2026-00123
```

#### Response 200 OK

```json
{
  "status": 200,
  "mensaje": "Operación exitosa",
  "data": {
    "codigoReserva": "RC-2026-00123",
    "estadoReserva": "CON",
    "origenCanalReserva": "BOOKING",
    "fechaReservaUtc": "2026-04-10T14:30:00Z",
    "fechaConfirmacionUtc": "2026-04-10T14:31:00Z",
    "fechaCancelacionUtc": null,
    "motivoCancelacion": null,
    "observaciones": "Por favor entregar con tanque lleno",
    "vehiculo": {
      "idVehiculo": 5,
      "codigoInterno": "VEH-004",
      "marca": "Suzuki",
      "modelo": "Grand Vitara"
    },
    "localizacionRecogida": {
      "idLocalizacion": 1,
      "nombre": "Aeropuerto Quito"
    },
    "localizacionDevolucion": {
      "idLocalizacion": 1,
      "nombre": "Aeropuerto Quito"
    },
    "fechaInicio": "2026-04-15",
    "fechaFin": "2026-04-18",
    "horaInicio": "08:00:00",
    "horaFin": "10:00:00",
    "cantidadDias": 3,
    "cliente": {
      "nombres": "Juan Carlos",
      "apellidos": "Pérez Gómez",
      "tipoIdentificacion": "CEDULA",
      "numeroIdentificacion": "1712345678",
      "correo": "juan.perez@email.com",
      "telefono": "0991234567"
    },
    "conductores": [
      {
        "nombres": "Juan Carlos",
        "apellidos": "Pérez Gómez",
        "tipoIdentificacion": "CEDULA",
        "numeroIdentificacion": "1712345678",
        "edadConductor": 35,
        "esPrincipal": true
      },
      {
        "nombres": "María José",
        "apellidos": "López Herrera",
        "tipoIdentificacion": "PASAPORTE",
        "numeroIdentificacion": "AB123456",
        "edadConductor": 29,
        "esPrincipal": false
      }
    ],
    "extras": [
      { "idExtra": 1, "nombre": "GPS", "cantidad": 1, "valorUnitario": 5.00, "subtotal": 5.00 },
      { "idExtra": 2, "nombre": "Silla de bebé", "cantidad": 2, "valorUnitario": 7.50, "subtotal": 15.00 }
    ],
    "subtotalVehiculo": 114.00,
    "subtotalExtras": 20.00,
    "subtotal": 134.00,
    "iva": 20.10,
    "total": 154.10,
    "_links": {
      "self": { "href": "/api/v2/booking/reservas/RC-2026-00123" },
      "factura": { "href": "/api/v2/booking/reservas/RC-2026-00123/factura" },
      "cancelar": { "href": "/api/v2/booking/reservas/RC-2026-00123/cancelar" }
    }
  }
}
```

#### Estados posibles de la reserva

| **Código** | **Significado** |
| --- | --- |
| `PEN` | Pendiente de confirmación |
| `CON` | Confirmada |
| `CAN` | Cancelada |

#### Códigos de error

| **Código** | **Descripción** |
| --- | --- |
| **404** | Reserva no encontrada |
| **500** | Error interno del servidor |
