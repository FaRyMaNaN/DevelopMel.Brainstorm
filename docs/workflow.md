# Flujo de aprendizaje y desarrollo

Este flujo sirve para introducir capacidades del laboratorio y desarrollar sus proyectos. El orquestador decide qué fases puede resolver directamente y cuáles conviene delegar.

## Fases

1. **Objetivo:** describir el problema en lenguaje claro y definir qué queda fuera.
2. **Contexto:** reunir solo los archivos, decisiones y restricciones necesarios.
3. **Plan:** preparar una propuesta estructurada, directamente o con `planner`, sin modificar todavía el código.
4. **Revisión del plan:** comprobar si es completo, ejecutable y coherente con el objetivo; recurrir a `reviewer` si una revisión separada aporta valor.
5. **Ejecución:** permitir cambios únicamente después de aprobar el plan.
6. **Verificación:** revisar el impacto y ejecutar solo las pruebas relacionadas con el comportamiento creado o modificado. En `DevelopMel.Tools`, el orden es `dotnet restore` → `dotnet build DevelopMel.Tools.slnx --no-restore` → `dotnet test DevelopMel.Tools.slnx --no-build --filter "<expresión de impacto>"`. Explicar la selección y sus límites; pedir autorización antes de ejecutar toda la batería.
7. **Aprendizaje:** documentar qué funcionó, qué falló y qué se puede reutilizar.

Para una historia de Trello, el plan detallado y sus tareas viven en la tarjeta. En el chat se da solo un resumen breve y el enlace; se espera allí la aprobación explícita antes de pasar a ejecución.

Para cambios solo de configuración o documentación, revisar el diff y validar su sintaxis o efecto relevante; no ejecutar por defecto los tests de la aplicación.

## Ciclo de historias en Trello

Trello es el tablero activo; el piloto de Azure Boards queda en pausa. En los tableros que adopten este flujo, una User Story es una tarjeta y sus tareas necesarias se registran en un checklist `Tareas` de esa misma tarjeta.

| Lista | Regla de transición |
|---|---|
| `Por hacer` | Crea la historia con su objetivo, alcance y criterios de aceptación. |
| `Planificación` | Mueve aquí la historia al empezar el plan. Define las tareas, su orden y cómo se verificará el resultado. Déjala aquí mientras espera la aprobación explícita del usuario; todavía no se implementa. |
| `En curso` | Mueve la historia cuando se apruebe el plan. Ejecuta las tareas acordadas y marca cada una solo cuando su resultado esté comprobado. |
| `Testing` | Mueve la historia al terminar la implementación. Revisa los cambios, ejecuta las comprobaciones pertinentes y contrasta el resultado con los criterios de aceptación. Si hacen falta correcciones del alcance aprobado, vuelve a `En curso`; si cambia el alcance, vuelve a `Planificación` para pedir aprobación. |
| `Pendiente de PR` | Mueve aquí la historia cuando la implementación, la revisión y las comprobaciones hayan terminado satisfactoriamente. Espera la autorización explícita del usuario para commit, push y creación de la PR, indicando archivos, mensaje, remoto, rama y destino de la PR. Aprobar el plan o este estado no autoriza la publicación. Permanece aquí durante la publicación autorizada y si esta falla; registra el bloqueo sin repetir ni forzar operaciones. Si hacen falta correcciones vuelve a `En curso`; si cambia el alcance, a `Planificación`. |
| `Hecho` | Mueve la historia solo cuando el checklist de tareas necesarias esté completo, los criterios de aceptación estén verificados, la publicación autorizada haya terminado y quede un comentario con el enlace a la PR, el resultado, la evidencia y los límites de la verificación. No es necesario esperar al merge. Después pregunta por archivar la sesión según el procedimiento de cierre. |

Si hay un bloqueo, anótalo en la tarjeta y no la cierres. Completar el checklist no cambia el estado automáticamente.

### Cierre de la sesión de una tarea

Cuando la tarea esté terminada y verificada y su PR esté creada, presenta el resumen de cierre con el enlace a la PR, la evidencia y los límites de la verificación. Después pregunta: **«¿Quieres archivar esta sesión?»**. Crear la PR no equivale por sí solo a terminar ni verificar la tarea; no hace falta esperar al merge para formular la pregunta si se cumplen las condiciones anteriores.

Espera confirmación explícita antes de archivar y limita la acción a la sesión de esa tarea. Si el usuario no confirma, mantenla abierta. No archives otras sesiones, borres conversaciones ni alteres la tarjeta, rama o PR como efecto del archivado. Si no puedes archivar con las herramientas disponibles, indícalo y solicita que el usuario lo haga desde su cliente; no declares que se ha archivado sin comprobarlo.

Esta pregunta no autoriza commits, push ni publicaciones: conservan sus confirmaciones independientes. Tampoco autoriza archivar en lote las sesiones antiguas.

La decisión y su motivo están registrados en [la decisión 0010](decisions/0010-cierre-y-archivado-de-sesiones.md).

### Plantilla de tarjeta

- **Título:** resultado que se quiere conseguir.
- **Historia:** Como [usuario], quiero [resultado] para [beneficio].
- **Alcance:** qué incluye y qué queda fuera.
- **Criterios de aceptación:** condiciones observables que deben cumplirse.
- **Plan:** enfoque y comprobaciones previstas; registra la aprobación antes de ejecutar.
- **Checklist `Tareas`:** pasos concretos de implementación, revisión y pruebas aplicables.
- **Publicación:** registrar la autorización explícita de commit, push y PR; mantener la tarjeta en `Pendiente de PR` mientras se espera o se completa.
- **Comentario de cierre:** enlace a la PR, qué se verificó, con qué resultado y qué quedó sin verificar.

## Especialistas de programación

| Agente | Responsabilidad | Herramientas y límites |
| --- | --- | --- |
| `planner` | Proponer un plan verificable, riesgos y pruebas. | Lectura y búsqueda; sin edición ni shell. |
| `implementer` | Implementar el plan aprobado y sus pruebas y documentación. | Edición y búsqueda; shell sujeto a aprobación y a las restricciones configuradas. No hace commits, push ni publicaciones. |
| `reviewer` | Revisar lo modificado y su impacto directo; comunicar hallazgos verificables. | Lectura y búsqueda; sin edición ni shell. No revisa como independiente su propia implementación. |

El modelo predeterminado es `github-copilot/gpt-6-luna#medium` para el orquestador y los especialistas. Luna es suficiente para coordinación, implementación y revisión si la tarea tiene una planificación y un contexto adecuados. Si una planificación concreta es compleja, el orquestador puede proponer un modelo más capaz, explicar por qué y pedir aprobación antes de cambiarlo; tras terminar esa planificación vuelve a Luna. El modelo de implementación o revisión no se cambia sin autorización separada. Los agentes integrados `explore` y `general` siguen disponibles cuando su responsabilidad resulte adecuada; `explore` localiza contexto, pero no sustituye una revisión de código. Los especialistas heredan el modelo de la sesión que los invoque.

La edición del implementador se restringe al alcance de la tarea por instrucciones y revisión del orquestador; los permisos estáticos no pueden expresar automáticamente las rutas aprobadas de cada encargo. Los permisos de OpenCode no son un sandbox: una compilación o prueba puede ejecutar código con los permisos del sistema operativo. No se deben enviar secretos a los agentes.

La shell del implementador solicita permiso, pero `--auto` puede aprobarlo automáticamente y las aprobaciones persistentes pueden ser más amplias de lo esperado. No uses `--auto` ni concedas aprobaciones generales cuando se dependa de la confirmación manual. Las denegaciones de comandos de Git y publicación cubren casos directos, no todas las formas de ejecutar procesos.

Como `reviewer` no tiene shell, para revisar un plan recibe el plan y su contexto pertinente; para revisar cambios, el orquestador le entrega el diff completo del repositorio afectado —cambios preparados, no preparados y archivos nuevos— y los resultados reales de las comprobaciones. El encargo identifica los cambios de la tarea: el revisor solo examina estos y el contexto directamente necesario para comprobar su impacto, sin ampliar la revisión a cambios ajenos o funcionalidades sin relación.

El revisor tiene un máximo inicial de ocho pasos por intervención. No es un límite de tokens y una nueva intervención reinicia el contador. Si no ha cubierto el alcance o falta evidencia, debe declarar la revisión incompleta. Por defecto se hace una revisión; las adicionales se justifican por el riesgo, la corrección de hallazgos importantes o una petición del usuario, sin omitir controles necesarios.

Antes de que archivos o diffs potencialmente sensibles lleguen al modelo o a un subagente, se requiere una comprobación humana o local que no muestre valores secretos. Los detectores no garantizan la ausencia de secretos: ante hallazgos o incertidumbre relevante, se detiene la inspección y se acuerda una revisión segura sin dar por completa una revisión con evidencia omitida. Una revisión en otra sesión separa responsabilidades, pero no garantiza una opinión independiente del modelo ni reemplaza la revisión humana cuando corresponda.

## Delegación proporcional

- **Sin especialistas:** consultas, documentación y cambios acotados de bajo riesgo que el orquestador pueda resolver y verificar directamente.
- **Un especialista:** cuando una responsabilidad concreta aporta valor, por ejemplo `reviewer` para una revisión separada de un cambio sensible implementado por el orquestador.
- **Varios especialistas:** cuando cada encargo aporte una ventaja que justifique su coste, por ejemplo planificación, implementación y revisión separadas para un cambio complejo. No se lanzan automáticamente los tres.

Autenticación, permisos, pérdida de datos y compatibilidad pública requieren una revisión distinta de quien implementó. Los hallazgos críticos o altos deben resolverse antes de considerar terminado el cambio. La proporcionalidad no reduce las pruebas ni los controles de seguridad necesarios.

Cada delegación debe tener un objetivo y contexto mínimos, rutas pertinentes, restricciones, resultado y criterios de aceptación. No se deben repetir búsquedas ni enviar conversaciones completas si bastan los fragmentos necesarios; solo se paralelizan tareas independientes. Un especialista puede usarse en una tarea sencilla para aprender o comprobar su funcionamiento si ese propósito está explícito.

## Consumo y medición

Se puede consultar el consumo agregado del proyecto en el día con:

```powershell
opencode stats --project . --days 0 --cost
```

La salida agrupa las sesiones y subagentes del proyecto durante ese periodo: **no identifica por sí sola el consumo de una tarea concreta**. Una diferencia entre lecturas también puede incluir otras sesiones activas. No atribuyas esos totales a un encargo; si no hay medición específica y completa, indica que el consumo por tarea no está disponible. Los importes mostrados son orientativos, no una factura del proveedor; distingue los tokens de caché si se presentan.

Si se necesita más detalle y OpenCode proporciona los datos, se pueden recopilar las métricas por mensaje del orquestador dentro del intervalo de la tarea y de las sesiones hijas utilizadas, siguiendo la paginación. Indica el momento de corte y cualquier dato ausente; no sumes categorías si no está claro si se solapan. Una medición obtenida antes de responder no incluye la respuesta final.

Medir no exige lanzar agentes adicionales ni ejecutar estadísticas en cada paso. Reduce contexto y llamadas redundantes, pero mantén las comprobaciones exigidas por el riesgo.

## Contrato mínimo de una tarea

Antes de pedir trabajo a un agente, la tarea debe incluir:

- objetivo,
- contexto disponible,
- restricciones,
- resultado esperado,
- criterios de aceptación,
- permisos del agente,
- formato de entrega.

Si falta alguno de estos puntos, el agente debe pedir aclaración o declarar la suposición que está haciendo; no debe rellenar silenciosamente los huecos importantes.

## Contrato mínimo de un agente

Cuando creemos un agente documentaremos:

- nombre y responsabilidad,
- qué problemas resuelve,
- qué problemas no resuelve,
- entradas requeridas,
- formato de salida,
- herramientas que puede utilizar,
- riesgos conocidos,
- validación de su resultado,
- ejemplos de uso.

Las definiciones están en `.opencode/agents/`; los criterios y límites anteriores se aplican además de las instrucciones del proyecto afectado.
