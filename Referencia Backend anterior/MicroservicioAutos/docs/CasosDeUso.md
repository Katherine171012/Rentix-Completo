# Casos de Uso del Sistema de Alquiler de Vehiculos

Documento elaborado en formato funcional (Actor + Descripcion), siguiendo el estilo de la documentacion del proyecto.

## Actores
- Administrador
- Vendedor
- Cliente
- Sistema

## RF1 - Gestion de clientes

### Caso de uso RF1.1: Listar clientes
- Actor: Administrador
- Descripcion: Permite visualizar el listado general de clientes registrados en el sistema.

### Caso de uso RF1.2: Consultar clientes con filtros
- Actor: Administrador
- Descripcion: Permite consultar clientes mediante criterios y paginacion para facilitar la gestion.

### Caso de uso RF1.3: Obtener cliente por ID
- Actor: Administrador
- Descripcion: Permite visualizar el detalle de un cliente especifico.

### Caso de uso RF1.4: Obtener cliente por identificacion
- Actor: Administrador
- Descripcion: Permite localizar un cliente usando su numero de identificacion.

### Caso de uso RF1.5: Crear cliente
- Actor: Administrador
- Descripcion: Permite registrar un nuevo cliente validando datos obligatorios y reglas de negocio.

### Caso de uso RF1.6: Actualizar cliente
- Actor: Administrador
- Descripcion: Permite modificar la informacion de un cliente existente.

### Caso de uso RF1.7: Buscar clientes
- Actor: Administrador
- Descripcion: Permite realizar busquedas de clientes por distintos parametros.

### Caso de uso RF1.8: Inactivar cliente
- Actor: Administrador
- Descripcion: Permite realizar la eliminacion logica de un cliente mediante cambio de estado.

## RF2 - Gestion de vehiculos

### Caso de uso RF2.1: Listar vehiculos
- Actor: Administrador
- Descripcion: Permite visualizar el listado general de vehiculos del sistema.

### Caso de uso RF2.2: Consultar vehiculos
- Actor: Administrador
- Descripcion: Permite consultar vehiculos con filtros y paginacion.

### Caso de uso RF2.3: Consultar catalogo de vehiculos
- Actor: Cliente
- Descripcion: Permite visualizar el catalogo disponible de vehiculos para renta.

### Caso de uso RF2.4: Obtener vehiculo por ID
- Actor: Administrador, Vendedor, Cliente
- Descripcion: Permite consultar el detalle de un vehiculo especifico.

### Caso de uso RF2.5: Crear vehiculo
- Actor: Administrador
- Descripcion: Permite registrar un nuevo vehiculo con sus atributos correspondientes.

### Caso de uso RF2.6: Actualizar vehiculo
- Actor: Administrador
- Descripcion: Permite modificar los datos de un vehiculo existente.

### Caso de uso RF2.7: Buscar vehiculos
- Actor: Administrador
- Descripcion: Permite buscar vehiculos por parametros de negocio.

### Caso de uso RF2.8: Listar vehiculos disponibles
- Actor: Cliente, Vendedor, Administrador
- Descripcion: Permite consultar vehiculos disponibles para un periodo.

### Caso de uso RF2.9: Consultar disponibilidad de vehiculo
- Actor: Cliente, Vendedor, Administrador
- Descripcion: Permite validar disponibilidad de un vehiculo especifico en fechas dadas.

### Caso de uso RF2.10: Inactivar vehiculo
- Actor: Administrador
- Descripcion: Permite deshabilitar logicamente un vehiculo.

### Caso de uso RF2.11: Activar vehiculo
- Actor: Administrador
- Descripcion: Permite habilitar nuevamente un vehiculo.

### Caso de uso RF2.12: Poner vehiculo en mantenimiento
- Actor: Administrador
- Descripcion: Permite cambiar el estado del vehiculo a mantenimiento.

### Caso de uso RF2.13: Marcar vehiculo como disponible
- Actor: Administrador
- Descripcion: Permite cambiar el estado del vehiculo a disponible para su uso.

## RF3 - Gestion de reservas

### Caso de uso RF3.1: Validar disponibilidad para flujo commerce
- Actor: Cliente
- Descripcion: Permite validar disponibilidad de vehiculos dentro del flujo de compra o checkout.

### Caso de uso RF3.2: Listar reservas
- Actor: Administrador, Vendedor, Cliente
- Descripcion: Permite visualizar el listado de reservas registradas.

### Caso de uso RF3.3: Obtener reserva por ID
- Actor: Administrador, Vendedor, Cliente
- Descripcion: Permite visualizar el detalle de una reserva en particular.

### Caso de uso RF3.4: Crear reserva
- Actor: Administrador, Vendedor, Cliente
- Descripcion: Permite registrar una nueva reserva asociada a cliente y vehiculo.

### Caso de uso RF3.5: Actualizar reserva
- Actor: Administrador, Vendedor
- Descripcion: Permite modificar datos permitidos de una reserva.

### Caso de uso RF3.6: Buscar reservas
- Actor: Administrador, Vendedor
- Descripcion: Permite consultar reservas por criterios de filtro.

### Caso de uso RF3.7: Consultar reservas
- Actor: Administrador, Vendedor, Cliente
- Descripcion: Permite consultar reservas con mecanismos de paginacion.

### Caso de uso RF3.8: Confirmar reserva
- Actor: Administrador, Vendedor, Cliente
- Descripcion: Permite confirmar una reserva de acuerdo con las reglas del sistema.

### Caso de uso RF3.9: Cancelar reserva
- Actor: Administrador, Vendedor
- Descripcion: Permite cancelar una reserva vigente.

### Caso de uso RF3.10: Reprogramar reserva
- Actor: Administrador, Vendedor
- Descripcion: Permite cambiar fechas de una reserva existente.

### Caso de uso RF3.11: Iniciar reserva
- Actor: Administrador, Vendedor
- Descripcion: Permite marcar el inicio de la ejecucion de una reserva.

### Caso de uso RF3.12: Finalizar reserva
- Actor: Administrador, Vendedor
- Descripcion: Permite marcar el cierre de una reserva.

## RF4 - Gestion de conductores

### Caso de uso RF4.1: Listar conductores
- Actor: Administrador, Vendedor
- Descripcion: Permite visualizar el listado de conductores registrados.

### Caso de uso RF4.2: Consultar conductores
- Actor: Administrador, Vendedor
- Descripcion: Permite consultar conductores con filtros y paginacion.

### Caso de uso RF4.3: Obtener conductor por ID
- Actor: Administrador, Vendedor
- Descripcion: Permite visualizar el detalle de un conductor.

### Caso de uso RF4.4: Crear conductor
- Actor: Administrador, Vendedor, Cliente
- Descripcion: Permite registrar un conductor para su uso en reservas.

### Caso de uso RF4.5: Actualizar conductor
- Actor: Administrador, Vendedor
- Descripcion: Permite modificar informacion del conductor.

### Caso de uso RF4.6: Buscar conductores
- Actor: Administrador, Vendedor
- Descripcion: Permite buscar conductores por parametros.

### Caso de uso RF4.7: Inactivar conductor
- Actor: Administrador, Vendedor
- Descripcion: Permite inactivar logicamente un conductor.

## RF5 - Gestion de extras

### Caso de uso RF5.1: Listar extras
- Actor: Administrador, Vendedor
- Descripcion: Permite visualizar el listado de extras disponibles.

### Caso de uso RF5.2: Obtener extra por ID
- Actor: Administrador, Vendedor
- Descripcion: Permite visualizar detalle de un extra.

### Caso de uso RF5.3: Crear extra
- Actor: Administrador, Vendedor
- Descripcion: Permite registrar un nuevo extra en el sistema.

### Caso de uso RF5.4: Actualizar extra
- Actor: Administrador, Vendedor
- Descripcion: Permite modificar la informacion de un extra.

### Caso de uso RF5.5: Inactivar extra
- Actor: Administrador, Vendedor
- Descripcion: Permite inactivar logicamente un extra.

## RF6 - Gestion de reserva-conductor

### Caso de uso RF6.1: Asignar conductor a reserva
- Actor: Administrador, Vendedor, Cliente
- Descripcion: Permite asociar un conductor a una reserva, incluyendo principal y secundarios.

### Caso de uso RF6.2: Quitar conductor de reserva
- Actor: Administrador, Vendedor, Cliente
- Descripcion: Permite retirar la asociacion de un conductor con una reserva.

### Caso de uso RF6.3: Listar conductores por reserva
- Actor: Administrador, Vendedor, Cliente
- Descripcion: Permite visualizar los conductores asociados a una reserva.

## RF7 - Gestion de reserva-extra

### Caso de uso RF7.1: Agregar extra a reserva
- Actor: Administrador, Vendedor, Cliente
- Descripcion: Permite asociar uno o varios extras a una reserva.

### Caso de uso RF7.2: Quitar extra de reserva
- Actor: Administrador, Vendedor, Cliente
- Descripcion: Permite eliminar un extra previamente asociado a una reserva.

### Caso de uso RF7.3: Listar extras por reserva
- Actor: Administrador, Vendedor, Cliente
- Descripcion: Permite consultar los extras de una reserva.

## RF8 - Gestion de facturacion

### Caso de uso RF8.1: Listar facturas
- Actor: Administrador, Vendedor
- Descripcion: Permite visualizar el listado general de facturas.

### Caso de uso RF8.2: Obtener factura por ID
- Actor: Administrador, Vendedor
- Descripcion: Permite consultar el detalle de una factura.

### Caso de uso RF8.3: Generar factura
- Actor: Administrador, Vendedor
- Descripcion: Permite generar una factura a partir de una reserva.

### Caso de uso RF8.4: Buscar facturas
- Actor: Administrador, Vendedor
- Descripcion: Permite buscar facturas por criterios.

### Caso de uso RF8.5: Consultar facturas
- Actor: Administrador, Vendedor
- Descripcion: Permite consultar facturas con paginacion.

### Caso de uso RF8.6: Anular factura
- Actor: Administrador, Vendedor
- Descripcion: Permite anular una factura registrada.

### Caso de uso RF8.7: Consultar factura por reserva
- Actor: Administrador, Vendedor
- Descripcion: Permite obtener la factura relacionada a una reserva.

### Caso de uso RF8.8: Consultar facturas por cliente
- Actor: Administrador, Vendedor
- Descripcion: Permite obtener todas las facturas de un cliente.

### Caso de uso RF8.9: Obtener impresion de factura
- Actor: Administrador, Vendedor
- Descripcion: Permite obtener la vista o salida imprimible de una factura.

## RF9 - Gestion de usuarios y roles

### Caso de uso RF9.1: Listar usuarios
- Actor: Administrador
- Descripcion: Permite visualizar usuarios del sistema.

### Caso de uso RF9.2: Obtener usuario por ID
- Actor: Administrador
- Descripcion: Permite visualizar el detalle de un usuario.

### Caso de uso RF9.3: Crear usuario
- Actor: Administrador
- Descripcion: Permite registrar un nuevo usuario del sistema.

### Caso de uso RF9.4: Actualizar usuario
- Actor: Administrador
- Descripcion: Permite actualizar datos de un usuario.

### Caso de uso RF9.5: Buscar usuarios
- Actor: Administrador
- Descripcion: Permite buscar usuarios por parametros.

### Caso de uso RF9.6: Inactivar usuario
- Actor: Administrador
- Descripcion: Permite inactivar logicamente un usuario.

### Caso de uso RF9.7: Activar usuario
- Actor: Administrador
- Descripcion: Permite activar nuevamente un usuario.

### Caso de uso RF9.8: Cambiar clave de usuario
- Actor: Administrador
- Descripcion: Permite actualizar la contrasena de un usuario.

### Caso de uso RF9.9: Listar roles
- Actor: Administrador
- Descripcion: Permite visualizar roles del sistema.

### Caso de uso RF9.10: Obtener rol por ID
- Actor: Administrador
- Descripcion: Permite visualizar detalle de un rol.

### Caso de uso RF9.11: Crear rol
- Actor: Administrador
- Descripcion: Permite registrar un nuevo rol.

### Caso de uso RF9.12: Actualizar rol
- Actor: Administrador
- Descripcion: Permite actualizar informacion de rol.

### Caso de uso RF9.13: Inactivar rol
- Actor: Administrador
- Descripcion: Permite inactivar un rol.

### Caso de uso RF9.14: Asignar rol a usuario
- Actor: Administrador
- Descripcion: Permite asociar un rol a un usuario.

### Caso de uso RF9.15: Quitar rol a usuario
- Actor: Administrador
- Descripcion: Permite retirar un rol asociado a un usuario.

### Caso de uso RF9.16: Listar roles por usuario
- Actor: Administrador
- Descripcion: Permite consultar los roles de un usuario.

## RF10 - Gestion territorial y catalogos maestros

### Caso de uso RF10.1: Listar paises
- Actor: Administrador
- Descripcion: Permite visualizar paises registrados.

### Caso de uso RF10.2: Obtener pais por ID
- Actor: Administrador
- Descripcion: Permite visualizar detalle de un pais.

### Caso de uso RF10.3: Crear pais
- Actor: Administrador
- Descripcion: Permite registrar un nuevo pais.

### Caso de uso RF10.4: Actualizar pais
- Actor: Administrador
- Descripcion: Permite actualizar informacion de pais.

### Caso de uso RF10.5: Inactivar pais
- Actor: Administrador
- Descripcion: Permite inactivar logicamente un pais.

### Caso de uso RF10.6: Listar ciudades
- Actor: Administrador
- Descripcion: Permite visualizar ciudades registradas.

### Caso de uso RF10.7: Listar ciudades por pais
- Actor: Administrador
- Descripcion: Permite consultar ciudades filtradas por pais.

### Caso de uso RF10.8: Obtener ciudad por ID
- Actor: Administrador
- Descripcion: Permite visualizar el detalle de una ciudad.

### Caso de uso RF10.9: Crear ciudad
- Actor: Administrador
- Descripcion: Permite registrar una nueva ciudad.

### Caso de uso RF10.10: Actualizar ciudad
- Actor: Administrador
- Descripcion: Permite actualizar informacion de ciudad.

### Caso de uso RF10.11: Buscar ciudades
- Actor: Administrador
- Descripcion: Permite buscar ciudades por criterios.

### Caso de uso RF10.12: Inactivar ciudad
- Actor: Administrador
- Descripcion: Permite inactivar logicamente una ciudad.

### Caso de uso RF10.13: Listar marcas de vehiculo
- Actor: Administrador
- Descripcion: Permite visualizar marcas de vehiculo registradas.

### Caso de uso RF10.14: Obtener marca por ID
- Actor: Administrador
- Descripcion: Permite visualizar detalle de marca.

### Caso de uso RF10.15: Crear marca
- Actor: Administrador
- Descripcion: Permite registrar una nueva marca.

### Caso de uso RF10.16: Actualizar marca
- Actor: Administrador
- Descripcion: Permite actualizar informacion de marca.

### Caso de uso RF10.17: Inactivar marca
- Actor: Administrador
- Descripcion: Permite inactivar una marca.

### Caso de uso RF10.18: Listar categorias de vehiculo
- Actor: Administrador
- Descripcion: Permite visualizar categorias registradas.

### Caso de uso RF10.19: Obtener categoria por ID
- Actor: Administrador
- Descripcion: Permite visualizar detalle de categoria.

### Caso de uso RF10.20: Crear categoria
- Actor: Administrador
- Descripcion: Permite registrar una categoria de vehiculo.

### Caso de uso RF10.21: Actualizar categoria
- Actor: Administrador
- Descripcion: Permite actualizar informacion de categoria.

### Caso de uso RF10.22: Inactivar categoria
- Actor: Administrador
- Descripcion: Permite inactivar una categoria.

### Caso de uso RF10.23: Listar localizaciones
- Actor: Administrador
- Descripcion: Permite visualizar localizaciones registradas.

### Caso de uso RF10.24: Consultar localizaciones
- Actor: Administrador
- Descripcion: Permite consultar localizaciones con filtros.

### Caso de uso RF10.25: Obtener localizacion por ID
- Actor: Administrador
- Descripcion: Permite visualizar detalle de localizacion.

### Caso de uso RF10.26: Crear localizacion
- Actor: Administrador
- Descripcion: Permite registrar una nueva localizacion.

### Caso de uso RF10.27: Actualizar localizacion
- Actor: Administrador
- Descripcion: Permite actualizar informacion de localizacion.

### Caso de uso RF10.28: Buscar localizaciones
- Actor: Administrador
- Descripcion: Permite buscar localizaciones por parametros.

### Caso de uso RF10.29: Inactivar localizacion
- Actor: Administrador
- Descripcion: Permite inactivar logicamente una localizacion.

## RF11 - Gestion de autenticacion

### Caso de uso RF11.1: Iniciar sesion
- Actor: Administrador, Vendedor, Cliente
- Descripcion: Permite autenticarse en el sistema con credenciales validas.

### Caso de uso RF11.2: Registrar cliente en autenticacion
- Actor: Cliente
- Descripcion: Permite crear cuenta cliente desde el modulo de autenticacion.

### Caso de uso RF11.3: Cerrar sesion
- Actor: Administrador, Vendedor, Cliente
- Descripcion: Permite finalizar la sesion activa.

## RF12 - Gestion de auditoria

### Caso de uso RF12.1: Listar auditorias
- Actor: Administrador
- Descripcion: Permite visualizar eventos de auditoria del sistema.

### Caso de uso RF12.2: Obtener auditoria por ID
- Actor: Administrador
- Descripcion: Permite consultar el detalle de un evento de auditoria.

### Caso de uso RF12.3: Buscar auditorias
- Actor: Administrador
- Descripcion: Permite filtrar eventos de auditoria por criterios.
