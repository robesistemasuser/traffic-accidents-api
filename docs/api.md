# Traffic Accidents API

Documentación funcional de la API REST para el registro y consulta
de siniestros viales.

Base URL (local):
http://localhost:5049

La API expone endpoints para:

- Registrar siniestros viales
- Consultarlos con filtros por departamento y rango de fechas
- Aplicar paginación
- Consultar el catálogo de tipos de siniestro

La documentación interactiva completa se encuentra disponible en Swagger:
http://localhost:5049/swagger

## Pruebas

Se incluyeron pruebas unitarias enfocadas en:

- Entidades de dominio (reglas e invariantes)
- Command handlers principales

No se incluyeron pruebas de integración ni de infraestructura
por restricciones de tiempo, ya que el foco de la prueba es
la arquitectura y el diseño del dominio.

