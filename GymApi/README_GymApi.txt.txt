# Sistema Web para Gimnasio - Guía del Backend

## 1️⃣ Tecnologías y Lenguajes usados
- **Lenguaje principal:** C# (.NET 10)
- **Framework:** ASP.NET Core Web API
- **Base de datos:** SQLite (archivo local gym.db)
- **ORM:** Entity Framework Core (EF Core)
- **Herramientas de desarrollo:** Visual Studio Code
- **Pruebas de API:** REST Client (archivo .http)

## 2️⃣ Estructura de carpetas del backend
GymApi/
│
├─ Controllers/ → Controladores API
│ ├─ SociosController.cs
│ ├─ MembresiasController.cs
│ ├─ PagosController.cs
│ └─ ReportesController.cs
│
├─ Data/ → Contexto de base de datos
│ └─ GymContext.cs
│
├─ Models/ → Clases de entidades
│ ├─ Socio.cs
│ ├─ Membresia.cs
│ └─ Pago.cs
│
├─ gym.db → Base de datos SQLite (se crea automáticamente)
├─ Program.cs → Configuración principal de la API
└─ appsettings.json → Connection string de la DB

markdown
Copiar código

## 3️⃣ Endpoints disponibles

### Socios
- `GET /api/socios` → Listar todos los socios
- `GET /api/socios/{dni}` → Obtener socio por DNI
- `POST /api/socios` → Crear nuevo socio
- `PUT /api/socios/{dni}` → Modificar socio (excepto DNI)
- `DELETE /api/socios/{dni}` → Eliminar socio

### Membresías
- `POST /api/membresias` → Crear membresía (necesita DNI del socio)
- `GET /api/membresias/{dni}` → Obtener membresías de un socio por DNI

### Pagos
- `GET /api/pagos` → Listar todos los pagos
- `POST /api/pagos` → Registrar un pago (por DNI del socio)

### Reportes
- `GET /api/reportes/pagospodersocio/{dni}` → Pagos de un socio específico
- `GET /api/reportes/ganancias` → Ganancias totales o filtradas por año/mes
  - Parámetros opcionales:
    - `anio` → número de año
    - `mes` → número de mes (1-12)

## 4️⃣ Flujo de trabajo del sistema

1. **Registro de socio**
   - Front envía datos del socio (`POST /api/socios`)
   - Backend guarda socio en la DB

2. **Registro de membresía**
   - Front envía datos de membresía incluyendo el DNI del socio (`POST /api/membresias`)
   - Backend verifica que el socio exista y guarda la membresía

3. **Registro de pago**
   - Front envía pago incluyendo el DNI del socio (`POST /api/pagos`)
   - Backend verifica el socio y guarda el pago

4. **Consultas**
   - Listado de socios (`GET /api/socios`)
   - Listado de membresías de un socio (`GET /api/membresias/{dni}`)
   - Listado de pagos (`GET /api/pagos`)
   - Reportes de pagos o ganancias (`GET /api/reportes/...`)

5. **Modificaciones**
   - Actualización de socios (`PUT /api/socios/{dni}`)
   - Eliminación de socios (`DELETE /api/socios/{dni}`)

6. **Alertas de membresía vencida**  
   - Backend puede filtrar las membresías vencidas y el frontend muestra alertas visuales.

## 5️⃣ Notas importantes
- El sistema usa **DNI** como identificador principal de los socios en lugar de ID interno.
- La base de datos SQLite se crea automáticamente si no existe.
- Todos los endpoints esperan/entregan JSON.
- Para pruebas rápidas se puede usar **VS Code REST Client** con un archivo `.http`.

## 6️⃣ Recomendaciones para frontend
- Usar **fetch/Axios** para comunicarse con la API.
- Manejar errores del backend (404, 400, 500) y mostrarlos al usuario.
- Consultar membresías vencidas para mostrar alertas.
- Los reportes pueden ser visualizados con tablas o gráficos usando librerías JS (Chart.js, etc.).
