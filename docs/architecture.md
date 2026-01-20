# Arquitectura - Forums Service

## Descripción General

Forums Service implementa **Clean Architecture** combinada con **Domain-Driven Design (DDD)** y el patrón **CQRS (Command Query Responsibility Segregation)**. La arquitectura está dividida en 4 capas principales:

1. **Domain** - Lógica de negocio pura (Entities, Value Objects, Domain Events)
2. **Application** - Casos de uso (Commands, Queries, Handlers, Validadores)
3. **Infrastructure** - Implementaciones concretas (MongoDB, RabbitMQ, HTTP Clients)
4. **Api** - Punto de entrada HTTP (Controllers, Middlewares, Program.cs)

---

## Flujo de Datos

### Request → Response (Flujo típico)

```
┌─────────────┐
│   Cliente   │
│  (HTTP)     │
└──────┬──────┘
       │ POST /api/foros/{id}/hilos
       ▼
┌─────────────────────────────┐
│  1. Controller              │
│  (ForosController)          │
│  - Recibe el request        │
│  - Construye Command/Query  │
│  - Delega a MediatR         │
└──────────┬──────────────────┘
           │
           ▼
┌─────────────────────────────┐
│  2. MediatR Pipeline        │
│  - FluentValidation         │
│    (valida el command)      │
│  - Behaviors (opcional)     │
└──────────┬──────────────────┘
           │
           ▼
┌─────────────────────────────┐
│  3. Command/Query Handler   │
│  (Application Layer)        │
│  - Orquesta la lógica       │
│  - Llama al Repository      │
└──────────┬──────────────────┘
           │
           ▼
┌─────────────────────────────┐
│  4. Domain Layer            │
│  - Crea/Modifica Agregados  │
│  - Valida reglas de negocio │
│  - Emite Domain Events      │
└──────────┬──────────────────┘
           │
           ▼
┌─────────────────────────────┐
│  5. Repository              │
│  (Infrastructure Layer)     │
│  - Persiste en MongoDB      │
│  - Publica eventos a RabbitMQ│
└──────────┬──────────────────┘
           │
           ▼
┌─────────────────────────────┐
│  6. Response                │
│  - Retorna al cliente       │
│  - Código HTTP 201/200/204  │
└─────────────────────────────┘
```

### Ejemplo Concreto: Crear un Hilo de Discusión

1. **Cliente HTTP** → `POST /api/foros/{foroId}/hilos`
2. **ForosController.PublicarHilo()** → Recibe el request, construye `PublicarHiloCommand` y lo envía a MediatR
3. **FluentValidation** → Valida que el `Titulo` tenga entre 3 y 200 caracteres, que el `Contenido` tenga al menos 10 caracteres
4. **PublicarHiloHandler** → Obtiene el `Foro` del repositorio
5. **Foro (Agregado)** → Valida que el foro esté `Activo`, crea un nuevo `HiloDiscusion` y lo agrega a su colección
6. **Domain Event** → Se emite `HiloPublicado` (almacenado en memoria dentro del agregado)
7. **ForoRepository.UpdateAsync()** → Persiste el agregado completo en MongoDB y publica eventos de dominio a RabbitMQ
8. **Response** → Retorna `201 Created` con el ID del nuevo hilo

---

## Dependencias Externas

### 1. Base de Datos: MongoDB

**Conexión:** Configurada en `appsettings.json` bajo `MongoDbSettings`

```json
{
  "MongoDbSettings": {
    "ConnectionString": "mongodb://<username>:<password>@localhost:27017",
    "DatabaseName": "forumsdb"
  }
}
```

**Colecciones:**
- `foros` - Almacena el agregado completo `Foro` con sus `HiloDiscusion` y `Comentario` anidados (patrón de agregado como documento único)

**Clase Responsable:** 
- `MongoDbContext` (Infrastructure/Persistence/MongoDbContext.cs)
- Usa el driver oficial de MongoDB para .NET

### 2. Message Broker: RabbitMQ

**Conexión:** Configurada en `appsettings.json` bajo `RabbitMqSettings`

```json
{
  "RabbitMqSettings": {
    "Host": "localhost",
    "Username": "<username>",
    "Password": "<password>"
  }
}
```

**Eventos que Publica:**
- `ForoCreado` - Cuando se crea un foro
- `HiloPublicado` - Cuando se publica un hilo
- `ComentarioPublicado` - Cuando se publica un comentario

**Eventos que Consume:**
- `EventoPublicado` (desde `events-service`) - Crea automáticamente un foro para el evento
- `EventoFinalizado` (desde `events-service`) - Cierra el foro 7 días después

**Clases Responsables:**
- `RabbitMqProducer` (Infrastructure/Messaging/RabbitMqProducer.cs)
- `EventoPublicadoConsumer` (Infrastructure/Messaging/Consumers/EventoPublicadoConsumer.cs)
- `EventoFinalizadoConsumer` (Infrastructure/Messaging/Consumers/EventoFinalizadoConsumer.cs)

### 3. HTTP Client: Tickets Service

**Conexión:** Configurada en `appsettings.json` bajo `TicketsService`

```json
{
  "TicketsService": {
    "BaseUrl": "http://localhost:5005/"
  }
}
```

**Propósito:** Validar que el autor de un hilo o comentario tiene un ticket confirmado para el evento.

**Clase Responsable:**
- `TicketsService` (Infrastructure/Services/TicketsService.cs)
- Inyectado como `ITicketsService` mediante `HttpClient`

**Nota:** Actualmente esta integración está configurada pero no se está utilizando activamente en los handlers (posible funcionalidad pendiente o deshabilitada).

---

## Modelo de Datos

### Agregado Raíz: Foro

El **Foro** es el agregado raíz que encapsula toda la lógica de negocio relacionada con foros, hilos y comentarios.

```
┌─────────────────────────────────────────┐
│ Foro (AggregateRoot)                    │
├─────────────────────────────────────────┤
│ + Id: Guid                              │
│ + EventoId: Guid                        │
│ + Titulo: string                        │
│ + Descripcion: string                   │
│ + Estado: EstadoForo (enum)             │
│ + FechaCreacion: DateTime               │
│ + Configuracion: ConfiguracionForo (VO) │
│ + Hilos: List<HiloDiscusion>            │
├─────────────────────────────────────────┤
│ + AgregarHilo(HiloDiscusion)            │
│ + Cerrar()                              │
│ + Archivar()                            │
│ + Reactivar()                           │
└─────────────────────────────────────────┘
             │
             │ contiene
             ▼
┌─────────────────────────────────────────┐
│ HiloDiscusion (Entity)                  │
├─────────────────────────────────────────┤
│ + Id: Guid                              │
│ + AutorId: Guid                         │
│ + Titulo: string (3-200 chars)          │
│ + Contenido: string (min 10 chars)      │
│ + FechaPublicacion: DateTime            │
│ + FechaEdicion: DateTime?               │
│ + Destacado: bool                       │
│ + Bloqueado: bool                       │
│ + Comentarios: List<Comentario>         │
│ + Reacciones: List<Reaccion> (VO)       │
├─────────────────────────────────────────┤
│ + AgregarComentario(Comentario)         │
│ + Editar(usuarioId, nuevoContenido)    │
│ + Destacar() / QuitarDestacado()        │
│ + Bloquear() / Desbloquear()            │
└─────────────────────────────────────────┘
             │
             │ contiene
             ▼
┌─────────────────────────────────────────┐
│ Comentario (Entity)                     │
├─────────────────────────────────────────┤
│ + Id: Guid                              │
│ + AutorId: Guid                         │
│ + Contenido: string (min 1 char)        │
│ + FechaPublicacion: DateTime            │
│ + FechaEdicion: DateTime?               │
│ + ComentarioPadreId: Guid? (anidación)  │
│ + Eliminado: bool (soft delete)         │
│ + Reacciones: List<Reaccion> (VO)       │
├─────────────────────────────────────────┤
│ + Editar(usuarioId, nuevoContenido)    │
│ + Eliminar() / Restaurar()              │
│ + AgregarReaccion(Reaccion)             │
└─────────────────────────────────────────┘
```

### Entidades Principales

#### 1. Foro
- **Propósito:** Representa el foro completo de un evento
- **Invariantes:**
  - Un `EventoId` solo puede tener un foro asociado
  - Solo se pueden agregar hilos si el foro está en estado `Activo`
  - Emite evento `ForoCreado` al construirse

#### 2. HiloDiscusion
- **Propósito:** Hilo de conversación iniciado por un usuario
- **Invariantes:**
  - Título entre 3 y 200 caracteres
  - Contenido mínimo de 10 caracteres
  - Solo el autor puede editar (con validación de `AutorId`)
  - No se pueden agregar comentarios si está `Bloqueado`

#### 3. Comentario
- **Propósito:** Respuesta a un hilo o a otro comentario
- **Invariantes:**
  - Contenido mínimo de 1 carácter
  - Soporta anidación mediante `ComentarioPadreId`
  - Eliminación suave (`Eliminado = true`)
  - Solo el autor puede editar

### Value Objects

#### ConfiguracionForo
```csharp
{
  "permitirComentariosAnonimos": bool,
  "requiereAprobacion": bool,
  "notificarNuevosComentarios": bool,
  "maximoCaracteresComentario": int
}
```

#### Reaccion
```csharp
{
  "usuarioId": Guid,
  "tipo": TipoReaccion (MeGusta | MeEncanta | Util | Celebrar),
  "fecha": DateTime
}
```

### Enums

#### EstadoForo
- `Activo` - Foro abierto para publicaciones
- `Cerrado` - Solo lectura, no se permiten nuevas publicaciones
- `Archivado` - Foro archivado tras finalizar el evento

#### TipoReaccion
- `MeGusta`
- `MeEncanta`
- `Util`
- `Celebrar`

---

## Patrón CQRS

El servicio separa las operaciones de **lectura (queries)** y **escritura (commands)** utilizando MediatR:

### Commands (Escritura)
- `CrearForoCommand` → `CrearForoHandler`
- `PublicarHiloCommand` → `PublicarHiloHandler`
- `PublicarComentarioCommand` → `PublicarComentarioHandler`
- `EliminarComentarioCommand` → `EliminarComentarioHandler`

### Queries (Lectura)
- `GetForoByEventoQuery` → `GetForoByEventoHandler`
- `GetHilosByForoQuery` → `GetHilosByForoHandler`
- `GetComentariosByHiloQuery` → `GetComentariosByHiloHandler`

**Ventaja:** Permite optimizar lecturas y escrituras de forma independiente, y facilita la escalabilidad horizontal.

---

## Middleware

### ExceptionHandlingMiddleware

**Ubicación:** `src/forums-service.Api/Middlewares/ExceptionHandlingMiddleware.cs`

**Responsabilidad:** Captura todas las excepciones no controladas y devuelve una respuesta HTTP 500 con el formato:

```json
{
  "message": "An error occurred while processing your request.",
  "details": "Exception message"
}
```

**Problema:** Expone detalles internos de la excepción en producción (ver sección de Deuda Técnica).

---

## Deuda Técnica Detectada

### 1. **Exposición de detalles de excepción en producción** 🔴

**Archivo:** `ExceptionHandlingMiddleware.cs:42`

**Problema:**
```csharp
var result = new
{
    message = "An error occurred while processing your request.",
    details = exception.Message  // ← EXPONE DETALLES INTERNOS
};
```

**Riesgo:** En producción, esto puede revelar información sensible sobre la estructura interna del código, rutas de archivos, nombres de tablas, etc.

**Recomendación:**
```csharp
var result = app.Environment.IsDevelopment()
    ? new { message = "An error occurred.", details = exception.Message }
    : new { message = "An error occurred while processing your request." };
```

---

### 2. **Bugs documentados en los controladores** 🟡

**Archivo:** `ForosController.cs` (líneas 34, 44, 62)

Los comentarios del código mencionan "Bug 1", "Bug 2", "Bug 3":

**Bug 1 (línea 34):**
```csharp
// Bug 1: GetForoByEventoQuery tiene propiedad solo lectura, se debe usar el constructor.
var query = new GetForoByEventoQuery(eventoId);
```
✅ **Ya corregido en el código actual**

**Bug 2 (línea 44):**
```csharp
// Bug 2: PublicarHiloCommand es record con propiedades init; se debe construir con ForoId.
var fixedCommand = command with { ForoId = id };
```
✅ **Ya corregido usando sintaxis `with`**

**Bug 3 (línea 62):**
```csharp
// Bug 3: PublicarComentarioCommand es record con propiedades init; se debe construir con HiloId.
var fixedCommand = command with { HiloId = id };
```
✅ **Ya corregido usando sintaxis `with`**

**Acción Requerida:** Eliminar los comentarios de "Bug X" ya que están resueltos, para evitar confusión.

> **Nota:** La eliminación de estos comentarios del código fuente está fuera del alcance de este PR de documentación, pero se recomienda hacerlo en un PR futuro de limpieza de código.

---

### 3. **Parámetros de paginación ignorados** 🟡

**Archivo:** `ForosController.cs:51` y `HilosController.cs:34`

```csharp
public async Task<IActionResult> GetHilosByForo(
    Guid id, 
    [FromQuery] int page = 1,      // ← Parámetros NO utilizados
    [FromQuery] int pageSize = 10, // ← Parámetros NO utilizados
    [FromQuery] string ordenar = "recientes") // ← Parámetros NO utilizados
{
    var query = new GetHilosByForoQuery(id); // Solo pasa el ID
    var hilos = await _mediator.Send(query);
    return Ok(hilos);
}
```

**Problema:** Los clientes de la API asumen que pueden paginar y ordenar, pero la implementación ignora estos parámetros y devuelve todos los hilos. Esto puede causar problemas de rendimiento con foros grandes.

**Recomendación:**
- Implementar paginación en el Handler correspondiente
- O documentar explícitamente que la paginación no está implementada aún

---

### 4. **Validación de Tickets deshabilitada** 🟠

**Archivo:** `PublicarHiloHandler.cs` y `PublicarComentarioHandler.cs`

El servicio tiene configurado `ITicketsService` pero no se está utilizando para validar que el autor tenga un ticket confirmado.

**Código actual:**
```csharp
public async Task<Guid> Handle(PublicarHiloCommand request, CancellationToken cancellationToken)
{
    // TODO: Validar que el autor tenga ticket confirmado usando _ticketsService
    var foro = await _repository.GetByIdAsync(request.ForoId, cancellationToken);
    // ...
}
```

**Impacto:** Cualquier usuario puede publicar en cualquier foro, incluso sin tener ticket para el evento.

**Recomendación:**
- Implementar la validación de tickets
- O eliminar la dependencia de `ITicketsService` si no se va a usar

---

### 5. **Casting inseguro de colecciones** 🟡

**Archivo:** `Foro.cs:110`, `HiloDiscusion.cs:154`, etc.

```csharp
public void AgregarHilo(HiloDiscusion hilo)
{
    // ...
    ((List<HiloDiscusion>)Hilos).Add(hilo); // ← Casting forzado
}
```

**Problema:** El código expone las colecciones como `IReadOnlyList<T>` pero internamente hace casting a `List<T>` para modificarlas. Esto viola el principio de encapsulación y puede fallar si se cambia la implementación interna.

**Recomendación:**
```csharp
private readonly List<HiloDiscusion> _hilos = new();
public IReadOnlyList<HiloDiscusion> Hilos => _hilos.AsReadOnly();

public void AgregarHilo(HiloDiscusion hilo)
{
    // ...
    _hilos.Add(hilo);
}
```

---

### 6. **Bug: Endpoint con implementación incompleta (no compila)** 🔴

**Archivo:** `ComentariosController.cs:45`

```csharp
[HttpDelete("{id}")]
public async Task<IActionResult> EliminarComentario(Guid id, [FromBody] EliminarComentarioCommand command)
```

**Problema:** Este es un **bug crítico** que impide la compilación del proyecto:
- El tipo `EliminarComentarioCommand` no existe en el proyecto
- Falta implementar el comando, el handler y el validador
- El código actual genera error de compilación: `CS0246: The type or namespace name 'EliminarComentarioCommand' could not be found`

**Impacto:** El proyecto no puede compilarse en su estado actual sin comentar o eliminar este endpoint.

**Prioridad:** 🔴 **Crítica** - Bloquea la compilación y despliegue.

**Acción Requerida:** 
1. Implementar `EliminarComentarioCommand` con su handler completo, O
2. Comentar/eliminar el endpoint hasta que se implemente la funcionalidad

---

## Resumen de Deuda Técnica

| Prioridad | Issue | Archivo | Impacto |
|-----------|-------|---------|---------|
| 🔴 **Crítica** | Bug: Endpoint no implementado (no compila) | `ComentariosController.cs` | Bloquea compilación |
| 🔴 Alta | Exposición de excepciones en producción | `ExceptionHandlingMiddleware.cs` | Seguridad |
| 🟡 Media | Paginación no implementada | `ForosController.cs`, `HilosController.cs` | Performance |
| 🟡 Media | Comentarios de bugs resueltos | `ForosController.cs` | Mantenibilidad |
| 🟡 Media | Casting inseguro de colecciones | `Foro.cs`, `HiloDiscusion.cs`, `Comentario.cs` | Encapsulación |
| 🟠 Media-Baja | Validación de Tickets deshabilitada | `PublicarHiloHandler.cs` | Lógica de negocio |

---

## Conclusión

Forums Service es un microservicio bien estructurado que sigue buenas prácticas de arquitectura (Clean Architecture, DDD, CQRS). Sin embargo, tiene algunas áreas de mejora identificadas en la sección de Deuda Técnica que deberían abordarse antes de un despliegue a producción, especialmente la exposición de detalles de excepción y la implementación de paginación.
