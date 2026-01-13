using Microsoft.AspNetCore.Mvc;
using System;
using System.Threading.Tasks;
using Application.Commands.PublicarComentario;
using Application.Queries.GetHilosByForo;
using Domain.Entities;

namespace Api.Controllers
{
    [ApiController]
    [Route("api/hilos/{hiloId}/comentarios")]
    public class ComentariosController : ControllerBase
    {
        private readonly IMediator _mediator;

        public ComentariosController(IMediator mediator)
        {
            _mediator = mediator;
        }

        [HttpPost]
        public async Task<IActionResult> PublicarComentario(Guid hiloId, [FromBody] PublicarComentarioCommand command)
        {
            if (hiloId != command.HiloId)
            {
                return BadRequest("El ID del hilo no coincide.");
            }

            var result = await _mediator.Send(command);
            return CreatedAtAction(nameof(GetComentariosByHilo), new { hiloId = hiloId }, result);
        }

        [HttpGet]
        public async Task<IActionResult> GetComentariosByHilo(Guid hiloId, [FromQuery] int page = 1, [FromQuery] int pageSize = 10)
        {
            var query = new GetHilosByForoQuery(hiloId, page, pageSize);
            var result = await _mediator.Send(query);
            return Ok(result);
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> EliminarComentario(Guid id, [FromBody] EliminarComentarioCommand command)
        {
            if (id != command.ComentarioId)
            {
                return BadRequest("El ID del comentario no coincide.");
            }

            await _mediator.Send(command);
            return NoContent();
        }
    }
}