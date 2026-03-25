using Microsoft.Data.Sqlite;

namespace PersonasCRUD
{
    public class DetalleVentaRepository : IDetalleVentaRepository
    {
        private readonly SqliteConnectionFactory _f;
        public DetalleVentaRepository(SqliteConnectionFactory f) => _f = f;

        private static async Task EnableFksAsync(SqliteConnection c)
        {
            using var pragma = c.CreateCommand();
            pragma.CommandText = "PRAGMA foreign_keys = ON;";
            await pragma.ExecuteNonQueryAsync();
        }

        private static Detalle_Venta Map(SqliteDataReader r) => new()
        {
            Id_Detalle      = r.GetInt32(0),
            Id_Venta        = r.GetInt32(1),
            Id_Producto     = r.GetInt32(2),
            Cantidad        = r.GetInt32(3),
            Precio_Unitario = r.GetDecimal(4),
            Subtotal        = r.GetDecimal(5)
        };

        public async Task<Detalle_Venta?> GetByIdAsync(int id)
        {
            using var c = _f.CreateConnection();
            await c.OpenAsync(); await EnableFksAsync(c);
            using var cmd = c.CreateCommand();
            cmd.CommandText = @"SELECT id_detalle,id_venta,id_producto,cantidad,precio_unitario,subtotal
                                FROM Detalle_Venta WHERE id_detalle=@id";
            cmd.Parameters.AddWithValue("@id", id);
            using var rd = await cmd.ExecuteReaderAsync();
            return await rd.ReadAsync() ? Map(rd) : null;
        }

        public async Task<IEnumerable<Detalle_Venta>> GetAllAsync()
        {
            var list = new List<Detalle_Venta>();
            using var c = _f.CreateConnection();
            await c.OpenAsync(); await EnableFksAsync(c);
            using var cmd = c.CreateCommand();
            cmd.CommandText = @"SELECT id_detalle,id_venta,id_producto,cantidad,precio_unitario,subtotal FROM Detalle_Venta";
            using var rd = await cmd.ExecuteReaderAsync();
            while (await rd.ReadAsync()) list.Add(Map(rd));
            return list;
        }

        // Normalmente no se usa Add/Update/Delete directos en Detalle_Venta (se maneja por la venta)
        public Task<Detalle_Venta> AddAsync(Detalle_Venta e) => throw new NotSupportedException("Use CreateSaleAsync en VentaRepository.");
        public Task<bool> UpdateAsync(Detalle_Venta e)      => throw new NotSupportedException("Los detalles se gestionan por Venta.");
        public Task<bool> DeleteAsync(int id)               => throw new NotSupportedException("Los detalles se eliminan con la Venta.");

        public async Task<bool> ExistsAsync(int id)
        {
            using var c = _f.CreateConnection();
            await c.OpenAsync(); await EnableFksAsync(c);
            using var cmd = c.CreateCommand();
            cmd.CommandText = "SELECT COUNT(*) FROM Detalle_Venta WHERE id_detalle=@id";
            cmd.Parameters.AddWithValue("@id", id);
            return Convert.ToInt32(await cmd.ExecuteScalarAsync()) > 0;
        }

        public async Task<int> CountAsync()
        {
            using var c = _f.CreateConnection();
            await c.OpenAsync(); await EnableFksAsync(c);
            using var cmd = c.CreateCommand();
            cmd.CommandText = "SELECT COUNT(*) FROM Detalle_Venta";
            return Convert.ToInt32(await cmd.ExecuteScalarAsync());
        }

        public async Task<IEnumerable<Detalle_Venta>> FindAsync(Func<Detalle_Venta, bool> predicate)
            => (await GetAllAsync()).Where(predicate).ToList();

        public async Task<IEnumerable<Detalle_Venta>> GetByVentaAsync(int idVenta)
        {
            var list = new List<Detalle_Venta>();
            using var c = _f.CreateConnection();
            await c.OpenAsync(); await EnableFksAsync(c);
            using var cmd = c.CreateCommand();
            cmd.CommandText = @"SELECT id_detalle,id_venta,id_producto,cantidad,precio_unitario,subtotal
                                FROM Detalle_Venta WHERE id_venta=@id";
            cmd.Parameters.AddWithValue("@id", idVenta);
            using var rd = await cmd.ExecuteReaderAsync();
            while (await rd.ReadAsync()) list.Add(Map(rd));
            return list;
        }
    }
}
