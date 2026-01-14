using System;
using System.Threading.Tasks;
using MediatR;
using Microsoft.AspNetCore.Mvc;
using forums_service.Application.Commands.PublicarComentario;
using forums_service.Application.Queries.GetHilosByForo;

namespace forums_service.Api.Controllers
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
            // TODO: implementar query específica para comentarios por hilo.
            // De momento se devuelve 501 para no romper compilación ni contratos.
            return StatusCode(StatusCodes.Status501NotImplemented);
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