# API - Forums Service

## Descripción

Este documento describe el **contrato de interfaz HTTP** del microservicio Forums Service. Todos los endpoints siguen el estilo **REST** y devuelven respuestas en formato **JSON**.

**Base URL (Docker):** `http://localhost:8082`  
**Base URL (Local):** `https://localhost:5001`  
**Swagger UI:** `{baseUrl}/swagger`

---

## Índice de Endpoints

### Foros
- [POST /api/foros](#post-apiforos) - Crear un foro
- [GET /api/foros/evento/{eventoId}](#get-apiforoseventoeventoid) - Obtener foro por evento

### Hilos (dentro de Foros)
- [POST /api/foros/{id}/hilos](#post-apiforosidhi los) - Publicar hilo en un foro
- [GET /api/foros/{id}/hilos](#get-apiforosidhi los) - Listar hilos de un foro
- [POST /api/foros/{id}/comentarios](#post-apiforosidcomentarios) - Publicar comentario (shortcut desde foro)

### Hilos (ruta directa)
- [POST /api/hilos/{id}](#post-apihilosid) - Publicar hilo (ruta alternativa)
- [GET /api/hilos/{id}](#get-apihilosid) - Listar hilos (ruta alternativa)

### Comentarios
- [POST /api/hilos/{hiloId}/comentarios](#post-apihiloshiloidcomentarios) - Publicar comentario en un hilo
- [GET /api/hilos/{hiloId}/comentarios](#get-apihiloshiloidcomentarios) - Listar comentarios de un hilo
- ~~[DELETE /api/hilos/{hiloId}/comentarios/{id}](#delete-apihiloshiloidcomentariosid)~~ - **NO IMPLEMENTADO** (código no compila)

---

## Endpoints Detallados

### POST /api/foros

Crea un nuevo foro para un evento.

**Request Body:**
```json
{
  "eventoId": "00000000-0000-0000-0000-000000000001",
  "titulo": "Foro del evento Tech Summit 2026",
  "descripcion": "Espacio para preguntas, networking y discusiones sobre el evento",
  "configuracion": {
    "permitirComentariosAnonimos": false,
    "requiereAprobacion": false,
    "notificarNuevosComentarios": true,
    "maximoCaracteresComentario": 2000
  }
}
```

**Validaciones:**
- `eventoId`: Requerido, no puede ser `Guid.Empty`
- `titulo`: Requerido, no puede estar vacío
- `descripcion`: Requerida, no puede estar vacía
- `configuracion.maximoCaracteresComentario`: No puede ser negativo

**Response: 201 Created**
```json
{
  "foroId": "3fa85f64-5717-4562-b3fc-2c963f66afa6"
}
```

**Errors:**
- `400 Bad Request` - Validación fallida
- `409 Conflict` - Ya existe un foro para ese evento
- `500 Internal Server Error` - Error inesperado

---

### GET /api/foros/evento/{eventoId}

Obtiene el foro asociado a un evento específico.

**Path Parameters:**
- `eventoId` (Guid) - ID del evento

**Response: 200 OK**
```json
{
  "id": "3fa85f64-5717-4562-b3fc-2c963f66afa6",
  "eventoId": "00000000-0000-0000-0000-000000000001",
  "titulo": "Foro del evento Tech Summit 2026",
  "descripcion": "Espacio para preguntas, networking y discusiones sobre el evento",
  "estado": "Activo",
  "fechaCreacion": "2026-01-15T10:00:00Z",
  "configuracion": {
    "permitirComentariosAnonimos": false,
    "requiereAprobacion": false,
    "notificarNuevosComentarios": true,
    "maximoCaracteresComentario": 2000
  },
  "hilos": []
}
```

**Errors:**
- `404 Not Found` - No existe foro para ese evento
- `500 Internal Server Error` - Error inesperado

---

### POST /api/foros/{id}/hilos

Publica un nuevo hilo de discusión en un foro.

**Path Parameters:**
- `id` (Guid) - ID del foro

**Request Body:**
```json
{
  "autorId": "a1b2c3d4-5678-90ab-cdef-1234567890ab",
  "titulo": "¿Cómo llegar al venue desde el aeropuerto?",
  "contenido": "Hola a todos, es mi primera vez en la ciudad. ¿Alguien me puede recomendar la mejor forma de llegar al venue desde el aeropuerto internacional? ¿Hay shuttle del evento o es mejor tomar taxi/Uber?"
}
```

**Validaciones:**
- `autorId`: Requerido, no puede ser `Guid.Empty`
- `titulo`: Entre 3 y 200 caracteres
- `contenido`: Mínimo 10 caracteres
- El foro debe estar en estado `Activo`

**Response: 201 Created**
```json
{
  "hiloId": "7b8c9d0e-1234-5678-90ab-cdef12345678"
}
```

**Errors:**
- `400 Bad Request` - Validación fallida
- `404 Not Found` - Foro no encontrado
- `409 Conflict` - Foro no está activo
- `500 Internal Server Error` - Error inesperado

---

### GET /api/foros/{id}/hilos

Lista los hilos de discusión de un foro.

**Path Parameters:**
- `id` (Guid) - ID del foro

**Query Parameters:**
- `page` (int, default: 1) - Número de página **[NO IMPLEMENTADO]**
- `pageSize` (int, default: 10) - Tamaño de página **[NO IMPLEMENTADO]**

> ⚠️ **NOTA:** Los parámetros de paginación están definidos pero no implementados. La API devuelve todos los hilos del foro.

**Response: 200 OK**
```json
[
  {
    "id": "7b8c9d0e-1234-5678-90ab-cdef12345678",
    "autorId": "a1b2c3d4-5678-90ab-cdef-1234567890ab",
    "titulo": "¿Cómo llegar al venue desde el aeropuerto?",
    "contenido": "Hola a todos, es mi primera vez en la ciudad...",
    "fechaPublicacion": "2026-01-15T10:30:00Z",
    "fechaEdicion": null,
    "destacado": false,
    "bloqueado": false,
    "comentarios": [],
    "reacciones": []
  },
  {
    "id": "8c9d0e1f-2345-6789-0abc-def123456789",
    "autorId": "b2c3d4e5-6789-0abc-def1-23456789abcd",
    "titulo": "¿Habrá coffee break entre sesiones?",
    "contenido": "Me gustaría saber si habrá coffee break entre las charlas...",
    "fechaPublicacion": "2026-01-15T11:00:00Z",
    "fechaEdicion": null,
    "destacado": true,
    "bloqueado": false,
    "comentarios": [
      {
        "id": "9d0e1f2a-3456-789a-bcde-f123456789ab",
        "autorId": "c3d4e5f6-789a-bcde-f123-456789abcdef",
        "contenido": "Sí, habrá coffee break de 15 minutos entre cada sesión.",
        "fechaPublicacion": "2026-01-15T11:15:00Z",
        "fechaEdicion": null,
        "comentarioPadreId": null,
        "eliminado": false,
        "reacciones": [
          {
            "usuarioId": "a1b2c3d4-5678-90ab-cdef-1234567890ab",
            "tipo": "Util",
            "fecha": "2026-01-15T11:20:00Z"
          }
        ]
      }
    ],
    "reacciones": []
  }
]
```

**Errors:**
- `404 Not Found` - Foro no encontrado
- `500 Internal Server Error` - Error inesperado

---

### POST /api/foros/{id}/comentarios

Publica un comentario directamente desde el contexto del foro. Esta es una ruta de conveniencia que internamente construye el comando para publicar en un hilo.

**Path Parameters:**
- `id` (Guid) - ID del foro (internamente se usa como `hiloId`)

**Request Body:**
```json
{
  "autorId": "c3d4e5f6-789a-bcde-f123-456789abcdef",
  "contenido": "Gracias por la información, muy útil!",
  "comentarioPadreId": null
}
```

**Response: 201 Created**
```json
{
  "hiloId": "7b8c9d0e-1234-5678-90ab-cdef12345678",
  "autorId": "c3d4e5f6-789a-bcde-f123-456789abcdef",
  "contenido": "Gracias por la información, muy útil!",
  "comentarioPadreId": null
}
```

---

### POST /api/hilos/{id}

Publica un hilo (ruta alternativa). Requiere que el `foroId` del body coincida con el `id` de la ruta.

**Path Parameters:**
- `id` (Guid) - ID del foro

**Request Body:**
```json
{
  "foroId": "3fa85f64-5717-4562-b3fc-2c963f66afa6",
  "autorId": "a1b2c3d4-5678-90ab-cdef-1234567890ab",
  "titulo": "¿Dress code para el evento?",
  "contenido": "¿El evento tiene algún código de vestimenta específico o es casual?"
}
```

**Validaciones:**
- El `foroId` del body debe coincidir con el `id` de la URL

**Response: 201 Created**
```json
{
  "hiloId": "e1f2a3b4-5678-90cd-ef12-3456789abcde"
}
```

**Errors:**
- `400 Bad Request` - El ID del foro no coincide
- `404 Not Found` - Foro no encontrado
- `500 Internal Server Error` - Error inesperado

---

### GET /api/hilos/{id}

Lista los hilos de un foro (ruta alternativa).

**Path Parameters:**
- `id` (Guid) - ID del foro

**Query Parameters:**
- `page` (int, default: 1) - Número de página **[NO IMPLEMENTADO]**
- `pageSize` (int, default: 10) - Tamaño de página **[NO IMPLEMENTADO]**
- `ordenar` (string, default: "recientes") - Ordenamiento: `recientes`, `populares`, `destacados` **[NO IMPLEMENTADO]**

> ⚠️ **NOTA:** Los parámetros están definidos pero no implementados.

**Response:** Igual que `GET /api/foros/{id}/hilos`

---

### POST /api/hilos/{hiloId}/comentarios

Publica un comentario en un hilo de discusión.

**Path Parameters:**
- `hiloId` (Guid) - ID del hilo

**Request Body:**
```json
{
  "hiloId": "7b8c9d0e-1234-5678-90ab-cdef12345678",
  "autorId": "c3d4e5f6-789a-bcde-f123-456789abcdef",
  "contenido": "Yo tomé Uber y me costó aproximadamente $25 USD. El tráfico es ligero a las 8am.",
  "comentarioPadreId": null
}
```

**Para responder a otro comentario:**
```json
{
  "hiloId": "7b8c9d0e-1234-5678-90ab-cdef12345678",
  "autorId": "d4e5f6a7-89ab-cdef-1234-56789abcdef0",
  "contenido": "¿Y en la tarde? ¿El tráfico es igual?",
  "comentarioPadreId": "9d0e1f2a-3456-789a-bcde-f123456789ab"
}
```

**Validaciones:**
- `hiloId` del body debe coincidir con el `hiloId` de la URL
- `autorId`: Requerido, no puede ser `Guid.Empty`
- `contenido`: Mínimo 1 carácter
- El hilo no debe estar bloqueado

**Response: 201 Created**
```json
{
  "hiloId": "7b8c9d0e-1234-5678-90ab-cdef12345678",
  "autorId": "c3d4e5f6-789a-bcde-f123-456789abcdef",
  "contenido": "Yo tomé Uber y me costó aproximadamente $25 USD. El tráfico es ligero a las 8am.",
  "comentarioPadreId": null
}
```

**Errors:**
- `400 Bad Request` - El ID del hilo no coincide o validación fallida
- `404 Not Found` - Hilo no encontrado
- `409 Conflict` - Hilo bloqueado
- `500 Internal Server Error` - Error inesperado

---

### GET /api/hilos/{hiloId}/comentarios

Lista los comentarios de un hilo con paginación.

**Path Parameters:**
- `hiloId` (Guid) - ID del hilo

**Query Parameters:**
- `page` (int, default: 1, min: 1) - Número de página
- `pageSize` (int, default: 10, min: 1, max: 100) - Tamaño de página

> ✅ **Paginación implementada correctamente en este endpoint**

**Response: 200 OK**
```json
[
  {
    "id": "9d0e1f2a-3456-789a-bcde-f123456789ab",
    "autorId": "c3d4e5f6-789a-bcde-f123-456789abcdef",
    "contenido": "Yo tomé Uber y me costó aproximadamente $25 USD. El tráfico es ligero a las 8am.",
    "fechaPublicacion": "2026-01-15T10:45:00Z",
    "fechaEdicion": null,
    "comentarioPadreId": null,
    "eliminado": false,
    "reacciones": [
      {
        "usuarioId": "a1b2c3d4-5678-90ab-cdef-1234567890ab",
        "tipo": "Util",
        "fecha": "2026-01-15T11:00:00Z"
      }
    ]
  },
  {
    "id": "0e1f2a3b-4567-89ab-cdef-123456789abc",
    "autorId": "d4e5f6a7-89ab-cdef-1234-56789abcdef0",
    "contenido": "¿Y en la tarde? ¿El tráfico es igual?",
    "fechaPublicacion": "2026-01-15T11:30:00Z",
    "fechaEdicion": null,
    "comentarioPadreId": "9d0e1f2a-3456-789a-bcde-f123456789ab",
    "eliminado": false,
    "reacciones": []
  }
]
```

**Errors:**
- `404 Not Found` - Hilo no encontrado
- `500 Internal Server Error` - Error inesperado

---

### DELETE /api/hilos/{hiloId}/comentarios/{id}

⚠️ **ENDPOINT NO IMPLEMENTADO** - Este endpoint está definido en el código pero **no funciona** porque falta la implementación de `EliminarComentarioCommand`. El código actual no compila.

**Estado:** Funcionalidad pendiente de implementación.

**Diseño Esperado (cuando se implemente):**

Elimina un comentario (soft delete). Solo el autor del comentario puede eliminarlo.

**Path Parameters:**
- `hiloId` (Guid) - ID del hilo
- `id` (Guid) - ID del comentario

**Request Body Esperado:**
```json
{
  "comentarioId": "9d0e1f2a-3456-789a-bcde-f123456789ab",
  "usuarioId": "c3d4e5f6-789a-bcde-f123-456789abcdef",
  "razon": "Contenido duplicado"
}
```

**Response Esperado: 204 No Content**

(Sin cuerpo de respuesta)

**Errors Esperados:**
- `400 Bad Request` - El ID del comentario no coincide
- `403 Forbidden` - Usuario no autorizado para eliminar
- `404 Not Found` - Comentario no encontrado
- `500 Internal Server Error` - Error inesperado

**Nota:** Para usar este endpoint, primero debe implementarse:
1. `Application/Commands/EliminarComentario/EliminarComentarioCommand.cs`
2. `Application/Commands/EliminarComentario/EliminarComentarioHandler.cs`
3. `Application/Commands/EliminarComentario/EliminarComentarioValidator.cs` (opcional)

---

## Ejemplo Completo: Flujo de Creación

### 1. Crear un foro para un evento

```bash
curl -X POST http://localhost:8082/api/foros \
  -H "Content-Type: application/json" \
  -d '{
    "eventoId": "550e8400-e29b-41d4-a716-446655440001",
    "titulo": "Foro Tech Summit 2026",
    "descripcion": "Espacio para networking y preguntas",
    "configuracion": {
      "permitirComentariosAnonimos": false,
      "requiereAprobacion": false,
      "notificarNuevosComentarios": true,
      "maximoCaracteresComentario": 2000
    }
  }'
```

**Response:**
```json
{
  "foroId": "3fa85f64-5717-4562-b3fc-2c963f66afa6"
}
```

---

### 2. Publicar un hilo en el foro

```bash
curl -X POST http://localhost:8082/api/foros/3fa85f64-5717-4562-b3fc-2c963f66afa6/hilos \
  -H "Content-Type: application/json" \
  -d '{
    "autorId": "a1b2c3d4-5678-90ab-cdef-1234567890ab",
    "titulo": "¿Cómo llegar al venue?",
    "contenido": "Hola, es mi primera vez en la ciudad. ¿Alguien tiene recomendaciones de transporte desde el aeropuerto? Gracias de antemano."
  }'
```

**Response:**
```json
{
  "hiloId": "7b8c9d0e-1234-5678-90ab-cdef12345678"
}
```

---

### 3. Publicar un comentario en el hilo

```bash
curl -X POST http://localhost:8082/api/hilos/7b8c9d0e-1234-5678-90ab-cdef12345678/comentarios \
  -H "Content-Type: application/json" \
  -d '{
    "hiloId": "7b8c9d0e-1234-5678-90ab-cdef12345678",
    "autorId": "c3d4e5f6-789a-bcde-f123-456789abcdef",
    "contenido": "Te recomiendo tomar Uber, es económico y confiable. Aproximadamente $25 USD y 30 minutos de viaje.",
    "comentarioPadreId": null
  }'
```

**Response:**
```json
{
  "hiloId": "7b8c9d0e-1234-5678-90ab-cdef12345678",
  "autorId": "c3d4e5f6-789a-bcde-f123-456789abcdef",
  "contenido": "Te recomiendo tomar Uber, es económico y confiable. Aproximadamente $25 USD y 30 minutos de viaje.",
  "comentarioPadreId": null
}
```

---

### 4. Listar comentarios del hilo

```bash
curl -X GET "http://localhost:8082/api/hilos/7b8c9d0e-1234-5678-90ab-cdef12345678/comentarios?page=1&pageSize=10"
```

**Response:**
```json
[
  {
    "id": "9d0e1f2a-3456-789a-bcde-f123456789ab",
    "autorId": "c3d4e5f6-789a-bcde-f123-456789abcdef",
    "contenido": "Te recomiendo tomar Uber, es económico y confiable. Aproximadamente $25 USD y 30 minutos de viaje.",
    "fechaPublicacion": "2026-01-15T12:00:00Z",
    "fechaEdicion": null,
    "comentarioPadreId": null,
    "eliminado": false,
    "reacciones": []
  }
]
```

---

## Códigos de Estado HTTP

| Código | Significado | Uso |
|--------|-------------|-----|
| 200 OK | Solicitud exitosa | GET endpoints |
| 201 Created | Recurso creado exitosamente | POST endpoints |
| 204 No Content | Eliminación exitosa | DELETE endpoints |
| 400 Bad Request | Datos de entrada inválidos | Validación fallida |
| 403 Forbidden | No autorizado | Usuario sin permisos |
| 404 Not Found | Recurso no encontrado | ID inválido |
| 409 Conflict | Conflicto de estado | Foro cerrado, duplicados, etc. |
| 500 Internal Server Error | Error del servidor | Excepciones no controladas |

---

## Notas Importantes

1. **Autenticación/Autorización:** Este servicio no implementa autenticación. En producción, se recomienda añadir JWT o mTLS.

2. **Paginación:** Solo está implementada en `GET /api/hilos/{hiloId}/comentarios`. Los demás endpoints de listado ignoran los parámetros de paginación.

3. **Validación de Tickets:** Aunque el código tiene configurado `ITicketsService`, la validación de que un usuario tenga ticket para el evento no está activa.

4. **CORS:** No configurado. Si se consume desde un frontend en otro dominio, se debe habilitar CORS en `Program.cs`.

5. **Rate Limiting:** No implementado. Se recomienda añadir rate limiting para producción.

---

## Swagger / OpenAPI

El servicio expone documentación interactiva en Swagger UI:

- **Docker:** http://localhost:8082/swagger
- **Local:** https://localhost:5001/swagger

Desde Swagger puedes:
- Ver todos los endpoints disponibles
- Probar las APIs directamente desde el navegador
- Ver los esquemas de request/response
- Descargar la especificación OpenAPI en JSON/YAML
