# Skills del workspace

## Descubrimiento y carga

OpenCode V2 descubre automáticamente `.opencode/skills/<id>/SKILL.md`. Al agente se anuncian ID, nombre y descripción de las skills permitidas; el cuerpo se carga mediante `skill` **solo cuando corresponde**. Los archivos de apoyo no se inyectan automáticamente. No se añaden globs a `instructions`, cuerpos a prompts ni rutas redundantes a `opencode.json`.

Las skills son instrucciones y referencias, no herramientas ni una ampliación de permisos. Un encargo no exige cargar todo el catálogo. Se conserva la disponibilidad general del orquestador; los especialistas usan permisos por ID. El flujo y los modelos se rigen por [workflow.md](workflow.md).

| ID | Cuándo cargar | Uso habitual |
| --- | --- | --- |
| `frontend-design` | Página nueva, rediseño o dirección artística relevante. | Frontend; planner o revisor si el ámbito lo necesita. |
| `react-best-practices` | Implementación o revisión React con estado, fetching, renderizado o rendimiento pertinente. | Frontend y revisor; leer solo reglas relacionadas. |
| `web-design-guidelines` | Revisión de UI, interacción o accesibilidad. | Frontend y revisor; snapshot local, no descarga por revisión. |
| `visual-qa` | Evidencia visual, responsive y refinamiento proporcional. | Frontend; revisor recibe capturas y resultados, sin shell. |
| `developmel-design-system` | Antes de diseñar o modificar componentes, temas o convenciones. | Frontend; planner/revisor para reutilización o consistencia. |

Un cambio textual no exige las cinco skills. Ejemplos: corregir un endpoint → `implementer`, sin skills frontend; formulario React → frontend y las referencias pertinentes; portada comercial → dirección acordada, diseño/reutilización y Visual QA; login full-stack → contrato, especialistas necesarios y revisión independiente, incluida seguridad de servidor.

## Procedencia, licencias y versiones fijadas

Las copias de terceros son Markdown local. No se ha ejecutado un instalador ni añadido dependencias, navegadores o MCP. Las URLs de `main` sirven de punto de entrada, **no de actualización automática**.

| Recurso | Revisión de origen | Licencia y evidencia local |
| --- | --- | --- |
| [Anthropic Frontend Design](https://github.com/anthropics/skills/tree/719bc4d770751e89b8937629f83a2f87bcdef070/skills/frontend-design) | `719bc4d770751e89b8937629f83a2f87bcdef070` | Apache-2.0; `frontend-design/LICENSE.txt` conservado. El directorio original contiene skill y licencia; no contiene NOTICE. |
| [Vercel React Best Practices](https://github.com/vercel-labs/agent-skills/tree/18e8440f8e9eebe072fe1617bf19af957e942a97/skills/react-best-practices) | `18e8440f8e9eebe072fe1617bf19af957e942a97` | MIT declarado en su frontmatter y README raíz, conservado como `react-best-practices/UPSTREAM-README.md`. No hay LICENSE independiente en ese árbol upstream; `LICENSE.txt` local documenta esta circunstancia e incluye términos MIT estándar sin inventar un aviso de copyright del autor. |
| [Vercel Web Design Guidelines](https://github.com/vercel-labs/agent-skills/tree/18e8440f8e9eebe072fe1617bf19af957e942a97/skills/web-design-guidelines) | `18e8440f8e9eebe072fe1617bf19af957e942a97` | MIT declarado en el README del repositorio anterior; el snapshot de reglas tiene además licencia MIT de su repositorio de origen. |
| [Snapshot Web Interface Guidelines](https://github.com/vercel-labs/web-interface-guidelines/blob/434b7f91364665f2f733b310ec54809bf8f37937/command.md) | `434b7f91364665f2f733b310ec54809bf8f37937` | `web-design-guidelines/LICENSE`, original con copyright 2025 Vercel Labs; `references/command.md` conservado. |
| `visual-qa`, `developmel-design-system` | Propias del workspace; su revisión la fija Git. | No dependen de paquetes externos ni representan una certificación o biblioteca UI. |

El SHA-256 esperado del snapshot `web-design-guidelines/references/command.md` es `d246b026f4f29b5823a9cc857f9edf3d2507002e055e32040cadeaf3b38e0234`, publicado en el SKILL upstream. Los commits anteriores fijan el contenido restante. Los tres `SKILL.md` externos tienen un aviso de adaptación: se añadieron salvaguardas de integración; en React se alineó el nombre y se sustituyó la referencia compilada por archivos de reglas individuales.

Se conservan las 70 reglas React y su índice `_sections.md`; se omiten el documento compilado redundante, la plantilla para autores y metadatos/README de construcción que no requiere el uso. El README raíz se conserva por la licencia, **no como autorización para instalar otras skills o desplegar**.

Esta revisión comprueba declaraciones y condiciones de uso/redistribución de las fuentes consultadas, no constituye asesoramiento legal ni garantiza derechos sobre recursos que se incorporen después. Toda fuente, imagen, icono o paquete usado en un proyecto necesita su propia comprobación.

## Compatibilidad y dependencias

- OpenCode V2 admite frontmatter y referencias locales. La carga no requiere Node, compilación del catálogo ni acceso a red; los ejemplos son texto, no código ejecutado al cargar.
- React Best Practices mezcla React cliente, SSR/RSC, APIs recientes y Next.js. Hay que comprobar versión, bundler y arquitectura aprobados antes de aplicar una regla; no adoptar Next.js ni React Compiler por defecto.
- SWR, `better-all`, `lru-cache` y SVGO aparecen como ejemplos: **no se instalan** sin necesidad y aprobación. No son dependencias de las skills.
- Frontend Design menciona imágenes, fuentes y movimiento: el brief manda, y esas sugerencias no autorizan generación, descargas, servicios o paquetes.
- Visual QA usa solo herramientas ya disponibles. Si faltan navegador o visión, se solicita evidencia o validación humana y se declara el criterio sin comprobar. Nunca se instala un navegador automáticamente.

## Revisión de contenido y prioridades

Se han revisado los índices, la dirección de diseño, las reglas de interfaz y los ejemplos React de mayor riesgo (autenticación, caché entre peticiones, almacenamiento, hidratación y efectos diferidos), además de comprobar localmente el material descargado sin mostrar posibles secretos. No se ha ejecutado el código de los ejemplos ni certificado individualmente su corrección para todas las versiones.

Las adaptaciones evitan aplicar literalmente recomendaciones incompatibles con:

1. instrucciones de seguridad, alcance y permisos del workspace;
2. ficha, identidad visual y convenciones aprobadas del producto;
3. corrección, accesibilidad y versión real del framework;
4. evidencia y mediciones de la tarea.

Ejemplos: la tipografía editorial inglesa no obliga a usar Title Case en español; un botón nativo no necesita eventos de teclado redundantes; ocultar overflow no corrige una composición rota; caché global de datos privados, autorización desde localStorage o relajar CSP son inaceptables; una auditoría crítica no puede perder garantías por usar `after()`. Los multiplicadores de rendimiento de las referencias no son mediciones nuestras.

El revisor mantiene su formato de gravedad, evidencia, impacto y corrección, y su declaración de revisión incompleta. Ninguna skill puede sustituirlo por un simple «pass» ni afirmar conformidad WCAG por una lista de comprobación.

## Actualización y comprobaciones

1. Seleccionar una revisión fija de cada upstream y comparar solo su ámbito. No actualizar todo el catálogo ni instalar el repositorio completo.
2. Revisar cambios, licencia/avisos, enlaces, compatibilidad, dependencias y contenido potencialmente inseguro. Ante dudas relevantes de licencia o secretos, detener esa incorporación.
3. Conservar licencias y atribuciones; identificar las modificaciones locales. Actualizar los commits y hashes de este documento. No editar silenciosamente las reglas de terceros: si necesitan corrección, anotarla en la adaptación.
4. Verificar JSON, YAML de los agentes/skills, permisos de carga por ID y referencias locales. Comparar los recursos originales con la revisión fijada, teniendo en cuenta únicamente las adaptaciones declaradas.
5. Comprobar descubrimiento y carga real sin arrancar una aplicación ni ejecutar pruebas ajenas. Para cambios de permisos críticos, realizar revisión independiente y declarar las limitaciones de las pruebas.

No se automatiza la sincronización: evita cambios remotos no revisados y consumo de contexto accidental.

### Evidencia de esta incorporación

- OpenCode instalado: `v2.6.6`. Su API `/api/skill`, consultada con `location[directory]` del workspace, descubre los cinco IDs locales.
- La API `/api/agent` carga los cinco perfiles con `github-copilot/gpt-6-luna#medium` y `reviewer.steps = 8`. Se han comprobado JSON, YAML de agentes, listas exactas de skills y equivalencia de los permisos originales; MCP y valores base se mantienen respecto a `HEAD`.
- Se han evaluado localmente 59 casos sobre las reglas efectivamente cargadas: skills permitidas/denegadas, lectura y edición, shell con confirmación, bloqueo de publicación y de delegación de especialistas, y restricciones de planner/reviewer. Es una simulación de coincidencias de reglas, no una prueba de aislamiento del sistema operativo ni de ejecución de comandos prohibidos.
- Frontmatter de las cinco skills validado con el parser YAML ya instalado; no se añadieron dependencias para comprobarlo.
- 74 recursos originales de terceros comparados por SHA-256 con las descargas de las revisiones fijadas, excluyendo los tres `SKILL.md` adaptados y la plantilla omitida. El snapshot de interfaz coincide con el hash publicado y hay 70 reglas React.
- Carga real de `visual-qa` realizada mediante la herramienta `skill`; el cuerpo se obtiene al invocarla, no por incluirlo en los prompts.
- El catálogo del proveedor declara entrada `image` para `github-copilot/gpt-6-luna` y ofrece la variante `medium`. Esto comprueba metadatos de capacidad, no constituye una prueba de calidad visual ni una inspección de capturas.

No se ha cambiado una interfaz en esta tarea: no se han arrancado aplicaciones, realizado un recorrido visual ni ejecutado ejemplos de las referencias. Las capturas, la comprobación responsive y la integración full-stack reales se deben verificar en las tareas que produzcan interfaces; no se dan por superadas por configurar el flujo.

### Estado de la revisión independiente

La revisión independiente completa con `reviewer` encontró un hallazgo alto en el ejemplo de caché entre peticiones: la nota general de seguridad no estaba junto a la regla susceptible de copiarse. El revisor indicó que la caché global mutable, con clave solo por ID, puede exponer datos obsoletos o cruzados entre usuarios/tenants.

Se corrigió `.opencode/skills/react-best-practices/rules/server-cache-lru.md` con advertencia local: particionar por identidades/ámbitos de seguridad, autorizar independientemente cada petición, invalidar cambios y revocaciones, impedir que un cache hit omita la autorización y no usar el ejemplo con datos privados en producción sin garantías verificadas. El revisor hizo una comprobación focalizada de la corrección y confirmó que el hallazgo está **resuelto**, sin defectos residuales directos en el texto añadido. El ejemplo de código inferior conserva deliberadamente una clave simple; queda marcado como ilustrativo y no apto para uso productivo con datos de usuario.

El proveedor `github-copilot` rechazó dos intentos por cuota mensual. Con autorización expresa del usuario, tanto la revisión completa como la revisión focalizada posterior utilizaron `openai/gpt-6-luna#medium` solo para revisar; no se alteró la configuración permanente del workspace. La revisión completa cubrió el diff y los criterios; la focalizada examinó solo la regla de caché corregida.

Las limitaciones siguen siendo: no se ejecutaron ejemplos React ni tests de aplicación, la simulación de permisos no es una prueba de sandbox y no se probó una UI/navegación porque la tarea solo cambia configuración y documentación. Las fuentes upstream conservadas contienen espacios finales intencionales de Markdown/código; por eso la validación del índice usa `git -c core.whitespace=-blank-at-eol diff --cached --check` y no altera los originales. El detector local de secretos no halló coincidencias, sin garantizar ausencia de secretos.

El estado y la evidencia deben comprobarse de nuevo antes de publicar; ninguna revisión ni comprobación autoriza por sí misma commit, push o PR.
