using FluentValidation;
using forums_service.Application.Commands.PublicarHilo;

namespace forums_service.Application.Commands.PublicarHilo
{
    public class PublicarHiloValidator : AbstractValidator<PublicarHiloCommand>
    {
        public PublicarHiloValidator()
        {
            RuleFor(command => command.ForoId)
                .NotEmpty().WithMessage("El ID del foro es obligatorio.");

            RuleFor(command => command.AutorId)
                .NotEmpty().WithMessage("El ID del autor es obligatorio.");

            RuleFor(command => command.Titulo)
                .NotEmpty().WithMessage("El título es obligatorio.")
                .MaximumLength(200).WithMessage("El título no puede exceder los 200 caracteres.");

            RuleFor(command => command.Contenido)
                .NotEmpty().WithMessage("El contenido es obligatorio.")
                .MaximumLength(2000).WithMessage("El contenido no puede exceder los 2000 caracteres.");
        }
    }
}