using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using forums_service.Application.Common.Interfaces;
using forums_service.Domain.Entities;
using MongoDB.Driver;

namespace forums_service.Infrastructure.Persistence
{
    public class ApplicationDbContext : IApplicationDbContext
    {
        private readonly MongoDbContext _mongoDbContext;
        private readonly Dictionary<Guid, Foro> _trackedForos = new();

        public ApplicationDbContext(MongoDbContext mongoDbContext)
        {
            _mongoDbContext = mongoDbContext ?? throw new ArgumentNullException(nameof(mongoDbContext));
        }

        public async Task<Foro?> FindForoByIdAsync(Guid foroId, CancellationToken cancellationToken = default)
        {
            if (foroId == Guid.Empty)
            {
                return null;
            }

            var filter = Builders<Foro>.Filter.Eq(f => f.Id, foroId);
            var foro = await _mongoDbContext.Foros
                .Find(filter)
                .FirstOrDefaultAsync(cancellationToken);

            TrackForo(foro);
            return foro;
        }

        public async Task<HiloDiscusion?> FindHiloByIdAsync(Guid hiloId, CancellationToken cancellationToken = default)
        {
            if (hiloId == Guid.Empty)
            {
                return null;
            }

            var filter = Builders<Foro>.Filter.ElemMatch(
                f => f.Hilos,
                Builders<HiloDiscusion>.Filter.Eq(h => h.Id, hiloId));

            var foro = await _mongoDbContext.Foros
                .Find(filter)
                .FirstOrDefaultAsync(cancellationToken);

            if (foro == null)
            {
                return null;
            }

            TrackForo(foro);
            return foro.Hilos.FirstOrDefault(h => h.Id == hiloId);
        }

        public async Task<Comentario?> FindComentarioByIdAsync(Guid comentarioId, CancellationToken cancellationToken = default)
        {
            if (comentarioId == Guid.Empty)
            {
                return null;
            }

            var hiloFilter = Builders<HiloDiscusion>.Filter.ElemMatch(
                h => h.Comentarios,
                Builders<Comentario>.Filter.Eq(c => c.Id, comentarioId));

            var foroFilter = Builders<Foro>.Filter.ElemMatch(f => f.Hilos, hiloFilter);

            var foro = await _mongoDbContext.Foros
                .Find(foroFilter)
                .FirstOrDefaultAsync(cancellationToken);

            if (foro == null)
            {
                return null;
            }

            TrackForo(foro);

            foreach (var hilo in foro.Hilos)
            {
                var comentario = hilo.Comentarios.FirstOrDefault(c => c.Id == comentarioId);
                if (comentario != null)
                {
                    return comentario;
                }
            }

            return null;
        }

        public async Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
        {
            if (_trackedForos.Count == 0)
            {
                return 0;
            }

            var foros = _trackedForos.Values.ToList();
            _trackedForos.Clear();

            var savedForos = 0;
            foreach (var foro in foros)
            {
                var filter = Builders<Foro>.Filter.Eq(f => f.Id, foro.Id);
                var result = await _mongoDbContext.Foros.ReplaceOneAsync(
                    filter,
                    foro,
                    new ReplaceOptions { IsUpsert = false },
                    cancellationToken);

                if (result.MatchedCount == 0)
                {
                    throw new InvalidOperationException($"No se encontró el foro con ID {foro.Id} para guardar los cambios.");
                }

                savedForos++;
            }

            return savedForos;
        }

        private void TrackForo(Foro? foro)
        {
            if (foro == null)
            {
                return;
            }

            _trackedForos[foro.Id] = foro;
        }
    }
}
