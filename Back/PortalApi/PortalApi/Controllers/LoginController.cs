using PortalApi.Models;
using PortalApi.Services;
using Microsoft.AspNetCore.Mvc;

namespace PortalApi.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class LoginController : ControllerBase
    {

        [HttpGet("userTest")]
        public IActionResult GetUser()
        {
            //var service = new Services.LoginServices();
            var user = _service.GetUser();
            if (user != null)
            {
                return Ok(user);
            }
            else
            {
                return NotFound("User not found");
            }
        }



        private readonly LoginServices _service;

        public LoginController(LoginServices service)
        {
            _service = service;
        }

        [HttpPost("login")]
        public IActionResult Login([FromBody] LoginRequest request)
        {
            var user = _service.Login(request.UserId, request.Password);

            if (user == null)
            {
                return Unauthorized("로그인 실패");
            }

            return Ok(user);
        }



    }
}