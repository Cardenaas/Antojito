# Antojito

Aplicación de pedidos de comida. Las páginas actuales del prototipo se conservan en `wwwroot`; el proyecto ahora incluye una aplicación ASP.NET Core 10 y un catálogo que lee productos desde PostgreSQL con Entity Framework Core.

## Requisitos

- .NET SDK 10
- Git
- PostgreSQL accesible desde el equipo
- Herramienta Entity Framework Core 10 (`dotnet-ef`)

## Preparación local

Abre una terminal en la carpeta que contiene `Antojito.csproj` y configura una cadena de conexión local. No guardes contraseñas en archivos que vayas a subir a GitHub.

```powershell
dotnet tool install --global dotnet-ef --version 10.*
dotnet user-secrets init
dotnet user-secrets set "ConnectionStrings:Antojito" "Host=localhost;Port=5432;Database=antojito;Username=postgres;Password=TU_CLAVE_LOCAL"
dotnet restore
dotnet ef migrations add InicialAntojito
dotnet ef database update
dotnet run
```

Abre la dirección local que muestre `dotnet run` y visita `/catalogo`. El catálogo se llena con cuatro productos iniciales definidos en `Data/AntojitoDbContext.cs`.

Las páginas del prototipo quedan accesibles, por ejemplo, en `/menu.html`, `/seguimiento.html` y `/login.html`. Por ahora esas páginas conservan la simulación original con `localStorage`; sus pedidos y sesiones aún no están migrados a PostgreSQL.

## Publicar en Azure según la guía de clase

1. Comprueba que la suscripción Azure for Students esté activa.
2. Crea el grupo de recursos `rg-plaza` (o el nombre de grupo que solicite el docente).
3. Crea PostgreSQL y configura las reglas de red para tu equipo y Azure.
4. Crea App Service Linux con .NET 10 y plan Free F1 si está disponible.
5. Sube este repositorio a GitHub; el archivo `Antojito.csproj` está en la raíz para que el flujo de trabajo de Azure pueda compilarlo.
6. En App Service > Configuración > Variables de entorno, agrega `ConnectionStrings__Antojito` con la cadena de PostgreSQL. Usa los valores del servidor y la base que creaste; nunca la pongas en el código ni en GitHub.
7. Desde tu equipo, con la IP permitida por el firewall de PostgreSQL, ejecuta `dotnet ef database update` para crear las tablas y los productos iniciales en Azure.
8. En Centro de implementación, enlaza el repositorio de GitHub y la rama `main`.
9. Espera que GitHub Actions termine en verde y abre `https://<tu-app>.azurewebsites.net/catalogo`. Haz un cambio visible, commit y push para comprobar la publicación automática.
10. Cuando termines la actividad, elimina el grupo de recursos desde Azure para borrar sus recursos asociados y evitar consumir crédito.

Sigue los nombres de menús y las opciones de región que aparezcan en la guía vigente de la clase: las opciones disponibles pueden variar según la suscripción.

## Seguridad

- No subas contraseñas, cadenas de conexión, tokens ni perfiles de publicación.
- La tarjeta, transferencia y otras opciones de pago del prototipo son simulaciones; no procesan dinero real.
