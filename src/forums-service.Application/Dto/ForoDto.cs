using System;

namespace forums_service.Application.Dto
{
    public class ForoDto
    {
        public Guid Id { get; set; }
        public Guid EventoId { get; set; }
        public string Titulo { get; set; }
        public string Descripcion { get; set; }
        public string Estado { get; set; }
        public DateTime FechaCreacion { get; set; }
        public ConfiguracionForoDto Configuracion { get; set; }
    }

    public class ConfiguracionForoDto
    {
        public bool PermitirComentariosAnonimos { get; set; }
        public bool RequiereAprobacion { get; set; }
        public bool NotificarNuevosComentarios { get; set; }
        public int MaximoCaracteresComentario { get; set; }
    }
}