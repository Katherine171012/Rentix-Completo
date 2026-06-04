# Middleware.Rentix.Interno — endpoints (1:1 con microservicios)

Solo proxy: mismas rutas y JSON que cada MS en Azure. El middleware reenvía `Authorization` y `X-Internal-Service-Key`.

## Seguridad

**Auth** (`api/v1.0/auth`) — sin JWT

| Método | Ruta | Body |
|--------|------|------|
| POST | `/login` | `{ "username", "password" }` |
| POST | `/register` | `{ "idCliente", "username", "correo", "password", "nombreRol?" }` |
| POST | `/logout` | — |

**Interno** (`api/v1.0/interno/...`) — requiere JWT rol **ADMIN** o **ADMINISTRADOR**

| Recurso | Métodos |
|---------|---------|
| `/usuarios` | GET, GET `/{id}`, POST, PUT `/{id}`, POST `/{id}/inactivar`, POST `/{id}/activar`, POST `/{id}/cambiar-clave` |
| `/roles` | GET, GET `/{id}`, POST, PUT `/{id}`, POST `/{id}/inactivar` |
| `/usuarios-roles` | POST `/asignar`, POST `/quitar?idUsuarioRol=`, GET `?idUsuario=` |
| `/auditorias` | GET, GET `/{id}`, POST `/buscar` |

## Catálogo (`api/v1.0/interno/...`)

| Recurso | Métodos |
|---------|---------|
| `/vehiculos` | GET, GET `/consulta`, GET `/catalogo`, GET `/{id}`, POST, PUT `/{id}`, POST `/buscar`, POST `/{id}/inactivar`, POST `/{id}/activar` |
| `/extras` | GET, GET `/{id}`, POST, PUT `/{id}`, POST `/{id}/inactivar` |
| `/marcas-vehiculo` | GET, GET `/{id}`, POST, PUT `/{id}`, POST `/{id}/inactivar` |
| `/categorias-vehiculo` | GET, GET `/{id}`, POST, PUT `/{id}`, POST `/{id}/inactivar` |

## Localizaciones (`api/v1.0/interno/...`)

| Recurso | Métodos |
|---------|---------|
| `/paises` | GET, GET `/{id}`, POST, PUT `/{id}`, POST `/{id}/inactivar` |
| `/ciudades` | GET, GET `/pais/{idPais}`, GET `/{id}`, POST, PUT `/{id}`, POST `/buscar`, POST `/{id}/inactivar` |
| `/localizaciones` | GET, GET `/consulta`, GET `/{id}`, POST, PUT `/{id}`, POST `/buscar`, POST `/{id}/inactivar` |

## Clientes (`api/v1.0/interno/...`)

| Recurso | Métodos |
|---------|---------|
| `/clientes` | GET, GET `/consulta`, GET `/{id}`, GET `/identificacion/{numero}`, POST, PUT `/{id}`, POST `/buscar`, POST `/obtener-o-crear`, POST `/{id}/inactivar` |
| `/conductores` | GET, GET `/consulta`, GET `/{id}`, POST, PUT `/{id}`, POST `/buscar`, POST `/obtener-o-crear`, POST `/{id}/inactivar` |

## Reservas (`api/v1.0/...`)

| Recurso | Métodos |
|---------|---------|
| `/reservas` | GET, GET `/{id}`, POST, PUT `/{id}`, POST `/buscar`, GET `/consulta`, POST `/{id}/confirmar`, POST `/{id}/cancelar`, POST `/{id}/reprogramar`, POST `/{id}/iniciar`, POST `/{id}/finalizar` |
| `/reservas-extras` | POST `/agregar`, POST `/quitar?idReservaXExtra=`, GET `?idReserva=` |
| `/reservas-conductores` | POST `/asignar`, POST `/quitar?idReservaXConductor=`, GET `?idReserva=` |
| `/facturas` | GET, GET `/{id}`, POST `/generar`, POST `/buscar`, GET `/consulta`, POST `/{id}/anular`, GET `/reserva/{reservaId}`, GET `/cliente/{clienteId}`, GET `/{id}/impresion` |
