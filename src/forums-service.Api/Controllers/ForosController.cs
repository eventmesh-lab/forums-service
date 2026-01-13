using Microsoft.AspNetCore.Mvc;
using System;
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
            var query = new GetForoByEventoQuery { EventoId = eventoId };
            var foro = await _mediator.Send(query);
            if (foro == null) return NotFound();
            return Ok(foro);
        }

        [HttpPost("{id}/hilos")]
        public async Task<IActionResult> PublicarHilo(Guid id, [FromBody] PublicarHiloCommand command)
        {
            command.ForoId = id;
            var result = await _mediator.Send(command);
            return CreatedAtAction(nameof(GetHilosByForo), new { id = id }, result);
        }

        [HttpGet("{id}/hilos")]
        public async Task<IActionResult> GetHilosByForo(Guid id, [FromQuery] int page = 1, [FromQuery] int pageSize = 10)
        {
            var query = new GetHilosByForoQuery { ForoId = id, Page = page, PageSize = pageSize };
            var hilos = await _mediator.Send(query);
            return Ok(hilos);
        }

        [HttpPost("{id}/comentarios")]
        public async Task<IActionResult> PublicarComentario(Guid id, [FromBody] PublicarComentarioCommand command)
        {
            command.HiloId = id;
            var result = await _mediator.Send(command);
            return CreatedAtAction(nameof(GetHilosByForo), new { id = id }, result);
        }
    }
}