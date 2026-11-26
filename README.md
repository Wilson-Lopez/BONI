# Semana14 - API Code First (Facturación)

API en ASP.NET Core con Entity Framework Core (Code First) y Swagger.
Tablas: **Customers**, **Invoices**, **Products** y **Details**.

## Qué necesitas instalado

1. **.NET 10 SDK**: https://dotnet.microsoft.com/download
   Para comprobarlo, abre una terminal y escribe `dotnet --version`. Debe salir 10.x.
2. **SQL Server**, cualquiera de estos:
   - SQL Server Express: https://www.microsoft.com/es-es/sql-server/sql-server-downloads
   - LocalDB, que ya viene si tienes Visual Studio instalado.

No necesitas crear la base de datos ni ejecutar migraciones: **la API crea la base
`FacturacionDB` sola** la primera vez que la ejecutas, con datos de prueba incluidos.

## Cómo ejecutarlo

### Opción 1: terminal (la más fácil)

```powershell
git clone https://github.com/Wilson-Lopez/BONI.git
cd BONI/Semana14
dotnet run
```

Cuando aparezca `Now listening on: http://localhost:5214`, abre en el navegador:

**http://localhost:5214/swagger**

Para detener la API, presiona `Ctrl + C` en la terminal.

### Opción 2: Visual Studio Code

Abre la carpeta `BONI` y presiona **F5**. Swagger se abre solo.
Necesitas la extensión **C# Dev Kit**.

### Opción 3: Visual Studio

Abre `Semana14.slnx` y presiona **F5** (o el botón verde ▶).

## Cómo probarlo en Swagger

Cada endpoint ya trae un ejemplo. Despliégalo y presiona **Execute**.

| Pedido | Endpoint |
|---|---|
| Insertar Product | `POST /api/Products` |
| Eliminar Product | `DELETE /api/Products` |
| Actualizar Precio al producto | `PUT /api/Products/price` |
| Eliminar Lista de Product | `DELETE /api/Products/list` |
| Insertar Customer | `POST /api/Customers` |
| Eliminar Customer | `DELETE /api/Customers` |
| Actualizar numeroDocumento al cliente | `PUT /api/Customers/document-number` |
| Insertar Invoice | `POST /api/Invoices` |
| Insertar Lista de Factura por cliente | `POST /api/Invoices/list` |
| Insertar Factura Detalle | `POST /api/Invoices/details` |

Los `GET` sirven para ver los datos después de insertar o eliminar.

## Si algo falla

- **"No se encontró SQL Server en esta PC"**: la API busca automáticamente
  `localhost\SQLEXPRESS`, `localhost` y `(localdb)\MSSQLLocalDB`. Si tu servidor tiene
  otro nombre, ábrelo en SQL Server Management Studio, copia el nombre que sale en
  "Server name" y ponlo en `Semana14/appsettings.json`, en `Server=...`.
- **"The current .NET SDK does not support targeting .NET 10.0"**: instala el .NET 10 SDK.
- **El puerto 5214 está ocupado**: cierra la otra ventana donde esté corriendo la API.

## Migraciones (Code First)

| Migración | Qué hace |
|---|---|
| `InitialCreate` | Crea las 4 tablas del diagrama |
| `AddEmailToCustomer` | Agrega la columna `Email` a Customers |
| `SeedData` | Inserta clientes, productos y facturas de prueba |
