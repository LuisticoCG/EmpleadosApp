# Sistema de Registro de Empleados (CRUD)

Prueba técnica para el puesto de Desarrollador Web Jr. La aplicación permite **crear, listar, actualizar y eliminar** empleados mediante una API REST en ASP.NET Core conectada a SQL Server, con un frontend en React que consume la API.

Autor: Luis Adrián Castro Govea

---

## Tecnologías y versiones

| Componente | Versión |
|---|---|
| .NET SDK | 10 o superior (proyectos `net10.0`, LTS) |
| Backend | ASP.NET Core Web API con controllers |
| Acceso a datos | Entity Framework Core 10 (proveedor SQL Server) |
| Base de datos | SQL Server 2022 (Developer), ejecutado en Docker |
| Node.js | 22.19.0 |
| Frontend | React 19.3.1 con Vite 8.4.4 |
| Documentación de la API | OpenAPI + Swagger UI |

---

## Arquitectura

La solución sigue una arquitectura en capas, donde cada proyecto tiene una sola responsabilidad:

```
EmpleadosApp/
├── Empleados.Domain/          Entidad Empleado. No depende de ningún otro proyecto.
├── Empleados.Application/     DTOs, validaciones, interfaces y el servicio con la lógica de negocio.
├── Empleados.Infrastructure/  AppDbContext, repositorio y migraciones de EF Core.
├── Empleados.Api/             Controller REST, middleware de errores y configuración (Program.cs).
├── empleados-frontend/        Aplicación React (Vite): tabla con buscador, contador de empleados, formulario, mensajes de éxito/error y eliminación con confirmación. Diseño responsivo.
├── database/                  Script SQL y respaldo .bak de la base de datos.
└── Empleados.slnx             Solución de .NET.
```

**Dependencias entre capas:** `Api → Application → Domain` e `Infrastructure → Application / Domain`.
**Flujo de una petición:** `Controller → Service → Repository → DbContext → SQL Server`.

Decisiones principales:

- **Repositorio y servicio detrás de interfaces** (`IEmpleadoRepository`, `IEmpleadoService`), registrados con inyección de dependencias. El controller no conoce Entity Framework.
- **DTOs** para separar lo que entra y sale de la API de la entidad de base de datos.
- **Validaciones** con DataAnnotations e `IValidatableObject` en `EmpleadoRequestDto`. Gracias a `[ApiController]`, una petición inválida responde `400` antes de llegar al servicio.
- **Errores en formato estándar ProblemDetails**: `400` con el detalle por campo, `404` cuando el Id no existe.
- **Middleware global de errores** (`ManejoErroresMiddleware`): cualquier excepción no controlada se registra en el log y el cliente recibe un `500` con un mensaje genérico, sin exponer detalles internos.
- **Frontend desacoplado**: todas las llamadas HTTP están en `src/api/empleadosApi.js`, y la URL de la API se configura en `.env`.
- Las columnas de texto usan `NVARCHAR` (en lugar de `VARCHAR`) para guardar acentos y ñ sin problemas. Las longitudes respetan el modelo solicitado.

---

## Modelo de datos

Tabla `Empleados`:

| Campo | Tipo | Restricciones |
|---|---|---|
| Id | INT IDENTITY | Llave primaria, autoincremental |
| Nombre | NVARCHAR(120) | Obligatorio |
| Telefono | NVARCHAR(20) | Obligatorio (la API exige 10 dígitos) |
| Puesto | NVARCHAR(80) | Obligatorio |
| FechaIngreso | DATE | Obligatorio (no puede ser una fecha futura) |

---

## Endpoints

| Método | Ruta | Descripción | Respuestas |
|---|---|---|---|
| GET | `/api/empleados` | Lista todos los empleados | 200 |
| GET | `/api/empleados/{id}` | Obtiene un empleado por Id | 200, 404 |
| POST | `/api/empleados` | Crea un empleado | 201, 400 |
| PUT | `/api/empleados/{id}` | Actualiza un empleado existente | 204, 400, 404 |
| DELETE | `/api/empleados/{id}` | Elimina un empleado existente | 204, 404 |

Ejemplo de cuerpo para `POST` y `PUT`:

```json
{
  "nombre": "Ana Sofía López Martínez",
  "telefono": "6691234567",
  "puesto": "Contadora general",
  "fechaIngreso": "2022-07-01"
}
```

Reglas de validación:

- `nombre`: obligatorio, de 2 a 120 caracteres.
- `telefono`: obligatorio, exactamente 10 dígitos.
- `puesto`: obligatorio, máximo 80 caracteres.
- `fechaIngreso`: obligatoria y no puede ser futura.

---

## Requisitos previos

- [.NET SDK 10 o superior](https://dotnet.microsoft.com/download)
- [Node.js 22](https://nodejs.org/) (incluye npm)
- SQL Server 2019 o superior (instalado localmente o en Docker)
- Opcional: herramienta de EF Core, `dotnet tool install --global dotnet-ef`

---

## Paso 1. Preparar la base de datos (elige una opción)

### Opción A: restaurar el respaldo `.bak`

Archivo: `database/EmpleadosDb.bak` (también va en `basedatos.zip`).

**Con SQL Server Management Studio:** clic derecho en *Databases* → *Restore Database...* → *Device* → selecciona `EmpleadosDb.bak` → *OK*.
El respaldo se generó en SQL Server para Linux (Docker). Si SSMS marca un error de rutas, en la página *Files* activa **"Relocate all files to folder"**.

**Con T-SQL** (ajusta las rutas a tu equipo):

```sql
RESTORE FILELISTONLY FROM DISK = N'C:\Respaldos\EmpleadosDb.bak';

RESTORE DATABASE EmpleadosDb
FROM DISK = N'C:\Respaldos\EmpleadosDb.bak'
WITH MOVE N'EmpleadosDb'     TO N'C:\Program Files\Microsoft SQL Server\MSSQL16.MSSQLSERVER\MSSQL\DATA\EmpleadosDb.mdf',
     MOVE N'EmpleadosDb_log' TO N'C:\Program Files\Microsoft SQL Server\MSSQL16.MSSQLSERVER\MSSQL\DATA\EmpleadosDb_log.ldf',
     REPLACE;
```

`RESTORE FILELISTONLY` muestra los nombres lógicos de los archivos por si fueran distintos.

### Opción B: ejecutar el script SQL

Ejecuta `database/EmpleadosDb.sql` en SSMS, Azure Data Studio, la extensión SQL Server de VS Code o `sqlcmd`. El script crea la base `EmpleadosDb`, la tabla `Empleados` e inserta 3 registros de prueba.

### Opción C: migraciones de Entity Framework Core

Desde la raíz de la solución (crea la base con la tabla vacía):

```bash
dotnet ef database update --project Empleados.Infrastructure --startup-project Empleados.Api
```

### SQL Server con Docker (macOS o Linux)

```bash
docker run --platform linux/amd64 \
  -e "ACCEPT_EULA=Y" \
  -e "MSSQL_SA_PASSWORD=Empleados#2026" \
  -p 1433:1433 --name sqlserver \
  -d mcr.microsoft.com/mssql/server:2022-latest
```

En Mac con Apple Silicon, activa en Docker Desktop la opción *"Use Rosetta for x86_64/amd64 emulation"*.

---

## Paso 2. Configurar la cadena de conexión

Archivo: `Empleados.Api/appsettings.json`

```json
"ConnectionStrings": {
  "DefaultConnection": "Server=localhost,1433;Database=EmpleadosDb;User Id=sa;Password=Empleados#2026;TrustServerCertificate=True"
}
```

Otros ejemplos:

- Autenticación de Windows: `Server=localhost;Database=EmpleadosDb;Trusted_Connection=True;TrustServerCertificate=True`
- SQL Server Express: `Server=localhost\SQLEXPRESS;Database=EmpleadosDb;Trusted_Connection=True;TrustServerCertificate=True`

`TrustServerCertificate=True` solo se usa en desarrollo local, porque el servidor usa un certificado autofirmado.

---

## Paso 3. Ejecutar la API

```bash
cd Empleados.Api
dotnet run
```

- API: http://localhost:5085
- Swagger UI: http://localhost:5085/swagger

---

## Paso 4. Ejecutar el frontend

En otra terminal:

```bash
cd empleados-frontend
npm install
npm run dev
```

Abre http://localhost:5173.

- La URL de la API se configura en `empleados-frontend/.env` con `VITE_API_URL=http://localhost:5085/api`.
- La API tiene habilitado CORS para `http://localhost:5173`. Si el frontend corre en otro puerto, actualiza la política `Frontend` en `Empleados.Api/Program.cs`.

---

## Cómo probar los casos de error

| Caso | Resultado esperado |
|---|---|
| Crear con campos vacíos o teléfono inválido | 400 con un mensaje por campo |
| Crear con fecha de ingreso futura | 400, "La fecha de ingreso no puede ser futura." |
| Consultar, actualizar o eliminar un Id inexistente | 404, "No existe un empleado con Id ..." |
| Base de datos apagada | 500 con mensaje genérico (el detalle queda en el log de la API) |



---

## Pruebas unitarias

El proyecto `Empleados.Application.Tests` (xUnit) contiene 17 pruebas:

- **EmpleadoServiceTests**: crear, listar, actualizar y eliminar, incluyendo los casos de Id inexistente. Usa un repositorio falso en memoria (`RepositorioEmpleadosEnMemoria`), por lo que no necesita base de datos.
- **EmpleadoRequestDtoTests**: campos obligatorios, teléfono de 10 dígitos, longitud del puesto y fecha de ingreso vacía o futura.

Para ejecutarlas, desde la raíz de la solución:

```bash
dotnet test
```
