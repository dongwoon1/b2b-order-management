using PortalApi.Models;
using PortalApi.Repositories;
using Npgsql;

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

        public LoginServices(LoginRepository repository)
        {
            _repository = repository;
        }

        public User GetUser()
        {
            return _repository.GetUser();
        }


        /// <summary>
        /// 로그인 서비스
        /// </summary>
        /// <param name="userId"></param>
        /// <param name="password"></param>
        /// <returns></returns>
        public User Login(string userId, string password)
        {
            return _repository.Login(userId, password);
        }





    }
}
