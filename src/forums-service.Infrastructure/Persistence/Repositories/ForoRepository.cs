public class ForoRepository : IForoRepository
{
    private readonly MongoDbContext _context;

    public ForoRepository(MongoDbContext context)
    {
        _context = context;
    }

    public async Task<Foro> GetByIdAsync(Guid id)
    {
        return await _context.Foros.Find(f => f.Id == id).FirstOrDefaultAsync();
    }

    public async Task<IEnumerable<Foro>> GetByEventoIdAsync(Guid eventoId)
    {
        return await _context.Foros.Find(f => f.EventoId == eventoId).ToListAsync();
    }

    public async Task AddAsync(Foro foro)
    {
        await _context.Foros.InsertOneAsync(foro);
    }

    public async Task UpdateAsync(Foro foro)
    {
        await _context.Foros.ReplaceOneAsync(f => f.Id == foro.Id, foro);
    }

    public async Task DeleteAsync(Guid id)
    {
        await _context.Foros.DeleteOneAsync(f => f.Id == id);
    }
}