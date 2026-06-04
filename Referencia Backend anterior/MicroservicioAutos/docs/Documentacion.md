INTRODUCCIÓN 
En la actualidad, la digitalización de los servicios ha transformado la manera en que las personas acceden a soluciones de transporte. El alquiler de vehículos se ha convertido en una alternativa práctica y flexible frente a la compra de automóviles o el uso de transporte público. Sin embargo, muchos sistemas de alquiler aún presentan limitaciones en cuanto a disponibilidad en tiempo real, procesos manuales, y falta de integración con plataformas digitales modernas.
En este contexto, surge la necesidad de desarrollar un sistema de alquiler de autos eficiente, intuitivo y accesible, que permita a los usuarios consultar, reservar y gestionar vehículos de manera rápida y segura. Además, este sistema estará integrado con una plataforma de tipo booking, lo que facilitará la planificación de viajes al permitir a los usuarios gestionar en un solo entorno servicios como transporte, alojamiento u otras reservas.
El sistema propuesto busca optimizar la gestión administrativa del negocio, mejorar la experiencia del usuario y garantizar un control adecuado de los vehículos, reservas y clientes, mediante el uso de tecnologías modernas y un enfoque centrado en el usuario.
FASE REQUERIMIENTOS 
En la fase de requerimientos se recopilan y analizan las necesidades del sistema para definir de forma clara su comportamiento y alcance. Se establecen los requerimientos funcionales, detallando los casos de uso, niveles de funcionalidad y reglas de negocio. Asimismo, se definen los requerimientos no funcionales relacionados con usabilidad, rendimiento y seguridad, junto con sus parámetros. Esta fase sirve como base para el diseño, la implementación y la planificación de pruebas del sistema.
Requerimientos funcionales 
En el presente proyecto se establecieron las reglas del negocio, las cuales determinan las condiciones, restricciones y políticas que rigen el funcionamiento del sistema y garantizan que los procesos se alineen con los objetivos de la organización.
Reglas generales del negocio 
•	El cliente debe estar registrado en el sistema para poder realizar una reserva.
•	Un vehículo debe estar disponible para poder ser reservado.
•	No se permite la superposición de reservas para un mismo vehículo en un mismo rango de fechas.
•	Toda reserva debe tener una fecha de inicio y una fecha de fin válidas.
•	Una reserva debe estar asociada a un pago para ser confirmada.
•	El sistema debe permitir la recepción de reservas desde plataformas externas.
Casos de Uso - Nivel general
En este proyecto se definió el diagrama general de casos de uso. Dicho diagrama presenta las funcionalidades principales que el sistema ofrecerá. 
 
Nivel 1 -Gestión de clientes 
 
Nivel 1- Gestión de vehículos
 




Nivel 1 – Gestión de reservas 
 
Nivel 1 – Gestión de pagos 
 
Nivel 1 – Gestión de cuenta 
 
Nivel 1 – Búsqueda vehículo
 
Nivel 1 – Gestión reservas externas 
 
Nivel 1 - Sincronización de vehículos
 
Casos de uso a detalle

 
RF1 -Gestión de clientes 
Caso de uso F1.1: Ingresar Cliente 
  
Actor: Administrador 
Descripción: 
Permite al Administrador registrar un nuevo cliente en el sistema, validando que la información ingresada sea completa, correcta y no duplicada antes de almacenarla en la base de datos. 
Flujo principal
1.	El Administrador selecciona la opción “Crear nuevo cliente” desde la pantalla principal del módulo de clientes.
2.	El sistema presenta el formulario de registro de clientes vacío.
3.	El sistema solicita el ingreso de los datos del cliente.
4.	El Administrador ingresa los datos del cliente.
5.	El Administrador presiona el botón “Guardar Cliente”
6.	El sistema valida que la identificación ingresada sea numérica.
5.1 Si el tipo de dato es inválido, se ejecuta el Flujo Alterno 5A.
7.	El sistema valida la longitud de la identificación (10 o 13 dígitos).
6.1 Si la longitud es inválida, se ejecuta el Flujo Alterno 6B.
8.	El sistema verifica que no exista un cliente registrado con la misma identificación.
7.1 Si el cliente ya existe, se ejecuta el Flujo Alterno 7A.
9.	El sistema valida que todos los campos obligatorios estén completos.
9.1 Si existen campos obligatorios vacíos, se ejecuta el Flujo Alterno 9A.
10.	El sistema valida el formato de los datos ingresados.
10.1 Si el formato es inválido, se ejecuta el Flujo Alterno 10A.
11.	El sistema valida que los datos ingresados cumplan las reglas de negocio.
12.	El sistema prepara la información del cliente para su almacenamiento.
13.	El sistema intenta guardar el cliente en la base de datos.
14.	El sistema registra el cliente correctamente con estado ACT.
15.	El sistema confirma que la operación fue exitosa.
16.	El sistema muestra M1 – Cliente registrado correctamente.
17.	El sistema finaliza el caso de uso.
Flujos alternos
5A – Tipo de dato inválido
1.	El sistema detecta que la identificación ingresada no es numérica.
2.	El sistema muestra M8 – Identificación inválida.
3.	El sistema mantiene el formulario activo.
4.	El sistema retorna al paso 4 del flujo principal.
6B – Longitud de identificación inválida
1.	El sistema detecta que la identificación no tiene 10 ni 13 dígitos.
2.	El sistema muestra M7 – Longitud de identificación inválida.
3.	El sistema mantiene el formulario activo.
4.	El sistema retorna al paso 4 del flujo principal.
7A – Cliente duplicado
1.	El sistema detecta un cliente previamente registrado con la misma identificación.
2.	El sistema muestra M10 – Cliente duplicado.
3.	El sistema mantiene el formulario activo.
4.	El sistema retorna al paso 4 del flujo principal.
9A – Campos obligatorios incompletos
1.	El sistema detecta campos obligatorios sin completar.
2.	El sistema muestra M11 – Campos obligatorios incompletos.
3.	El sistema mantiene el formulario activo.
4.	El sistema retorna al paso 8 del flujo principal.
10A – Formato de dato inválido
1.	El sistema detecta un formato incorrecto en los datos ingresados (correo electrónico).
2.	El sistema muestra M23 – Formato de correo inválido.
3.	El sistema mantiene el formulario activo.
4.	El sistema retorna al paso 8 del flujo principal.
Excepciones
•	E1 – Falla de conexión a la base de datos:
Ocurre al verificar duplicidad o al intentar guardar el cliente. El sistema cancela la operación y muestra el mensaje correspondiente.
•	E3 – Error en la ejecución de consultas SQL:
Ocurre durante el almacenamiento del cliente. El sistema revierte la transacción y finaliza el caso de uso.
•	E12 – Error inesperado del sistema:
Ocurre en cualquier punto del proceso. El sistema finaliza el caso de uso de forma controlada.
Reglas del Negocio
•	La identificación del cliente es obligatoria y debe ser numérica.
•	La identificación debe tener una longitud válida de 10 o 13 dígitos.
•	No se permite registrar clientes con identificación duplicada.
•	Todos los campos obligatorios deben completarse antes de guardar la información.
•	El correo electrónico debe cumplir con un formato válido.
•	El cliente se registra inicialmente con estado ACT.
•	La creación del cliente se maneja como una transacción; si ocurre un error, el sistema revierte la operación.
•	El cliente no se elimina físicamente del sistema, solo puede cambiar su estado.
•	El sistema garantiza la consistencia de la información almacenada.
Caso de uso F6.2: Modificar Cliente 
  
Actor: Administrador 
Descripción: 
Permite al Administrador actualizar la información de un cliente previamente registrado en el sistema, validando que los cambios sean correctos, coherentes y cumplan las reglas de negocio antes de guardarse. 
Flujo principal
1.	El Administrador selecciona la opción “Editar” sobre un cliente desde el listado.
2.	El sistema presenta el formulario de edición con la información actual del cliente.
3.	El sistema muestra el ID del cliente y la identificación en modo solo lectura.
4.	El Administrador modifica los datos permitidos del cliente.
5.	El Administrador presiona la opción “Guardar Cambios”.
6.	El sistema valida que los campos obligatorios estén completos.
6.1 Si existen campos obligatorios vacíos, se ejecuta el Flujo Alterno 6A.
7.	El sistema valida el formato de los datos ingresados.
7.1 Si el formato es inválido, se ejecuta el Flujo Alterno 7A.
8.	El sistema valida que los datos ingresados cumplan las reglas de negocio.
9.	El sistema prepara la información del cliente para su actualización.
10.	El sistema intenta actualizar los datos del cliente en la base de datos.
11.	El sistema actualiza correctamente la información del cliente.
12.	El sistema muestra M2 – Cliente actualizado correctamente.
13.	El sistema finaliza el caso de uso.
Flujos alternos
6A – Campos obligatorios incompletos
1.	El sistema detecta que uno o más campos obligatorios no han sido completados.
2.	El sistema muestra M11 – Campos obligatorios incompletos.
3.	El sistema mantiene el formulario de edición activo.
4.	El sistema retorna al paso 4 del flujo principal.
7A – Formato de dato inválido
1.	El sistema detecta un formato incorrecto en los datos ingresados (correo electrónico).
2.	El sistema muestra M23 – Formato de correo inválido.
3.	El sistema mantiene el formulario de edición activo.
4.	El sistema retorna al paso 4 del flujo principal.
Excepciones
•	E3 – Error en la ejecución de consultas SQL:
Ocurre durante la actualización de los datos del cliente. El sistema revierte la operación y finaliza el caso de uso.
•	E12 – Error inesperado del sistema:
Ocurre en cualquier punto del proceso. El sistema finaliza el caso de uso de forma controlada.
Reglas del Negocio
•	El ID del cliente no puede ser modificado.
•	La identificación del cliente no puede ser modificada.
•	Todos los campos obligatorios deben completarse antes de guardar los cambios.
•	El correo electrónico debe cumplir con el formato válido definido por el sistema.
•	La actualización del cliente se maneja como una transacción; si ocurre un error, el sistema revierte la operación.
•	El sistema garantiza la consistencia de la información actualizada. 
Caso de uso F6.3: Eliminar Cliente 
  
Actor: Administrador 
Descripción: 
Permite al Administrador eliminar un cliente del sistema mediante un proceso de confirmación. Al confirmar la eliminación, el sistema realiza una eliminación lógica cambiando el estado del cliente, sin borrar físicamente el registro de la base de datos
Flujo principal 
1.	El Administrador selecciona la opción “Eliminar” sobre un cliente desde el listado.
2.	El sistema muestra una ventana de confirmación de eliminación con la información del cliente.
3.	El sistema solicita confirmación para eliminar el cliente.
4.	El Administrador confirma la eliminación seleccionando la opción “Sí, eliminar”.
5.	El sistema inicia el proceso de eliminación del cliente.
6.	El sistema actualiza el estado del cliente a INA(Inactivo).
7.	El sistema confirma que la operación se realizó correctamente.
8.	El sistema muestra M3 – Cliente eliminado correctamente.
9.	El sistema finaliza el caso de uso.
Flujos alternos 
4A – Cancelar de eliminación 
1.	El Administrador selecciona la opción “Cancelar”.
2.	El sistema cancela el proceso de eliminación.
3.	El sistema retorna al listado de clientes.
4.	El sistema muestra M5 – Operación cancelada.
Excepciones 
•	E1 – Falla de conexión a la base de datos: 
Ocurre al intentar eliminar el cliente. El sistema cancela la operación y registra el error. 
•	E3 – Error en la ejecución de consultas SQL: 
Ocurre durante la eliminación del cliente. El sistema revierte la operación y finaliza el caso de uso. 
•	E6 – Violación de restricciones de integridad: 
Ocurre si el cliente está relacionado con otros registros (por ejemplo, facturas). El sistema cancela la eliminación y registra el evento. 
•	E7 – Error en el manejo de transacciones: 
Ocurre si la eliminación no puede completarse correctamente. El sistema revierte los cambios. 
•	E12 – Error inesperado del sistema: 
Ocurre en cualquier punto del proceso. El sistema finaliza el caso de uso de forma controlada. 
Reglas del Negocio  
1.	El cliente no se elimina físicamente de la base de datos.
2.	La eliminación del cliente se realiza mediante un cambio de estado a INA.
3.	El sistema debe solicitar confirmación antes de ejecutar la eliminación.
4.	La eliminación del cliente se maneja como una transacción; si ocurre un error, el sistema revierte la operación.
5.	El sistema garantiza la integridad y consistencia de la información almacenada.
Caso de uso F6.4.1: Consultar Clientes (Consulta General) 
  
Actor: Administrador 
Descripción:
Permite al Administrador visualizar el listado general de clientes registrados en el sistema, mostrando su información principal, estado actual y opciones de acción disponibles, de acuerdo con las reglas del sistema.
Flujo principal
1.	El Administrador accede al módulo Clientes.
2.	El sistema obtiene el listado de clientes registrados.
3.	El sistema ordena los clientes según su estado.
4.	El sistema presenta el listado paginado de clientes.
5.	El sistema muestra la información principal de cada cliente.
6.	El sistema muestra el estado actual de cada cliente.
7.	El sistema habilita las acciones disponibles según el estado del cliente.
8.	El Administrador navega por las páginas del listado.
9.	El Administrador selecciona la cantidad de registros a mostrar por página.
10.	El sistema actualiza el listado según la cantidad seleccionada.
11.	El sistema mantiene visible el listado general de clientes.
12.	El sistema finaliza el caso de uso.
Flujos alternos
7A – Cliente no activo
1.	El sistema detecta que el cliente no se encuentra en estado activo.
2.	El sistema deshabilita las opciones de edición y eliminación.
3.	El sistema muestra únicamente la opción de visualización.
4.	El sistema mantiene el listado de clientes visible.
Excepciones
•	E12 – Error inesperado del sistema:
Ocurre al obtener o presentar el listado de clientes. El sistema muestra el mensaje correspondiente y finaliza el caso de uso de forma controlada.
Reglas del Negocio
•	El sistema debe mostrar todos los clientes registrados.
•	Los clientes se ordenan por estado.
•	Solo los clientes en estado ACT pueden ser editados o eliminados.
•	Los clientes en estado SUS o INA solo pueden ser visualizados.
•	El listado de clientes se presenta de forma paginada.
•	El Administrador puede seleccionar la cantidad de registros por página.
•	El sistema garantiza la consistencia de la información mostrada.
Caso de uso F6.4.2: Consultar Cliente por Parámetros 
  
Actor: Administrador 
Descripción: 
Permite al Administrador consultar clientes registrados en el sistema mediante un criterio de búsqueda específico. Al ejecutar la consulta, el sistema valida la información ingresada y presenta los resultados encontrados de forma paginada.
Flujo principal 
1.	El Administrador selecciona la opción “Consulta por parámetro” desde el módulo Clientes.
2.	El sistema despliega el panel de búsqueda por parámetro.
3.	El Administrador selecciona el criterio de búsqueda.
4.	El Administrador ingresa el valor correspondiente al criterio seleccionado.
5.	El Administrador presiona la opción “Buscar”.
6.	El sistema valida que se haya seleccionado un criterio y que el valor de búsqueda no esté vacío.
6.1 Si la validación falla, se ejecuta el Flujo Alterno 6A.
7.	El sistema ejecuta la consulta según el criterio seleccionado.
8.	El sistema obtiene los clientes que coinciden con el parámetro ingresado.
9.	El sistema presenta el listado de resultados encontrados.
10.	El sistema muestra las acciones disponibles según el estado del cliente.
11.	El Administrador puede realizar una nueva consulta o volver al listado general.
12.	El sistema finaliza el caso de uso.
Flujos alternos 
6A – Parámetro de búsqueda inválido o vacío
1.	El sistema detecta que no se ha seleccionado un criterio o que el valor de búsqueda está vacío.
2.	El sistema muestra M57 – Parámetro de búsqueda inválido.
3.	El sistema mantiene el panel de búsqueda activo.
4.	El sistema retorna al paso 3 del flujo principal.
8A – Sin resultados encontrados
1.	El sistema ejecuta la consulta y no encuentra coincidencias.
2.	El sistema muestra M59 – No se encontraron resultados.
3.	El sistema mantiene el panel de búsqueda visible.
4.	El sistema finaliza el caso de uso.
Excepciones 
•	E1 – Falla de conexión a la base de datos: 
Ocurre al ejecutar la consulta filtrada. El sistema cancela la operación. 
•	E3 – Error en la ejecución de consultas SQL: 
Ocurre durante la búsqueda por parámetros. El sistema finaliza el proceso. 
•	E10 – Error de conversión de datos: 
Ocurre al procesar los resultados. El sistema cancela la consulta. 
•	E12 – Error inesperado del sistema: 
Ocurre en cualquier punto del proceso. El sistema finaliza el caso de uso. 
Reglas del Negocio  
•	El criterio de búsqueda debe ser seleccionado obligatoriamente.
•	El valor de búsqueda no puede estar vacío.
•	El sistema permite buscar clientes por nombre, identificación, correo electrónico o ciudad.
•	La búsqueda por ciudad se realiza mediante selección de una ciudad existente.
•	Los resultados se presentan de forma paginada.
•	Las acciones disponibles dependen del estado del cliente.
•	El sistema garantiza la consistencia de la información mostrada.
Requerimientos no funcionales
Clasificación de Somerville 
 
En el presente proyecto, los requerimientos no funcionales establecen los atributos de calidad que debe cumplir el sistema de gestión de proveedores, productos y clientes para asegurar una correcta experiencia de uso, desempeño adecuado y protección de la información.
Usabilidad 
La usabilidad se refiere a la facilidad con la que los usuarios pueden aprender, comprender y utilizar el sistema de gestión de proveedores, productos y clientes de manera correcta y eficiente.
Parámetros aplicados al proyecto:
•	El sistema aplica heurísticas de usabilidad de Nielsen, como la visibilidad del estado del sistema, mostrando mensajes de confirmación al registrar, editar o eliminar proveedores, productos y clientes.
•	Se implementa la prevención de errores mediante validaciones en los formularios antes de guardar la información.
•	Las funcionalidades principales del sistema son accesibles de forma clara e intuitiva, permitiendo al usuario completar tareas sin capacitación previa.
Rendimiento
El rendimiento define la capacidad del sistema para responder de manera eficiente a las operaciones realizadas durante la gestión de clientes, vehículos y reservas, garantizando tiempos de respuesta adecuados y un uso óptimo de los recursos del sistema.
Parámetros aplicados al proyecto:
•	El tiempo de respuesta del sistema para operaciones de registro, actualización y eliminación es de hasta 0,2 segundos en un entorno local y bajo carga normal.
•	La visualización de listados de proveedores, productos y clientes se realiza en un tiempo máximo de 0,5 segundos.
•	El sistema mantiene un desempeño estable durante la ejecución continua de operaciones sin afectar la experiencia del usuario.
Seguridad
La seguridad se refiere a la capacidad del sistema para proteger la información gestionada, garantizando que los datos de proveedores, productos y clientes solo sean accesibles por usuarios autorizados y no sean alterados de forma indebida.
•	El acceso al sistema se realiza mediante autenticación de usuario y contraseña.
•	Las funcionalidades del sistema están restringidas según roles de usuario, controlando el acceso a operaciones críticas.
•	La información almacenada en la base de datos se protege mediante controles de acceso, evitando accesos no autorizados o modificaciones indebidas.
Arquitectura FRONT END
Documentación de Estructura Frontend
Proyecto: RentixAutos (Vue + Vite)
1. Estructura general del proyecto
frontend-rentixautos/
├── public/
│   ├── favicon.ico
│   └── robots.txt
├── src/
│   ├── api/
│   ├── assets/
│   ├── components/
│   ├── layouts/
│   ├── router/
│   ├── stores/
│   ├── views/
│   ├── utils/
│   ├── styles/
│   ├── App.vue
│   └── main.js
├── .env
├── package.json
├── vite.config.js
└── README.md
Arquitectura del Proyecto Frontend (RentixAutos)
Este documento ofrece una visión general de la arquitectura del proyecto frontend. Está diseñado para ser una guía rápida de inducción y ayudar a los desarrolladores a entender cómo está estructurado el código sin entrar en detalles excesivos.
Tecnologías Principales
El proyecto está construido con herramientas modernas del ecosistema JavaScript:
•	Framework Core: Vue 3 (Composition API)
•	Herramienta de Construcción (Bundler): Vite
•	Enrutamiento: Vue Router
•	Manejo de Estado: Pinia
•	Cliente HTTP: Axios
•	Iconos: Lucide Vue Next
•	Estilos: Vanilla CSS puro (organizado en archivos modulares como variables.css, base.css, etc.)
•	Calidad de Código: ESLint, Oxlint y Prettier
Estructura de Carpetas (src/)
El proyecto sigue una arquitectura Modular / Orientada a Funcionalidades (Feature-Sliced). Esto significa que en lugar de agrupar todos los controladores o vistas juntos, el código se agrupa por su dominio o "módulo" de negocio.
A continuación se detalla la función de cada carpeta principal dentro de src/:
1. modules/ (El núcleo de la aplicación)
Aquí reside la lógica de negocio, dividida por áreas. En este proyecto se tienen los siguientes módulos:
•	admin/: Funciones administrativas (ej. gestión de vehículos, usuarios).
•	auth/: Autenticación, inicio de sesión, registro.
•	client/: Vistas y funciones para los clientes del sistema.
•	commerce/: Relacionado con transacciones, alquileres, catálogo, etc.
•	system/: Configuraciones o vistas a nivel de sistema.
Anatomía de un Módulo: Cada módulo dentro de modules/ funciona de manera independiente y suele contener:
•	components/: Componentes de interfaz de usuario que solo se usan en este módulo.
•	services/: Llamadas a la API (Axios) específicas del módulo.
•	views/: Las páginas o vistas principales de este módulo.
•	utils/ y types/: Utilidades y definiciones exclusivas del módulo.
2. core/
Contiene la configuración central y fundamental para que la aplicación funcione correctamente.
•	constants/: Constantes globales (ej. variables de entorno, claves genéricas).
•	http/: Configuración del cliente Axios, interceptores de peticiones y respuestas.
•	router/: Configuraciones centrales del enrutador.
3. shared/
Código que se comparte entre varios módulos. A diferencia de la carpeta core, aquí se alojan elementos de la interfaz de usuario y lógica de negocio reutilizable.
•	components/: Componentes de interfaz de usuario globales (ej. botones genéricos, modales).
•	composables/: Funciones reutilizables de Vue (Composition API).
•	utils/: Funciones de ayuda generales (formateo de fechas, conversiones de moneda, etc.).
4. layouts/
Contiene las plantillas base estructurales de las páginas. Por ejemplo:
•	AdminLayout.vue: Plantilla con menú lateral y cabecera para el panel de administración.
•	AuthLayout.vue: Plantilla limpia para la vista de inicio de sesión.
•	MainLayout.vue: Plantilla pública para la navegación principal del usuario.
5. api/
Contiene configuraciones base de las llamadas API o endpoints compartidos que no pertenecen a un módulo específico.
6. router/
Define las rutas generales de la aplicación. Su función principal es importar las sub-rutas de cada uno de los módulos y unificarlas en el enrutador principal de Vue.
7. stores/
Archivos de estado global utilizando Pinia. Aquí se almacena la información que necesita estar disponible de forma transversal en toda la aplicación (como el estado de la sesión del usuario, la configuración del tema visual, etc.).
8. styles/
Sistema de estilos globales de la aplicación. El archivo global.css actúa como orquestador, importando otros archivos para mantener el orden de cascada:
•	variables.css: Valores predefinidos de colores, fuentes, espaciados (Design Tokens).
•	base.css: Normalización de CSS y estilos de etiquetas HTML básicas.
•	utilities.css: Clases de utilidad reutilizables a lo largo del proyecto.
•	responsive.css y admin.css: Estilos específicos adaptativos y de secciones particulares.
Flujo de Trabajo y Componentes
La interacción entre las diferentes capas del proyecto sigue el siguiente ciclo de vida general:
1.	Navegación: El usuario ingresa a una URL o realiza una acción de navegación. El módulo de enrutamiento (router/) detecta y procesa la URL.
2.	Carga de Interfaz: Se renderiza la plantilla estructural correspondiente (layouts/) y en su interior se inyecta la vista solicitada (generalmente ubicada en modules/[nombre-del-modulo]/views/).
3.	Petición de Datos: La vista inicializa su ciclo de vida y llama a un servicio de API (modules/[nombre-del-modulo]/services/).
4.	Comunicación Externa: El servicio utiliza el cliente HTTP (core/http/) para enviar la petición al servidor backend.
5.	Gestión de Estado: (Paso opcional) Si los datos recuperados o el cambio de estado requieren compartirse con otras partes de la aplicación, estos se almacenan en la memoria global (stores/).
6.	Renderizado Final: La vista procesa los datos obtenidos y se los transmite a sus componentes internos (modules/[nombre-del-modulo]/components/ o shared/components/) para que sean presentados en la interfaz de usuario.

Documentación de Estructura Backend
Proyecto: MicroservicioAutos (.NET 8)
1. Estructura de solución
MicroservicioAutos/
├── MicroservicioAutosApi/               # Capa API (Controllers, middleware, startup)
├── MicroservicioAutosBussines/          # Lógica de negocio (Services, Validators, DTOs)
├── MicroservicioAutosDataManagement/    # Capa intermedia de acceso (DataServices, Mappers)
├── MicroservicioAutosDataAccess/        # EF Core (DbContext, Entities, Repositories, Configurations)
├── Database/                            # Scripts/migraciones SQL (si aplica)
├── docs/                                # Documentación técnica y pruebas HTTP
└── MicroservicioAutos.sln               # Solución principal
2. Responsabilidad por proyecto
2.1 MicroservicioAutosApi
•	Expone endpoints REST (Controllers/V1).
•	Maneja autenticación/autorización JWT.
•	Middleware global:
•	ExceptionHandlingMiddleware
•	AuditoriaEjecucionMiddleware
•	Configuración en:
•	Program.cs
•	Extensions/* (CORS, Auth, Swagger, Versioning)
2.2 MicroservicioAutosBussines
•	Orquesta reglas de negocio.
•	Contiene:
•	Services/
•	Interfaces/
•	Validators/
•	DTOs/ (Requests/Responses/Filters)
•	Mappers/
•	Exceptions/
•	Aquí se validan reglas funcionales (estados, permisos, flujos de reserva, etc.).
2.3 MicroservicioAutosDataManagement
•	Adaptador entre negocio y repositorios.
•	Contiene:
•	Services/ (DataServices)
•	Interfaces/
•	Mappers/
•	Models/ (DataModels)
•	Mantiene desacoplada la lógica de negocio del ORM.
2.4 MicroservicioAutosDataAccess
•	Persistencia con EF Core.
•	Contiene:
•	Context/ (DbContext)
•	Entities/
•	Configurations/ (Fluent API y constraints por entidad)
•	Repositories/
•	Constants/ (estados y catálogos)
•	Aquí viven consultas LINQ y reglas de base de datos.
3. Flujo de una request (end-to-end)
1.	Controller (API) recibe request.
2.	Service (Business) valida y aplica reglas.
3.	DataService (DataManagement) transforma modelos.
4.	Repository (DataAccess) consulta/guarda en SQL.
5.	Retorna DTO de respuesta al cliente.
4. Módulos backend implementados (alto nivel)
•	Auth (AuthController)
•	Usuarios / Roles / UsuarioRol
•	Clientes
•	Vehículos (marca, categoría, localización)
•	Catálogos territoriales (país, ciudad)
•	Reservas
•	Reserva-Conductor
•	Reserva-Extra
•	Facturas
•	Auditoría
5. Convenciones importantes
•	Estados de catálogo: ACT, INA
•	Reserva: PEN, CON, CAN (+ legacy según constantes)
•	Validaciones en Validators/*
•	Errores de negocio con excepciones controladas (400/404/409)
•	Middleware global para manejo uniforme de errores
6. Configuración
•	appsettings.json: configuración base
•	appsettings.Development.json: entorno local
•	JWT:
•	issuer, audience, expiration, secret
•	CORS:
•	definido en Program.cs / extensiones
Diagramas de Secuencia: Arquitectura Backend (MicroservicioAutos)
A continuación, se presentan los diagramas de secuencia que ilustran el flujo de las peticiones a través de las diferentes capas del proyecto .NET 8. Estos diagramas están diseñados para ser copiados o exportados como imágenes para tu documento de Word.

1. Flujo de Creación de un Registro (Ejemplo: Módulo de Clientes)
Este diagrama detalla paso a paso cómo viaja la información desde que el usuario envía los datos para crear un nuevo Cliente, pasando por todas las capas de validación, lógica de negocio y finalmente guardándose en la base de datos SQL.
 
2. Flujo de Consulta / Listado (Ejemplo: Obtener Cliente por ID)
Este diagrama ilustra una lectura de base de datos. Es un flujo más directo y rápido, ya que usualmente no requiere validaciones de guardado complejas, aunque sí pasa por las capas arquitectónicas para respetar el diseño.
 
3. Funcionamiento Global de un Request (Intervención de Middlewares)
Este diagrama es útil para documentar cómo la arquitectura maneja aspectos transversales (Errores y Auditoría) antes de llegar a los Controladores de la API.
 
8. Diseño preliminar de eventos o servicios para futura integración (SOA/EDA)
El sistema incorpora una propuesta preliminar orientada a arquitecturas distribuidas y escalables, considerando una futura integración basada en servicios (SOA) y eventos (EDA).
Se identificaron eventos de negocio importantes que podrían ser publicados automáticamente por el sistema para permitir interoperabilidad con otros módulos o plataformas externas. Entre los principales eventos considerados están:
•	ReservaCreada
•	PagoConfirmado
•	FacturaGenerada
•	VehiculoDisponibleActualizado
•	ClienteRegistrado
Estos eventos permitirían, en una futura evolución del sistema, integrar funcionalidades como:
•	envío automático de notificaciones,
•	integración con pasarelas de pago,
•	generación de reportes en tiempo real,
•	sincronización con aplicaciones móviles,
•	sistemas externos de auditoría o analítica.
La solución fue diseñada siguiendo un enfoque desacoplado mediante APIs REST documentadas con OpenAPI/Swagger, lo que facilita la transición hacia arquitecturas orientadas a servicios y eventos sin necesidad de rediseñar completamente la plataforma.

Link Repositorio del proyecto 
Reto 1 - Integracion de sistemas

