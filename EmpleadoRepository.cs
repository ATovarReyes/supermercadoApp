using Microsoft.Data.Sqlite;

namespace PersonasCRUD
{
    public class EmpleadoRepository : IEmpleadoRepository
    {
        private readonly SqliteConnectionFactory _f;
        public EmpleadoRepository(SqliteConnectionFactory f) => _f = f;

        private static async Task EnableFksAsync(SqliteConnection c)
        {
            using var pragma = c.CreateCommand();
            pragma.CommandText = "PRAGMA foreign_keys = ON;";
            await pragma.ExecuteNonQueryAsync();
        }

        private static Empleado Map(SqliteDataReader r) => new()
        {
            Id_Empleado         = r.GetInt32(0),
            Nombre              = r.GetString(1),
            Documento           = r.GetString(2),
            Cargo               = r.GetString(3),
            Telefono            = r.IsDBNull(4) ? null : r.GetString(4),
            Correo              = r.IsDBNull(5) ? null : r.GetString(5),
            Fecha_Contratacion  = DateTime.Parse(r.GetString(6)),
            Salario             = r.IsDBNull(7) ? null : r.GetDecimal(7),
            Estado              = r.GetInt32(8)
        };

        public async Task<Empleado?> GetByIdAsync(int id)
        {
            using var c = _f.CreateConnection();
            await c.OpenAsync(); await EnableFksAsync(c);
            using var cmd = c.CreateCommand();
            cmd.CommandText = @"SELECT id_empleado,nombre,documento,cargo,telefono,correo,fecha_contratacion,salario,estado
                                FROM Empleado WHERE id_empleado=@id";
            cmd.Parameters.AddWithValue("@id", id);
            using var rd = await cmd.ExecuteReaderAsync();
            return await rd.ReadAsync() ? Map(rd) : null;
        }

        public async Task<Empleado?> GetByDocumentoAsync(string documento)
        {
            using var c = _f.CreateConnection();
            await c.OpenAsync(); await EnableFksAsync(c);
            using var cmd = c.CreateCommand();
            cmd.CommandText = @"SELECT id_empleado,nombre,documento,cargo,telefono,correo,fecha_contratacion,salario,estado
                                FROM Empleado WHERE documento=@doc";
            cmd.Parameters.AddWithValue("@doc", documento);
            using var rd = await cmd.ExecuteReaderAsync();
            return await rd.ReadAsync() ? Map(rd) : null;
        }

        public async Task<IEnumerable<Empleado>> GetAllAsync()
        {
            var list = new List<Empleado>();
            using var c = _f.CreateConnection();
            await c.OpenAsync(); await EnableFksAsync(c);
            using var cmd = c.CreateCommand();
            cmd.CommandText = @"SELECT id_empleado,nombre,documento,cargo,telefono,correo,fecha_contratacion,salario,estado FROM Empleado";
            using var rd = await cmd.ExecuteReaderAsync();
            while (await rd.ReadAsync()) list.Add(Map(rd));
            return list;
        }

        public async Task<Empleado> AddAsync(Empleado e)
        {
            if (string.IsNullOrWhiteSpace(e.Nombre))    throw new ArgumentException("El nombre es requerido.");
            if (string.IsNullOrWhiteSpace(e.Documento)) throw new ArgumentException("El documento es requerido.");
            if (string.IsNullOrWhiteSpace(e.Cargo))     throw new ArgumentException("El cargo es requerido.");

            using var c = _f.CreateConnection();
            await c.OpenAsync(); await EnableFksAsync(c);
            using var cmd = c.CreateCommand();
            cmd.CommandText = @"INSERT INTO Empleado
                (nombre,documento,cargo,telefono,correo,fecha_contratacion,salario,estado)
                VALUES (@n,@doc,@car,@tel,@cor,@fec,@sal,@est)";
            cmd.Parameters.AddWithValue("@n",   e.Nombre);
            cmd.Parameters.AddWithValue("@doc", e.Documento);
            cmd.Parameters.AddWithValue("@car", e.Cargo);
            cmd.Parameters.AddWithValue("@tel", (object?)e.Telefono ?? DBNull.Value);
            cmd.Parameters.AddWithValue("@cor", (object?)e.Correo   ?? DBNull.Value);
            cmd.Parameters.AddWithValue("@fec", e.Fecha_Contratacion.ToString("yyyy-MM-dd"));
            cmd.Parameters.AddWithValue("@sal", (object?)e.Salario ?? DBNull.Value);
            cmd.Parameters.AddWithValue("@est", e.Estado);

            try
            {
                await cmd.ExecuteNonQueryAsync();
            }
            catch (SqliteException ex) when (ex.SqliteErrorCode == 19) // UNIQUE documento
            {
                throw new InvalidOperationException("Ya existe un empleado con ese documento.", ex);
            }

            cmd.CommandText = "SELECT last_insert_rowid()";
            e.Id_Empleado = Convert.ToInt32(await cmd.ExecuteScalarAsync());
            return e;
        }

        public async Task<bool> UpdateAsync(Empleado e)
        {
            using var c = _f.CreateConnection();
            await c.OpenAsync(); await EnableFksAsync(c);
            using var cmd = c.CreateCommand();
            cmd.CommandText = @"UPDATE Empleado SET
                nombre=@n, documento=@doc, cargo=@car, telefono=@tel, correo=@cor,
                fecha_contratacion=@fec, salario=@sal, estado=@est
                WHERE id_empleado=@id";
            cmd.Parameters.AddWithValue("@n",   e.Nombre);
            cmd.Parameters.AddWithValue("@doc", e.Documento);
            cmd.Parameters.AddWithValue("@car", e.Cargo);
            cmd.Parameters.AddWithValue("@tel", (object?)e.Telefono ?? DBNull.Value);
            cmd.Parameters.AddWithValue("@cor", (object?)e.Correo   ?? DBNull.Value);
            cmd.Parameters.AddWithValue("@fec", e.Fecha_Contratacion.ToString("yyyy-MM-dd"));
            cmd.Parameters.AddWithValue("@sal", (object?)e.Salario ?? DBNull.Value);
            cmd.Parameters.AddWithValue("@est", e.Estado);
            cmd.Parameters.AddWithValue("@id",  e.Id_Empleado);

            try
            {
                return (await cmd.ExecuteNonQueryAsync()) > 0;
            }
            catch (SqliteException ex) when (ex.SqliteErrorCode == 19) // UNIQUE documento
            {
                throw new InvalidOperationException("No se pudo actualizar: el documento ya existe en otro empleado.", ex);
            }
        }

        public async Task<bool> DeleteAsync(int id)
        {
            using var c = _f.CreateConnection();
            await c.OpenAsync(); await EnableFksAsync(c);
            using var cmd = c.CreateCommand();
            cmd.CommandText = "DELETE FROM Empleado WHERE id_empleado=@id";
            cmd.Parameters.AddWithValue("@id", id);
            try
            {
                return (await cmd.ExecuteNonQueryAsync()) > 0;
            }
            catch (SqliteException ex) when (ex.SqliteErrorCode == 19) // FK (ventas que refieren al empleado)
            {
                throw new InvalidOperationException("No se puede eliminar: existen ventas asociadas a este empleado.", ex);
            }
        }

        public async Task<bool> ExistsAsync(int id)
        {
            using var c = _f.CreateConnection();
            await c.OpenAsync(); await EnableFksAsync(c);
            using var cmd = c.CreateCommand();
            cmd.CommandText = "SELECT COUNT(*) FROM Empleado WHERE id_empleado=@id";
            cmd.Parameters.AddWithValue("@id", id);
            return Convert.ToInt32(await cmd.ExecuteScalarAsync()) > 0;
        }

        public async Task<int> CountAsync()
        {
            using var c = _f.CreateConnection();
            await c.OpenAsync(); await EnableFksAsync(c);
            using var cmd = c.CreateCommand();
            cmd.CommandText = "SELECT COUNT(*) FROM Empleado";
            return Convert.ToInt32(await cmd.ExecuteScalarAsync());
        }

        public async Task<IEnumerable<Empleado>> FindAsync(Func<Empleado, bool> predicate)
            => (await GetAllAsync()).Where(predicate).ToList();
    }
}
