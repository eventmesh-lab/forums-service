# Guía de uso — Forums Service API

Este documento explica cómo levantar el microservicio y cómo consumir sus endpoints principales.

## 1. Requisitos

- Docker (opcional, recomendado para MongoDB y ejecución completa)
- .NET SDK 8 (si se ejecuta localmente sin contenedor)

## 2. Configuración rápida (Docker)

En el directorio raíz del servicio, levantar la base de datos y la API:

- MongoDB + API en contenedor:
  - `docker compose up -d`

La API queda disponible en:

- Base URL: `http://localhost:8082`
- Swagger UI: `http://localhost:8082/swagger`

> El compose ya configura `MongoDbSettings__ConnectionString` y `MongoDbSettings__DatabaseName`.

## 3. Configuración local (sin Docker)

1) Iniciar MongoDB localmente y actualizar credenciales en [src/forums-service.Api/appsettings.json](../src/forums-service.Api/appsettings.json).

2) Ejecutar la API:

- `dotnet run --project src/forums-service.Api`

URLs típicas en desarrollo:

- `https://localhost:5001`
- `http://localhost:5000`

Swagger UI:

- `https://localhost:5001/swagger`

## 4. Endpoints principales

### 4.1 Crear foro

**POST** `/api/foros`

**Body**

```json
{
  "eventoId": "00000000-0000-0000-0000-000000000001",
  "titulo": "Foro del evento",
  "descripcion": "Espacio para preguntas y respuestas",
  "configuracion": {
    "permitirComentariosAnonimos": false,
    "requiereAprobacion": false,
    "notificarNuevosComentarios": true,
    "maximoCaracteresComentario": 2000
  }
}
```

**Respuesta (201)**

```json
{
  "foroId": "00000000-0000-0000-0000-000000000010"
}
```

### 4.2 Obtener foro por evento

**GET** `/api/foros/evento/{eventoId}`

**Respuesta (200)**

```json
{
  "id": "00000000-0000-0000-0000-000000000010",
  "eventoId": "00000000-0000-0000-0000-000000000001",
  "titulo": "Foro del evento",
  "descripcion": "Espacio para preguntas y respuestas",
  "estado": "Activo",
  "fechaCreacion": "2026-01-15T10:00:00Z",
  "configuracion": {
    "permitirComentariosAnonimos": false,
    "requiereAprobacion": false,
    "notificarNuevosComentarios": true,
    "maximoCaracteresComentario": 2000
  }
}
```

### 4.3 Publicar hilo (ruta dentro de foros)

**POST** `/api/foros/{foroId}/hilos`

**Body**

```json
{
  "autorId": "00000000-0000-0000-0000-000000000101",
  "titulo": "¿Cómo llegar al venue?",
  "contenido": "¿Cuál es la mejor ruta desde el metro?"
}
```

**Respuesta (201)**

```json
{
  "hiloId": "00000000-0000-0000-0000-000000000201"
}
```

### 4.4 Listar hilos por foro

**GET** `/api/foros/{foroId}/hilos`

**Respuesta (200)**

```json
[
  {
    "id": "00000000-0000-0000-0000-000000000201",
    "autorId": "00000000-0000-0000-0000-000000000101",
    "titulo": "¿Cómo llegar al venue?",
    "contenido": "¿Cuál es la mejor ruta desde el metro?",
    "fechaPublicacion": "2026-01-15T10:30:00Z",
    "fechaEdicion": null,
    "destacado": false,
    "bloqueado": false,
    "comentarios": [],
    "reacciones": []
  }
]
```

### 4.5 Publicar hilo (ruta directa)

**POST** `/api/hilos/{foroId}`

**Body**

```json
{
  "foroId": "00000000-0000-0000-0000-000000000010",
  "autorId": "00000000-0000-0000-0000-000000000101",
  "titulo": "¿Cómo llegar al venue?",
  "contenido": "¿Cuál es la mejor ruta desde el metro?"
}
```

**Respuesta (201)**

```json
{
  "hiloId": "00000000-0000-0000-0000-000000000201"
}
```

> El `foroId` del body debe coincidir con el `{foroId}` de la ruta.

### 4.6 Listar hilos por foro (ruta directa)

**GET** `/api/hilos/{foroId}`

**Query params (opcionales)**

- `page` (int)
- `pageSize` (int)
- `ordenar` (`recientes` | `populares` | `destacados`)

**Respuesta (200)**

```json
[
  {
    "id": "00000000-0000-0000-0000-000000000201",
    "autorId": "00000000-0000-0000-0000-000000000101",
    "titulo": "¿Cómo llegar al venue?",
    "contenido": "¿Cuál es la mejor ruta desde el metro?",
    "fechaPublicacion": "2026-01-15T10:30:00Z",
    "fechaEdicion": null,
    "destacado": false,
    "bloqueado": false,
    "comentarios": [],
    "reacciones": []
  }
]
```

### 4.7 Publicar comentario en hilo

**POST** `/api/hilos/{hiloId}/comentarios`

**Body**

```json
{
  "hiloId": "00000000-0000-0000-0000-000000000201",
  "autorId": "00000000-0000-0000-0000-000000000301",
  "contenido": "La mejor opción es tomar la línea 1.",
  "comentarioPadreId": null
}
```

**Respuesta (201)**

```json
{
  "hiloId": "00000000-0000-0000-0000-000000000201",
  "autorId": "00000000-0000-0000-0000-000000000301",
  "contenido": "La mejor opción es tomar la línea 1.",
  "comentarioPadreId": null
}
```

> El `hiloId` del body debe coincidir con el `{hiloId}` de la ruta.

### 4.8 Listar comentarios por hilo

**GET** `/api/hilos/{hiloId}/comentarios`

**Query params (opcionales)**

- `page` (int)
- `pageSize` (int, 1..100)

**Respuesta (200)**

```json
[
  {
    "id": "00000000-0000-0000-0000-000000000401",
    "autorId": "00000000-0000-0000-0000-000000000301",
    "contenido": "La mejor opción es tomar la línea 1.",
    "fechaPublicacion": "2026-01-15T11:00:00Z",
    "fechaEdicion": null,
    "comentarioPadreId": null,
    "eliminado": false
  }
]
```

### 4.9 Eliminar comentario

**DELETE** `/api/hilos/{hiloId}/comentarios/{comentarioId}`

**Body**

```json
{
  "comentarioId": "00000000-0000-0000-0000-000000000401",
  "usuarioId": "00000000-0000-0000-0000-000000000301",
  "razon": "Solicitud del autor"
}
```

**Respuesta (204)** sin contenido.

> El `comentarioId` del body debe coincidir con el `{comentarioId}` de la ruta.

## 5. Ejemplos rápidos (curl)

### Crear foro

```bash
curl -X POST http://localhost:8082/api/foros \
  -H "Content-Type: application/json" \
  -d '{
    "eventoId":"00000000-0000-0000-0000-000000000001",
    "titulo":"Foro del evento",
    "descripcion":"Espacio para preguntas y respuestas",
    "configuracion":{
      "permitirComentariosAnonimos":false,
      "requiereAprobacion":false,
      "notificarNuevosComentarios":true,
      "maximoCaracteresComentario":2000
    }
  }'
```

### Publicar hilo

```bash
curl -X POST http://localhost:8082/api/foros/00000000-0000-0000-0000-000000000010/hilos \
  -H "Content-Type: application/json" \
  -d '{
    "autorId":"00000000-0000-0000-0000-000000000101",
    "titulo":"¿Cómo llegar al venue?",
    "contenido":"¿Cuál es la mejor ruta desde el metro?"
  }'
```

### Publicar comentario

```bash
curl -X POST http://localhost:8082/api/hilos/00000000-0000-0000-0000-000000000201/comentarios \
  -H "Content-Type: application/json" \
  -d '{
    "hiloId":"00000000-0000-0000-0000-000000000201",
    "autorId":"00000000-0000-0000-0000-000000000301",
    "contenido":"La mejor opción es tomar la línea 1.",
    "comentarioPadreId":null
  }'
```

## 6. Notas

- El servicio no aplica autenticación en este proyecto; si se integra en el ecosistema, se recomienda agregar JWT o mTLS.
- Para revisar el modelo de dominio completo, ver [docs/forums-service.md](forums-service.md).
