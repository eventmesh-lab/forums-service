public class EventoFinalizadoConsumer : RabbitMqConsumer<EventoFinalizado>
{
    private readonly IForoRepository _foroRepository;

    public EventoFinalizadoConsumer(IForoRepository foroRepository)
    {
        _foroRepository = foroRepository;
    }

    protected override async Task HandleMessage(EventoFinalizado message)
    {
        // Logic to handle the event when an event is finalized
        var foro = await _foroRepository.GetForoByEventoIdAsync(message.EventoId);
        if (foro != null)
        {
            // Close the forum after the event is finalized
            foro.CerrarForo();
            await _foroRepository.UpdateAsync(foro);
        }
    }
}