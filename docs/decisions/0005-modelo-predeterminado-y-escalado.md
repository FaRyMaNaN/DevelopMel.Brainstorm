# Decisión 0005: modelo predeterminado y escalado bajo aprobación

## Estado

Aceptada.

## Decisión

- Usar `github-copilot/gpt-6-luna#medium` como modelo predeterminado del workspace y del agente `orchestrator`.
- Los subagentes `planner`, `implementer` y `reviewer` heredan el modelo de la sesión cuando no se especifica uno distinto. Luna es suficiente si el trabajo está bien planificado y contextualizado.
- Para una planificación concreta compleja, el orquestador puede proponer un modelo más capaz, explicar el alcance y las consecuencias, y esperar la aprobación explícita antes de cambiarlo. Al terminar esa planificación vuelve a Luna.
- No cambiar el modelo de implementación o revisión sin consultar por separado.
- No elegir silenciosamente un modelo superior ni atribuir tokens o costes agregados a una tarea concreta.

## Motivo y consecuencias

El workspace prioriza un consumo justo y medido. El modelo anterior `gpt-6.1-terra#max` era más capaz y de mayor coste de catálogo, pero no necesario para la coordinación cotidiana ni para especialistas con contratos claros. El escalado excepcional conserva la posibilidad de usar más capacidad cuando el diseño lo requiera sin convertirla en el valor por defecto.

El coste real depende del plan y la facturación de GitHub Copilot; los precios del catálogo de OpenCode son orientativos y no sustituyen la factura del proveedor. Los modelos más económicos tampoco garantizan menos tokens si provocan repeticiones.

## Validación

Comprobar el JSON, que OpenCode carga Luna como modelo predeterminado del orquestador y que `planner`, `implementer` y `reviewer` no fijan modelos propios. La política de ofrecer escalado y pedir aprobación queda en el agente principal y en `docs/workflow.md`.
