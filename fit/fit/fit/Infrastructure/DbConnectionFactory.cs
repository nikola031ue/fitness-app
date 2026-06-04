using Npgsql;
using System.Configuration;
using System.Data;

namespace fit.Infrastructure
{
    public class DbConnectionFactory
    {
        private readonly string _connectionString;

        public DbConnectionFactory()
        {
            _connectionString = ConfigurationManager.AppSettings["ConnectionStrings:DefaultConnection"];
        }

        public IDbConnection CreateConnection()
        {
            return new NpgsqlConnection(_connectionString);
        }
    }
}
