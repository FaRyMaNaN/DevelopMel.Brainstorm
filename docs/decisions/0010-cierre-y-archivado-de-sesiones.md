# Decisión 0010: Cierre y archivado de sesiones por tarea

## Estado

Aprobada por el usuario el 2026-12-22.

## Contexto

El trabajo por tarea está acumulando sesiones abiertas. Hace falta recordar su cierre sin perder el control del usuario ni archivar conversaciones que aún estén en uso.

## Decisión

Al terminar y verificar la tarea y una vez creada su PR, preguntar si el usuario quiere archivar la sesión de esa tarea y esperar su confirmación explícita. El procedimiento está en [el flujo de trabajo](../workflow.md#cierre-de-la-sesión-de-una-tarea).

## Consecuencias y validación

- Se reutilizan las instrucciones y el flujo existentes; no se añade un agente, plugin ni automatización.
- El archivado no es automático, no elimina conversaciones y no incluye otras sesiones.
- No sustituye las autorizaciones de Git y publicación ni exige esperar al merge de la PR.
- La regla se valida revisando la coherencia entre `AGENTS.md`, el flujo y esta decisión; su ejecución real se comprobará al cerrar una tarea con PR. Este cambio documental no demuestra que se haya archivado ninguna sesión.
