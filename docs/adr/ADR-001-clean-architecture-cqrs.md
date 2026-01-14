# ADR-001: Clean Architecture y CQRS

## Status
Accepted

## Context
La aplicación requiere una separación clara de responsabilidades,
facilidad de testeo y capacidad de evolución.

## Decision
Se adopta Clean Architecture con separación en:
- Domain
- Application
- Infrastructure
- API

Se implementa CQRS separando comandos (write) y queries (read).

## Consequences
### Positivas
- Dominio desacoplado de frameworks
- Casos de uso explícitos
- Mayor mantenibilidad y testabilidad

### Negativas
- Mayor cantidad de archivos
- Curva inicial ligeramente mayor
