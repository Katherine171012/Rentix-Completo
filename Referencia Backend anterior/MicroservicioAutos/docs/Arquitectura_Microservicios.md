# Propuesta de Arquitectura de Microservicios
**Proyecto:** Sistema de Alquiler de Vehículos

Basado en los principios de **Diseño Guiado por el Dominio (DDD - Domain-Driven Design)**, el proyecto monolítico actual se dividirá en microservicios agrupando la lógica de negocio por **"Contextos Delimitados" (Bounded Contexts)**. 

A continuación se detalla la propuesta de separación por microservicios, mapeando los casos de uso (RFs) y las entidades de la base de datos a sus respectivos dominios.

## 1. Microservicio de Identidad y Accesos (IAM Service)
**Responsabilidad:** Gestionar la seguridad, autenticación, autorización y los usuarios del sistema (empleados, administradores).

* **Casos de Uso:** 
  * RF9 - Gestión de usuarios y roles
  * RF11 - Gestión de autenticación
* **Tablas / Entidades:**
  * `UsuarioAppEntity`
  * `RolEntity`
  * `UsuarioRolEntity`

## 2. Microservicio de Clientes (Customer Service)
**Responsabilidad:** Administrar la información de los clientes (quienes alquilan los vehículos). Se separa de los usuarios del sistema porque los clientes pueden tener reglas de negocio muy distintas (scoring, validación de identidad externa, historial de renta).

* **Casos de Uso:** 
  * RF1 - Gestión de clientes
* **Tablas / Entidades:**
  * `ClienteEntity`

## 3. Microservicio de Flota y Catálogos (Fleet & Catalog Service)
**Responsabilidad:** Administrar el inventario de vehículos, sus características técnicas y las ubicaciones físicas donde pueden ser retirados o devueltos. Agrupa también los catálogos maestros relacionados a la flota territorial.

* **Casos de Uso:** 
  * RF2 - Gestión de vehículos
  * RF10 - Gestión territorial y catálogos maestros (Países, Ciudades, Marcas, Categorías, Localizaciones)
* **Tablas / Entidades:**
  * `VehiculoEntity`
  * `MarcaVehiculoEntity`
  * `CategoriaVehiculoEntity`
  * `LocalizacionEntity`
  * `PaisEntity`
  * `CiudadEntity`

## 4. Microservicio de Reservas y Facturación (Booking & Billing Service)
**Responsabilidad:** Es el motor (core) del sistema. Gestiona todo el ciclo de vida del alquiler de un vehículo, verificando disponibilidad, asociando complementos (extras y conductores adicionales) y gestionando la facturación, cobros e impuestos de dicha reserva. Al unir ambos contextos, se reduce la complejidad de la comunicación transaccional entre una reserva confirmada y su pago.

* **Casos de Uso:** 
  * RF3 - Gestión de reservas
  * RF4 - Gestión de conductores
  * RF5 - Gestión de extras
  * RF6 - Gestión de reserva-conductor
  * RF7 - Gestión de reserva-extra
  * RF8 - Gestión de facturación
* **Tablas / Entidades:**
  * `ReservaEntity`
  * `ConductorEntity` *(Los conductores secundarios solo tienen sentido en el contexto de una reserva)*
  * `ExtraEntity` *(Servicios o ítems adicionales para la reserva)*
  * `ReservaConductorEntity`
  * `ReservaExtraEntity`
  * `FacturaEntity`

## 5. Microservicio de Auditoría (Audit & Logging Service)
**Responsabilidad:** Ser el punto centralizado donde todos los demás microservicios envían sus logs y eventos críticos de negocio de manera segura.

* **Casos de Uso:** 
  * RF12 - Gestión de auditoría
* **Tablas / Entidades:**
  * `AuditoriaEntity`

---

## Patrones de Comunicación Recomendados

1. **Comunicación Síncrona (HTTP/REST o gRPC):**
   * Utilizar para lecturas inmediatas y necesarias entre dominios. Por ejemplo, el *Microservicio de Reservas y Facturación* consulta al *Microservicio de Flota* para verificar la disponibilidad de un vehículo en una fecha específica.

2. **Comunicación Asíncrona (Eventos/Mensajería - ej. RabbitMQ, Kafka, Azure Service Bus):**
   * Utilizar para flujos de negocio desconectados. Por ejemplo:
     * Al crearse una factura pagada en el *Microservicio de Reservas y Facturación*, se puede emitir un evento que notifique a otros sistemas (ej. reportes financieros externos si existieran).
     * Acciones críticas de todos los microservicios emiten eventos que el *Microservicio de Auditoría* consume para guardar en su bitácora.

3. **Aislamiento de Datos (Database per Service):**
   * Cada uno de los 5 microservicios propuestos debe poseer su propia base de datos (o al menos un esquema aislado) con sus entidades respectivas, garantizando así un bajo acoplamiento y permitiendo escalar las bases de datos de forma independiente.
