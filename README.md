# SupermercadoApp – Versión Consola

## 📌 Descripción
Este proyecto es una aplicación de consola que simula la gestión de un
supermercado. Permite administrar productos, categorías, proveedores y
realizar operaciones de ventas. Está pensado como un ejercicio académico
de programación orientada a objetos y gestión de datos en consola.


**Persistencia:** SQLite mediante archivo `supermercado.db3` en la raíz del proyecto.

---

## ▶️ Ejecución del Proyecto

### 1) Requisitos
- [.NET SDK 6.0 o superior](https://dotnet.microsoft.com/download)
- Windows, macOS o Linux con terminal (PowerShell/CMD/Terminal)
- **SQLite** (no necesitas instalar nada adicional: se usa `Microsoft.Data.Sqlite` desde NuGet).

### 2) Preparación
Clona o descomprime el proyecto y entra a la carpeta:
```bash
cd SupermercadoApp
```

Asegúrate de que el archivo **`supermercado.db3`** esté en la **carpeta raíz del proyecto** (misma carpeta que `Program.cs` y el `.csproj`).  
Si lo mueves a otra ruta, ajusta la cadena de conexión (ver sección **🔧 Configuración de conexión**).

### 3) Restaurar y compilar
```bash
dotnet restore
dotnet build
```

### 4) Ejecutar
```bash
dotnet run
```

> Al iniciar, la app se conecta a **SQLite** usando `SqliteConnectionFactory` y opera sobre `supermercado.db3`.

---

## 🔧 Configuración de conexión (SQLite)
La aplicación usa una **fábrica de conexiones** (`SqliteConnectionFactory`) que, por defecto, apunta a:
```
Data Source=supermercado.db3
```
Si deseas usar una **ruta absoluta**, puedes cambiarla dentro de `SqliteConnectionFactory` (ejemplo):
```
Data Source=C:\Users\<tu_usuario>\Documentos\SupermercadoApp\supermercado.db3
```
> Recomendación: mantén el archivo en la raíz del proyecto para evitar rutas dependientes del equipo.

---

## 🏗️ Decisiones de Diseño (primera entrega)

1. **Estructura plana en la carpeta raíz**  
   Todas las clases y repositorios están en la **carpeta principal** del proyecto para priorizar rapidez de entrega y facilidad de ejecución en esta primera fase.

2. **Persistencia real con SQLite**  
   La data **no** está en memoria. Se usa **SQLite** con el archivo `supermercado.db3` y `Microsoft.Data.Sqlite`.  
   Esto permite **consultas reales**, **consistencia** y que el proyecto escale a otras capas sin reescribir la lógica.

3. **Patrón Repositorio + Interfaces**  
   Se definen interfaces (`IProductoRepository`, `ICategoriaRepository`, `IClienteRepository`, `IProveedorRepository`, `IEmpleadoRepository`, `IVentaRepository`, `IDetalleVentaRepository`, `IGenericRepository`) y sus implementaciones concretas para **aislar la lógica de acceso a datos**, facilitar pruebas y permitir futuras migraciones de motor.

4. **POO y responsabilidades claras**  
   Entidades (`Producto`, `Categoria`, `Proveedor`, `Cliente`, `Empleado`, `Venta`, `Detalle_Venta`) modelan el dominio; la consola orquesta los flujos desde `Program`.

5. **Interacción por consola**  
   Menú textual simple para CRUD y ventas. La UI es deliberadamente mínima para enfocarse en **lógica de negocio** y **persistencia**.

6. **Validaciones básicas y reglas de stock**  
   - No se permiten precios/stock negativos.  
   - Durante ventas se valida disponibilidad de stock.  
   - **Alerta de stock bajo** (por ejemplo, `< 5`) al consultar o actualizar existencias.

---

## 📂 Estructura del Proyecto (según entrega actual)
> Puede variar ligeramente por nombres, pero la raíz incluye los siguientes archivos/tipos:

```
SupermercadoApp/
├── bin/
├── obj/
├── SupermercadoCRUD.csproj
├── Program.cs
├── SqliteConnectionFactory.cs
├── IGenericRepository.cs
├── IProductoRepository.cs
├── ICategoriaRepository.cs
├── IProveedorRepository.cs
├── IClienteRepository.cs
├── IEmpleadoRepository.cs
├── IVentaRepository.cs
├── IDetalleVentaRepository.cs
├── ProductoRepository.cs
├── CategoriaRepository.cs
├── ProveedorRepository.cs
├── ClienteRepository.cs
├── EmpleadoRepository.cs
├── VentaRepository.cs
├── DetalleVentaRepository.cs
├── Producto.cs
├── Categoria.cs
├── Proveedor.cs
├── Cliente.cs
├── Empleado.cs
├── Venta.cs
├── Detalle_Venta.cs
└── supermercado.db3   ← Base de datos SQLite
```

---

## 🧪 Notas útiles para pruebas
- Si ves errores de **“database is locked”**, cierra conexiones pendientes y evita mantener lecturas abiertas mucho tiempo.
- Si cambias la ubicación de `supermercado.db3`, recuerda ajustar `SqliteConnectionFactory`.
- Para “resetear” el entorno, puedes **respaldar** o **reemplazar** `supermercado.db3` por una copia limpia.

---