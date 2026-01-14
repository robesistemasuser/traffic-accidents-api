# Traffic Accidents API – .NET 8

API REST desarrollada en **.NET 8** para el registro y consulta de siniestros viales.

Este proyecto fue implementado como parte de una **prueba técnica para desarrollador backend senior**, con énfasis en arquitectura, claridad del dominio y buenas prácticas.

La solución aplica **Clean Architecture**, **Domain-Driven Design (DDD)** y **CQRS**, priorizando mantenibilidad, desacoplamiento y facilidad de evolución.

---

## Objetivo

El objetivo principal de la API es:

- Registrar siniestros viales
- Consultarlos aplicando:
  - Filtro por departamento
  - Rango de fechas
  - Combinación de filtros
- Soportar paginación en las consultas
- Mantener una arquitectura testeable y extensible

---

## Arquitectura

La solución sigue el enfoque de **Clean Architecture**, separando responsabilidades por capas:

```
src/
├── TrafficAccidents.Domain
│   └── Modelo de dominio (DDD puro)
├── TrafficAccidents.Application
│   └── Casos de uso y lógica de aplicación (CQRS)
├── TrafficAccidents.Infrastructure
│   └── Persistencia (EF Core, PostgreSQL)
└── TrafficAccidents.Api
    └── API REST, controladores y Swagger
```

### Flujo de dependencias

- API → Application
- API → Infrastructure
- Application → Domain
- Infrastructure → Domain

El **dominio no depende de frameworks ni de infraestructura**.

---

## Decisiones técnicas clave

- Clean Architecture para una separación clara de responsabilidades
- CQRS para diferenciar operaciones de escritura y lectura
- MediatR como mediator entre capas
- Entity Framework Core 8 como ORM
- PostgreSQL como motor de base de datos
- Tipos de siniestro modelados como enum de dominio
- Servicio de lectura separado para consultas optimizadas
- Filtros combinables y paginación
- Manejo global de errores mediante middleware
- Fechas y horas manejadas en UTC usando `DateTimeOffset`
- Docker Compose para facilitar la ejecución local

Las decisiones arquitectónicas se documentan en la carpeta `docs/adr`.

---

## Base de datos

- Motor: **PostgreSQL**
- Tabla principal: `accidents`
- Índices definidos sobre:
  - `Department`
  - `EventDateTime`
- Cambios de esquema gestionados mediante **migraciones de EF Core**

---

## Cómo ejecutar la solución

### 1. Levantar la base de datos

```bash
docker compose up -d
```

### 2. Aplicar migraciones

```bash
dotnet ef database update \
  --project src/TrafficAccidents.Infrastructure \
  --startup-project src/TrafficAccidents.Api
```

### 3. Ejecutar la API

```bash
dotnet run --project src/TrafficAccidents.Api
```

### 4. Acceder a Swagger

```
http://localhost:5049/swagger
```

---

## 🧪 Pruebas

La solución incluye pruebas unitarias enfocadas en:

- Validar invariantes del dominio (DDD)
- Verificar el comportamiento de los casos de uso (CQRS)
- Aislar dependencias mediante test doubles

Las pruebas se ejecutan con:

```bash
dotnet test


## Autor

Prueba técnica desarrollada por Roberto Reales Acevedo
Perfil: Backend Developer (.NET)
