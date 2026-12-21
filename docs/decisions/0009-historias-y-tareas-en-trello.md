# Decisión 0009: Historias y tareas en Trello

## Estado

Flujo aprobado y configurado en el tablero [Brainstorm](https://trello.com/b/xIzhgSBb/brainstorm).

## Decisión

- Mantener Trello como tablero activo del workspace y dejar en pausa el piloto de Azure Boards, sin cambiar la configuración de los conectores ni migrar tarjetas.
- Gestionar cada historia en una única tarjeta. Las tareas necesarias son ítems de su checklist, no tarjetas independientes.
- Separar planificación y aprobación de la implementación, y reservar `Testing` para revisar y verificar antes de cerrar. El cierre no es automático.

## Motivo y validación

La tarjeta concentra el alcance, el avance y la evidencia, y permite cerrar la entrega como una unidad sin perder el detalle de las tareas. El procedimiento y la plantilla reutilizable están en [el flujo de trabajo](../workflow.md).

Se verificó en Trello que `Planificación` quedó entre `Por hacer` y `En curso`, y que `Testing` quedó antes de `Hecho`. Se conservó `En espera` como lista auxiliar, sin mover tarjetas.
