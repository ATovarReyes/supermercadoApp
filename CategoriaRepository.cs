using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Microsoft.Data.Sqlite;

namespace PersonasCRUD
{
    public class CategoriaRepository : ICategoriaRepository
    {
        private readonly SqliteConnectionFactory _factory;
        public CategoriaRepository(SqliteConnectionFactory factory) => _factory = factory;

        private static async Task EnableFksAsync(SqliteConnection conn)
        {
            using var pragma = conn.CreateCommand();
            pragma.CommandText = "PRAGMA foreign_keys = ON;";
            await pragma.ExecuteNonQueryAsync();
        }

        private static Categoria Map(SqliteDataReader r) => new Categoria
        {
            Id_Categoria = r.GetInt32(0),
            Nombre = r.GetString(1),
            Descripcion = r.IsDBNull(2) ? null : r.GetString(2),
            Estado = r.GetInt32(3)
        };

        public async Task<Categoria?> GetByIdAsync(int id)
        {
            using var conn = _factory.CreateConnection();
            await conn.OpenAsync();
            await EnableFksAsync(conn);

            using var cmd = conn.CreateCommand();
            cmd.CommandText = "SELECT id_categoria, nombre, descripcion, estado FROM Categoria WHERE id_categoria = @id";
            cmd.Parameters.AddWithValue("@id", id);

            using var rd = await cmd.ExecuteReaderAsync();
            return await rd.ReadAsync() ? Map(rd) : null;
        }

        public async Task<IEnumerable<Categoria>> GetAllAsync()
        {
            var list = new List<Categoria>();
            using var conn = _factory.CreateConnection();
            await conn.OpenAsync();
            await EnableFksAsync(conn);

            using var cmd = conn.CreateCommand();
            cmd.CommandText = "SELECT id_categoria, nombre, descripcion, estado FROM Categoria";

            using var rd = await cmd.ExecuteReaderAsync();
            while (await rd.ReadAsync()) list.Add(Map(rd));
            return list;
        }

        public async Task<Categoria> AddAsync(Categoria e)
        {
            if (string.IsNullOrWhiteSpace(e.Nombre))
                throw new ArgumentException("El nombre de la categoría es requerido.");

            using var conn = _factory.CreateConnection();
            await conn.OpenAsync();
            await EnableFksAsync(conn);

            using var cmd = conn.CreateCommand();
            cmd.CommandText = @"INSERT INTO Categoria (nombre, descripcion, estado)
                                VALUES (@n, @d, @s)";
            cmd.Parameters.AddWithValue("@n", e.Nombre);
            cmd.Parameters.AddWithValue("@d", (object?)e.Descripcion ?? DBNull.Value);
            cmd.Parameters.AddWithValue("@s", e.Estado);

            await cmd.ExecuteNonQueryAsync();

            cmd.CommandText = "SELECT last_insert_rowid()";
            e.Id_Categoria = Convert.ToInt32(await cmd.ExecuteScalarAsync());
            return e;
        }

        public async Task<bool> UpdateAsync(Categoria e)
        {
            using var conn = _factory.CreateConnection();
            await conn.OpenAsync();
            await EnableFksAsync(conn);

            using var cmd = conn.CreateCommand();
            cmd.CommandText = @"UPDATE Categoria
                                SET nombre=@n, descripcion=@d, estado=@s
                                WHERE id_categoria=@id";
            cmd.Parameters.AddWithValue("@n", e.Nombre);
            cmd.Parameters.AddWithValue("@d", (object?)e.Descripcion ?? DBNull.Value);
            cmd.Parameters.AddWithValue("@s", e.Estado);
            cmd.Parameters.AddWithValue("@id", e.Id_Categoria);

            var rows = await cmd.ExecuteNonQueryAsync();
            return rows > 0;
        }

        public async Task<bool> DeleteAsync(int id)
        {
            using var conn = _factory.CreateConnection();
            await conn.OpenAsync();
            await EnableFksAsync(conn);

            using var cmd = conn.CreateCommand();
            cmd.CommandText = "DELETE FROM Categoria WHERE id_categoria=@id";
            cmd.Parameters.AddWithValue("@id", id);
            var rows = await cmd.ExecuteNonQueryAsync();
            return rows > 0;
        }

        public async Task<bool> ExistsAsync(int id)
        {
            using var conn = _factory.CreateConnection();
            await conn.OpenAsync();
            await EnableFksAsync(conn);

            using var cmd = conn.CreateCommand();
            cmd.CommandText = "SELECT COUNT(*) FROM Categoria WHERE id_categoria=@id";
            cmd.Parameters.AddWithValue("@id", id);
            return Convert.ToInt32(await cmd.ExecuteScalarAsync()) > 0;
        }

        public async Task<int> CountAsync()
        {
            using var conn = _factory.CreateConnection();
            await conn.OpenAsync();
            await EnableFksAsync(conn);

            using var cmd = conn.CreateCommand();
            cmd.CommandText = "SELECT COUNT(*) FROM Categoria";
            return Convert.ToInt32(await cmd.ExecuteScalarAsync());
        }

        public async Task<IEnumerable<Categoria>> FindAsync(Func<Categoria, bool> predicate)
        {
            var all = await GetAllAsync();
            var result = new List<Categoria>();
            foreach (var c in all) if (predicate(c)) result.Add(c);
            return result;
        }
    }
}
