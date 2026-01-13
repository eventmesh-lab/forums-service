using FluentValidation;
using forums_service.Application.Commands.CrearForo;

namespace forums_service.Application.Commands.CrearForo
{
    public class CrearForoValidator : AbstractValidator<CrearForoCommand>
    {
        public CrearForoValidator()
        {
            RuleFor(command => command.EventoId)
                .NotEmpty().WithMessage("El ID del evento es obligatorio.");

            RuleFor(command => command.Titulo)
                .NotEmpty().WithMessage("El título es obligatorio.")
                .MaximumLength(100).WithMessage("El título no puede exceder los 100 caracteres.");

            RuleFor(command => command.Descripcion)
                .NotEmpty().WithMessage("La descripción es obligatoria.")
                .MaximumLength(500).WithMessage("La descripción no puede exceder los 500 caracteres.");

            RuleFor(command => command.Configuracion)
                .NotNull().WithMessage("La configuración del foro es obligatoria.");
        }
    }
}