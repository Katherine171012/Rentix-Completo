# Auditoría Middleware.Rentix.Interno (BFF / Proxy)

## Arquitectura corregida

- **Solo proxy HTTP**: no hay acceso a PostgreSQL/Supabase.
- **JSON idéntico al MS**: el body de entrada se reenvía en bruto (sin re-serializar DTOs).
- **Query string completo**: se reenvía `Request.QueryString` tal cual.
- **Headers**: `Authorization` (JWT) + `X-Internal-Service-Key`.
- **Desarrollo**: middleware en `localhost:5201` (o IIS Express); microservicios en **Azure** (`appsettings.Development.json`).

## Problemas que se corrigieron

| Problema | Corrección |
|----------|------------|
| Swagger vacío ("No operations defined") | Filtro `DocInclusionPredicate` excluía rutas `api/v1/...`; ahora incluye **todos** los endpoints |
| Body POST alterado por `[FromBody]` | Eliminado `[FromBody]`; proxy lee el stream HTTP original |
| Faltaba microservicio **Reservas** | 4 controladores V1 + `ReservasBaseUrl` + HttpClient |
| Faltaba **Auth** (login) | `AuthController` → MS Seguridad |
| URLs localhost en Development | URLs de Production/Azure en `RentixInternoServices` |
| Clientes REST duplicados/desalineados | Un solo `IInternoRequestProxy` |

---

## Mapa de endpoints (middleware → microservicio)

Base Azure (Development): ver `appsettings.Development.json`.

### Seguridad (`RentixHttpClientNames.Seguridad`)

| Middleware | MS real | Método |
|------------|---------|--------|
| `POST /api/v1.0/auth/login` | Igual | Login |
| `POST /api/v1.0/auth/register` | Igual | Registro |
| `POST /api/v1.0/auth/logout` | Igual | Logout |
| `GET/POST/PUT .../interno/usuarios` | Igual | Usuarios |
| `.../interno/roles` | Igual | Roles |
| `.../interno/usuarios-roles` | Igual | Asignar/quitar/listar |
| `.../interno/auditorias` | Igual | Auditoría |

### Clientes (`Clientes`)

| Middleware | MS real |
|------------|---------|
| `.../interno/clientes` (GET, consulta, identificación, POST, PUT, buscar, obtener-o-crear, inactivar) | Igual |
| `.../interno/conductores` | Igual |

### Catálogo (`Catalogo`)

| Middleware | MS real |
|------------|---------|
| `.../interno/vehiculos` | Igual (listar, consulta, catálogo, CRUD, buscar, activar/inactivar) |
| `.../interno/extras` | Igual |
| `.../interno/marcas-vehiculo` | Igual |
| `.../interno/categorias-vehiculo` | Igual |

### Localizaciones (`Localizaciones`)

| Middleware | MS real |
|------------|---------|
| `.../interno/localizaciones` | Igual — incluye teléfono, correo, horario, zona horaria, estado, ciudad en el JSON del MS |
| `.../interno/ciudades` | Igual |
| `.../interno/paises` | Igual |

### Reservas (`Reservas`) — rutas V1 (no llevan `/interno/`)

| Middleware | MS real |
|------------|---------|
| `.../reservas` | Igual — crear, listar, buscar, confirmar, cancelar, reprogramar, etc. |
| `.../facturas` | Igual — generar, buscar, anular, impresión |
| `.../reservas-extras` | Igual |
| `.../reservas-conductores` | Igual |

**Total aproximado: 90+ acciones HTTP** (misma cantidad que los controladores fuente).

---

## Pruebas rápidas (curl)

Reemplace `{KEY}` y `{JWT}` según su entorno.

```bash
# Base local middleware
BASE=http://localhost:5201
KEY=RentixInternalService_DevKey_ChangeInProduction_Min32Chars!

# Catálogo — vehículos (anónimo en MS)
curl -s -H "X-Internal-Service-Key: $KEY" "$BASE/api/v1.0/interno/vehiculos?soloActivos=true"

# Localizaciones — debe traer teléfono, correo, horarioAtencion, etc. si el MS los devuelve
curl -s -H "X-Internal-Service-Key: $KEY" "$BASE/api/v1.0/interno/localizaciones?soloActivos=false"

# Auth — login (sin JWT)
curl -s -X POST -H "Content-Type: application/json" -H "X-Internal-Service-Key: $KEY" \
  -d "{\"usuario\":\"admin\",\"clave\":\"...\"}" "$BASE/api/v1.0/auth/login"

# Reservas — listar (requiere JWT + roles)
curl -s -H "X-Internal-Service-Key: $KEY" -H "Authorization: Bearer {JWT}" \
  "$BASE/api/v1.0/reservas"
```

Swagger: `http://localhost:5201/swagger` — debe listar todos los controladores.

---

## Qué falta / siguientes pasos

| Item | Estado |
|------|--------|
| Integrar **JWT validation** en el middleware (opcional; hoy solo reenvía el token al MS) | Pendiente si el front exige validación en el BFF |
| **Rate limiting / CORS** para el front | Pendiente según despliegue |
| Publicar middleware interno en Azure (App Service aparte de Booking) | Pendiente DevOps |
| Tests automatizados de contrato (snapshot JSON MS vs middleware) | Pendiente |
| Booking V2 sigue en **Middleware.Rentix** (5200), no en este proyecto | Por diseño |
| Si algún campo no aparece (ej. localización en vehículo), verificar **respuesta del MS Catálogo en Azure**, no transformación del middleware | El proxy no filtra campos |

---

## Ejecutar

```bash
dotnet run --project src/Middleware.Rentix.Interno.Api
```
