using System;
using System.Linq;                  
using System.Threading.Tasks;
using PersonasCRUD;
using Microsoft.Data.Sqlite;        

namespace PersonasCRUD
{
    class Program
    {
        // === Config global de alertas ===
        private const int UMBRAL_BAJO_STOCK = 5;

        // Helper global (no local) para que sea visible desde otros metodos
        private static async Task MostrarAlertasBajoStockAsync(IProductoRepository repo, int umbral)
        {
            var bajos = (await repo.GetLowStockAsync(umbral)).ToList();
            if (!bajos.Any()) return;

            var prevColor = Console.ForegroundColor;
            Console.ForegroundColor = ConsoleColor.Yellow;
            Console.WriteLine($"\n⚠ Productos por agotarse (stock ≤ {umbral}):");
            foreach (var p in bajos)
                Console.WriteLine($"   • {p.Id_Producto} | {p.Nombre} | Stock: {p.Stock}");
            Console.ForegroundColor = prevColor;

            try
            {
                if (OperatingSystem.IsWindows())
                    Console.Beep(880, 180);
            }
            catch { /* en algunos entornos no está disponible */ }
        }

        static async Task Main()
        {
            const string conn = "Data Source=supermercado.db3";
            var factory = new SqliteConnectionFactory(conn);

            // Repositorios
            var productoRepo = new ProductoRepository(factory);
            var categoriaRepo = new CategoriaRepository(factory);
            var proveedorRepo = new ProveedorRepository(factory);
            var clienteRepo = new ClienteRepository(factory);
            var empleadoRepo = new EmpleadoRepository(factory);
            var ventaRepo = new VentaRepository(factory);
            var detVentaRepo = new DetalleVentaRepository(factory); // opcional (para listar detalles)

            while (true)
            {
                Console.WriteLine("\n=== SISTEMA CRUD SUPERMERCADO ===");
                Console.WriteLine("1) Categorias");
                Console.WriteLine("2) Productos");
                Console.WriteLine("3) Proveedores");
                Console.WriteLine("4) Clientes");
                Console.WriteLine("5) Empleados");
                Console.WriteLine("6) Ventas");
                Console.WriteLine("9) Salir");
                Console.Write("👉 Opción: ");
                var op = Console.ReadLine();

                switch (op)
                {
                    case "1": await ModuloCategorias(categoriaRepo); break;
                    case "2": await ModuloProducto(productoRepo); break;
                    case "3": await ModuloProveedores(proveedorRepo); break;
                    case "4": await ModuloClientes(clienteRepo); break;
                    case "5": await ModuloEmpleados(empleadoRepo); break;
                    case "6": await ModuloVentas(ventaRepo, detVentaRepo); break;
                    case "9": return;
                    default: Console.WriteLine("Opción inválida"); break;
                }
            }
        }

        private static async Task ModuloProducto(IProductoRepository repo)
        {
            // Al entrar al módulo: mostrar alertas
            await MostrarAlertasBajoStockAsync(repo, UMBRAL_BAJO_STOCK);

            while (true)
            {
                Console.WriteLine("\n=== GESTIÓN DE PRODUCTOS ===");
                Console.WriteLine("1. Listar");
                Console.WriteLine("2. Agregar");
                Console.WriteLine("3. Editar");
                Console.WriteLine("4. Eliminar");
                Console.WriteLine("5. Buscar por nombre");
                Console.WriteLine("6. Bajo stock");
                Console.WriteLine("9. Atrás");
                Console.Write("👉 Opción: ");
                var op = Console.ReadLine();

                switch (op)
                {
                    case "1":
                    {
                        var all = await repo.GetAllAsync();
                        if (!all.Any()) { Console.WriteLine("No hay productos."); break; }
                        foreach (var p in all)
                        {
                            var marca = p.Stock <= UMBRAL_BAJO_STOCK ? " ⚠" : "";
                            Console.WriteLine($"{p.Id_Producto} | {p.Nombre} | ${p.Precio} | Stock: {p.Stock}{marca}");
                        }
                        break;
                    }
                    case "2":
                    {
                        Console.Write("Nombre: "); var n = Console.ReadLine() ?? "";
                        Console.Write("Precio: "); decimal.TryParse(Console.ReadLine(), out var pr);
                        Console.Write("Stock: "); int.TryParse(Console.ReadLine(), out var st);
                        Console.Write("Id Categoria: "); int.TryParse(Console.ReadLine(), out var ic);
                        Console.Write("Id Proveedor: "); int.TryParse(Console.ReadLine(), out var ip);

                        var nuevo = await repo.AddAsync(new Producto
                        {
                            Nombre = n,
                            Precio = pr,
                            Stock = st,
                            Id_Categoria = ic,
                            Id_Proveedor = ip,
                            Fecha_Ingreso = DateTime.Today,
                            Estado = 1
                        });
                        Console.WriteLine($"✅ Creado con ID {nuevo.Id_Producto}");

                        // Después de agregar, refrescar alerta
                        await MostrarAlertasBajoStockAsync(repo, UMBRAL_BAJO_STOCK);
                        break;
                    }
                    case "3":
                    {
                        Console.Write("ID a editar: ");
                        if (!int.TryParse(Console.ReadLine(), out var id))
                        {
                            Console.WriteLine("ID inválido");
                            break;
                        }

                        var prod = await repo.GetByIdAsync(id);
                        if (prod == null)
                        {
                            Console.WriteLine("❌ No existe");
                            break;
                        }

                        // Nombre
                        Console.Write($"Nombre ({prod.Nombre}): ");
                        var inNombre = Console.ReadLine();
                        if (!string.IsNullOrWhiteSpace(inNombre)) prod.Nombre = inNombre;

                        // Descripción
                        Console.Write($"Descripción ({prod.Descripcion ?? "—"}): ");
                        var inDesc = Console.ReadLine();
                        if (!string.IsNullOrWhiteSpace(inDesc)) prod.Descripcion = inDesc;

                        // Precio
                        Console.Write($"Precio ({prod.Precio}): ");
                        var inPrecio = Console.ReadLine();
                        if (!string.IsNullOrWhiteSpace(inPrecio) && decimal.TryParse(inPrecio, out var precio))
                            prod.Precio = precio;

                        // Stock
                        Console.Write($"Stock ({prod.Stock}): ");
                        var inStock = Console.ReadLine();
                        if (!string.IsNullOrWhiteSpace(inStock) && int.TryParse(inStock, out var stock))
                            prod.Stock = stock;

                        // Id Categoría
                        Console.Write($"Id Categoria ({prod.Id_Categoria}): ");
                        var inCat = Console.ReadLine();
                        if (!string.IsNullOrWhiteSpace(inCat) && int.TryParse(inCat, out var idCat))
                            prod.Id_Categoria = idCat;

                        // Id Proveedor
                        Console.Write($"Id Proveedor ({prod.Id_Proveedor}): ");
                        var inProv = Console.ReadLine();
                        if (!string.IsNullOrWhiteSpace(inProv) && int.TryParse(inProv, out var idProv))
                            prod.Id_Proveedor = idProv;

                        // Fecha ingreso
                        Console.Write($"Fecha ingreso ({prod.Fecha_Ingreso:yyyy-MM-dd}) [yyyy-MM-dd]: ");
                        var inFecha = Console.ReadLine();
                        if (!string.IsNullOrWhiteSpace(inFecha) && DateTime.TryParse(inFecha, out var fecha))
                            prod.Fecha_Ingreso = fecha;

                        // Estado
                        Console.Write($"Estado 1/0 ({prod.Estado}): ");
                        var inEstado = Console.ReadLine();
                        if (!string.IsNullOrWhiteSpace(inEstado) && int.TryParse(inEstado, out var est))
                            prod.Estado = est;

                        // Guardar
                        try
                        {
                            var ok = await repo.UpdateAsync(prod);
                            Console.WriteLine(ok ? "✔ Actualizado" : "⚠ No se modificó");
                        }
                        catch (SqliteException ex) when (ex.SqliteErrorCode == 19) // constraint failed
                        {
                            Console.WriteLine("❌ Error de clave foránea: verifica Id_Categoria e Id_Proveedor existentes/activos.");
                        }
                        break;
                    }

                    case "4":
                    {
                        Console.Write("ID a eliminar: "); int.TryParse(Console.ReadLine(), out var del);
                        Console.WriteLine(await repo.DeleteAsync(del) ? "✔ Eliminado" : "❌ No se eliminó");

                        // Tras eliminar, refrescar alerta (no suele cambiar stock, pero por consistencia)
                        await MostrarAlertasBajoStockAsync(repo, UMBRAL_BAJO_STOCK);
                        break;
                    }
                    case "5":
                    {
                        Console.Write("Buscar nombre: "); var term = Console.ReadLine() ?? "";
                        var found = await repo.SearchByNameAsync(term);
                        if (!found.Any()) { Console.WriteLine("Sin coincidencias."); break; }
                        foreach (var p in found) Console.WriteLine($"{p.Id_Producto} | {p.Nombre}");
                        break;
                    }
                    case "6":
                    {
                        Console.Write("Umbral: "); int.TryParse(Console.ReadLine(), out var th);
                        var low = await repo.GetLowStockAsync(th);
                        if (!low.Any()) { Console.WriteLine("No hay productos bajo el umbral."); break; }
                        foreach (var p in low) Console.WriteLine($"⚠ {p.Id_Producto} | {p.Nombre} | Stock: {p.Stock}");
                        break;
                    }
                    case "9": return;
                    default: Console.WriteLine("Opción inválida"); break;
                }
            }
        }

        private static async Task ModuloCategorias(ICategoriaRepository repo)
        {
            Console.WriteLine("\n— CATEGORÍAS —");
            Console.WriteLine("1. Listar");
            Console.WriteLine("2. Agregar");
            Console.WriteLine("3. Editar");
            Console.WriteLine("4. Eliminar");
            Console.WriteLine("9. Atrás");
            Console.Write("👉 Opción: ");
            var op = Console.ReadLine();

            switch (op)
            {
                case "1":
                {
                    var cats = await repo.GetAllAsync();
                    if (!cats.Any()) { Console.WriteLine("No hay categorías."); break; }
                    Console.WriteLine("ID | Nombre | Estado | Descripción");
                    foreach (var c in cats)
                        Console.WriteLine($"{c.Id_Categoria} | {c.Nombre} | {c.Estado} | {c.Descripcion}");
                    break;
                }
                case "2":
                {
                    Console.Write("Nombre: ");
                    var n = Console.ReadLine() ?? string.Empty;
                    Console.Write("Descripción (opcional): ");
                    var d = Console.ReadLine();
                    var created = await repo.AddAsync(new Categoria { Nombre = n, Descripcion = d, Estado = 1 });
                    Console.WriteLine($"✅ Creada con ID {created.Id_Categoria}");
                    break;
                }
                case "3":
                {
                    Console.Write("ID a editar: ");
                    if (!int.TryParse(Console.ReadLine(), out var idE)) { Console.WriteLine("ID inválido"); break; }
                    var cat = await repo.GetByIdAsync(idE);
                    if (cat == null) { Console.WriteLine("No existe."); break; }

                    Console.Write($"Nombre ({cat.Nombre}): ");
                    var nn = Console.ReadLine();
                    if (!string.IsNullOrWhiteSpace(nn)) cat.Nombre = nn;

                    Console.Write($"Descripción ({cat.Descripcion}): ");
                    var nd = Console.ReadLine();
                    if (!string.IsNullOrWhiteSpace(nd)) cat.Descripcion = nd;

                    Console.Write($"Estado 1/0 ({cat.Estado}): ");
                    var esTxt = Console.ReadLine();
                    if (int.TryParse(esTxt, out var es)) cat.Estado = es;

                    Console.WriteLine(await repo.UpdateAsync(cat) ? "✔ Actualizada" : "⚠ Sin cambios");
                    break;
                }
                case "4":
                {
                    Console.Write("ID a eliminar: ");
                    if (!int.TryParse(Console.ReadLine(), out var idD)) { Console.WriteLine("ID inválido"); break; }
                    Console.WriteLine(await repo.DeleteAsync(idD) ? "✔ Eliminada" : "❌ No se eliminó");
                    break;
                }
                case "9":
                default:
                    break;
            }
        }

        private static async Task ModuloProveedores(IProveedorRepository repo)
        {
            while (true)
            {
                Console.WriteLine("\n=== GESTIÓN DE PROVEEDORES ===");
                Console.WriteLine("1. Listar");
                Console.WriteLine("2. Agregar");
                Console.WriteLine("3. Editar");
                Console.WriteLine("4. Eliminar");
                Console.WriteLine("9. Atrás");
                Console.Write("👉 Opción: ");
                var op = Console.ReadLine();

                switch (op)
                {
                    case "1":
                    {
                        var all = await repo.GetAllAsync();
                        if (!all.Any()) { Console.WriteLine("No hay proveedores."); break; }
                        Console.WriteLine("ID | Nombre | Contacto | Teléfono | Correo | Estado");
                        foreach (var p in all)
                            Console.WriteLine($"{p.Id_Proveedor} | {p.Nombre} | {p.Contacto} | {p.Telefono} | {p.Correo} | {p.Estado}");
                        break;
                    }
                    case "2":
                    {
                        Console.Write("Nombre: "); var n = Console.ReadLine() ?? "";
                        Console.Write("Contacto: "); var co = Console.ReadLine();
                        Console.Write("Teléfono: "); var te = Console.ReadLine();
                        Console.Write("Correo: "); var cor = Console.ReadLine();
                        Console.Write("Dirección: "); var dir = Console.ReadLine();
                        var created = await repo.AddAsync(new Proveedor
                        {
                            Nombre = n,
                            Contacto = co,
                            Telefono = te,
                            Correo = cor,
                            Direccion = dir,
                            Estado = 1
                        });
                        Console.WriteLine($"✅ Creado con ID {created.Id_Proveedor}");
                        break;
                    }
                    case "3":
                    {
                        Console.Write("ID a editar: ");
                        if (!int.TryParse(Console.ReadLine(), out var idE)) { Console.WriteLine("ID inválido"); break; }
                        var p = await repo.GetByIdAsync(idE);
                        if (p == null) { Console.WriteLine("No existe."); break; }

                        Console.Write($"Nombre ({p.Nombre}): "); var nn = Console.ReadLine(); if (!string.IsNullOrWhiteSpace(nn)) p.Nombre = nn;
                        Console.Write($"Contacto ({p.Contacto}): "); var nco = Console.ReadLine(); if (!string.IsNullOrWhiteSpace(nco)) p.Contacto = nco;
                        Console.Write($"Teléfono ({p.Telefono}): "); var nte = Console.ReadLine(); if (!string.IsNullOrWhiteSpace(nte)) p.Telefono = nte;
                        Console.Write($"Correo ({p.Correo}): "); var ncor = Console.ReadLine(); if (!string.IsNullOrWhiteSpace(ncor)) p.Correo = ncor;
                        Console.Write($"Dirección ({p.Direccion}): "); var ndir = Console.ReadLine(); if (!string.IsNullOrWhiteSpace(ndir)) p.Direccion = ndir;
                        Console.Write($"Estado 1/0 ({p.Estado}): "); var esT = Console.ReadLine(); if (int.TryParse(esT, out var es)) p.Estado = es;

                        Console.WriteLine(await repo.UpdateAsync(p) ? "✔ Actualizado" : "⚠ Sin cambios");
                        break;
                    }
                    case "4":
                    {
                        Console.Write("ID a eliminar: ");
                        if (!int.TryParse(Console.ReadLine(), out var idD)) { Console.WriteLine("ID inválido"); break; }
                        try
                        {
                            Console.WriteLine(await repo.DeleteAsync(idD) ? "✔ Eliminado" : "❌ No se eliminó");
                        }
                        catch (InvalidOperationException ex)
                        {
                            Console.WriteLine($"❌ {ex.Message}");
                        }
                        break;
                    }
                    case "9": return;
                    default: Console.WriteLine("Opción inválida"); break;
                }
            }
        }

        private static async Task ModuloClientes(IClienteRepository repo)
        {
            while (true)
            {
                Console.WriteLine("\n=== GESTIÓN DE CLIENTES ===");
                Console.WriteLine("1. Listar");
                Console.WriteLine("2. Agregar");
                Console.WriteLine("3. Editar");
                Console.WriteLine("4. Eliminar");
                Console.WriteLine("5. Buscar por documento");
                Console.WriteLine("9. Atrás");
                Console.Write("👉 Opción: ");
                var op = Console.ReadLine();

                switch (op)
                {
                    case "1":
                    {
                        var all = await repo.GetAllAsync();
                        if (!all.Any()) { Console.WriteLine("No hay clientes."); break; }
                        Console.WriteLine("ID | Nombre | Documento | Teléfono | Correo | Estado");
                        foreach (var c in all)
                            Console.WriteLine($"{c.Id_Cliente} | {c.Nombre} | {c.Documento} | {c.Telefono} | {c.Correo} | {c.Estado}");
                        break;
                    }
                    case "2":
                    {
                        Console.Write("Nombre: "); var n = Console.ReadLine() ?? "";
                        Console.Write("Documento: "); var doc = Console.ReadLine() ?? "";
                        Console.Write("Teléfono: "); var tel = Console.ReadLine();
                        Console.Write("Dirección: "); var dir = Console.ReadLine();
                        Console.Write("Correo: "); var cor = Console.ReadLine();

                        try
                        {
                            var created = await repo.AddAsync(new Cliente
                            {
                                Nombre = n,
                                Documento = doc,
                                Telefono = tel,
                                Direccion = dir,
                                Correo = cor,
                                Fecha_Registro = DateTime.Today,
                                Estado = 1
                            });
                            Console.WriteLine($"✅ Creado con ID {created.Id_Cliente}");
                        }
                        catch (InvalidOperationException ex)
                        {
                            Console.WriteLine($"❌ {ex.Message}");
                        }
                        break;
                    }
                    case "3":
                    {
                        Console.Write("ID a editar: ");
                        if (!int.TryParse(Console.ReadLine(), out var idE)) { Console.WriteLine("ID inválido"); break; }

                        var cte = await repo.GetByIdAsync(idE);
                        if (cte == null) { Console.WriteLine("No existe."); break; }

                        Console.Write($"Nombre ({cte.Nombre}): "); var nn = Console.ReadLine(); if (!string.IsNullOrWhiteSpace(nn)) cte.Nombre = nn;
                        Console.Write($"Documento ({cte.Documento}): "); var ndoc = Console.ReadLine(); if (!string.IsNullOrWhiteSpace(ndoc)) cte.Documento = ndoc;
                        Console.Write($"Teléfono ({cte.Telefono}): "); var ntel = Console.ReadLine(); if (!string.IsNullOrWhiteSpace(ntel)) cte.Telefono = ntel;
                        Console.Write($"Dirección ({cte.Direccion}): "); var ndir = Console.ReadLine(); if (!string.IsNullOrWhiteSpace(ndir)) cte.Direccion = ndir;
                        Console.Write($"Correo ({cte.Correo}): "); var ncor = Console.ReadLine(); if (!string.IsNullOrWhiteSpace(ncor)) cte.Correo = ncor;
                        Console.Write($"Estado 1/0 ({cte.Estado}): "); var estT = Console.ReadLine(); if (int.TryParse(estT, out var est)) cte.Estado = est;

                        try
                        {
                            Console.WriteLine(await repo.UpdateAsync(cte) ? "✔ Actualizado" : "⚠ Sin cambios");
                        }
                        catch (InvalidOperationException ex)
                        {
                            Console.WriteLine($"❌ {ex.Message}");
                        }
                        break;
                    }
                    case "4":
                    {
                        Console.Write("ID a eliminar: ");
                        if (!int.TryParse(Console.ReadLine(), out var idD)) { Console.WriteLine("ID inválido"); break; }
                        Console.WriteLine(await repo.DeleteAsync(idD) ? "✔ Eliminado" : "❌ No se eliminó");
                        break;
                    }
                    case "5":
                    {
                        Console.Write("Documento a buscar: ");
                        var doc = Console.ReadLine() ?? "";
                        var cte = await repo.GetByDocumentoAsync(doc);
                        if (cte == null) { Console.WriteLine("No encontrado."); break; }
                        Console.WriteLine($"{cte.Id_Cliente} | {cte.Nombre} | {cte.Documento} | {cte.Telefono} | {cte.Correo} | {cte.Estado}");
                        break;
                    }
                    case "9": return;
                    default: Console.WriteLine("Opción inválida"); break;
                }
            }
        }

        private static async Task ModuloEmpleados(IEmpleadoRepository repo)
        {
            while (true)
            {
                Console.WriteLine("\n=== GESTIÓN DE EMPLEADOS ===");
                Console.WriteLine("1. Listar");
                Console.WriteLine("2. Agregar");
                Console.WriteLine("3. Editar");
                Console.WriteLine("4. Eliminar");
                Console.WriteLine("5. Buscar por documento");
                Console.WriteLine("9. Atrás");
                Console.Write("👉 Opción: ");
                var op = Console.ReadLine();

                switch (op)
                {
                    case "1":
                    {
                        var all = await repo.GetAllAsync();
                        if (!all.Any()) { Console.WriteLine("No hay empleados."); break; }
                        Console.WriteLine("ID | Nombre | Documento | Cargo | Teléfono | Correo | Salario | Estado");
                        foreach (var e in all)
                            Console.WriteLine($"{e.Id_Empleado} | {e.Nombre} | {e.Documento} | {e.Cargo} | {e.Telefono} | {e.Correo} | {e.Salario} | {e.Estado}");
                        break;
                    }
                    case "2":
                    {
                        Console.Write("Nombre: "); var n = Console.ReadLine() ?? "";
                        Console.Write("Documento: "); var doc = Console.ReadLine() ?? "";
                        Console.Write("Cargo: "); var car = Console.ReadLine() ?? "";
                        Console.Write("Teléfono: "); var tel = Console.ReadLine();
                        Console.Write("Correo: "); var cor = Console.ReadLine();
                        Console.Write("Salario: "); decimal? sal = null; if (decimal.TryParse(Console.ReadLine(), out var sval)) sal = sval;

                        try
                        {
                            var created = await repo.AddAsync(new Empleado
                            {
                                Nombre = n,
                                Documento = doc,
                                Cargo = car,
                                Telefono = tel,
                                Correo = cor,
                                Fecha_Contratacion = DateTime.Today,
                                Salario = sal,
                                Estado = 1
                            });
                            Console.WriteLine($"✅ Creado con ID {created.Id_Empleado}");
                        }
                        catch (InvalidOperationException ex)
                        {
                            Console.WriteLine($"❌ {ex.Message}");
                        }
                        break;
                    }
                    case "3":
                    {
                        Console.Write("ID a editar: ");
                        if (!int.TryParse(Console.ReadLine(), out var idE)) { Console.WriteLine("ID inválido"); break; }
                        var emp = await repo.GetByIdAsync(idE);
                        if (emp == null) { Console.WriteLine("No existe."); break; }

                        Console.Write($"Nombre ({emp.Nombre}): "); var nn = Console.ReadLine(); if (!string.IsNullOrWhiteSpace(nn)) emp.Nombre = nn;
                        Console.Write($"Documento ({emp.Documento}): "); var ndoc = Console.ReadLine(); if (!string.IsNullOrWhiteSpace(ndoc)) emp.Documento = ndoc;
                        Console.Write($"Cargo ({emp.Cargo}): "); var ncar = Console.ReadLine(); if (!string.IsNullOrWhiteSpace(ncar)) emp.Cargo = ncar;
                        Console.Write($"Teléfono ({emp.Telefono}): "); var ntel = Console.ReadLine(); if (!string.IsNullOrWhiteSpace(ntel)) emp.Telefono = ntel;
                        Console.Write($"Correo ({emp.Correo}): "); var ncor = Console.ReadLine(); if (!string.IsNullOrWhiteSpace(ncor)) emp.Correo = ncor;
                        Console.Write($"Salario ({emp.Salario}): "); var nsal = Console.ReadLine(); if (decimal.TryParse(nsal, out var d)) emp.Salario = d;
                        Console.Write($"Estado 1/0 ({emp.Estado}): "); var estT = Console.ReadLine(); if (int.TryParse(estT, out var est)) emp.Estado = est;

                        try
                        {
                            Console.WriteLine(await repo.UpdateAsync(emp) ? "✔ Actualizado" : "⚠ Sin cambios");
                        }
                        catch (InvalidOperationException ex)
                        {
                            Console.WriteLine($"❌ {ex.Message}");
                        }
                        break;
                    }
                    case "4":
                    {
                        Console.Write("ID a eliminar: ");
                        if (!int.TryParse(Console.ReadLine(), out var idD)) { Console.WriteLine("ID inválido"); break; }
                        try
                        {
                            Console.WriteLine(await repo.DeleteAsync(idD) ? "✔ Eliminado" : "❌ No se eliminó");
                        }
                        catch (InvalidOperationException ex)
                        {
                            Console.WriteLine($"❌ {ex.Message}");
                        }
                        break;
                    }
                    case "5":
                    {
                        Console.Write("Documento: ");
                        var doc = Console.ReadLine() ?? "";
                        var emp = await repo.GetByDocumentoAsync(doc);
                        if (emp == null) { Console.WriteLine("No encontrado."); break; }
                        Console.WriteLine($"{emp.Id_Empleado} | {emp.Nombre} | {emp.Documento} | {emp.Cargo} | {emp.Telefono} | {emp.Correo} | {emp.Salario} | {emp.Estado}");
                        break;
                    }
                    case "9": return;
                    default: Console.WriteLine("Opción inválida"); break;
                }
            }
        }

        private static async Task ModuloVentas(IVentaRepository ventas, IDetalleVentaRepository? detallesRepo = null)
        {
            while (true)
            {
                Console.WriteLine("\n=== GESTIÓN DE VENTAS ===");
                Console.WriteLine("1. Registrar nueva venta");
                Console.WriteLine("2. Listar ventas (todas)");
                Console.WriteLine("3. Buscar por fecha");
                Console.WriteLine("4. Ver detalles de una venta");
                Console.WriteLine("5. Eliminar venta");
                Console.WriteLine("9. Atrás");
                Console.Write("👉 Opción: ");
                var op = Console.ReadLine();

                switch (op)
                {
                    case "1":
                    {
                        Console.Write("Id Cliente: "); int.TryParse(Console.ReadLine(), out var idC);
                        Console.Write("Id Empleado: "); int.TryParse(Console.ReadLine(), out var idE);
                        Console.Write("Método de pago: "); var mp = Console.ReadLine() ?? "EFECTIVO";

                        var items = new System.Collections.Generic.List<(int IdProducto, int Cantidad)>();
                        while (true)
                        {
                            Console.Write("Id Producto (0 para terminar): ");
                            int.TryParse(Console.ReadLine(), out var idP);
                            if (idP == 0) break;
                            Console.Write("Cantidad: ");
                            int.TryParse(Console.ReadLine(), out var cant);
                            items.Add((idP, cant));
                        }

                        try
                        {
                            var v = await ventas.CreateSaleAsync(idC, idE, mp, items);
                            Console.WriteLine($"✅ Venta registrada. ID: {v.Id_Venta} | Total: ${v.Total}");
                        }
                        catch (Exception ex)
                        {
                            Console.WriteLine($"❌ Error al registrar la venta: {ex.Message}");
                        }
                        break;
                    }
                    case "2":
                    {
                        var all = await ventas.GetAllAsync();
                        if (!all.Any()) { Console.WriteLine("No hay ventas."); break; }
                        Console.WriteLine("ID | Fecha | Cliente | Empleado | Total | Pago | Estado");
                        foreach (var v in all)
                            Console.WriteLine($"{v.Id_Venta} | {v.Fecha_Venta:yyyy-MM-dd HH:mm} | {v.Id_Cliente} | {v.Id_Empleado} | {v.Total} | {v.Metodo_Pago} | {v.Estado}");
                        break;
                    }
                    case "3":
                    {
                        Console.Write("Desde (YYYY-MM-DD): ");
                        DateTime.TryParse(Console.ReadLine(), out var d1);
                        Console.Write("Hasta (YYYY-MM-DD): ");
                        DateTime.TryParse(Console.ReadLine(), out var d2);
                        var list = await ventas.GetByFechaAsync(d1, d2);
                        if (!list.Any()) { Console.WriteLine("Sin resultados."); break; }
                        foreach (var v in list)
                            Console.WriteLine($"{v.Id_Venta} | {v.Fecha_Venta:yyyy-MM-dd HH:mm} | Total: {v.Total}");
                        break;
                    }
                    case "4":
                    {
                        Console.Write("ID venta: ");
                        int.TryParse(Console.ReadLine(), out var idV);
                        var v = await ventas.GetByIdAsync(idV);
                        if (v == null) { Console.WriteLine("No existe."); break; }
                        Console.WriteLine($"Venta #{v.Id_Venta} | {v.Fecha_Venta:yyyy-MM-dd HH:mm} | Total: {v.Total} | Pago: {v.Metodo_Pago}");
                        var dets = detallesRepo != null ? await detallesRepo.GetByVentaAsync(idV) : await ventas.GetDetallesAsync(idV);
                        if (!dets.Any()) { Console.WriteLine("Sin detalles."); break; }
                        Console.WriteLine("Producto | Cantidad | Precio | Subtotal");
                        foreach (var d in dets)
                            Console.WriteLine($"{d.Id_Producto} | {d.Cantidad} | {d.Precio_Unitario} | {d.Subtotal}");
                        break;
                    }
                    case "5":
                    {
                        Console.Write("ID venta a eliminar: ");
                        int.TryParse(Console.ReadLine(), out var idDel);
                        try
                        {
                            Console.WriteLine(await ventas.DeleteAsync(idDel) ? "✔ Venta eliminada (stock repuesto)" : "❌ No se eliminó");
                        }
                        catch (Exception ex)
                        {
                            Console.WriteLine($"❌ {ex.Message}");
                        }
                        break;
                    }
                    case "9": return;
                    default: Console.WriteLine("Opción inválida"); break;
                }
            }
        }
    }
}
