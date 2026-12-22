# Decisión 0009: Historias y tareas en Trello

## Estado

Flujo aprobado y configurado en el tablero [Brainstorm](https://trello.com/b/xIzhgSBb/brainstorm).

## Decisión

- Mantener Trello como tablero activo del workspace y dejar en pausa el piloto de Azure Boards, sin cambiar la configuración de los conectores ni migrar tarjetas.
- Gestionar cada historia en una única tarjeta. Las tareas necesarias son ítems de su checklist, no tarjetas independientes.
- Separar planificación y aprobación de la implementación, y reservar `Testing` para revisar y verificar antes de cerrar. El cierre no es automático.
- Incorporar `Pendiente de PR` entre `Testing` y `Hecho`, aprobado por el usuario el 2026-12-22: aloja historias verificadas mientras esperan autorización de commit, push y creación de la PR, y hasta completar la publicación autorizada. Aprobar el plan no autoriza estas acciones.
- Mantener `Hecho` para historias con tareas y criterios comprobados, publicación completada y evidencia con enlace a la PR. No esperar al merge; después preguntar por archivar la sesión según la decisión [0010](0010-cierre-y-archivado-de-sesiones.md).

## Motivo y validación

La tarjeta concentra el alcance, el avance y la evidencia, y permite cerrar la entrega como una unidad sin perder el detalle de las tareas. El procedimiento y la plantilla reutilizable están en [el flujo de trabajo](../workflow.md).

Se verificó en Trello que `Planificación` quedó entre `Por hacer` y `En curso`, y que `Testing` quedó antes de `Hecho`. Se conservó `En espera` como lista auxiliar, sin mover tarjetas.

En la ampliación del 2026-12-22 se creó `Pendiente de PR` entre `Testing` y `Hecho` y se trasladó allí US-OBS-03, ya verificada y pendiente de autorización de publicación. No se modificaron las demás listas ni se autorizaron acciones Git por este cambio.
