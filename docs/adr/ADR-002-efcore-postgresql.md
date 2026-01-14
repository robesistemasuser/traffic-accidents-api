# ADR-002: EF Core con PostgreSQL

## Status
Accepted

## Context
Se requiere persistencia relacional, soporte a migraciones
y compatibilidad con .NET 8.

## Decision
Se selecciona:
- Entity Framework Core 8
- PostgreSQL como base de datos

## Consequences
### Positivas
- Migraciones controladas
- Tipos avanzados (UUID, timestamps)
- Amplio soporte en .NET

### Negativas
- EF Core agrega cierta abstracción
- Requiere cuidado en queries complejas
