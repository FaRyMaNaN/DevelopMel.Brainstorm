# Decisión 0016: proveedor OpenAI para los modelos del workspace

## Estado

Aceptada por instrucción explícita de la usuaria el 31 de diciembre de 2026.

## Decisión

- Usar `openai/gpt-6-luna#medium` como base rutinaria del workspace.
- Fijar `openai/gpt-6-luna` y la variante `medium` en el agente principal y en los cinco roles de `opencode.json`: `orchestrator`, `planner`, `implementer`, `frontend-developer` y `reviewer`.
- Mantener la política de escalado aprobada: proponerlo solo ante una necesidad de capacidad y un bloqueo real, esperar aprobación por responsabilidad y volver a la base al terminar.
- La configuración no cambia el modelo de sesiones ya abiertas; estas deben reiniciarse o cambiarse expresamente para cargar la nueva referencia.

## Motivo

La referencia activa solicitada para este workspace es el proveedor `openai`. La configuración anterior apuntaba a `github-copilot` y podía fallar por cuota mensual de ese proveedor, impidiendo completar una revisión independiente.

## Validación

Revisar el JSON y comprobar que el modelo predeterminado y los cinco roles especifican `openai/gpt-6-luna#medium`. Esta decisión no afirma que la autenticación o la disponibilidad efectiva del proveedor se hayan probado en una sesión nueva.

## Evolución

Esta decisión actualiza la base de modelo descrita en las decisiones [0005](0005-modelo-predeterminado-y-escalado.md) y [0014](0014-especializacion-full-stack-y-skills.md). Sus referencias anteriores al proveedor conservan el registro histórico.
