using Application.Zanrovi.Commands;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace WebApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ZanrController : ControllerBase
    {
        private readonly ISender sender;

        public ZanrController(ISender sender)
        {
            this.sender = sender;
        }

        [HttpPost]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Create(CreateZanrCommand command)
        {
            var id = await sender.Send(command);
            return Created($"/api/zanrovi/{id}", new { id });
        }
    }
}
