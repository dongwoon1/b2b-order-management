using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace PortalApi.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AuthTestController : ControllerBase
    {
        [Authorize] // [Authorize] 어노테이션을 사용하여 인증이 필요한 엔드포인트임을 명시 = 즉, 인증에 성공한 사용자에게만 해당 API를 호출할 수 있도록 제한하는 코드
        [HttpGet]
        public IActionResult Get()
        {
            return Ok(new
            {
                message = "JWT 인증 성공"
            });
        }
    }
}
