using Microsoft.Data.Sqlite;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace PersonasCRUD
{
    public class VentaRepository : IVentaRepository
    {
        private readonly SqliteConnectionFactory _f;
        public VentaRepository(SqliteConnectionFactory f) => _f = f;

        private static async Task EnableFksAsync(SqliteConnection c)
        {
            using var pragma = c.CreateCommand();
            pragma.CommandText = "PRAGMA foreign_keys = ON;";
            await pragma.ExecuteNonQueryAsync();
        }

        private static Venta MapVenta(SqliteDataReader r) => new()
        {
            Id_Venta     = r.GetInt32(0),
            Fecha_Venta  = DateTime.Parse(r.GetString(1)),
            Id_Cliente   = r.GetInt32(2),
            Id_Empleado  = r.GetInt32(3),
            Total        = r.GetDecimal(4),
            Metodo_Pago  = r.GetString(5),
            Estado       = r.GetInt32(6)
        };

        private static Detalle_Venta MapDetalle(SqliteDataReader r) => new()
        {
            Id_Detalle      = r.GetInt32(0),
            Id_Venta        = r.GetInt32(1),
            Id_Producto     = r.GetInt32(2),
            Cantidad        = r.GetInt32(3),
            Precio_Unitario = r.GetDecimal(4),
            Subtotal        = r.GetDecimal(5)
        };

        public async Task<Venta?> GetByIdAsync(int id)
        {
            using var c = _f.CreateConnection();
            await c.OpenAsync();
            await EnableFksAsync(c);

            using var cmd = c.CreateCommand();
            cmd.CommandText = @"SELECT id_venta,fecha_venta,id_cliente,id_empleado,total,metodo_pago,estado
                                FROM Venta WHERE id_venta=@id";
            cmd.Parameters.AddWithValue("@id", id);

            using var rd = await cmd.ExecuteReaderAsync();
            return await rd.ReadAsync() ? MapVenta(rd) : null;
        }

        public async Task<IEnumerable<Venta>> GetAllAsync()
        {
            var list = new List<Venta>();
            using var c = _f.CreateConnection();
            await c.OpenAsync();
            await EnableFksAsync(c);

            using var cmd = c.CreateCommand();
            cmd.CommandText = @"SELECT id_venta,fecha_venta,id_cliente,id_empleado,total,metodo_pago,estado 
                                FROM Venta 
                                ORDER BY id_venta DESC";
            using var rd = await cmd.ExecuteReaderAsync();
            while (await rd.ReadAsync()) list.Add(MapVenta(rd));
            return list;
        }

        public async Task<Venta> AddAsync(Venta e)
        {
            // Normalmente NO se usa AddAsync directo para ventas (usar CreateSaleAsync).
            using var c = _f.CreateConnection();
            await c.OpenAsync();
            await EnableFksAsync(c);

            using var cmd = c.CreateCommand();
            cmd.CommandText = @"INSERT INTO Venta (fecha_venta,id_cliente,id_empleado,total,metodo_pago,estado)
                                VALUES (@fv,@ic,@ie,@t,@mp,@es)";
            cmd.Parameters.AddWithValue("@fv", e.Fecha_Venta.ToString("yyyy-MM-dd HH:mm:ss"));
            cmd.Parameters.AddWithValue("@ic", e.Id_Cliente);
            cmd.Parameters.AddWithValue("@ie", e.Id_Empleado);
            cmd.Parameters.AddWithValue("@t",  e.Total);
            cmd.Parameters.AddWithValue("@mp", e.Metodo_Pago);
            cmd.Parameters.AddWithValue("@es", e.Estado);
            await cmd.ExecuteNonQueryAsync();

            cmd.CommandText = "SELECT last_insert_rowid()";
            e.Id_Venta = Convert.ToInt32(await cmd.ExecuteScalarAsync());
            return e;
        }

        public async Task<bool> UpdateAsync(Venta e)
        {
            using var c = _f.CreateConnection();
            await c.OpenAsync();
            await EnableFksAsync(c);

            using var cmd = c.CreateCommand();
            cmd.CommandText = @"UPDATE Venta SET
                                fecha_venta=@fv, id_cliente=@ic, id_empleado=@ie,
                                total=@t, metodo_pago=@mp, estado=@es
                                WHERE id_venta=@id";
            cmd.Parameters.AddWithValue("@fv", e.Fecha_Venta.ToString("yyyy-MM-dd HH:mm:ss"));
            cmd.Parameters.AddWithValue("@ic", e.Id_Cliente);
            cmd.Parameters.AddWithValue("@ie", e.Id_Empleado);
            cmd.Parameters.AddWithValue("@t",  e.Total);
            cmd.Parameters.AddWithValue("@mp", e.Metodo_Pago);
            cmd.Parameters.AddWithValue("@es", e.Estado);
            cmd.Parameters.AddWithValue("@id", e.Id_Venta);
            return (await cmd.ExecuteNonQueryAsync()) > 0;
        }

        public async Task<bool> DeleteAsync(int id)
        {
            // Eliminar una venta: borra detalles y repone stock.
            using var c = _f.CreateConnection();
            await c.OpenAsync();
            await EnableFksAsync(c);

            // 🔧 Usamos BeginTransaction() sincrónico (retorna SqliteTransaction)
            using var tx = c.BeginTransaction();

            try
            {
                // 1) Recuperar detalles para reponer stock
                var detalles = new List<(int IdProducto, int Cantidad)>();
                using (var cmdD = c.CreateCommand())
                {
                    cmdD.Transaction = tx;
                    cmdD.CommandText = @"SELECT id_producto, cantidad 
                                         FROM Detalle_Venta 
                                         WHERE id_venta=@id";
                    cmdD.Parameters.AddWithValue("@id", id);
                    using var rd = await cmdD.ExecuteReaderAsync();
                    while (await rd.ReadAsync())
                        detalles.Add((rd.GetInt32(0), rd.GetInt32(1)));
                }

                // 2) Reponer stock
                foreach (var d in detalles)
                {
                    using var up = c.CreateCommand();
                    up.Transaction = tx;
                    up.CommandText = @"UPDATE Producto 
                                       SET stock = stock + @cant 
                                       WHERE id_producto=@idp";
                    up.Parameters.AddWithValue("@cant", d.Cantidad);
                    up.Parameters.AddWithValue("@idp", d.IdProducto);
                    await up.ExecuteNonQueryAsync();
                }

                // 3) Borrar detalles
                using (var delDet = c.CreateCommand())
                {
                    delDet.Transaction = tx;
                    delDet.CommandText = @"DELETE FROM Detalle_Venta WHERE id_venta=@id";
                    delDet.Parameters.AddWithValue("@id", id);
                    await delDet.ExecuteNonQueryAsync();
                }

                // 4) Borrar venta
                using (var delV = c.CreateCommand())
                {
                    delV.Transaction = tx;
                    delV.CommandText = @"DELETE FROM Venta WHERE id_venta=@id";
                    delV.Parameters.AddWithValue("@id", id);
                    var rows = await delV.ExecuteNonQueryAsync();
                    await tx.CommitAsync();
                    return rows > 0;
                }
            }
            catch
            {
                await tx.RollbackAsync();
                throw;
            }
        }

        public async Task<bool> ExistsAsync(int id)
        {
            using var c = _f.CreateConnection();
            await c.OpenAsync();
            await EnableFksAsync(c);

            using var cmd = c.CreateCommand();
            cmd.CommandText = "SELECT COUNT(*) FROM Venta WHERE id_venta=@id";
            cmd.Parameters.AddWithValue("@id", id);
            return Convert.ToInt32(await cmd.ExecuteScalarAsync()) > 0;
        }

        public async Task<int> CountAsync()
        {
            using var c = _f.CreateConnection();
            await c.OpenAsync();
            await EnableFksAsync(c);

            using var cmd = c.CreateCommand();
            cmd.CommandText = "SELECT COUNT(*) FROM Venta";
            return Convert.ToInt32(await cmd.ExecuteScalarAsync());
        }

        public async Task<IEnumerable<Venta>> FindAsync(Func<Venta, bool> predicate)
            => (await GetAllAsync()).Where(predicate).ToList();

        public async Task<IEnumerable<Venta>> GetByFechaAsync(DateTime desde, DateTime hasta)
        {
            var list = new List<Venta>();
            using var c = _f.CreateConnection();
            await c.OpenAsync();
            await EnableFksAsync(c);

            using var cmd = c.CreateCommand();
            cmd.CommandText = @"SELECT id_venta,fecha_venta,id_cliente,id_empleado,total,metodo_pago,estado
                                FROM Venta
                                WHERE fecha_venta >= @d AND fecha_venta <= @h
                                ORDER BY fecha_venta DESC";
            cmd.Parameters.AddWithValue("@d", desde.ToString("yyyy-MM-dd 00:00:00"));
            cmd.Parameters.AddWithValue("@h", hasta.ToString("yyyy-MM-dd 23:59:59"));
            using var rd = await cmd.ExecuteReaderAsync();
            while (await rd.ReadAsync()) list.Add(MapVenta(rd));
            return list;
        }

        public async Task<IEnumerable<Detalle_Venta>> GetDetallesAsync(int idVenta)
        {
            var list = new List<Detalle_Venta>();
            using var c = _f.CreateConnection();
            await c.OpenAsync();
            await EnableFksAsync(c);

            using var cmd = c.CreateCommand();
            cmd.CommandText = @"SELECT id_detalle,id_venta,id_producto,cantidad,precio_unitario,subtotal
                                FROM Detalle_Venta 
                                WHERE id_venta=@id";
            cmd.Parameters.AddWithValue("@id", idVenta);
            using var rd = await cmd.ExecuteReaderAsync();
            while (await rd.ReadAsync()) list.Add(MapDetalle(rd));
            return list;
        }

        public async Task<Venta> CreateSaleAsync(
            int idCliente,
            int idEmpleado,
            string metodoPago,
            IEnumerable<(int IdProducto, int Cantidad)> detalles)
        {
            if (string.IsNullOrWhiteSpace(metodoPago))
                throw new ArgumentException("El método de pago es requerido.");
            var detList = detalles?.ToList() ?? new();
            if (!detList.Any())
                throw new ArgumentException("Debe incluir al menos un producto en la venta.");

            using var c = _f.CreateConnection();
            await c.OpenAsync();
            await EnableFksAsync(c);

            // 🔧 Usamos BeginTransaction() sincrónico (retorna SqliteTransaction)
            using var tx = c.BeginTransaction();

            try
            {
                // 1) Validar cliente y empleado
                async Task<bool> ExistsAsync(string table, string key, int id)
                {
                    using var cmd = c.CreateCommand();
                    cmd.Transaction = tx;
                    cmd.CommandText = $"SELECT COUNT(*) FROM {table} WHERE {key}=@id AND estado=1";
                    cmd.Parameters.AddWithValue("@id", id);
                    return Convert.ToInt32(await cmd.ExecuteScalarAsync()) > 0;
                }

                if (!await ExistsAsync("Cliente", "id_cliente", idCliente))
                    throw new InvalidOperationException("El cliente no existe o está inactivo.");
                if (!await ExistsAsync("Empleado", "id_empleado", idEmpleado))
                    throw new InvalidOperationException("El empleado no existe o está inactivo.");

                // 2) Insertar venta con total 0 (luego se actualiza)
                int idVenta;
                using (var insV = c.CreateCommand())
                {
                    insV.Transaction = tx;
                    insV.CommandText = @"INSERT INTO Venta (fecha_venta,id_cliente,id_empleado,total,metodo_pago,estado)
                                         VALUES (@fv,@ic,@ie,0,@mp,1)";
                    insV.Parameters.AddWithValue("@fv", DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss"));
                    insV.Parameters.AddWithValue("@ic", idCliente);
                    insV.Parameters.AddWithValue("@ie", idEmpleado);
                    insV.Parameters.AddWithValue("@mp", metodoPago);
                    await insV.ExecuteNonQueryAsync();

                    insV.CommandText = "SELECT last_insert_rowid()";
                    idVenta = Convert.ToInt32(await insV.ExecuteScalarAsync());
                }

                decimal total = 0m;

                // 3) Por cada detalle:
                foreach (var d in detList)
                {
                    // 3a) Traer producto y validar stock
                    int stock = 0;
                    decimal precio = 0m;
                    int estado = 1;

                    using (var q = c.CreateCommand())
                    {
                        q.Transaction = tx;
                        q.CommandText = @"SELECT stock, precio, estado 
                                          FROM Producto 
                                          WHERE id_producto=@idp";
                        q.Parameters.AddWithValue("@idp", d.IdProducto);
                        using var rd = await q.ExecuteReaderAsync();
                        if (!await rd.ReadAsync())
                            throw new InvalidOperationException($"El producto {d.IdProducto} no existe.");
                        stock  = rd.GetInt32(0);
                        precio = rd.GetDecimal(1);
                        estado = rd.GetInt32(2);
                    }

                    if (estado != 1)                throw new InvalidOperationException($"El producto {d.IdProducto} está inactivo.");
                    if (d.Cantidad <= 0)            throw new InvalidOperationException("Cantidad inválida.");
                    if (stock < d.Cantidad)         throw new InvalidOperationException($"Stock insuficiente para el producto {d.IdProducto}.");

                    var subtotal = precio * d.Cantidad;

                    // 3b) Insertar detalle
                    using (var insD = c.CreateCommand())
                    {
                        insD.Transaction = tx;
                        insD.CommandText = @"INSERT INTO Detalle_Venta
                            (id_venta,id_producto,cantidad,precio_unitario,subtotal)
                            VALUES (@iv,@ip,@c,@pu,@st)";
                        insD.Parameters.AddWithValue("@iv", idVenta);
                        insD.Parameters.AddWithValue("@ip", d.IdProducto);
                        insD.Parameters.AddWithValue("@c",  d.Cantidad);
                        insD.Parameters.AddWithValue("@pu", precio);
                        insD.Parameters.AddWithValue("@st", subtotal);
                        await insD.ExecuteNonQueryAsync();
                    }

                    // 3c) Descontar stock
                    using (var up = c.CreateCommand())
                    {
                        up.Transaction = tx;
                        up.CommandText = @"UPDATE Producto 
                                           SET stock = stock - @c 
                                           WHERE id_producto=@ip";
                        up.Parameters.AddWithValue("@c",  d.Cantidad);
                        up.Parameters.AddWithValue("@ip", d.IdProducto);
                        await up.ExecuteNonQueryAsync();
                    }

                    total += subtotal;
                }

                // 4) Actualizar total en Venta
                using (var upV = c.CreateCommand())
                {
                    upV.Transaction = tx;
                    upV.CommandText = @"UPDATE Venta SET total=@t WHERE id_venta=@id";
                    upV.Parameters.AddWithValue("@t", total);
                    upV.Parameters.AddWithValue("@id", idVenta);
                    await upV.ExecuteNonQueryAsync();
                }

                await tx.CommitAsync();

                return new Venta
                {
                    Id_Venta    = idVenta,
                    Fecha_Venta = DateTime.Now,
                    Id_Cliente  = idCliente,
                    Id_Empleado = idEmpleado,
                    Total       = total,
                    Metodo_Pago = metodoPago,
                    Estado      = 1
                };
            }
            catch
            {
                await tx.RollbackAsync();
                throw;
            }
        }
    }
}
