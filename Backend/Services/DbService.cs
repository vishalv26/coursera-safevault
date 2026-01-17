using Microsoft.Data.Sqlite;
using SafeVault.Backend.Models;

namespace SafeVault.Backend.Services
{
    // Simple SQLite-backed service using parameterized queries to prevent SQL injection.
    public class DbService : IDbService
    {
        private readonly string _connString;
        public DbService(IConfiguration config)
        {
            // File-based SQLite for demonstration. In production, use secure connection strings and secret storage.
            _connString = "Data Source=safevault.db";
            EnsureSchema();
        }

        private void EnsureSchema()
        {
            using var conn = new SqliteConnection(_connString);
            conn.Open();
            using var cmd = conn.CreateCommand();
            cmd.CommandText = @"CREATE TABLE IF NOT EXISTS Secrets (
                Id INTEGER PRIMARY KEY AUTOINCREMENT,
                Key TEXT NOT NULL,
                Value TEXT NOT NULL,
                Owner TEXT
            );";
            cmd.ExecuteNonQuery();
        }

        public IEnumerable<Secret> GetAll()
        {
            var list = new List<Secret>();
            using var conn = new SqliteConnection(_connString);
            conn.Open();
            using var cmd = conn.CreateCommand();
            cmd.CommandText = "SELECT Id, Key, Value, Owner FROM Secrets";
            using var rdr = cmd.ExecuteReader();
            while (rdr.Read())
            {
                list.Add(new Secret { Id = rdr.GetInt32(0), Key = rdr.GetString(1), Value = rdr.GetString(2), Owner = rdr.IsDBNull(3) ? null : rdr.GetString(3) });
            }
            return list;
        }

        public Secret? Get(int id)
        {
            using var conn = new SqliteConnection(_connString);
            conn.Open();
            using var cmd = conn.CreateCommand();
            cmd.CommandText = "SELECT Id, Key, Value, Owner FROM Secrets WHERE Id = @id";
            cmd.Parameters.AddWithValue("@id", id);
            using var rdr = cmd.ExecuteReader();
            if (rdr.Read())
            {
                return new Secret { Id = rdr.GetInt32(0), Key = rdr.GetString(1), Value = rdr.GetString(2), Owner = rdr.IsDBNull(3) ? null : rdr.GetString(3) };
            }
            return null;
        }

        public Secret Create(Secret secret)
        {
            using var conn = new SqliteConnection(_connString);
            conn.Open();
            using var cmd = conn.CreateCommand();
            cmd.CommandText = "INSERT INTO Secrets (Key, Value, Owner) VALUES (@key, @value, @owner); SELECT last_insert_rowid();";
            cmd.Parameters.AddWithValue("@key", secret.Key ?? string.Empty);
            cmd.Parameters.AddWithValue("@value", secret.Value ?? string.Empty);
            cmd.Parameters.AddWithValue("@owner", secret.Owner ?? (object)DBNull.Value);
            var id = (long)cmd.ExecuteScalar();
            secret.Id = (int)id;
            return secret;
        }

        public Secret? Update(int id, Secret secret)
        {
            using var conn = new SqliteConnection(_connString);
            conn.Open();
            using var cmd = conn.CreateCommand();
            cmd.CommandText = "UPDATE Secrets SET Key = @key, Value = @value, Owner = @owner WHERE Id = @id";
            cmd.Parameters.AddWithValue("@key", secret.Key ?? string.Empty);
            cmd.Parameters.AddWithValue("@value", secret.Value ?? string.Empty);
            cmd.Parameters.AddWithValue("@owner", secret.Owner ?? (object)DBNull.Value);
            cmd.Parameters.AddWithValue("@id", id);
            var affected = cmd.ExecuteNonQuery();
            return affected > 0 ? Get(id) : null;
        }

        public bool Delete(int id)
        {
            using var conn = new SqliteConnection(_connString);
            conn.Open();
            using var cmd = conn.CreateCommand();
            cmd.CommandText = "DELETE FROM Secrets WHERE Id = @id";
            cmd.Parameters.AddWithValue("@id", id);
            var affected = cmd.ExecuteNonQuery();
            return affected > 0;
        }
    }
}
