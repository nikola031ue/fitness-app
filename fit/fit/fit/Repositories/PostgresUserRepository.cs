using fit.Models;
using Npgsql;
using System;
using System.Data;

namespace fit.Repositories
{
    public class PostgresUserRepository : IUserRepository
    {
        private readonly Infrastructure.DbConnectionFactory _connectionFactory;

        public PostgresUserRepository(Infrastructure.DbConnectionFactory connectionFactory)
        {
            _connectionFactory = connectionFactory;
        }

        public User GetById(Guid id)
        {
            using (var conn = _connectionFactory.CreateConnection())
            {
                conn.Open();
                using (var cmd = conn.CreateCommand())
                {
                    cmd.CommandText = @"
                        SELECT u.id, u.first_name, u.last_name, u.email, u.password_hash,
                               r.name AS role, u.is_active, u.created_at, u.last_login_at
                        FROM users u
                        INNER JOIN roles r ON r.id = u.role_id
                        WHERE u.id = @id";
                    AddParameter(cmd, "id", id);
                    using (var reader = cmd.ExecuteReader())
                        return reader.Read() ? MapUser(reader) : null;
                }
            }
        }

        public User GetByEmail(string email)
        {
            using (var conn = _connectionFactory.CreateConnection())
            {
                conn.Open();
                using (var cmd = conn.CreateCommand())
                {
                    cmd.CommandText = @"
                        SELECT u.id, u.first_name, u.last_name, u.email, u.password_hash,
                               r.name AS role, u.is_active, u.created_at, u.last_login_at
                        FROM users u
                        INNER JOIN roles r ON r.id = u.role_id
                        WHERE LOWER(u.email) = LOWER(@email)";
                    AddParameter(cmd, "email", email);
                    using (var reader = cmd.ExecuteReader())
                        return reader.Read() ? MapUser(reader) : null;
                }
            }
        }

        public bool EmailExists(string email)
        {
            return GetByEmail(email) != null;
        }

        public User Create(User user)
        {
            using (var conn = _connectionFactory.CreateConnection())
            {
                conn.Open();
                using (var cmd = conn.CreateCommand())
                {
                    cmd.CommandText = @"
                        INSERT INTO users (id, first_name, last_name, email, password_hash, role_id, is_active, created_at)
                        VALUES (@id, @firstName, @lastName, @email, @passwordHash,
                                (SELECT id FROM roles WHERE name = @role), @isActive, @createdAt)";

                    user.Id = Guid.NewGuid();
                    user.CreatedAt = DateTime.UtcNow;
                    user.IsActive = true;

                    AddParameter(cmd, "id", user.Id);
                    AddParameter(cmd, "firstName", user.FirstName);
                    AddParameter(cmd, "lastName", user.LastName);
                    AddParameter(cmd, "email", user.Email.ToLowerInvariant());
                    AddParameter(cmd, "passwordHash", user.PasswordHash);
                    AddParameter(cmd, "role", user.Role.ToString().ToLowerInvariant());
                    AddParameter(cmd, "isActive", user.IsActive);
                    AddParameter(cmd, "createdAt", user.CreatedAt);

                    cmd.ExecuteNonQuery();
                    return user;
                }
            }
        }

        public void Update(User user)
        {
            using (var conn = _connectionFactory.CreateConnection())
            {
                conn.Open();
                using (var cmd = conn.CreateCommand())
                {
                    cmd.CommandText = @"
                        UPDATE users
                        SET last_login_at = @lastLoginAt
                        WHERE id = @id";
                    AddParameter(cmd, "lastLoginAt", (object)user.LastLoginAt ?? DBNull.Value);
                    AddParameter(cmd, "id", user.Id);
                    cmd.ExecuteNonQuery();
                }
            }
        }

        public void UpdateProfile(Guid id, string firstName, string lastName)
        {
            using (var conn = _connectionFactory.CreateConnection())
            {
                conn.Open();
                using (var cmd = conn.CreateCommand())
                {
                    cmd.CommandText = @"
                        UPDATE users
                        SET first_name = @firstName, last_name = @lastName
                        WHERE id = @id";
                    AddParameter(cmd, "firstName", firstName);
                    AddParameter(cmd, "lastName", lastName);
                    AddParameter(cmd, "id", id);
                    cmd.ExecuteNonQuery();
                }
            }
        }

        private static User MapUser(IDataReader reader)
        {
            return new User
            {
                Id = reader.GetGuid(reader.GetOrdinal("id")),
                FirstName = reader.GetString(reader.GetOrdinal("first_name")),
                LastName = reader.GetString(reader.GetOrdinal("last_name")),
                Email = reader.GetString(reader.GetOrdinal("email")),
                PasswordHash = reader.GetString(reader.GetOrdinal("password_hash")),
                Role = (UserRole)Enum.Parse(typeof(UserRole), reader.GetString(reader.GetOrdinal("role")), ignoreCase: true),
                IsActive = reader.GetBoolean(reader.GetOrdinal("is_active")),
                CreatedAt = reader.GetDateTime(reader.GetOrdinal("created_at")),
                LastLoginAt = reader.IsDBNull(reader.GetOrdinal("last_login_at"))
                    ? (DateTime?)null
                    : reader.GetDateTime(reader.GetOrdinal("last_login_at"))
            };
        }

        private static void AddParameter(IDbCommand cmd, string name, object value)
        {
            var param = cmd.CreateParameter();
            param.ParameterName = name;
            param.Value = value ?? DBNull.Value;
            cmd.Parameters.Add(param);
        }
    }
}
