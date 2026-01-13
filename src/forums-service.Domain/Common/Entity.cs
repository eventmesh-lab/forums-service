using System;

namespace forums_service.Domain.Common
{
    /// <summary>
    /// Clase base para todas las entidades del dominio.
    /// Proporciona un identificador único y semántica de igualdad por Id.
    /// </summary>
    public abstract class Entity
    {
        public Guid Id { get; protected set; }

        protected Entity()
        {
            Id = Guid.NewGuid();
        }

        public override bool Equals(object obj)
        {
            if (obj is Entity entity)
            {
                return Id.Equals(entity.Id);
            }

            return false;
        }

        public override int GetHashCode()
        {
            return Id.GetHashCode();
        }
    }
}