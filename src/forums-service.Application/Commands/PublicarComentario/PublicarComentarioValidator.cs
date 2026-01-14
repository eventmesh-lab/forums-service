using FluentValidation;

namespace forums_service.Application.Commands.PublicarComentario
{
    public class PublicarComentarioValidator : AbstractValidator<PublicarComentarioCommand>
    {
        public PublicarComentarioValidator()
        {
            RuleFor(command => command.HiloId)
                .NotEmpty().WithMessage("El ID del hilo es obligatorio.");

            RuleFor(command => command.AutorId)
                .NotEmpty().WithMessage("El ID del autor es obligatorio.");

            RuleFor(command => command.Contenido)
                .NotEmpty().WithMessage("El contenido del comentario es obligatorio.")
                .MaximumLength(2000).WithMessage("El contenido no puede exceder los 2000 caracteres.");

            RuleFor(command => command.ComentarioPadreId)
                .Must(BeAValidParentCommentId).WithMessage("El ID del comentario padre no es válido.");
        }

        private bool BeAValidParentCommentId(Guid? comentarioPadreId)
        {
            // Implementar lógica para validar el ID del comentario padre si es necesario
            return true; // Placeholder para la validación real
        }
    }
}