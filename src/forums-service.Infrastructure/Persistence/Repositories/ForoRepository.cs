using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using forums_service.Domain.Entities;
using forums_service.Domain.Enums;
using forums_service.Domain.Ports;
using MongoDB.Driver;

namespace forums_service.Infrastructure.Persistence.Repositories
{
    /// <summary>
    /// Implementación del repositorio de Foros usando MongoDB.
    /// Actúa como adaptador de persistencia (driven adapter) para el puerto IForoRepository.
    /// </summary>
    public class ForoRepository : IForoRepository
    {
        private readonly MongoDbContext _context;

        /// <summary>
        /// Inicializa el repositorio con el contexto de MongoDB.
        /// </summary>
        /// <param name="context">Contexto de MongoDB que provee acceso a las colecciones.</param>
        public ForoRepository(MongoDbContext context)
        {
            _context = context ?? throw new ArgumentNullException(nameof(context));
        }

        /// <inheritdoc/>
        public async Task<Foro?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
        {
            if (id == Guid.Empty)
            {
                throw new ArgumentException("El identificador del foro no puede estar vacío.", nameof(id));
            }

            var filter = Builders<Foro>.Filter.Eq(f => f.Id, id);
            return await _context.Foros
                .Find(filter)
                .FirstOrDefaultAsync(cancellationToken);
        }

        /// <inheritdoc/>
        public async Task<Foro?> GetByEventoIdAsync(Guid eventoId, CancellationToken cancellationToken = default)
        {
            if (eventoId == Guid.Empty)
            {
                throw new ArgumentException("El identificador del evento no puede estar vacío.", nameof(eventoId));
            }

            var filter = Builders<Foro>.Filter.Eq(f => f.EventoId, eventoId);
            return await _context.Foros
                .Find(filter)
                .FirstOrDefaultAsync(cancellationToken);
        }

        /// <inheritdoc/>
        public async Task<IReadOnlyList<Foro>> GetAllActivosAsync(CancellationToken cancellationToken = default)
        {
            var filter = Builders<Foro>.Filter.Eq(f => f.Estado, EstadoForo.Activo);
            var foros = await _context.Foros
                .Find(filter)
                .SortByDescending(f => f.FechaCreacion)
                .ToListAsync(cancellationToken);

            return foros.AsReadOnly();
        }

        /// <inheritdoc/>
        public async Task AddAsync(Foro foro, CancellationToken cancellationToken = default)
        {
            if (foro == null)
            {
                throw new ArgumentNullException(nameof(foro), "El foro no puede ser nulo.");
            }

            // Verificar que no exista ya un foro para el mismo evento
            var existente = await ExistsByEventoIdAsync(foro.EventoId, cancellationToken);
            if (existente)
            {
                throw new InvalidOperationException($"Ya existe un foro para el evento con ID {foro.EventoId}.");
            }

            await _context.Foros.InsertOneAsync(foro, new InsertOneOptions(), cancellationToken);
        }

        /// <inheritdoc/>
        public async Task UpdateAsync(Foro foro, CancellationToken cancellationToken = default)
        {
            if (foro == null)
            {
                throw new ArgumentNullException(nameof(foro), "El foro no puede ser nulo.");
            }

            var filter = Builders<Foro>.Filter.Eq(f => f.Id, foro.Id);
            var result = await _context.Foros.ReplaceOneAsync(
                filter,
                foro,
                new ReplaceOptions { IsUpsert = false },
                cancellationToken);

            if (result.MatchedCount == 0)
            {
                throw new InvalidOperationException($"No se encontró el foro con ID {foro.Id} para actualizar.");
            }
        }

        /// <inheritdoc/>
        public async Task DeleteAsync(Guid id, CancellationToken cancellationToken = default)
        {
            if (id == Guid.Empty)
            {
                throw new ArgumentException("El identificador del foro no puede estar vacío.", nameof(id));
            }

            var filter = Builders<Foro>.Filter.Eq(f => f.Id, id);
            var result = await _context.Foros.DeleteOneAsync(filter, cancellationToken);

            if (result.DeletedCount == 0)
            {
                throw new InvalidOperationException($"No se encontró el foro con ID {id} para eliminar.");
            }
        }

        /// <inheritdoc/>
        public async Task<bool> ExistsByEventoIdAsync(Guid eventoId, CancellationToken cancellationToken = default)
        {
            if (eventoId == Guid.Empty)
            {
                throw new ArgumentException("El identificador del evento no puede estar vacío.", nameof(eventoId));
            }

            var filter = Builders<Foro>.Filter.Eq(f => f.EventoId, eventoId);
            var count = await _context.Foros.CountDocumentsAsync(filter, cancellationToken: cancellationToken);

            return count > 0;
        }
    }
}
