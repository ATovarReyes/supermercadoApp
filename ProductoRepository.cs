using Microsoft.Data.Sqlite;

namespace PersonasCRUD
{
    public class ProductoRepository : IProductoRepository
    {
        private readonly SqliteConnectionFactory _factory;
        public ProductoRepository(SqliteConnectionFactory factory) => _factory = factory;

        private static Producto Map(SqliteDataReader r) => new Producto
        {
            Id_Producto = r.GetInt32(0),
            Nombre = r.GetString(1),
            Descripcion = r.IsDBNull(2) ? null : r.GetString(2),
            Precio = r.GetDecimal(3),
            Stock = r.GetInt32(4),
            Id_Categoria = r.GetInt32(5),
            Id_Proveedor = r.GetInt32(6),
            Fecha_Ingreso = DateTime.Parse(r.GetString(7)),
            Estado = r.GetInt32(8)
        };

        public async Task<Producto?> GetByIdAsync(int id)
        {
            using var conn = _factory.CreateConnection();
            await conn.OpenAsync();
            using var cmd = conn.CreateCommand();
            cmd.CommandText = "SELECT * FROM Producto WHERE id_producto=@id";
            cmd.Parameters.AddWithValue("@id", id);
            using var rd = await cmd.ExecuteReaderAsync();
            return await rd.ReadAsync() ? Map(rd) : null;
        }

        public async Task<IEnumerable<Producto>> GetAllAsync()
        {
            var list = new List<Producto>();
            using var conn = _factory.CreateConnection();
            await conn.OpenAsync();
            using var cmd = conn.CreateCommand();
            cmd.CommandText = "SELECT * FROM Producto";
            using var rd = await cmd.ExecuteReaderAsync();
            while (await rd.ReadAsync()) list.Add(Map(rd));
            return list;
        }

        public async Task<Producto> AddAsync(Producto e)
        {
            using var conn = _factory.CreateConnection();
            await conn.OpenAsync();
            using var cmd = conn.CreateCommand();
            cmd.CommandText = @"INSERT INTO Producto 
                (nombre, descripcion, precio, stock, id_categoria, id_proveedor, fecha_ingreso, estado)
                VALUES (@n,@d,@p,@s,@c,@pr,@f,@e)";
            cmd.Parameters.AddWithValue("@n", e.Nombre);
            cmd.Parameters.AddWithValue("@d", (object?)e.Descripcion ?? DBNull.Value);
            cmd.Parameters.AddWithValue("@p", e.Precio);
            cmd.Parameters.AddWithValue("@s", e.Stock);
            cmd.Parameters.AddWithValue("@c", e.Id_Categoria);
            cmd.Parameters.AddWithValue("@pr", e.Id_Proveedor);
            cmd.Parameters.AddWithValue("@f", e.Fecha_Ingreso.ToString("yyyy-MM-dd"));
            cmd.Parameters.AddWithValue("@e", e.Estado);
            await cmd.ExecuteNonQueryAsync();
            cmd.CommandText = "SELECT last_insert_rowid()";
            e.Id_Producto = Convert.ToInt32(await cmd.ExecuteScalarAsync());
            return e;
        }

        public async Task<bool> UpdateAsync(Producto e)
        {
            using var conn = _factory.CreateConnection();
            await conn.OpenAsync();
            using var cmd = conn.CreateCommand();
            cmd.CommandText = @"UPDATE Producto 
                SET nombre=@n, descripcion=@d, precio=@p, stock=@s, 
                    id_categoria=@c, id_proveedor=@pr, fecha_ingreso=@f, estado=@e
                WHERE id_producto=@id";
            cmd.Parameters.AddWithValue("@n", e.Nombre);
            cmd.Parameters.AddWithValue("@d", (object?)e.Descripcion ?? DBNull.Value);
            cmd.Parameters.AddWithValue("@p", e.Precio);
            cmd.Parameters.AddWithValue("@s", e.Stock);
            cmd.Parameters.AddWithValue("@c", e.Id_Categoria);
            cmd.Parameters.AddWithValue("@pr", e.Id_Proveedor);
            cmd.Parameters.AddWithValue("@f", e.Fecha_Ingreso.ToString("yyyy-MM-dd"));
            cmd.Parameters.AddWithValue("@e", e.Estado);
            cmd.Parameters.AddWithValue("@id", e.Id_Producto);
            return (await cmd.ExecuteNonQueryAsync()) > 0;
        }

        public async Task<bool> DeleteAsync(int id)
        {
            using var conn = _factory.CreateConnection();
            await conn.OpenAsync();
            using var cmd = conn.CreateCommand();
            cmd.CommandText = "DELETE FROM Producto WHERE id_producto=@id";
            cmd.Parameters.AddWithValue("@id", id);
            return (await cmd.ExecuteNonQueryAsync()) > 0;
        }

        public async Task<bool> ExistsAsync(int id)
        {
            using var conn = _factory.CreateConnection();
            await conn.OpenAsync();
            using var cmd = conn.CreateCommand();
            cmd.CommandText = "SELECT COUNT(*) FROM Producto WHERE id_producto=@id";
            cmd.Parameters.AddWithValue("@id", id);
            return Convert.ToInt32(await cmd.ExecuteScalarAsync()) > 0;
        }

        public async Task<int> CountAsync()
        {
            using var conn = _factory.CreateConnection();
            await conn.OpenAsync();
            using var cmd = conn.CreateCommand();
            cmd.CommandText = "SELECT COUNT(*) FROM Producto";
            return Convert.ToInt32(await cmd.ExecuteScalarAsync());
        }

        public async Task<IEnumerable<Producto>> FindAsync(Func<Producto, bool> predicate)
        {
            var all = await GetAllAsync();
            return all.Where(predicate).ToList();
        }

        // Métodos específicos
        public async Task<IEnumerable<Producto>> SearchByNameAsync(string name)
        {
            var term = (name ?? "").ToLowerInvariant();
            return (await GetAllAsync()).Where(p => p.Nombre.ToLowerInvariant().Contains(term));
        }

        public async Task<IEnumerable<Producto>> GetByCategoriaAsync(int idCategoria)
        {
            return (await GetAllAsync()).Where(p => p.Id_Categoria == idCategoria);
        }

        public async Task<IEnumerable<Producto>> GetByProveedorAsync(int idProveedor)
        {
            return (await GetAllAsync()).Where(p => p.Id_Proveedor == idProveedor);
        }

        public async Task<IEnumerable<Producto>> GetLowStockAsync(int threshold)
        {
            if (threshold <= 0) threshold = 5;
            return (await GetAllAsync()).Where(p => p.Stock <= threshold);
        }
    }
}
