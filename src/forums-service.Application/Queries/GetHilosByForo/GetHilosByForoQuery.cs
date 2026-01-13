namespace Application.Queries.GetHilosByForo
{
    public class GetHilosByForoQuery
    {
        public Guid ForoId { get; }

        public GetHilosByForoQuery(Guid foroId)
        {
            ForoId = foroId;
        }
    }
}