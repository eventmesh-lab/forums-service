using System;
using System.Threading.Tasks;
using forums_service.Application.Commands.PublicarHilo;
using forums_service.Application.Queries.GetHilosByForo;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace forums_service.Api.Controllers
{
    [ApiController]
    [Route("api/hilos")]
    public class HilosController : ControllerBase
    {
        private readonly IMediator _mediator;

        public HilosController(IMediator mediator)
        {
            _mediator = mediator;
        }

        [HttpPost("{id}")]
        public async Task<IActionResult> PublicarHilo(Guid id, [FromBody] PublicarHiloCommand command)
        {
            if (id != command.ForoId)
            {
                return BadRequest("El ID del foro no coincide.");
            }

            var hiloId = await _mediator.Send(command);
            return CreatedAtAction(nameof(GetHilosByForo), new { id }, new { hiloId });
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetHilosByForo(Guid id, [FromQuery] int page = 1, [FromQuery] int pageSize = 10, [FromQuery] string ordenar = "recientes")
        {
            // Bug 4: GetHilosByForoQuery no expone Page/PageSize/Ordenar; se usa solo ForoId.
            var query = new GetHilosByForoQuery(id);
            var result = await _mediator.Send(query);
            return Ok(result);
        }
    }
}