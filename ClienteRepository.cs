using Microsoft.Data.Sqlite;

namespace PersonasCRUD
{
    public class ClienteRepository : IClienteRepository
    {
        private readonly SqliteConnectionFactory _f;
        public ClienteRepository(SqliteConnectionFactory f) => _f = f;

        private static async Task EnableFksAsync(SqliteConnection c)
        {
            using var pragma = c.CreateCommand();
            pragma.CommandText = "PRAGMA foreign_keys = ON;";
            await pragma.ExecuteNonQueryAsync();
        }

        private static Cliente Map(SqliteDataReader r) => new()
        {
            Id_Cliente      = r.GetInt32(0),
            Nombre          = r.GetString(1),
            Documento       = r.GetString(2),
            Telefono        = r.IsDBNull(3) ? null : r.GetString(3),
            Direccion       = r.IsDBNull(4) ? null : r.GetString(4),
            Correo          = r.IsDBNull(5) ? null : r.GetString(5),
            Fecha_Registro  = DateTime.Parse(r.GetString(6)),
            Estado          = r.GetInt32(7)
        };

        public async Task<Cliente?> GetByIdAsync(int id)
        {
            using var c = _f.CreateConnection();
            await c.OpenAsync(); await EnableFksAsync(c);
            using var cmd = c.CreateCommand();
            cmd.CommandText = @"SELECT id_cliente,nombre,documento,telefono,direccion,correo,fecha_registro,estado
                                FROM Cliente WHERE id_cliente=@id";
            cmd.Parameters.AddWithValue("@id", id);
            using var rd = await cmd.ExecuteReaderAsync();
            return await rd.ReadAsync() ? Map(rd) : null;
        }

        public async Task<Cliente?> GetByDocumentoAsync(string documento)
        {
            using var c = _f.CreateConnection();
            await c.OpenAsync(); await EnableFksAsync(c);
            using var cmd = c.CreateCommand();
            cmd.CommandText = @"SELECT id_cliente,nombre,documento,telefono,direccion,correo,fecha_registro,estado
                                FROM Cliente WHERE documento=@doc";
            cmd.Parameters.AddWithValue("@doc", documento);
            using var rd = await cmd.ExecuteReaderAsync();
            return await rd.ReadAsync() ? Map(rd) : null;
        }

        public async Task<IEnumerable<Cliente>> GetAllAsync()
        {
            var list = new List<Cliente>();
            using var c = _f.CreateConnection();
            await c.OpenAsync(); await EnableFksAsync(c);
            using var cmd = c.CreateCommand();
            cmd.CommandText = @"SELECT id_cliente,nombre,documento,telefono,direccion,correo,fecha_registro,estado FROM Cliente";
            using var rd = await cmd.ExecuteReaderAsync();
            while (await rd.ReadAsync()) list.Add(Map(rd));
            return list;
        }

        public async Task<Cliente> AddAsync(Cliente e)
        {
            if (string.IsNullOrWhiteSpace(e.Nombre))    throw new ArgumentException("El nombre es requerido.");
            if (string.IsNullOrWhiteSpace(e.Documento)) throw new ArgumentException("El documento es requerido.");

            using var c = _f.CreateConnection();
            await c.OpenAsync(); await EnableFksAsync(c);
            using var cmd = c.CreateCommand();
            cmd.CommandText = @"INSERT INTO Cliente (nombre,documento,telefono,direccion,correo,fecha_registro,estado)
                                VALUES (@n,@doc,@tel,@dir,@cor,@fec,@est)";
            cmd.Parameters.AddWithValue("@n",  e.Nombre);
            cmd.Parameters.AddWithValue("@doc", e.Documento);
            cmd.Parameters.AddWithValue("@tel", (object?)e.Telefono ?? DBNull.Value);
            cmd.Parameters.AddWithValue("@dir", (object?)e.Direccion ?? DBNull.Value);
            cmd.Parameters.AddWithValue("@cor", (object?)e.Correo ?? DBNull.Value);
            cmd.Parameters.AddWithValue("@fec", e.Fecha_Registro.ToString("yyyy-MM-dd"));
            cmd.Parameters.AddWithValue("@est", e.Estado);

            try
            {
                await cmd.ExecuteNonQueryAsync();
            }
            catch (SqliteException ex) when (ex.SqliteErrorCode == 19) // constraint failed (UNIQUE documento)
            {
                throw new InvalidOperationException("Ya existe un cliente con ese documento.", ex);
            }

            cmd.CommandText = "SELECT last_insert_rowid()";
            e.Id_Cliente = Convert.ToInt32(await cmd.ExecuteScalarAsync());
            return e;
        }

        public async Task<bool> UpdateAsync(Cliente e)
        {
            using var c = _f.CreateConnection();
            await c.OpenAsync(); await EnableFksAsync(c);
            using var cmd = c.CreateCommand();
            cmd.CommandText = @"UPDATE Cliente SET 
                                nombre=@n, documento=@doc, telefono=@tel, direccion=@dir, correo=@cor,
                                fecha_registro=@fec, estado=@est
                                WHERE id_cliente=@id";
            cmd.Parameters.AddWithValue("@n", e.Nombre);
            cmd.Parameters.AddWithValue("@doc", e.Documento);
            cmd.Parameters.AddWithValue("@tel", (object?)e.Telefono ?? DBNull.Value);
            cmd.Parameters.AddWithValue("@dir", (object?)e.Direccion ?? DBNull.Value);
            cmd.Parameters.AddWithValue("@cor", (object?)e.Correo ?? DBNull.Value);
            cmd.Parameters.AddWithValue("@fec", e.Fecha_Registro.ToString("yyyy-MM-dd"));
            cmd.Parameters.AddWithValue("@est", e.Estado);
            cmd.Parameters.AddWithValue("@id", e.Id_Cliente);

            try
            {
                return (await cmd.ExecuteNonQueryAsync()) > 0;
            }
            catch (SqliteException ex) when (ex.SqliteErrorCode == 19) // UNIQUE documento
            {
                throw new InvalidOperationException("No se pudo actualizar: el documento ya existe en otro cliente.", ex);
            }
        }

        public async Task<bool> DeleteAsync(int id)
        {
            using var c = _f.CreateConnection();
            await c.OpenAsync(); await EnableFksAsync(c);
            using var cmd = c.CreateCommand();
            cmd.CommandText = "DELETE FROM Cliente WHERE id_cliente=@id";
            cmd.Parameters.AddWithValue("@id", id);
            return (await cmd.ExecuteNonQueryAsync()) > 0;
        }

        public async Task<bool> ExistsAsync(int id)
        {
            using var c = _f.CreateConnection();
            await c.OpenAsync(); await EnableFksAsync(c);
            using var cmd = c.CreateCommand();
            cmd.CommandText = "SELECT COUNT(*) FROM Cliente WHERE id_cliente=@id";
            cmd.Parameters.AddWithValue("@id", id);
            return Convert.ToInt32(await cmd.ExecuteScalarAsync()) > 0;
        }

        public async Task<int> CountAsync()
        {
            using var c = _f.CreateConnection();
            await c.OpenAsync(); await EnableFksAsync(c);
            using var cmd = c.CreateCommand();
            cmd.CommandText = "SELECT COUNT(*) FROM Cliente";
            return Convert.ToInt32(await cmd.ExecuteScalarAsync());
        }

        public async Task<IEnumerable<Cliente>> FindAsync(Func<Cliente, bool> predicate)
            => (await GetAllAsync()).Where(predicate).ToList();
    }
}
