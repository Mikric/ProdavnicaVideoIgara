using MediatR;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace WebApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class VideoIgreController : ControllerBase
    {
        private readonly ISender sender;

        public VideoIgreController(ISender sender)
        {
            this.sender = sender;
        }

        [HttpGet]
        public async Task<IActionResult> getVideoIgre([FromQuery])
        {
            return NotFound();
        }
    }
}
