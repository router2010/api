using Verisoft.Applications.BackOffice.Models;
using Microsoft.AspNetCore.Mvc;

namespace TmsWebAPI.Controllers
{
    [Route("api/[controller]")]
    public class PingController : Controller
    {
        [HttpGet]
        public IActionResult Get() => Ok("Pong");
    }
}