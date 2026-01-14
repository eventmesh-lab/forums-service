using System;

namespace forums_service.Application.Dto
{
    public class ComentarioDto
    {
        public Guid Id { get; set; }
        public Guid AutorId { get; set; }
        public string Contenido { get; set; }
        public DateTime FechaPublicacion { get; set; }
        public DateTime? FechaEdicion { get; set; }
        public Guid? ComentarioPadreId { get; set; }
        public bool Eliminado { get; set; }
    }
}