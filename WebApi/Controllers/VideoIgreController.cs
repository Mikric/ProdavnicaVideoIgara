using MediatR;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Application.VideoIgre.Queries;
using Application.VideoIgre.Commands;
using Microsoft.AspNetCore.Authorization;

namespace WebApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class VideoIgreController : ControllerBase
    {
        private readonly ISender _sender;

        public VideoIgreController(ISender sender)
        {
            this._sender = sender;
        }

        [HttpGet]
        public async Task<IActionResult> Search([FromQuery] SearchVideoIgraQuery query)
        {
            return Ok(await _sender.Send(query));
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetById([FromRoute] int id)
        {
            var igra = await _sender.Send(new GetVideoIgraByIdQuery {Id = id });
            if(igra == null)
                return NotFound();
            return Ok(igra);
        }

        [HttpPost]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Create([FromBody] CreateVideoIgraCommand command)
        {
            var id = await _sender.Send(command);
            return CreatedAtAction(nameof(GetById), new {id}, null);
        }

        [HttpGet("semanticka")]
        public async Task<IActionResult> SemantickaPretraga([FromQuery] SemantickaPretragaVideoIgraQuery query)
        {
            return Ok(await _sender.Send(query));
        }

        [HttpGet("pretraga")]
        public async Task<IActionResult> Pretraga([FromQuery] PretragaVideoIgraQuery query)
        {
            return Ok(await _sender.Send(query));
        }

        [HttpPost("embeddings")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> GenerisiEmbeddinge()
        {
            var broj = await _sender.Send(new GenerisiEmbeddingeCommand());
            return Ok(new { generisano = broj });
        }
    }
}
