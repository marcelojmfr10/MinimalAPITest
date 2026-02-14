# Shop.Api

Una API REST minimalista construida con las Minimal APIs de .NET 8.0, diseñada para gestionar una tienda en línea. El proyecto incluye endpoints para productos, clientes y órdenes, utilizando datos en memoria para facilitar el desarrollo y las pruebas locales.

## Características principales

- **Arquitectura por Features**: Organización clara del código en carpetas independientes por funcionalidad (Customers, Orders, Products)
- **Minimal API**: Uso de la última característica de ASP.NET Core para endpoints más concisos y eficientes
- **Datos en memoria**: `InMemoryDataSeeder` precarga datos de ejemplo para pruebas sin base de datos
- **Swagger/OpenAPI integrado**: Documentación interactiva de los endpoints disponible en `/swagger`
- **Inyección de dependencias**: Servicios registrados con patrones de dependency injection
- **Validación de datos**: Validación de entrada en endpoints críticos

## Arquitectura del proyecto

El proyecto está estructurado siguiendo el patrón de Features, donde cada funcionalidad está separada en su propia carpeta con subcarpetas para responsabilidades específicas:

```
Shop.Api/
├── Data/
│   └── InMemoryDataSeeder.cs       # Datos precargados
├── Features/
│   ├── Customers/
│   │   ├── Endpoints/               # Definición de rutas HTTP
│   │   ├── Models/                  # Entidades y respuestas
│   │   └── Services/                # Lógica de negocio
│   ├── Orders/
│   │   ├── Endpoints/
│   │   ├── Models/
│   │   └── Services/
│   └── Products/
│       ├── Endpoints/
│       ├── Models/
│       └── Services/
├── Properties/
│   └── launchSettings.json          # Configuración de puertos y perfiles
├── Program.cs                        # Configuración principal y mapeo de endpoints
├── appsettings.json                 # Configuración de la aplicación
└── Shop.Api.http                    # Ejemplos de solicitudes HTTP
```

### Estructura de capas

- **Endpoints**: Métodos estáticos que definen las rutas HTTP y manejan las solicitudes/respuestas
- **Models**: Entidades de dominio (`Product`, `Customer`, `Order`) y DTOs de respuesta
- **Services**: Implementaciones en memoria que contienen la lógica de negocio (CRUD, búsquedas, etc.)

## Tecnologías utilizadas

| Tecnología      | Versión   | Propósito                 |
| --------------- | --------- | ------------------------- |
| .NET            | 8.0       | Framework principal       |
| C#              | 12        | Lenguaje de programación  |
| Minimal API     | integrada | Definición de endpoints   |
| Swagger/OpenAPI | 8.0.20    | Documentación interactiva |
| ASP.NET Core    | 8.0       | Framework web             |

## Configuración y ejecución

### Requisitos previos

- [.NET SDK 8.0](https://dotnet.microsoft.com/download/dotnet/8.0) o superior

### Pasos para ejecutar

1. **Clonar o descargar el repositorio**

   ```bash
   cd C:\CSharp\MinimalAPITest
   ```

2. **Restaurar las dependencias NuGet**

   ```bash
   dotnet restore
   ```

3. **Ejecutar la aplicación**

   ```bash
   dotnet run --project Shop.Api
   ```

4. **Acceder a la API**
   - URL base: `http://localhost:5088`
   - Swagger UI: `http://localhost:5088/swagger`
   - HTTPS: `https://localhost:7074` (si se prefiere)

La aplicación se ejecuta en modo desarrollo y abre automáticamente Swagger UI en el navegador.

## Endpoints principales

### GET `/`

Devuelve un mensaje de bienvenida para verificar que la API está funcionando.

**Respuesta (200 OK):**

```
Shop Api corriendo
```

### Productos

| Método | Rutas            | Descripción                           |
| ------ | ---------------- | ------------------------------------- |
| GET    | `/products`      | Obtiene todos los productos           |
| GET    | `/products/{id}` | Obtiene un producto específico por ID |
| POST   | `/products`      | Crea un nuevo producto                |
| PUT    | `/products/{id}` | Actualiza un producto existente       |
| DELETE | `/products/{id}` | Elimina un producto                   |

### Clientes

| Método | Ruta              | Descripción                          |
| ------ | ----------------- | ------------------------------------ |
| GET    | `/customers`      | Obtiene todos los clientes           |
| GET    | `/customers/{id}` | Obtiene un cliente específico por ID |

> **Nota:** Los endpoints de clientes actualmente son de solo lectura.

### Órdenes

| Método | Ruta      | Descripción                                                     |
| ------ | --------- | --------------------------------------------------------------- |
| GET    | `/orders` | Obtiene todas las órdenes con información de cliente y producto |

> **Nota:** Los endpoints de órdenes son de solo lectura. Incluyen un INNER JOIN para combinar información de clientes y productos.

## Ejemplos de uso

### Listar todos los productos

```bash
curl -X GET "http://localhost:5088/products" \
  -H "Accept: application/json"
```

**Respuesta (200 OK):**

```json
[
  {
    "id": 1,
    "name": "mouse",
    "price": 15.0,
    "inStock": true
  },
  {
    "id": 2,
    "name": "monitor",
    "price": 30.0,
    "inStock": true
  },
  {
    "id": 3,
    "name": "gráfica",
    "price": 120.0,
    "inStock": false
  }
]
```

### Obtener un producto específico

```bash
curl -X GET "http://localhost:5088/products/1" \
  -H "Accept: application/json"
```

**Respuesta (200 OK):**

```json
{
  "id": 1,
  "name": "mouse",
  "price": 15.0,
  "inStock": true
}
```

### Crear un nuevo producto

```bash
curl -X POST "http://localhost:5088/products" \
  -H "Content-Type: application/json" \
  -d '{
    "name": "teclado",
    "price": 45.50,
    "inStock": true
  }'
```

**Respuesta (201 Created):**

```json
{
  "id": 4,
  "name": "teclado",
  "price": 45.5,
  "inStock": true
}
```

### Actualizar un producto

```bash
curl -X PUT "http://localhost:5088/products/1" \
  -H "Content-Type: application/json" \
  -d '{
    "name": "mouse inalámbrico",
    "price": 20.00,
    "inStock": true
  }'
```

**Respuesta (200 OK):**

```json
{
  "id": 1,
  "name": "mouse inalámbrico",
  "price": 20.0,
  "inStock": true
}
```

### Eliminar un producto

```bash
curl -X DELETE "http://localhost:5088/products/1"
```

**Respuesta (204 No Content)** - sin cuerpo

### Listar todos los clientes

```bash
curl -X GET "http://localhost:5088/customers" \
  -H "Accept: application/json"
```

**Respuesta (200 OK):**

```json
[
  {
    "id": 1,
    "name": "Marcelo",
    "email": "marcelo@gmail.com"
  },
  {
    "id": 2,
    "name": "Rosa",
    "email": "rosa@gmail.com"
  },
  {
    "id": 3,
    "name": "Julia",
    "email": "julia@gmail.com"
  }
]
```

### Listar todas las órdenes

```bash
curl -X GET "http://localhost:5088/orders" \
  -H "Accept: application/json"
```

**Respuesta (200 OK):**

```json
[
  {
    "id": 1,
    "orderDate": "2026-02-14T12:00:00Z",
    "customerName": "Marcelo",
    "customerEmail": "marcelo@gmail.com",
    "productName": "mouse",
    "productPrice": 15.0,
    "quantity": 10,
    "total": 150.0
  },
  {
    "id": 2,
    "orderDate": "2026-02-14T13:00:00Z",
    "customerName": "Rosa",
    "customerEmail": "rosa@gmail.com",
    "productName": "monitor",
    "productPrice": 30.0,
    "quantity": 2,
    "total": 60.0
  }
]
```

### Usar con Swagger UI

Una alternativa más cómoda es usar Swagger UI:

1. Navega a `http://localhost:5088/swagger`
2. Haz clic en cualquier endpoint para expandirlo
3. Haz clic en "Try it out"
4. Completa los parámetros o el cuerpo de la solicitud
5. Haz clic en "Execute"

## Datos de ejemplo

El proyecto utiliza `InMemoryDataSeeder` para precargar datos en memoria al iniciar la aplicación. Esto significa que:

- **No requiere base de datos externa**: Los datos residen en la memoria RAM durante la ejecución
- **Datos de prueba integrados**: Se cargan automáticamente 3 productos, 3 clientes y 2 órdenes
- **Datos volátiles**: Los cambios realizados mediante POST, PUT, DELETE se pierden al reiniciar la aplicación
- **Ideal para desarrollo**: Permite probar la API sin configuración de base de datos

Los datos precargados se encuentran en [`Data/InMemoryDataSeeder.cs`](Shop.Api/Data/InMemoryDataSeeder.cs):

- **Productos**: mouse ($15), monitor ($30), gráfica ($120)
- **Clientes**: Marcelo, Rosa, Julia
- **Órdenes**: 2 órdenes de ejemplo relacionando clientes con productos

## Pruebas automatizadas

Las pruebas automatizadas se agregarán en futuras versiones del proyecto. Por el momento, se recomienda:

- Usar **Swagger UI** (`/swagger`) para pruebas manuales en navegador
- Usar **curl** o **Postman** para pruebas desde línea de comandos
- Usar el archivo **`Shop.Api.http`** con extensiones de VS Code como REST Client

## Próximas mejoras

- [ ] Agregar pruebas unitarias (xUnit)
- [ ] Agregar pruebas de integración
- [ ] Implementar persistencia con base de datos (Entity Framework Core)
- [ ] Agregar autenticación y autorización
- [ ] Agregar paginación en endpoints GET
- [ ] Creación de órdenes mediante POST
- [ ] Validación más robusta con Fluent Validation

## Licencia

Este proyecto no tiene licencia definida. Consulta con los propietarios del repositorio para obtener más información sobre los términos de uso.

## Contribuciones

Las contribuciones son bienvenidas. Por favor, crea un issue o un pull request con tus sugerencias y mejoras.

---

**Última actualización:** Febrero 2026  
**Versión de .NET:** 8.0
