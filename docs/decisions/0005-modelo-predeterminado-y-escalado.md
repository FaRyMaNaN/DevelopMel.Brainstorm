# Decisión 0005: modelo predeterminado y escalado bajo aprobación

## Estado

Aceptada; evolucionada por la [decisión 0014](0014-especializacion-full-stack-y-skills.md). El contexto y la validación originales se conservan debajo como registro histórico.

## Decisión original

- Usar `github-copilot/gpt-6-luna#medium` como modelo predeterminado del workspace y del agente `orchestrator`.
- Los subagentes `planner`, `implementer` y `reviewer` heredan el modelo de la sesión cuando no se especifica uno distinto. Luna es suficiente si el trabajo está bien planificado y contextualizado.
- Para una planificación concreta compleja, el orquestador puede proponer un modelo más capaz, explicar el alcance y las consecuencias, y esperar la aprobación explícita antes de cambiarlo. Al terminar esa planificación vuelve a Luna.
- No cambiar el modelo de implementación o revisión sin consultar por separado.
- No elegir silenciosamente un modelo superior ni atribuir tokens o costes agregados a una tarea concreta.

## Motivo y consecuencias

El workspace prioriza un consumo justo y medido. El modelo anterior `gpt-6.1-terra#max` era más capaz y de mayor coste de catálogo, pero no necesario para la coordinación cotidiana ni para especialistas con contratos claros. El escalado excepcional conserva la posibilidad de usar más capacidad cuando el diseño lo requiera sin convertirla en el valor por defecto.

El coste real depende del plan y la facturación de GitHub Copilot; los precios del catálogo de OpenCode son orientativos y no sustituyen la factura del proveedor. Los modelos más económicos tampoco garantizan menos tokens si provocan repeticiones.

## Validación original

Comprobar el JSON, que OpenCode carga Luna como modelo predeterminado del orquestador y que `planner`, `implementer` y `reviewer` no fijan modelos propios. La política de ofrecer escalado y pedir aprobación queda en el agente principal y en `docs/workflow.md`.

## Evolución vigente: especialización full-stack

La base rutinaria se actualizó a `openai/gpt-6-luna#medium` mediante la [decisión 0016](0016-proveedor-openai-para-modelos-del-workspace.md), explícita en la forma expandida de `opencode.json` para `orchestrator`, `planner`, `implementer`, `frontend-developer` y `reviewer`. Esta fijación sustituye la herencia implícita original para evitar que un escalado de la sesión principal cambie accidentalmente a todos los especialistas.

El escalado puede proponerse para arquitectura, seguridad o diseño relevante ante una necesidad concreta de capacidad y bloqueo real; no se seleccionan modelos superiores por el nombre del rol. Se explica modelo/variante, responsabilidad, alcance y consecuencias y se espera aprobación explícita. Una autorización no se extiende a otras responsabilidades. Al terminar el encargo se vuelve a la base. Evaluar imágenes exige visión comprobada; si falta, se pide aprobación para un modelo apropiado o revisión humana.

La validación vigente comprueba los cinco modelos explícitos y la conservación de MCP y seguridad; la carga efectiva en OpenCode y la visión se comprueban en el entorno real antes de afirmarlas. La política detallada vive en [workflow](../workflow.md) y no requiere cambiar el modelo de una sesión ya abierta.
