# Definición del proyecto — Antojito

## 1. Descripción general

**Antojito** es una plataforma web para la gestión de pedidos de un establecimiento de comida. Su propósito es permitir que los clientes consulten un menú digital, seleccionen productos, armen un carrito, realicen un pedido y consulten su estado e historial. Al mismo tiempo, permite que un administrador gestione los productos disponibles, consulte los pedidos recibidos y revise información de ventas.

La plataforma busca centralizar el proceso que inicia cuando un cliente selecciona un producto y termina cuando el pedido es entregado o recogido. El cliente interactúa principalmente con las pantallas de menú, detalle de producto, carrito, checkout, seguimiento e historial. El administrador utiliza un panel para administrar pedidos, productos y ventas.

El repositorio conserva un prototipo de navegador que simula sesión y pedidos con `localStorage`. La rama `feature/antojito-azure` añade ASP.NET Core 10, Entity Framework Core y PostgreSQL para el catálogo de productos; todavía no migra autenticación ni pedidos al servidor. El estado final real debe describirse según esas dos partes, sin presentar el prototipo como una aplicación completa con backend.

### Uso general

1. El usuario ingresa mediante la pantalla de inicio de sesión.
2. El sistema identifica si corresponde al rol **cliente** o **administrador**.
3. El cliente consulta el menú y selecciona productos disponibles.
4. Los productos seleccionados se agregan al carrito.
5. El cliente confirma el pedido, selecciona el tipo de entrega y el método de pago y registra los datos necesarios.
6. El pedido queda inicialmente en estado **Recibido**.
7. El cliente puede consultar el seguimiento y el historial de sus pedidos.
8. El administrador consulta los pedidos y actualiza su estado, administra los productos y consulta las ventas.

---

## 2. Problema

En un establecimiento de comida, la recepción y administración de pedidos puede involucrar varios procesos separados: consulta del menú, selección de productos, registro de datos de entrega, seguimiento del estado y control administrativo. Cuando estos procesos se realizan de manera manual o mediante herramientas independientes, aumenta la posibilidad de errores en la información del pedido, dificultades para consultar su estado y falta de centralización de los datos.

Antojito aborda este problema mediante una plataforma web que reúne en un mismo sistema el catálogo de productos, el carrito, el registro del pedido, el seguimiento y la administración. De esta manera, el cliente puede realizar el proceso sin depender de una interacción manual para cada etapa, mientras que el administrador dispone de una interfaz para consultar y gestionar los pedidos y productos.

El problema se concreta en las siguientes necesidades:

- El cliente necesita consultar rápidamente los productos disponibles y sus precios.
- El cliente necesita conocer el contenido y valor de su carrito antes de confirmar un pedido.
- El sistema necesita registrar información de entrega y método de pago asociada a cada pedido.
- El cliente necesita consultar el estado de un pedido después de realizarlo.
- El administrador necesita consultar los pedidos recibidos y actualizar su estado.
- El administrador necesita mantener actualizado el catálogo de productos.
- La información de pedidos debe conservarse para permitir consultas posteriores e historial de ventas.

La solución propuesta es centralizar estas operaciones en una única plataforma web respaldada por una base de datos.

---

## 3. Objetivos

### Objetivo general

Desarrollar una plataforma web para gestionar el proceso de pedidos de Antojito, permitiendo a los clientes consultar productos, realizar pedidos y hacer seguimiento de ellos, y proporcionando a los administradores herramientas para gestionar productos, pedidos y ventas.

### Objetivos específicos

1. **Centralizar el catálogo:** permitir que el cliente consulte los productos disponibles, sus categorías, precios y características desde una interfaz web.

2. **Gestionar pedidos:** permitir que un cliente agregue productos al carrito, modifique cantidades y confirme un pedido indicando tipo de entrega, dirección cuando corresponda y método de pago.

3. **Controlar el estado de los pedidos:** registrar cada pedido inicialmente como **Recibido** y permitir al administrador avanzar su estado mediante las etapas definidas por el sistema.

4. **Gestionar el catálogo:** permitir al administrador crear, editar y activar o desactivar productos sin eliminar su información histórica.

5. **Consultar información de pedidos:** permitir al cliente consultar sus pedidos y al administrador consultar los pedidos que pertenecen a la operación del establecimiento.

6. **Preparar una persistencia estructurada:** implementar en la versión final una base de datos que almacene usuarios, roles, productos, categorías, pedidos y detalles de pedidos, reemplazando el almacenamiento temporal del prototipo.

---

## 4. Stakeholders, actores y roles

### Stakeholders

| Stakeholder | Interés en el proyecto |
|---|---|
| Propietario o responsable de Antojito | Necesita controlar pedidos, productos y ventas del establecimiento. |
| Clientes | Necesitan consultar productos, realizar pedidos y conocer su estado. |
| Personal encargado de pedidos | Necesita consultar los pedidos y actualizar sus estados. |
| Equipo desarrollador | Diseña, implementa, prueba y mantiene la plataforma. |
| Docente de Programación Web | Evalúa el cumplimiento de los requisitos académicos y técnicos del proyecto. |

### Actores y roles

#### Cliente

El cliente es el usuario que realiza pedidos mediante la plataforma.

Puede:

- Iniciar sesión.
- Consultar el menú.
- Filtrar productos por categoría.
- Consultar el detalle de un producto.
- Agregar productos al carrito.
- Modificar cantidades del carrito.
- Seleccionar el tipo de entrega.
- Indicar dirección cuando solicita domicilio.
- Seleccionar método de pago.
- Confirmar pedidos.
- Consultar el seguimiento de sus pedidos.
- Consultar su historial de pedidos.
- Cerrar sesión.

#### Administrador

El administrador es el usuario encargado de gestionar la operación desde el panel administrativo.

Puede:

- Iniciar sesión como administrador.
- Consultar pedidos.
- Avanzar el estado de los pedidos según el flujo definido.
- Crear productos.
- Editar productos.
- Activar o desactivar productos.
- Consultar información de ventas.
- Cerrar sesión.

### Login

La plataforma requiere inicio de sesión para acceder a las funciones de usuario. El prototipo actual utiliza dos cuentas de prueba para representar los roles cliente y administrador. En la versión final, las credenciales deberán validarse contra la base de datos y las contraseñas no deberán almacenarse en texto plano.

El acceso se controla según el rol:

- Un **cliente** es dirigido al menú y no debe acceder a las funciones administrativas.
- Un **administrador** es dirigido al panel de pedidos y no debe utilizar las funciones exclusivas del cliente.

---

## 5. Alcance

### Incluye

El alcance funcional definido para Antojito comprende las siguientes funcionalidades. Su estado real en el código se detalla en las secciones 7 y 8; varias siguen disponibles únicamente como simulación local:

- Inicio de sesión con identificación de rol.
- Gestión de sesión y cierre de sesión.
- Consulta del menú de productos.
- Consulta de detalle de productos.
- Organización de productos por categorías.
- Control de disponibilidad de productos.
- Carrito de compras.
- Modificación de cantidades del carrito.
- Checkout del pedido.
- Selección entre domicilio y recoger en el establecimiento.
- Registro de dirección para pedidos a domicilio.
- Selección de método de pago.
- Registro de pedidos.
- Seguimiento del estado del pedido.
- Historial de pedidos del cliente.
- Administración de productos por parte del administrador.
- Consulta y gestión de pedidos por parte del administrador.
- Consulta de información de ventas.
- Persistencia definitiva mediante base de datos en la versión final.

### No incluye

En esta versión del proyecto no se contempla:

- Aplicación móvil nativa para Android o iOS.
- Integración real con plataformas externas de domicilios.
- Procesamiento real de pagos con bancos, tarjetas o pasarelas de pago.
- Integración con sistemas contables externos.
- Facturación electrónica oficial.
- Chat en tiempo real entre cliente y establecimiento.
- Notificaciones mediante SMS o WhatsApp.
- Gestión de proveedores o compras de inventario.
- Sistema de puntos, fidelización o cupones.
- Inteligencia artificial para recomendaciones de productos.
- Geolocalización automática del domicilio.

Cualquier funcionalidad que no esté incluida explícitamente en el alcance no forma parte de la versión definida para este proyecto, salvo que posteriormente se registre como un cambio en el historial del documento.

---

## 6. Funcionalidades

### Funcionalidades del cliente

**F-01. Inicio de sesión:** el cliente puede ingresar mediante correo electrónico y contraseña.

**F-02. Consulta del menú:** el cliente puede visualizar los productos disponibles, su categoría, precio y descripción.

**F-03. Consulta de producto:** el cliente puede consultar información específica de un producto antes de agregarlo al carrito.

**F-04. Filtrado de productos:** el cliente puede consultar los productos según su categoría.

**F-05. Carrito de compras:** el cliente puede agregar productos disponibles, consultar el contenido del carrito y modificar cantidades.

**F-06. Checkout:** el cliente puede confirmar el pedido indicando tipo de entrega, dirección cuando sea necesaria y método de pago.

**F-07. Registro de pedido:** el sistema registra el pedido asociado al cliente y lo crea inicialmente en estado **Recibido**.

**F-08. Seguimiento:** el cliente puede consultar el estado actual de su pedido.

**F-09. Historial:** el cliente puede consultar los pedidos realizados anteriormente que le pertenecen.

**F-10. Cierre de sesión:** el cliente puede finalizar su sesión desde la plataforma.

### Funcionalidades del administrador

**F-11. Inicio de sesión administrativo:** el administrador puede ingresar mediante sus credenciales.

**F-12. Gestión de pedidos:** el administrador puede consultar los pedidos registrados.

**F-13. Actualización de estados:** el administrador puede avanzar el estado de un pedido siguiendo las etapas establecidas por la plataforma.

**F-14. Creación de productos:** el administrador puede registrar nuevos productos indicando su información principal.

**F-15. Edición de productos:** el administrador puede modificar la información de un producto existente.

**F-16. Activación y desactivación de productos:** el administrador puede controlar si un producto aparece como disponible para los clientes.

**F-17. Consulta de ventas:** el administrador puede consultar información resumida relacionada con las ventas y pedidos.

**F-18. Cierre de sesión administrativo:** el administrador puede finalizar su sesión.

### Correspondencia con el programa actual

Las pantallas `login.html`, `menu.html`, `producto.html`, `carrito.html`, `checkout.html`, `seguimiento.html`, `historial.html`, `admin-pedidos.html`, `admin-menu.html` y `admin-ventas.html` existen como prototipo de navegador. Sus sesiones y pedidos usan `localStorage`. En ASP.NET Core solo están implementados el catálogo MVC y una API de lectura de productos; no todas las funcionalidades de esta sección están respaldadas por el servidor.

> **Estado:** las funciones descritas son el alcance funcional original. La tabla de la sección 7 indica cuáles están implementadas, modificadas o pendientes en el código actual.

## 7. Requerimientos funcionales

| ID | Requerimiento | Rol | Prioridad | Estado y motivo |
|---|---|---|---|---|
| RF-01 | El sistema debe permitir iniciar sesión con correo y contraseña, distinguiendo el rol cliente del rol administrador. | Todos | Alta | Modificado: solo simulado en navegador; falta autenticación de servidor y autorización por roles. |
| RF-02 | El sistema debe mostrar el catálogo de productos organizado por categoría. | Cliente | Alta | Modificado: existe prototipo local y API de lectura; depende de PostgreSQL configurado para usar datos del backend. |
| RF-03 | El sistema debe permitir consultar el detalle de un producto antes de agregarlo al carrito. | Cliente | Media | Implementado en prototipo local; aún no consulta detalle desde el backend. |
| RF-04 | El sistema debe permitir filtrar los productos por categoría. | Cliente | Media | Implementado en prototipo local; el filtro API solo está disponible en el catálogo. |
| RF-05 | El sistema debe permitir agregar al carrito solo productos marcados como disponibles, y modificar sus cantidades. | Cliente | Alta | Modificado: validado en JavaScript y `localStorage`; el carrito no persiste en PostgreSQL. |
| RF-06 | El sistema debe permitir confirmar el pedido indicando tipo de entrega (domicilio o recoger), dirección cuando aplique, y método de pago. | Cliente | Alta | Modificado: flujo simulado en navegador; falta API y persistencia de pedidos. |
| RF-07 | El sistema debe calcular automáticamente subtotal, costo de domicilio y total del pedido. | Cliente | Alta | Modificado: cálculo del prototipo en navegador; falta cálculo y validación del servidor. |
| RF-08 | El sistema debe registrar el pedido en estado "Recibido" al confirmarse el checkout. | Cliente | Alta | Recortado del backend: el prototipo lo guarda solo en `localStorage`; no hay registro en PostgreSQL. |
| RF-09 | El sistema debe permitir al cliente consultar el estado actual de su pedido. | Cliente | Alta | Modificado: consulta solo datos simulados locales; no hay API de pedidos. |
| RF-10 | El sistema debe permitir al cliente consultar su historial de pedidos anteriores. | Cliente | Media | Modificado: historial solo simulado localmente; no hay historial en PostgreSQL. |
| RF-11 | El sistema debe permitir al cliente cerrar sesión. | Cliente | Baja | Modificado: implementado en el prototipo; la sesión no está autenticada por el servidor. |
| RF-12 | El sistema debe permitir al administrador consultar todos los pedidos registrados. | Administrador | Alta | Modificado: implementado solo en prototipo; falta endpoint y autorización de administrador. |
| RF-13 | El sistema debe permitir al administrador avanzar el estado de un pedido siguiendo el orden establecido (recibido → preparación → listo → entregado). | Administrador | Alta | Modificado: implementado solo en prototipo; falta validación de transición y persistencia en servidor. |
| RF-14 | El sistema debe permitir al administrador crear nuevos productos con su información principal. | Administrador | Alta | Modificado: implementado solo en prototipo; falta endpoint protegido de escritura y validación de servidor. |
| RF-15 | El sistema debe permitir al administrador editar la información de un producto existente. | Administrador | Media | Modificado: implementado solo en prototipo; falta endpoint protegido de escritura. |
| RF-16 | El sistema debe permitir al administrador activar o desactivar un producto. | Administrador | Media | Modificado: implementado solo en prototipo; falta endpoint protegido de escritura. |
| RF-17 | El sistema debe permitir al administrador consultar un reporte de ventas (unidades vendidas por producto e ingresos por categoría). | Administrador | Media | Modificado: reporte con datos simulados; requiere pedidos persistidos. |
| RF-18 | El sistema debe permitir al administrador cerrar sesión. | Administrador | Baja | Modificado: implementado en el prototipo; la sesión no está autenticada por el servidor. |

## 8. Requerimientos no funcionales

| ID | Categoría | Requerimiento | Estado y motivo |
|---|---|---|---|
| RNF-01 | Seguridad | Las contraseñas se almacenan como `password_hash` mediante un algoritmo seguro (bcrypt/Argon2), nunca en texto plano. | Recortado del backend: el login actual es una simulación de JavaScript; no hay tabla de usuarios ni hashes. |
| RNF-02 | Seguridad | El acceso a las pantallas de administrador (`admin-*.html`) se restringe a usuarios con rol administrador, tanto en la interfaz como en el servidor. | Modificado: la restricción existe solo en la interfaz del prototipo; falta autorización del servidor. |
| RNF-03 | Usabilidad | La interfaz se diseña mobile-first, con un contenedor principal pensado para anchos de teléfono (~440 px) y adaptable a pantallas más grandes. | Implementado en el prototipo; pendiente revisar cada pantalla final en móvil y escritorio. |
| RNF-04 | Compatibilidad | La plataforma funciona en las versiones vigentes de Chrome, Edge y Firefox. | Recortado de verificación: no hay pruebas cruzadas documentadas. |
| RNF-05 | Rendimiento | El catálogo de productos debe cargar en menos de 2 segundos con conexión estable. | Recortado de verificación: no hay medición registrada. |
| RNF-06 | Mantenibilidad | El modelo de datos usa catálogos normalizados (roles, estados_pedido, metodos_pago, tipos_entrega) en vez de valores de texto libres, para facilitar cambios futuros sin modificar código. | Modificado: PostgreSQL/EF Core actual solo modela `Productos`; los demás catálogos siguen en el diseño, no en la migración. |
| RNF-07 | Disponibilidad | La plataforma debe estar disponible durante el horario de atención del restaurante. | Recortado: App Service existe, pero la aplicación no está publicada funcionalmente. |

## 9. Reglas de negocio

**RN-01.** Un pedido no puede registrarse vacío; debe tener al menos un producto en el detalle.

**RN-02.** Solo se pueden agregar al carrito productos marcados como disponibles (`disponible = TRUE`).

**RN-03.** El estado de un pedido solo avanza en el orden definido por `estados_pedido.orden` (recibido → preparación → listo → entregado), salvo cancelación.

**RN-04.** Solo el administrador puede cambiar el estado de un pedido.

**RN-05.** El total del pedido se calcula automáticamente: `total = subtotal + domicilio`.

**RN-06.** Un cliente solo puede consultar y cancelar sus propios pedidos.

**RN-07.** Un producto con pedidos activos asociados no se elimina; se desactiva (`disponible = FALSE`).

**RN-08.** La dirección de entrega es obligatoria únicamente cuando el tipo de entrega es "domicilio".

## 10. Modelo de datos

| Entidad | Atributos principales |
|---|---|
| roles | id, nombre |
| usuarios | id, nombre, correo, password_hash, rol_id, activo, creado_en |
| categorias | id, nombre, activa |
| productos | id, nombre, descripcion, precio, emoji, categoria_id, disponible, creado_en |
| estados_pedido | id, nombre, orden |
| metodos_pago | id, nombre |
| tipos_entrega | id, nombre |
| pedidos | id, usuario_id, estado_id, tipo_entrega_id, metodo_pago_id, direccion, subtotal, domicilio, total, creado_en |
| detalle_pedido | id, pedido_id, producto_id, cantidad, precio_unitario, observaciones, subtotal |

**Modelo objetivo del primer entregable:** las entidades y relaciones de la tabla anterior describen el sistema completo planeado. El archivo `database/antojito.sql` conserva un esquema inicial en sintaxis MySQL y no lo ejecuta la aplicación actual.

**Modelo implementado en la rama actual:** PostgreSQL mediante Npgsql/EF Core; por ahora existe únicamente `Producto` con `Id`, `Nombre`, `Categoria`, `Descripcion`, `Precio` y `Disponible`. La migración `Migrations/20261128144233_InicialAntojito.cs` crea la tabla `Productos` y cuatro registros iniciales. Usuarios, roles, pedidos, detalles y sus relaciones no están implementados en esa migración.

## 11. Pantallas y flujo

| Pantalla | Rol | Para qué sirve |
|---|---|---|
| `login.html` | Todos | Iniciar sesión según el rol (cliente o administrador). |
| `menu.html` | Cliente | Consultar el catálogo de productos filtrado por categoría. |
| `producto.html` | Cliente | Ver el detalle de un producto y agregarlo al carrito. |
| `carrito.html` | Cliente | Revisar y modificar las cantidades de los productos agregados. |
| `checkout.html` | Cliente | Elegir tipo de entrega, dirección (si aplica) y método de pago, y confirmar el pedido. |
| `seguimiento.html` | Cliente | Consultar el estado actual del pedido activo. |
| `historial.html` | Cliente | Consultar los pedidos anteriores del cliente. |
| `admin-pedidos.html` | Administrador | Consultar los pedidos registrados y avanzar su estado. |
| `admin-menu.html` | Administrador | Crear, editar y activar/desactivar productos del menú. |
| `admin-ventas.html` | Administrador | Consultar el reporte de ventas: unidades vendidas por producto e ingresos por categoría. |
| `/catalogo` | Todos | Catálogo HTML renderizado por ASP.NET Core MVC y PostgreSQL cuando hay conexión configurada. |

**Flujo del cliente:** `login → menu → producto → carrito → checkout → seguimiento → historial`

**Flujo del administrador:** `login → admin-pedidos → admin-menu → admin-ventas` (las tres pantallas administrativas son independientes entre sí; el administrador navega libremente entre ellas después de iniciar sesión).

## 12. Mockup

Las diez imágenes de referencia están en `docs/mockup/`: una por pantalla principal. Son mockups del prototipo y no garantizan que todas las pantallas ya usen el backend. La vista MVC `/catalogo` es un flujo técnico adicional y no tiene todavía mockup propio.

## 13. Historias de usuario, casos de uso, restricciones y supuestos

**Historias de usuario:**

- Como cliente, quiero consultar el menú por categorías, para encontrar rápido lo que quiero pedir.
- Como cliente, quiero ver el detalle de un producto antes de agregarlo, para decidir con información completa.
- Como cliente, quiero armar un carrito y modificar cantidades, para ajustar mi pedido antes de confirmarlo.
- Como cliente, quiero elegir entre domicilio o recoger en tienda, para adaptar el pedido a mi situación.
- Como cliente, quiero ver el estado de mi pedido, para saber cuánto falta para recibirlo.
- Como cliente, quiero consultar mi historial de pedidos, para repetir uno anterior fácilmente.
- Como administrador, quiero gestionar los productos del menú, para mantenerlo actualizado.
- Como administrador, quiero ver los pedidos registrados y avanzar su estado, para organizar la cocina.
- Como administrador, quiero consultar un reporte de ventas, para saber qué productos se venden más.

**Casos de uso:**

*Realizar pedido*
- Actor: Cliente. Precondición: sesión iniciada, al menos un producto en el carrito.
- Flujo: revisa el carrito, elige tipo de entrega y método de pago (indica dirección si es domicilio), confirma; el sistema calcula el total y registra el pedido en estado "Recibido".
- Excepción: si falta la dirección para un pedido a domicilio, el sistema no permite confirmar y solicita completarla (RN-08).

*Gestionar pedidos*
- Actor: Administrador. Precondición: sesión iniciada, al menos un pedido registrado.
- Flujo: entra a `admin-pedidos.html`, consulta los pedidos, abre uno y avanza su estado.
- Excepción: si intenta saltarse un estado, el sistema no lo permite y muestra cuál es el siguiente estado válido (RN-03).

*Gestionar productos del menú*
- Actor: Administrador. Precondición: sesión iniciada.
- Flujo: entra a `admin-menu.html`, crea o edita un producto, o cambia su disponibilidad.
- Excepción: si intenta eliminar un producto con pedidos activos asociados, el sistema lo desactiva en vez de eliminarlo (RN-07).

**Restricciones:**
- Tiempo: 7 semanas, la mitad del semestre.
- Equipo: 2 personas.
- El proyecto debe llevar frontend, backend y base de datos completos; el prototipo actual usa `localStorage` como reemplazo temporal mientras se conecta el backend (ver `docs/estado-implementacion.md`).
- No se maneja pago real, solo simulación.
- Es un solo restaurante, no un marketplace.

**Supuestos:**
- Se asume que Antojito opera en un solo local físico.
- Se asume que los domicilios los reparte personal propio del restaurante, sin rastreo por GPS.
- Se asume una única moneda (pesos colombianos) y una sola zona horaria para todos los pedidos.

## 14. Estructura, base de datos, modelo y API

### Estructura actual

| Ruta | Responsabilidad |
|---|---|
| `Controllers/` | Controlador MVC del catálogo y `ProductosApiController` para API JSON. |
| `Models/Producto.cs` | Entidad de producto. |
| `Data/AntojitoDbContext.cs` | Configuración EF Core y cuatro productos de demostración. |
| `Migrations/` | Migración `20261128144233_InicialAntojito` para PostgreSQL. |
| `Views/Catalogo/` | Vista Razor del catálogo MVC. |
| `wwwroot/` | Prototipo HTML/CSS/JavaScript; menú con consumo de la API y fallback local. |
| `appsettings.example.json` | Nombres de configuración y ejemplo de cadena sin credenciales reales. |

### Base de datos y modelo implementado

La aplicación ASP.NET Core usa PostgreSQL mediante Npgsql y Entity Framework Core. El único modelo persistido actualmente es `Producto`: `Id`, `Nombre`, `Categoria`, `Descripcion`, `Precio` y `Disponible`. La migración inicial crea `Productos` y registra cuatro productos de ejemplo. El esquema más amplio descrito en la sección 10 es el modelo objetivo; el archivo `database/antojito.sql` es un borrador anterior en sintaxis MySQL y no lo ejecuta esta aplicación.

### Endpoints

| Método | Ruta | Respuesta / comportamiento |
|---|---|---|
| `GET` | `/catalogo` | Página HTML del catálogo renderizada por MVC. |
| `GET` | `/api/productos` | Lista JSON de productos disponibles. Acepta el filtro opcional `?categoria=Entradas`. |
| `GET` | `/api/productos/{id}` | Devuelve un producto disponible o `404 Not Found`. |

`wwwroot/menu.html` consume `GET /api/productos` y adapta los resultados a la interfaz. Si la API no responde, usa el catálogo de demostración guardado en el navegador. La API todavía no expone creación, edición, pedidos, usuarios ni autenticación. Requiere una cadena de conexión válida y una base de datos con la migración aplicada.

## 15. Publicación y configuración

### Entornos

| Entorno | Configuración | Estado |
|---|---|---|
| Local | Cadena `ConnectionStrings:Antojito`, configurada con User Secrets (`dotnet user-secrets set "ConnectionStrings:Antojito" "..."`). PostgreSQL local accesible. | La aplicación puede ejecutarse localmente después de configurar la base y aplicar migraciones. |
| Azure App Service | Variable `ConnectionStrings__Antojito` en la configuración de la aplicación; la cadena real debe guardarse como configuración privada, nunca en Git. | App Service creada en Brasil Sur, pero el despliegue no quedó funcionando. PostgreSQL B1ms no se pudo crear por disponibilidad del SKU; no hay base Azure conectada ni URL pública validada. |

Los valores de conexión, contraseñas y tokens no se registran en este documento ni en el repositorio. `appsettings.example.json` contiene únicamente nombres y marcadores de posición. El App Service `antojito-santi-iue-281128` existe, pero no debe presentarse como una dirección de entrega funcional hasta terminar y verificar la publicación.

## 16. Aportes del equipo

La tabla debe coincidir con los commits y Pull Requests visibles en GitHub. Se registran únicamente aportes respaldados por la información disponible; el equipo debe revisar y completar los datos faltantes antes de entregar.

| Integrante | Aporte verificable | Evidencia Git |
|---|---|---|
| Santiago Giraldo | Pantalla de seguimiento del pedido construida con Bootstrap 5. | PR #4, “Pantalla de seguimiento del pedido con Bootstrap 5” (`pantalla/seguimiento`). |
| Santiago Giraldo | Preparación inicial del proyecto ASP.NET Core para PostgreSQL y Azure. | Rama `feature/antojito-azure`, commit `56426cc` (`prepara Antojito para PostgreSQL`). |
| Juan Esteban Cárdenas | Pendiente de registrar después de verificar su funcionalidad, commits y PR propios. | No se atribuye un aporte sin evidencia Git verificada. Completar esta fila con el compañero. |

Los cambios asistidos por IA descritos al final de este documento deben ser revisados, entendidos y validados por el equipo. No se deben atribuir como trabajo manual de un integrante ni reemplazan los aportes que deben quedar en Git.

## Historial de cambios

| Fecha | Qué cambió | Quién |
|---|---|---|
| 2026-09-25 | Versión inicial: descripción general, problema, objetivos, stakeholders, alcance y funcionalidades. | Equipo |
| 2026-09-26 | Se agregan las secciones 7 a 13 (requerimientos, reglas de negocio, modelo de datos, pantallas, mockup e historias/casos de uso), alineadas con el esquema SQL y el prototipo HTML ya construidos. | Equipo |
| 2026-12-04 | Se actualizan los estados de requisitos y el modelo para distinguir el prototipo del backend actual; se agregan las secciones 14 a 16 y se registra el apoyo de IA. | Codex (asistencia IA); pendiente revisión y validación del equipo. |

## Referencias

- Mozilla Developer Network, "Formularios web". Consultada como referencia para la validación de los campos del carrito y el checkout (sección 7, RF-06 y RF-07). Enlace: developer.mozilla.org/es/docs/Learn/Forms
- MySQL 8.0 Reference Manual, "CREATE TABLE Statement". Consultada como referencia para las restricciones (`CHECK`, llaves foráneas) del esquema en `database/antojito.sql` (sección 10). Enlace: dev.mysql.com/doc/refman/8.0/en/create-table.html

## Declaración de uso de inteligencia artificial

El equipo informó que usó Claude (Anthropic) como apoyo para estructurar y redactar secciones anteriores de `docs/definicion.md`, tomando como referencia el prototipo, el esquema SQL inicial y el README. En esta actualización también se usó Codex para revisar los requisitos frente al repositorio, redactar cambios de documentación y README, preparar `appsettings.example.json` y `global.json`, implementar una API de lectura para productos y conectar el menú del prototipo a esa API con fallback local. Estos cambios requieren revisión y validación del equipo. La declaración no reemplaza la obligación de comprender y poder explicar el código entregado; el equipo debe corregir esta descripción si el uso real de las herramientas difiere.
