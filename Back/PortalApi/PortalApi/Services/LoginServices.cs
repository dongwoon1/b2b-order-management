using PortalApi.Models;
using PortalApi.Repositories;
using Npgsql;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using Microsoft.IdentityModel.Tokens;

namespace PortalApi.Services
{
    public class LoginServices
    {

        /** 서버 전달 연습 */
        //public string GetMessage()
        //{
        //    var conString = "Host=localhost;Port=5432;Database=LOGIN_TBL;Username=postgres;Password=REDACTED";

        //    using var con = new NpgsqlConnection(conString);

        //    con.Open();

        //    using var cmd = new NpgsqlCommand(
        //        "SELECT * FROM users"
        //        , con
        //        );

        //    var result = cmd.ExecuteScalar();


        //    return result.ToString() ?? "0";
        //}


        private readonly LoginRepository _repository;
        private readonly IConfiguration _configuration;

        public LoginServices(LoginRepository repository)
        {
            _repository = repository;
        }

        public User GetUser()
        {
            return _repository.GetUser();
        }


        /// <summary>
        /// Login Service
        /// </summary>
        /// <param name="userId"></param>
        /// <param name="password"></param>
        /// <returns></returns>
        public LoginResponse? Login(string userId, string password)
        {
            var user = _repository.Login(userId);

            if (user == null)
            {
                return null;
            }

            if (!BCrypt.Net.BCrypt.Verify(password, user.Password))
            {
                return null;
            }

            return new LoginResponse
            {
                userId = user.UserId,
                token = GenerateToken(user.UserId)
            };
        }

        public LoginServices(LoginRepository repository, IConfiguration configuration)
        {
            _repository = repository;
            _configuration = configuration;
        }

        /// <summary>
        /// Token Process
        /// </summary>
        /// <param name="userId"></param>
        /// <returns></returns>
        private string GenerateToken(string userId)
        {
            var claims = new[]
            {
                new Claim(ClaimTypes.Name, userId)
            };

            var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_configuration["Jwt:Key"]));

            var credentials = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

            var token = new JwtSecurityToken(
                    issuer: _configuration["Jwt:Issuer"], 
                    audience: _configuration["Jwt:Audience"], 
                    claims: claims,
                    expires: DateTime.Now.AddHours(1),
                    signingCredentials: credentials
            );

            return new JwtSecurityTokenHandler().WriteToken(token);
        }



    }
}
