using Microsoft.Data.Sqlite;

namespace PersonasCRUD
{
    public class ProveedorRepository : IProveedorRepository
    {
        private readonly SqliteConnectionFactory _f;
        public ProveedorRepository(SqliteConnectionFactory f) => _f = f;

        private static async Task EnableFksAsync(SqliteConnection c)
        {
            using var pragma = c.CreateCommand();
            pragma.CommandText = "PRAGMA foreign_keys = ON;";
            await pragma.ExecuteNonQueryAsync();
        }

        private static Proveedor Map(SqliteDataReader r) => new()
        {
            Id_Proveedor = r.GetInt32(0),
            Nombre       = r.GetString(1),
            Contacto     = r.IsDBNull(2) ? null : r.GetString(2),
            Telefono     = r.IsDBNull(3) ? null : r.GetString(3),
            Correo       = r.IsDBNull(4) ? null : r.GetString(4),
            Direccion    = r.IsDBNull(5) ? null : r.GetString(5),
            Estado       = r.GetInt32(6)
        };

        public async Task<Proveedor?> GetByIdAsync(int id)
        {
            using var c = _f.CreateConnection();
            await c.OpenAsync(); await EnableFksAsync(c);
            using var cmd = c.CreateCommand();
            cmd.CommandText = @"SELECT id_proveedor,nombre,contacto,telefono,correo,direccion,estado
                                FROM Proveedor WHERE id_proveedor=@id";
            cmd.Parameters.AddWithValue("@id", id);
            using var rd = await cmd.ExecuteReaderAsync();
            return await rd.ReadAsync() ? Map(rd) : null;
        }

        public async Task<IEnumerable<Proveedor>> GetAllAsync()
        {
            var list = new List<Proveedor>();
            using var c = _f.CreateConnection();
            await c.OpenAsync(); await EnableFksAsync(c);
            using var cmd = c.CreateCommand();
            cmd.CommandText = @"SELECT id_proveedor,nombre,contacto,telefono,correo,direccion,estado FROM Proveedor";
            using var rd = await cmd.ExecuteReaderAsync();
            while (await rd.ReadAsync()) list.Add(Map(rd));
            return list;
        }

        public async Task<Proveedor> AddAsync(Proveedor e)
        {
            if (string.IsNullOrWhiteSpace(e.Nombre))
                throw new ArgumentException("El nombre del proveedor es requerido.");

            using var c = _f.CreateConnection();
            await c.OpenAsync(); await EnableFksAsync(c);
            using var cmd = c.CreateCommand();
            cmd.CommandText = @"INSERT INTO Proveedor (nombre,contacto,telefono,correo,direccion,estado)
                                VALUES (@n,@co,@te,@cor,@dir,@es)";
            cmd.Parameters.AddWithValue("@n",  e.Nombre);
            cmd.Parameters.AddWithValue("@co", (object?)e.Contacto  ?? DBNull.Value);
            cmd.Parameters.AddWithValue("@te", (object?)e.Telefono  ?? DBNull.Value);
            cmd.Parameters.AddWithValue("@cor",(object?)e.Correo    ?? DBNull.Value);
            cmd.Parameters.AddWithValue("@dir",(object?)e.Direccion ?? DBNull.Value);
            cmd.Parameters.AddWithValue("@es", e.Estado);
            await cmd.ExecuteNonQueryAsync();

            cmd.CommandText = "SELECT last_insert_rowid()";
            e.Id_Proveedor = Convert.ToInt32(await cmd.ExecuteScalarAsync());
            return e;
        }

        public async Task<bool> UpdateAsync(Proveedor e)
        {
            using var c = _f.CreateConnection();
            await c.OpenAsync(); await EnableFksAsync(c);
            using var cmd = c.CreateCommand();
            cmd.CommandText = @"UPDATE Proveedor SET
                                nombre=@n, contacto=@co, telefono=@te, correo=@cor, direccion=@dir, estado=@es
                                WHERE id_proveedor=@id";
            cmd.Parameters.AddWithValue("@n",  e.Nombre);
            cmd.Parameters.AddWithValue("@co", (object?)e.Contacto  ?? DBNull.Value);
            cmd.Parameters.AddWithValue("@te", (object?)e.Telefono  ?? DBNull.Value);
            cmd.Parameters.AddWithValue("@cor",(object?)e.Correo    ?? DBNull.Value);
            cmd.Parameters.AddWithValue("@dir",(object?)e.Direccion ?? DBNull.Value);
            cmd.Parameters.AddWithValue("@es", e.Estado);
            cmd.Parameters.AddWithValue("@id", e.Id_Proveedor);
            return (await cmd.ExecuteNonQueryAsync()) > 0;
        }

        public async Task<bool> DeleteAsync(int id)
        {
            using var c = _f.CreateConnection();
            await c.OpenAsync(); await EnableFksAsync(c);
            using var cmd = c.CreateCommand();
            cmd.CommandText = "DELETE FROM Proveedor WHERE id_proveedor=@id";
            cmd.Parameters.AddWithValue("@id", id);
            try
            {
                return (await cmd.ExecuteNonQueryAsync()) > 0;
            }
            catch (SqliteException ex) when (ex.SqliteErrorCode == 19) // FK constraint
            {
                throw new InvalidOperationException("No se puede eliminar: hay productos que dependen de este proveedor.", ex);
            }
        }

        public async Task<bool> ExistsAsync(int id)
        {
            using var c = _f.CreateConnection();
            await c.OpenAsync(); await EnableFksAsync(c);
            using var cmd = c.CreateCommand();
            cmd.CommandText = "SELECT COUNT(*) FROM Proveedor WHERE id_proveedor=@id";
            cmd.Parameters.AddWithValue("@id", id);
            return Convert.ToInt32(await cmd.ExecuteScalarAsync()) > 0;
        }

        public async Task<int> CountAsync()
        {
            using var c = _f.CreateConnection();
            await c.OpenAsync(); await EnableFksAsync(c);
            using var cmd = c.CreateCommand();
            cmd.CommandText = "SELECT COUNT(*) FROM Proveedor";
            return Convert.ToInt32(await cmd.ExecuteScalarAsync());
        }

        public async Task<IEnumerable<Proveedor>> FindAsync(Func<Proveedor, bool> predicate)
            => (await GetAllAsync()).Where(predicate).ToList();
    }
}
