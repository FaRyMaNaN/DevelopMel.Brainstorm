# Decisión 0014: especialización full-stack y skills bajo demanda

## Estado

Aceptada para la evolución del workspace; no autoriza cambios de aplicaciones, submódulos, publicación ni cambios de modelo de sesiones abiertas.

## Contexto

El workspace ya dispone de orquestación, planificación, implementación y revisión, además de Tools, una plantilla de API y una aplicación React con componentes y estilos reutilizables. La implementación genérica no expresa con claridad las responsabilidades de backend y de UI/UX. Se necesita frontend senior con identidad visual propia y validación real sin multiplicar especialistas ni copiar guías extensas en cada prompt.

## Decisión

- Conservar los IDs existentes. Los cinco roles son `orchestrator`, `planner`, `implementer`, `frontend-developer` y `reviewer`.
- Especializar `implementer` como Backend Developer de .NET, APIs, EF Core, persistencia, transacciones, Tools y LINQ primero; puede mantener configuración existente dentro de un encargo acotado.
- Crear únicamente `frontend-developer`: React/TypeScript senior, UI/UX, dirección artística, tipografía, identidad propia, responsive, WCAG, componentes, formularios, estados, rendimiento e integración de APIs, sesiones y permisos en UI. No implementa backend ni sustituye autorización de servidor. Ningún agente existente cubría de forma explícita esa responsabilidad; se reutilizan componentes y estilos, no se crea una biblioteca UI.
- Orientar `planner` a arquitectura full-stack, contratos y riesgos. Ampliar la revisión a lo técnico, funcional, visual y seguridad, manteniendo independencia, ausencia de shell/edición y ocho pasos por intervención; si no cubre el alcance, debe declararse incompleta.
- Centralizar reglas comunes en `AGENTS.md` y política detallada en `docs/workflow.md`. Conservar intake completo, seguridad y detector previo al envío de material sensible, autorizaciones Git, pruebas por impacto, flujo Trello y cierre con archivado opcional confirmado.
- Resolver tareas sencillas directamente o con un especialista; medias con plan breve cuando haga falta y revisión selectiva. Los cambios críticos definidos en el flujo exigen siempre plan previo aprobado y revisión independiente. Las fases no exigen un documento separado para cada texto/CSS ni convocar todos los roles. Nuevas decisiones sí requieren aprobación.
- Aprobar dirección para cambios visuales relevantes y usar skills, capturas cuando haya herramientas y refinamiento. Acordar contratos full-stack antes de paralelizar y validar integración después.

## Modelos y permisos

La base rutinaria se actualiza a `openai/gpt-6-luna#medium` por la [decisión 0016](0016-proveedor-openai-para-modelos-del-workspace.md) y permanece fijada explícitamente para los cinco roles en `opencode.json`, sin herencia accidental. Evoluciona la [decisión 0005](0005-modelo-predeterminado-y-escalado.md), cuyo contexto histórico permanece. Se propone escalado por capacidad y bloqueo real en arquitectura, seguridad o diseño relevante, con aprobación por responsabilidad y retorno a la base tras el encargo. El análisis de imágenes requiere visión comprobada.

Los escritores declaran explícitamente permisos simétricos de lectura, edición y shell con confirmación, protección de secretos y Git y prohibición de publicación; no se inventa herencia entre agentes. Se mantiene denegación por defecto de especialistas. Las skills se permiten por ID: planner dispone de `frontend-design` y `developmel-design-system`; frontend de las cinco; reviewer de las cinco con `frontend-design` solo para dirección artística pertinente; backend no necesita skills frontend por defecto. El principal mantiene su disponibilidad general.

Las skills se descubren automáticamente en `.opencode/skills`, sin globs de instrucciones, cuerpos copiados ni duplicación en configuración. Sus IDs son `frontend-design`, `react-best-practices`, `web-design-guidelines`, `visual-qa` y `developmel-design-system`. No amplían permisos ni obligan a usar red.

## Fuentes y reutilización

El catálogo [skills.md](../skills.md) registra detalle, atribución, licencias y validación. Las referencias externas aprobadas son Anthropic `719bc4d770751e89b8937629f83a2f87bcdef070` (Apache-2.0), Vercel agent-skills `18e8440f8e9eebe072fe1617bf19af957e942a97` (MIT declarada en README y React SKILL) y snapshot de guidelines `434b7f91364665f2f733b310ec54809bf8f37937` (MIT en LICENSE). La incorporación de esas fuentes se documenta y valida en el catálogo, no se presume aquí ejecutada.

Backend reutiliza `projects/DevelopMel.Tools` y `templates/DevelopMel.ApiTemplate`. Frontend busca en `projects/DevelopMel.Restauracion.Web/src/components` y `projects/DevelopMel.Restauracion.Web/src/app/globals.css`. Esta decisión no modifica esos proyectos ni añade librerías.

## Consecuencias y validación

La especialización mejora la asignación sin imponer más delegaciones. El coste sigue dependiendo del encargo y proveedor, no se inventan métricas. Skills y permisos estáticos no sustituyen instrucciones de alcance, revisión ni seguridad del sistema operativo.

Se comprueban cinco roles y modelos explícitos, IDs compatibles, permisos exactos de skills, simetría de escritores, límites del revisor y conservación de MCP. La validación efectiva de descubrimiento y carga en OpenCode corresponde al entorno real; una inspección estática no la demuestra.

No se garantiza navegador ni se añade MCP: instalaciones y dependencias requieren aprobación. El principal o frontend aportan capturas al revisor; leer código no permite afirmar navegación, apariencia ni conformidad WCAG. Si faltan herramientas, visión o evidencia, se registra el apartado pendiente. No se ejecutan pruebas de aplicaciones para este cambio de configuración y documentación.
