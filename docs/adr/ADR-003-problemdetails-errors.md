# ADR-003: Manejo de fecha y hora en UTC

## Status
Accepted

## Context
La aplicación puede ser consumida por clientes en distintas zonas horarias.

## Decision
Se utiliza `DateTimeOffset` y formato ISO 8601 en UTC
para representar la fecha y hora de los eventos.

## Consequences
- Evita problemas de zona horaria
- Facilita integración con frontends
- El frontend es responsable de convertir hora local a UTC
