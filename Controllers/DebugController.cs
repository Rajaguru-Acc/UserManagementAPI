using Microsoft.AspNetCore.Mvc;

namespace UserManagementAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class DebugController : ControllerBase
    {
        // Accessible anonymously to allow testing middleware without a token
        [HttpGet("throw")]
        [Microsoft.AspNetCore.Authorization.AllowAnonymous]
        public IActionResult Throw()
        {
            throw new System.Exception("Deliberate test exception from /api/debug/throw");
        }
    }
}
