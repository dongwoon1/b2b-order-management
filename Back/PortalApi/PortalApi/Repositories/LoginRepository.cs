using PortalApi.Models;
using Npgsql;
using Dapper;

namespace PortalApi.Repositories
{
    public class LoginRepository
    {

        private readonly string _connectionString;

        /// <summary>
        /// Constructor
        /// </summary>
        /// <param name="configuration"></param>
        public LoginRepository(IConfiguration configuration)
        {
            _connectionString = configuration.GetConnectionString("DefaultConnection");
        }

        public User GetUser()
        {
            using var conn = new NpgsqlConnection(_connectionString);

            conn.Open();

            var user = conn.QueryFirstOrDefault<User>(@"
                SELECT 
                    id,
                    user_id AS userId,
                    password
                FROM users 
                WHERE user_id = 'admin'
                ");

            return user;
        }

        public User Login(string userId, string password)
        {
            using var conn = new NpgsqlConnection(_connectionString);

            conn.Open();

            return conn.QueryFirstOrDefault<User>(@"
                SELECT 
                    id,
                    user_id AS userId,
                    password
                FROM users
                WHERE user_id = @userId
                AND password = @password",
                new {
                    userId, 
                    password
                });

        }
    }
}
