# Domain Model – Traffic Accidents

## Aggregate Root

### Accident

El agregado principal del dominio es `Accident`, que representa un siniestro vial.

#### Propiedades
- **Id**: Identificador único (UUID)
- **EventDateTime**: Fecha y hora del evento (UTC)
- **Department**: Departamento donde ocurrió
- **City**: Ciudad donde ocurrió
- **AccidentType**: Tipo de siniestro (enum)
- **VehiclesInvolved**: Número de vehículos involucrados
- **Victims**: Número de víctimas
- **Description**: Descripción opcional

---

## Value Objects / Enums

### AccidentType
Enum que representa los tipos posibles de siniestro:
- Colision
- Atropello
- Volcamiento
- Choque
- Otro

---

## Invariantes del dominio

- El número de vehículos involucrados debe ser mayor o igual a cero
- El número de víctimas no puede ser negativo
- La fecha del evento es obligatoria
- El tipo de accidente debe pertenecer al enum definido

---

## Decisiones de modelado

- `Accident` se modela como Aggregate Root
- No se utilizan entidades anidadas para mantener el dominio simple
- `AccidentType` se mantiene como enum para evitar sobre-ingeniería
