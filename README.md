#INTEGRANTES: Santiago Giraldo, Juan Esteban Cardenas 


# Antojito

Plataforma web para la gestión de pedidos de un negocio de comida.

## Roles
- **Cliente:** consulta el menú, agrega productos al carrito, realiza pedidos, consulta seguimiento e historial.
- **Administrador:** gestiona pedidos, productos y consulta estadísticas de ventas.

## Estado actual
El proyecto contiene el prototipo funcional del frontend. En esta etapa usa `localStorage` para simular persistencia, sesiones y datos mientras se implementa el backend.

## Estructura
- Páginas HTML del cliente y administrador.
- `script.js`: lógica compartida, validaciones, sesión, carrito y pedidos.
- `styles.css`: estilos de la interfaz.
- `database/antojito.sql`: modelo inicial de la base de datos.
- `docs/`: espacio para definición, mockups y presentación.
- `Antojito.csproj`, `Program.cs`, `Controllers/`, `Models/`, `Data/`, `Views/` y `Migrations/`: backend ASP.NET Core con Entity Framework Core y PostgreSQL.
- `wwwroot/`: copia del frontend para servirlo desde ASP.NET Core. El diseño y los flujos existentes se conservan; `postgres-catalogo.js` solo actualiza el menú de Antojito cuando la API de PostgreSQL responde.

## Credenciales de prueba del prototipo
- Cliente: `cliente@antojito.com` / `cliente123`
- Administrador: `admin@antojito.com` / `admin123`

> Estas credenciales son únicamente para el prototipo. En la implementación final las cuentas deben consultarse desde la base de datos y las contraseñas deben almacenarse mediante hash seguro.

## ASP.NET Core y PostgreSQL

Requisitos: .NET SDK 10.0.103 y PostgreSQL accesible. La aplicación abre el inicio de sesión existente en `/` y expone el catálogo de Antojito en `GET /api/productos` y `GET /api/productos/{id}`. Los menús de otros restaurantes, cuentas, pedidos y administración siguen usando el almacenamiento local del prototipo.

Desde esta carpeta, configura una conexión local privada, restaura paquetes, aplica las migraciones PostgreSQL y ejecuta la aplicación:

```bash
dotnet tool install --global dotnet-ef --version 10.0.0
dotnet user-secrets init
dotnet user-secrets set "ConnectionStrings:Antojito" "Host=localhost;Port=5432;Database=antojito;Username=postgres;Password=TU_CLAVE"
dotnet restore
dotnet ef database update
dotnet run
```

Abre la dirección local que muestra `dotnet run`. No guardes la contraseña en Git. `database/antojito.sql` es el esquema SQL del prototipo original; ASP.NET Core crea y actualiza PostgreSQL mediante las migraciones de Entity Framework Core.
