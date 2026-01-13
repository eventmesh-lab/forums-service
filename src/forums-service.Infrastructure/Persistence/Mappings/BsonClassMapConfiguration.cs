using System;
using forums_service.Domain.Common;
using forums_service.Domain.Entities;
using forums_service.Domain.Enums;
using forums_service.Domain.ValueObjects;
using MongoDB.Bson;
using MongoDB.Bson.Serialization;
using MongoDB.Bson.Serialization.Conventions;
using MongoDB.Bson.Serialization.IdGenerators;
using MongoDB.Bson.Serialization.Serializers;

namespace forums_service.Infrastructure.Persistence.Mappings
{
    /// <summary>
    /// Configuración centralizada de mapeos BsonClassMap para las entidades del dominio.
    /// Permite mantener el dominio limpio de atributos BSON, siguiendo los principios de Clean Architecture.
    /// </summary>
    public static class BsonClassMapConfiguration
    {
        private static bool _isConfigured = false;
        private static readonly object _lock = new object();

        /// <summary>
        /// Registra todos los mapeos de clases de dominio a documentos MongoDB.
        /// Este método es idempotente y seguro para llamar múltiples veces.
        /// </summary>
        public static void Configure()
        {
            lock (_lock)
            {
                if (_isConfigured) return;

                RegisterConventions();
                RegisterEntityMappings();
                RegisterValueObjectMappings();
                RegisterEnumMappings();

                _isConfigured = true;
            }
        }

        /// <summary>
        /// Registra las convenciones globales para el mapeo de MongoDB.
        /// </summary>
        private static void RegisterConventions()
        {
            var conventionPack = new ConventionPack
            {
                // Usa camelCase para los nombres de los campos en MongoDB
                new CamelCaseElementNameConvention(),
                // Ignora propiedades con valor por defecto para reducir tamaño del documento
                new IgnoreIfDefaultConvention(true),
                // Ignora elementos extra en el documento que no existen en la clase
                new IgnoreExtraElementsConvention(true)
            };

            ConventionRegistry.Register("ForumsServiceConventions", conventionPack, _ => true);
        }

        /// <summary>
        /// Registra los mapeos para las entidades del dominio.
        /// </summary>
        private static void RegisterEntityMappings()
        {
            // Mapeo de la clase base Entity
            if (!BsonClassMap.IsClassMapRegistered(typeof(Entity)))
            {
                BsonClassMap.RegisterClassMap<Entity>(cm =>
                {
                    cm.AutoMap();
                    cm.SetIsRootClass(true);
                    cm.MapIdMember(e => e.Id)
                      .SetIdGenerator(GuidGenerator.Instance)
                      .SetSerializer(new GuidSerializer(BsonType.String));
                });
            }

            // Mapeo de la clase base AggregateRoot
            if (!BsonClassMap.IsClassMapRegistered(typeof(AggregateRoot)))
            {
                BsonClassMap.RegisterClassMap<AggregateRoot>(cm =>
                {
                    cm.AutoMap();
                    // Ignoramos los eventos de dominio en la persistencia (son transitorios)
                    cm.UnmapMember(ar => ar.DomainEvents);
                });
            }

            // Mapeo de Foro (Aggregate Root)
            if (!BsonClassMap.IsClassMapRegistered(typeof(Foro)))
            {
                BsonClassMap.RegisterClassMap<Foro>(cm =>
                {
                    cm.AutoMap();
                    cm.MapMember(f => f.EventoId)
                      .SetSerializer(new GuidSerializer(BsonType.String));
                    cm.MapMember(f => f.Titulo);
                    cm.MapMember(f => f.Descripcion);
                    cm.MapMember(f => f.Estado);
                    cm.MapMember(f => f.FechaCreacion);
                    cm.MapMember(f => f.Configuracion);
                    cm.MapMember(f => f.Hilos);
                    // El constructor sin parámetros es necesario para la deserialización
                    cm.SetIgnoreExtraElements(true);
                });
            }

            // Mapeo de HiloDiscusion
            if (!BsonClassMap.IsClassMapRegistered(typeof(HiloDiscusion)))
            {
                BsonClassMap.RegisterClassMap<HiloDiscusion>(cm =>
                {
                    cm.AutoMap();
                    cm.MapMember(h => h.AutorId)
                      .SetSerializer(new GuidSerializer(BsonType.String));
                    cm.MapMember(h => h.Titulo);
                    cm.MapMember(h => h.Contenido);
                    cm.MapMember(h => h.FechaPublicacion);
                    cm.MapMember(h => h.FechaEdicion);
                    cm.MapMember(h => h.Destacado);
                    cm.MapMember(h => h.Bloqueado);
                    cm.MapMember(h => h.Comentarios);
                    cm.MapMember(h => h.Reacciones);
                    cm.SetIgnoreExtraElements(true);
                });
            }

            // Mapeo de Comentario
            if (!BsonClassMap.IsClassMapRegistered(typeof(Comentario)))
            {
                BsonClassMap.RegisterClassMap<Comentario>(cm =>
                {
                    cm.AutoMap();
                    cm.MapMember(c => c.AutorId)
                      .SetSerializer(new GuidSerializer(BsonType.String));
                    cm.MapMember(c => c.Contenido);
                    cm.MapMember(c => c.FechaPublicacion);
                    cm.MapMember(c => c.FechaEdicion);
                    cm.MapMember(c => c.ComentarioPadreId)
                      .SetSerializer(new NullableSerializer<Guid>(new GuidSerializer(BsonType.String)));
                    cm.MapMember(c => c.Eliminado);
                    cm.MapMember(c => c.Reacciones);
                    cm.SetIgnoreExtraElements(true);
                });
            }
        }

        /// <summary>
        /// Registra los mapeos para los Value Objects del dominio.
        /// </summary>
        private static void RegisterValueObjectMappings()
        {
            // Mapeo de ConfiguracionForo
            if (!BsonClassMap.IsClassMapRegistered(typeof(ConfiguracionForo)))
            {
                BsonClassMap.RegisterClassMap<ConfiguracionForo>(cm =>
                {
                    cm.AutoMap();
                    cm.MapMember(c => c.PermitirComentariosAnonimos);
                    cm.MapMember(c => c.RequiereAprobacion);
                    cm.MapMember(c => c.NotificarNuevosComentarios);
                    cm.MapMember(c => c.MaximoCaracteresComentario);
                    cm.SetIgnoreExtraElements(true);
                });
            }

            // Mapeo de Reaccion
            if (!BsonClassMap.IsClassMapRegistered(typeof(Reaccion)))
            {
                BsonClassMap.RegisterClassMap<Reaccion>(cm =>
                {
                    cm.AutoMap();
                    cm.MapMember(r => r.UsuarioId)
                      .SetSerializer(new GuidSerializer(BsonType.String));
                    cm.MapMember(r => r.Tipo);
                    cm.MapMember(r => r.Fecha);
                    cm.SetIgnoreExtraElements(true);
                });
            }
        }

        /// <summary>
        /// Registra la serialización de enums como strings para mejor legibilidad.
        /// </summary>
        private static void RegisterEnumMappings()
        {
            // Serializar EstadoForo como string
            BsonSerializer.RegisterSerializer(
                typeof(EstadoForo),
                new EnumSerializer<EstadoForo>(BsonType.String));

            // Serializar TipoReaccion como string
            BsonSerializer.RegisterSerializer(
                typeof(TipoReaccion),
                new EnumSerializer<TipoReaccion>(BsonType.String));
        }
    }
}
