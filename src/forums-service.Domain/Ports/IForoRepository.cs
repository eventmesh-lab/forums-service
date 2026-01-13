using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using forums_service.Domain.Entities;

namespace forums_service.Domain.Ports
{
    /// <summary>
    /// Puerto de salida (driven port) para operaciones de persistencia del agregado Foro.
    /// Define el contrato que debe implementar cualquier adaptador de persistencia.
    /// </summary>
    public interface IForoRepository
    {
        /// <summary>
        /// Obtiene un foro por su identificador único.
        /// </summary>
        /// <param name="id">Identificador del foro.</param>
        /// <param name="cancellationToken">Token de cancelación.</param>
        /// <returns>El foro encontrado o null si no existe.</returns>
        Task<Foro?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);

        /// <summary>
        /// Obtiene el foro asociado a un evento específico.
        /// </summary>
        /// <param name="eventoId">Identificador del evento.</param>
        /// <param name="cancellationToken">Token de cancelación.</param>
        /// <returns>El foro del evento o null si no existe.</returns>
        Task<Foro?> GetByEventoIdAsync(Guid eventoId, CancellationToken cancellationToken = default);

        /// <summary>
        /// Obtiene todos los foros activos.
        /// </summary>
        /// <param name="cancellationToken">Token de cancelación.</param>
        /// <returns>Lista de foros activos.</returns>
        Task<IReadOnlyList<Foro>> GetAllActivosAsync(CancellationToken cancellationToken = default);

        /// <summary>
        /// Agrega un nuevo foro al repositorio.
        /// </summary>
        /// <param name="foro">Foro a agregar.</param>
        /// <param name="cancellationToken">Token de cancelación.</param>
        Task AddAsync(Foro foro, CancellationToken cancellationToken = default);

        /// <summary>
        /// Actualiza un foro existente.
        /// </summary>
        /// <param name="foro">Foro con los datos actualizados.</param>
        /// <param name="cancellationToken">Token de cancelación.</param>
        Task UpdateAsync(Foro foro, CancellationToken cancellationToken = default);

        /// <summary>
        /// Elimina un foro por su identificador.
        /// </summary>
        /// <param name="id">Identificador del foro a eliminar.</param>
        /// <param name="cancellationToken">Token de cancelación.</param>
        Task DeleteAsync(Guid id, CancellationToken cancellationToken = default);

        /// <summary>
        /// Verifica si existe un foro para el evento especificado.
        /// </summary>
        /// <param name="eventoId">Identificador del evento.</param>
        /// <param name="cancellationToken">Token de cancelación.</param>
        /// <returns>True si existe un foro para el evento, false en caso contrario.</returns>
        Task<bool> ExistsByEventoIdAsync(Guid eventoId, CancellationToken cancellationToken = default);
    }
}
