# Antojito

Plataforma web para consultar el menú y gestionar pedidos de un restaurante colombiano.

**Integrantes:** Santiago Giraldo y Juan Esteban Cárdenas.
**Estado:** prototipo de navegador más un primer corte ASP.NET Core/PostgreSQL. Todavía no cumple todos los requisitos del entregable final; consulta [`docs/estado-implementacion.md`](docs/estado-implementacion.md).

**Repositorio:** [Cardenaas/Antojito](https://github.com/Cardenaas/Antojito)

![Mockup del menú de Antojito](docs/mockup/Menu.png)

## Dirección pública

Se creó la App Service [`antojito-santi-iue-281128`](https://antojito-santi-iue-281128.azurewebsites.net), pero la publicación del código no se completó. La dirección no debe presentarse como una plataforma funcional hasta que el equipo verifique que carga correctamente.

## Tecnologías y estructura

- ASP.NET Core MVC y .NET SDK `10.0.103`.
- Entity Framework Core 10 y PostgreSQL mediante Npgsql.
- `Controllers/`: vistas MVC y API de catálogo.
- `Models/`: modelo de producto.
- `Data/`: `AntojitoDbContext` y datos iniciales del catálogo.
- `Migrations/`: migración inicial de PostgreSQL.
- `Views/`: catálogo MVC.
- `wwwroot/`: prototipo HTML/CSS/JavaScript; los flujos de pedidos y sesión siguen usando `localStorage`.
- `database/antojito.sql`: esquema inicial MySQL del prototipo; no lo usa la aplicación ASP.NET Core actual. La migración EF Core es el esquema ejecutable de la versión PostgreSQL.
- `docs/definicion.md`: definición del proyecto y estado frente a los requisitos.

## Ejecutar localmente

Requisitos: SDK .NET `10.0.103`, Git y un servidor PostgreSQL local accesible.

Crea una base local vacía llamada `antojito` desde `psql` (por ejemplo, `createdb -U postgres antojito`) o desde la herramienta de PostgreSQL que uses. La migración de EF Core crea la tabla y los productos iniciales.

En la carpeta que contiene `Antojito.csproj`, configura el secreto local. Sustituye `REEMPLAZA_ESTO` por una contraseña local; no subas ese valor a Git:

```bash
dotnet tool install --global dotnet-ef --version 10.0.0
dotnet user-secrets init
dotnet user-secrets set "ConnectionStrings:Antojito" "Host=localhost;Port=5432;Database=antojito;Username=postgres;Password=REEMPLAZA_ESTO"
dotnet restore
dotnet ef database update
dotnet run
```

Abre la dirección que muestre `dotnet run`. El catálogo respaldado por la base está en `/catalogo`; la API de productos está en `/api/productos`.

`appsettings.example.json` muestra el nombre de la configuración sin incluir secretos. En Azure App Service, el nombre equivalente de la variable de entorno es `ConnectionStrings__Antojito`. La migración inicial crea únicamente la tabla `Productos`; usuarios y pedidos aún no están integrados al backend.

## API disponible

| Método y ruta | Descripción |
|---|---|
| `GET /api/productos` | Lista productos disponibles; acepta el filtro opcional `?categoria=Entradas`. |
| `GET /api/productos/{id}` | Devuelve un producto disponible o `404`. |
| `GET /catalogo` | Renderiza el catálogo con MVC; no es un endpoint JSON. |

La página `wwwroot/menu.html` consulta `GET /api/productos` y transforma la respuesta para mostrar el menú. Si no logra contactar la API, mantiene los datos de demostración de `localStorage`. La API depende de una base PostgreSQL configurada y accesible.

## Cuentas del prototipo

Estas cuentas están codificadas en el JavaScript del prototipo y **no** son autenticación de servidor:

- Cliente: `cliente@antojito.com` / `cliente123`
- Administrador: `admin@antojito.com` / `admin123`

No utilizar esas claves para cuentas reales ni describir la protección del prototipo como autorización segura.

## Azure y despliegue

Se crearon el grupo `rg-antojito`, el plan Linux gratuito F1 `plan-antojito-f1` y la App Service `antojito-santi-iue-281128` en Brasil Sur. El servidor PostgreSQL B1ms fue rechazado por Azure con `SkuNotAvailable`; no hay una base Azure conectada. La integración GitHub Actions y la publicación manual tampoco quedaron completadas. Por ello no se ha aplicado la migración a Azure ni se ha validado una URL pública funcional.

La App Service espera la cadena de conexión bajo `ConnectionStrings__Antojito`. Nunca se debe guardar una cadena real, clave, perfil de publicación o token en Git.

## Mockups y presentación

Las imágenes de referencia están en [`docs/mockup/`](docs/mockup/). El PDF de presentación incluido en el archivo de referencia no es el formato final solicitado por la actividad; el equipo debe preparar y guardar sus diapositivas en un formato editable en `docs/presentacion/`.

## Aportes e historial

El historial real de Git y los Pull Requests son la fuente para registrar los aportes individuales. La tabla de la sección 16 de [`docs/definicion.md`](docs/definicion.md) debe revisarse contra los PR y commits de cada integrante antes de entregar. No atribuir aportes sin respaldo en GitHub.
