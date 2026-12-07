using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace WebApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class VideoIgreController : ControllerBase
    {
        [HttpGet]
        public IActionResult getVideoIgre()
        {
            return NotFound();
        }
    }
}
