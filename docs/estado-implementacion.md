# Estado de implementación

Este documento separa el prototipo de navegador de las funciones que ya usan ASP.NET Core y PostgreSQL. La rama actual todavía no es la entrega final completa.

## Funciona en el prototipo local

- Inicio de sesión simulado para cliente y administrador; la sesión vive en `localStorage`.
- Catálogo, filtros, detalle y carrito simulados desde `wwwroot/script.js`.
- Checkout, estados e historial simulados en el navegador.
- Administración de productos, pedidos y ventas simulados en el navegador.
- Validación del formulario de entrega en el cliente.

Estas funciones no deben describirse como autenticación segura ni como persistencia de servidor.

## Implementado en ASP.NET Core

- Proyecto ASP.NET Core MVC con .NET SDK 10.0.103.
- Modelo `Producto`, contexto `AntojitoDbContext` y migración `InicialAntojito` para PostgreSQL mediante Npgsql.
- Catálogo server-rendered en `GET /catalogo`.
- API de solo lectura para productos: `GET /api/productos`, `GET /api/productos/{id}`.
- `wwwroot/menu.html` consulta la API y, si no está disponible, conserva el catálogo de demostración local.

La API necesita una cadena de conexión válida y que la migración se aplique a una base PostgreSQL para responder con datos.

## Pendiente para considerar el proyecto final

- Base PostgreSQL real accesible; Azure rechazó los intentos de SKU B1ms y la migración no se ha aplicado en Azure.
- API de escritura para pedidos y gestión administrativa de productos.
- Autenticación en servidor, contraseñas con hash y autorización por roles.
- Validaciones equivalentes en servidor para creación de pedidos y administración.
- Sustituir la persistencia de pedidos y sesiones en `localStorage` por base de datos.
- OpenAPI/Swagger y manejo de errores documentado para todas las operaciones.
- Despliegue funcional. La App Service existe, pero la ruta publicada aún no sirve la página de Antojito.
- Pruebas funcionales y de integración realizadas por el equipo.
- Diapositivas de sustentación en formato de presentación editable.

## Datos y seguridad

- Los pagos son simulados; no se capturan datos de tarjetas ni se procesan transacciones.
- No se deben subir contraseñas ni cadenas de conexión reales.
- Las cuentas `cliente@antojito.com` y `admin@antojito.com` son exclusivamente para el prototipo local y no son cuentas del backend.
