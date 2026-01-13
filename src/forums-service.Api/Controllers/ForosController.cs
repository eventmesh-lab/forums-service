using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks;
using Application.Commands.CrearForo;
using Application.Commands.PublicarHilo;
using Application.Commands.PublicarComentario;
using Application.Queries.GetForoByEvento;
using Application.Queries.GetHilosByForo;
using Dto;

namespace Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ForosController : ControllerBase
    {
        private readonly IMediator _mediator;

        public ForosController(IMediator mediator)
        {
            _mediator = mediator;
        }

        [HttpPost]
        public async Task<IActionResult> CrearForo([FromBody] CrearForoCommand command)
        {
            var result = await _mediator.Send(command);
            return CreatedAtAction(nameof(GetForoByEvento), new { eventoId = command.EventoId }, result);
        }

        [HttpGet("evento/{eventoId}")]
        public async Task<IActionResult> GetForoByEvento(Guid eventoId)
        {
            // Bug 1: GetForoByEventoQuery tiene propiedad solo lectura, se debe usar el constructor.
            var query = new GetForoByEventoQuery(eventoId);
            var foro = await _mediator.Send(query);
            if (foro == null) return NotFound();
            return Ok(foro);
        }

        [HttpPost("{id}/hilos")]
        public async Task<IActionResult> PublicarHilo(Guid id, [FromBody] PublicarHiloCommand command)
        {
            // Bug 2: PublicarHiloCommand es record con propiedades init; se debe construir con ForoId.
            var fixedCommand = command with { ForoId = id };
            var result = await _mediator.Send(fixedCommand);
            return CreatedAtAction(nameof(GetHilosByForo), new { id = id }, result);
        }

        [HttpGet("{id}/hilos")]
        public async Task<IActionResult> GetHilosByForo(Guid id, [FromQuery] int page = 1, [FromQuery] int pageSize = 10)
        {
            // Bug 4 (parte): GetHilosByForoQuery solo acepta ForoId; paginación se manejará en handler.
            var query = new GetHilosByForoQuery(id);
            var hilos = await _mediator.Send(query);
            return Ok(hilos);
        }

        [HttpPost("{id}/comentarios")]
        public async Task<IActionResult> PublicarComentario(Guid id, [FromBody] PublicarComentarioCommand command)
        {
            // Bug 3: PublicarComentarioCommand es record con propiedades init; se debe construir con HiloId.
            var fixedCommand = command with { HiloId = id };
            var result = await _mediator.Send(fixedCommand);
            return CreatedAtAction(nameof(GetHilosByForo), new { id = id }, result);
        }
    }
}