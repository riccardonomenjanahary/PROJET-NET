using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace RealTimeStream.API.Controllers
{
    public class BuggyController : ControllerBase
    {
        [Authorize] // Cette ligne force l'utilisateur à être connecté
        [HttpGet("api/buggy/auth")]
        public ActionResult<string> GetSecret()
        {
            return "Si tu vois ce message, c'est que ton Token est valide !";
        }
    }
}