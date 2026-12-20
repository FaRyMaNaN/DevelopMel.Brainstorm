# Decisión 0004: especialistas de programación y delegación proporcional

## Estado

Aceptada.

## Contexto

El usuario quiere seguir desarrollando `DevelopMel.Tools` y preparar el workspace para futuros proyectos, aprendiendo a separar planificación, implementación y revisión sin convertir cada tarea en una cadena de agentes costosa.

OpenCode ya ofrece `plan` como agente principal, `explore` para buscar contexto y `general` para tareas amplias. `plan` no es un subagente delegable desde el orquestador, `explore` no es un revisor de código y `general` no tiene por sí mismo los contratos específicos que queremos reutilizar. Se mantienen disponibles para los casos en que sean adecuados.

## Decisión

- Incorporar `planner`, `implementer` y `reviewer` como subagentes del workspace, con objetivos, entradas, salidas, límites y criterios de validación propios. El orquestador continúa coordinando y revisando sus resultados.
- Usar el menor número de agentes que aporte valor real. El orquestador resuelve directamente las tareas simples que puede verificar; se delega una o varias responsabilidades cuando el riesgo, la complejidad o el aprendizaje lo justifican.
- Mantener la aprobación del plan antes de ejecutar cambios. Para cambios sensibles o de alto impacto, exigir una revisión distinta de quien implementó y resolver los hallazgos críticos o altos antes de dar el trabajo por terminado.
- Fijar `github-copilot/gpt-6-luna#medium` como modelo predeterminado del workspace para el orquestador y los especialistas. Luna será suficiente para coordinación, implementación y revisión con una buena planificación y contexto.
- Si una planificación concreta es compleja, el orquestador puede proponer un modelo más capaz con justificación y solicitar aprobación antes del cambio; vuelve a Luna al terminarla. Los modelos de implementación y revisión no se elevan sin aprobación separada. Los especialistas heredan el modelo de la sesión que los invoque si no tienen una selección explícita.
- La separación de sesiones no implica por sí sola que los modelos sean distintos ni garantiza una revisión humana.
- Limitar `planner` y `reviewer` a lectura y búsqueda, sin edición ni shell. El orquestador facilita al revisor el plan y el contexto pertinentes, o bien el diff completo y la evidencia real cuando se revisen cambios.
- Acotar la revisión a los cambios de la tarea y el contexto necesario para su impacto directo; no ampliar a trabajo ajeno sin relación. El revisor tiene un límite inicial de ocho pasos por intervención y debe declarar cualquier revisión incompleta. Por defecto se realiza una sola revisión y se justifican las adicionales.
- Permitir al `implementer` editar dentro de la tarea aprobada y solicitar la ejecución de comandos de verificación. Sus reglas de shell piden permiso y bloquean algunos comandos directos de commit, push y publicación; su contrato prohíbe ejecutar esas operaciones. El orquestador conserva la responsabilidad de pedir confirmación explícita antes de cualquier publicación remota.
- Documentar el flujo y la medición agregada en `docs/workflow.md`. No atribuir a una tarea estadísticas de otras sesiones ni presentar importes estimados como facturas.

## Consecuencias y límites

- Los permisos se configuran con una denegación general y excepciones para cada responsabilidad. El acceso directo a archivos `.env` se deniega, salvo ejemplos autorizados, pero eso no constituye una protección completa de secretos frente a búsquedas, contenido de otras rutas o procesos ejecutados por shell. Antes de inspeccionar o delegar contenido potencialmente sensible se necesita una comprobación local o humana que no muestre valores; los detectores pueden fallar.
- El permiso de edición del implementador no se ajusta automáticamente a cada tarea: las rutas autorizadas se indican en el encargo y el orquestador revisa el diff. Tampoco se pueden enumerar todas las formas indirectas de ejecutar Git o publicar. OpenCode no es un sandbox.
- `--auto` puede aprobar permisos que normalmente preguntarían, y las aprobaciones persistentes pueden ampliar el acceso. No se debe depender de una confirmación manual usando `--auto` ni conceder permisos generales innecesarios.
- Una revisión separada y las comprobaciones añaden tiempo y consumo. Se reduce el contexto y se evita duplicar trabajo, sin recortar pruebas o seguridad. Los cambios solo de documentación o configuración no disparan por defecto los tests de la aplicación.
- El límite de pasos no es un límite de tokens y se reinicia con una nueva intervención; nunca convierte una revisión parcial en completa.
- La raíz sigue siendo el workspace; cada proyecto conserva sus propias instrucciones, pruebas y repositorio. Esta decisión no modifica el stack ni el código de `DevelopMel.Tools`.

## Validación

Comprobar el descubrimiento y modo de los tres agentes en el OpenCode instalado; contrastar los permisos efectivos, incluidas denegaciones de edición y shell para los roles de solo lectura; probar una tarea delegada acotada y una revisión independiente; y revisar el diff y los enlaces de la documentación. Declarar cualquier comprobación no realizada.
