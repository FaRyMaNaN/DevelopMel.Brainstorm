# Flujo de aprendizaje y desarrollo

Este flujo sirve para introducir capacidades del laboratorio y desarrollar sus proyectos. El orquestador decide qué fases puede resolver directamente y cuáles conviene delegar.

## Fases

1. **Objetivo:** describir el problema en lenguaje claro y definir qué queda fuera.
2. **Contexto:** reunir solo los archivos, decisiones y restricciones necesarios.
3. **Plan:** preparar una propuesta estructurada, directamente o con `planner`, sin modificar todavía el código.
4. **Revisión del plan:** comprobar si es completo, ejecutable y coherente con el objetivo; recurrir a `reviewer` si una revisión separada aporta valor.
5. **Ejecución:** implementar el alcance autorizado; cuando el riesgo o Trello exijan plan previo, solo después de su aprobación.
6. **Verificación:** revisar el impacto y ejecutar solo las pruebas relacionadas con el comportamiento creado o modificado. En `DevelopMel.Tools`, el orden es `dotnet restore` → `dotnet build DevelopMel.Tools.slnx --no-restore` → `dotnet test DevelopMel.Tools.slnx --no-build --filter "<expresión de impacto>"`. Explicar la selección y sus límites; pedir autorización antes de ejecutar toda la batería.
7. **Aprendizaje:** documentar qué funcionó, qué falló y qué se puede reutilizar.

Para una historia de Trello, el plan detallado y sus tareas viven en la tarjeta. En el chat se da solo un resumen breve y el enlace; se espera allí la aprobación explícita antes de pasar a ejecución.

Para cambios solo de configuración o documentación, revisar el diff y validar su sintaxis o efecto relevante; no ejecutar por defecto los tests de la aplicación.

Estas fases son organizativas: no obligan a convocar todos los especialistas ni a crear un documento de plan separado para cada corrección de texto o CSS. En tareas sencillas basta el alcance acordado y una comprobación proporcional. Las decisiones nuevas o cambios de decisiones requieren aprobación. No se repite el intake en cada tarea: para proyectos nuevos se aplica íntegramente [project-intake.md](project-intake.md); después se usa la ficha aprobada y sus fuentes. La proporcionalidad no modifica las puertas de Trello.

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
| `orchestrator` | Coordinar alcance, aprendizaje, selección de especialistas e integración. | Capacidades del agente principal; aplica las reglas comunes, la autorización Git y el alcance aprobado. |
| `planner` | Arquitectura full-stack, contratos, plan verificable, riesgos y pruebas. | Lectura, búsqueda y skills permitidas; sin edición ni shell. |
| `implementer` | Backend Developer: .NET, APIs, EF Core, persistencia, transacciones, Tools y LINQ; mantenimiento acotado de configuración existente. Conserva su ID. | Edición y búsqueda; shell sujeto a aprobación. No altera el índice ni hace commits, push o publicaciones. |
| `frontend-developer` | React/TypeScript senior, UI/UX, dirección artística, tipografía, identidad propia, responsive, WCAG, componentes, formularios, estados, rendimiento e integración de APIs, sesiones y permisos en UI. No implementa backend. | Edición, búsqueda y skills permitidas; shell para pruebas y capturas autorizadas. Mismos límites de secretos, índice y publicación que backend. |
| `reviewer` | Revisión técnica, funcional, visual y de seguridad del cambio y su impacto directo. | Lectura, búsqueda, imágenes y skills pertinentes; sin edición ni shell. No revisa como independiente su implementación; imágenes solo con visión comprobada. |

La base rutinaria es `github-copilot/gpt-6-luna#medium`, fijada explícitamente en forma expandida en `opencode.json` para los cinco roles y evitar herencia accidental del modelo de quien los invoque. No se cambia el modelo por el mero nombre del rol. Ante arquitectura, seguridad o diseño relevante que requiera más capacidad y un bloqueo real, el orquestador propone el modelo y variante, responsabilidad, alcance, motivo, límites y consecuencias; espera aprobación explícita para esa responsabilidad y vuelve a la base al terminar el encargo. La aprobación para planificar no autoriza cambiar implementación o revisión. Para evaluar imágenes se comprueba previamente que el modelo tiene visión; si no está acreditada, se solicita un modelo apropiado con aprobación o revisión humana, sin afirmar evaluación visual. Los agentes integrados `explore` y `general` no son nuevos roles del workspace; pueden ayudar cuando corresponda, pero `explore` no sustituye una revisión.

La edición de backend y frontend se restringe al alcance por instrucciones y comprobación del orquestador; los permisos estáticos no expresan automáticamente las rutas aprobadas de cada encargo. Ambos escritores declaran explícitamente permisos simétricos de lectura, edición, shell con confirmación y denegaciones de secretos, metadatos Git y publicación; no se presupone herencia entre agentes. Solo frontend añade las skills de su especialidad. Los permisos de OpenCode no son un sandbox: una compilación o prueba puede ejecutar código con los permisos del sistema operativo. No se deben enviar secretos a los agentes.

La shell de ambos escritores solicita permiso, pero `--auto` puede aprobarlo automáticamente y las aprobaciones persistentes pueden ser más amplias de lo esperado. No uses `--auto` ni concedas aprobaciones generales cuando se dependa de la confirmación manual. Las denegaciones de comandos de Git y publicación cubren casos directos, no todas las formas de ejecutar procesos.

Como `reviewer` no tiene shell, para revisar un plan recibe el plan y su contexto pertinente; para revisar cambios, el orquestador le entrega el diff completo del repositorio afectado —cambios preparados, no preparados y archivos nuevos— y los resultados reales de las comprobaciones. El encargo identifica los cambios de la tarea: el revisor solo examina estos y el contexto directamente necesario para comprobar su impacto, sin ampliar la revisión a cambios ajenos o funcionalidades sin relación.

Para revisión visual recibe capturas del principal o de frontend con ruta, tamaño de pantalla, estado y dirección aprobada. Puede leerlas con visión comprobada, pero no navegar ni generar capturas por sí mismo. Leer código no permite afirmar que se ha navegado, contrastado la apariencia o comprobado WCAG. Sin evidencia suficiente marca el apartado visual pendiente, no aprobado.

El revisor tiene un máximo inicial de ocho pasos por intervención. No es un límite de tokens y una nueva intervención reinicia el contador. Si no ha cubierto el alcance o falta evidencia, debe declarar la revisión incompleta. Por defecto se hace una revisión; las adicionales se justifican por el riesgo, la corrección de hallazgos importantes o una petición del usuario, sin omitir controles necesarios.

Antes de que archivos o diffs potencialmente sensibles lleguen al modelo o a un subagente, se requiere una comprobación humana o local que no muestre valores secretos. Los detectores no garantizan la ausencia de secretos: ante hallazgos o incertidumbre relevante, se detiene la inspección y se acuerda una revisión segura sin dar por completa una revisión con evidencia omitida. Una revisión en otra sesión separa responsabilidades, pero no garantiza una opinión independiente del modelo ni reemplaza la revisión humana cuando corresponda.

## Delegación proporcional

- **Sencillas:** resolver directamente o delegar una sola vez al especialista adecuado, sin `planner` ni `reviewer` innecesarios. Validación proporcional, no inexistente.
- **Medias:** plan breve si hace falta aclarar dependencias o alcance y revisión selectiva según el impacto; no convocar roles automáticamente.
- **Críticas:** autenticación, permisos, persistencia, transacciones, arquitectura, refactorización de alto impacto, pérdida de datos o compatibilidad pública requieren siempre plan previo aprobado y revisión independiente de quien implementó. El plan puede prepararlo el principal; no exige por sí solo un agente adicional.
- **Visuales relevantes:** acordar dirección artística, tipografía, identidad, jerarquía, responsive y criterios antes de implementar; aplicar las skills pertinentes, obtener capturas si las herramientas lo permiten y refinar frente a la dirección aprobada. Si no hay herramientas, registrar el bloqueo y las comprobaciones pendientes, sin inventar evidencia.
- **Full-stack:** acordar contratos y responsables antes de paralelizar frontend y backend, y comprobar después el recorrido integrado.

Los hallazgos críticos o altos deben resolverse antes de considerar terminado el cambio. La proporcionalidad no reduce pruebas, controles de seguridad ni las aprobaciones y transiciones obligatorias de Trello.

Cada delegación debe tener un objetivo y contexto mínimos, rutas pertinentes, restricciones, resultado y criterios de aceptación. No se deben repetir búsquedas ni enviar conversaciones completas si bastan los fragmentos necesarios; solo se paralelizan tareas independientes. Un especialista puede usarse en una tarea sencilla para aprender o comprobar su funcionamiento si ese propósito está explícito.

### Contratos y validación full-stack

Antes del trabajo paralelo se acuerdan, según aplique, endpoints y métodos, DTO y tipos/nulabilidad, validación, formato de errores y códigos HTTP, autenticación/sesión, permisos impuestos en servidor, paginación, filtros, ordenación y compatibilidad. Se identifican estados de UI, responsables de cada ruta, dependencias y pruebas de contrato e integración. Si cambia un contrato, el especialista consulta al orquestador; no improvisa una decisión que afecte al otro lado.

Backend reutiliza `DevelopMel.Tools` y `templates/DevelopMel.ApiTemplate`, con LINQ primero y excepciones justificadas. Frontend busca primero en `projects/DevelopMel.Restauracion.Web/src/components` y `projects/DevelopMel.Restauracion.Web/src/app/globals.css`; no se crea una biblioteca UI sin un caso real y aprobación. Ocultar controles o rutas del cliente no sustituye autorización en servidor. La integración se valida con evidencia real de errores, sesiones, permisos y flujos afectados; pruebas aisladas de cada capa no demuestran por sí solas el recorrido completo.

### Skills bajo demanda y evidencia visual

Las skills se descubren automáticamente en `.opencode/skills/`; el catálogo, fuentes, licencias, referencias fijadas y validación se mantienen en [skills.md](skills.md). No se añaden globs de `instructions`, cuerpos de skills ni entradas duplicadas de configuración para cargarlas. Las reglas comunes siguen en `AGENTS.md` y este documento; las skills son conocimiento operativo, no autorización ni sustituto de criterios.

| Rol | Skills permitidas y selección |
| --- | --- |
| `orchestrator` | Disponibilidad general existente; carga solo las pertinentes. |
| `planner` | `frontend-design`, `developmel-design-system` cuando hay dirección o arquitectura frontend. |
| `implementer` | Ninguna skill frontend por defecto. |
| `frontend-developer` | `frontend-design`, `react-best-practices`, `web-design-guidelines`, `visual-qa`, `developmel-design-system`, según el trabajo. |
| `reviewer` | `react-best-practices`, `web-design-guidelines`, `visual-qa`, `developmel-design-system`; `frontend-design` si importa la dirección artística. |

Los especialistas mantienen denegación por defecto y permisos de skill por ID, sin abrir `skill *`. Una skill no amplía herramientas, rutas ni acceso de red. Puede trabajar con fuentes locales: no requiere descargar contenido para cada tarea.

Las herramientas de navegador no están garantizadas; no se incorpora un MCP de navegador ni se instalan navegador o dependencias sin aprobación. Con herramientas disponibles, el principal o frontend ejecuta capturas autorizadas de estados y tamaños pertinentes, contrasta dirección visual, responsive y accesibilidad y refina defectos antes de entregar. Las capturas complementan pruebas funcionales y comprobaciones manuales de teclado, foco, semántica y contraste; no bastan para declarar conformidad WCAG completa. Si falta herramienta, evidencia o visión comprobada, se explicita el límite y se solicita comprobación humana o del principal.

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
