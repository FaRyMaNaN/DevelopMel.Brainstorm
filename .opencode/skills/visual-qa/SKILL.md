---
name: visual-qa
description: Validación visual proporcional de interfaces, capturas responsive, interacción, accesibilidad y refinamiento. Para frontend y revisiones con evidencia visual.
---

# Visual QA

## Entradas y preparación

Recibe rutas/páginas y alcance, dirección artística aprobada, criterios, estados y roles de prueba, comandos autorizados y evidencia existente. Consulta la ficha del proyecto. Para un retoque localizado no audites toda la aplicación.

1. Identifica herramientas **ya disponibles**: navegador conectado o automatización y binarios instalados en el proyecto. El permiso de shell no concede permiso para instalar Playwright, navegadores, MCP, dependencias ni servicios externos.
2. Usa cuentas y datos de prueba. No muestres cookies, tokens, datos personales ni secretos en capturas, consola o informes. No entres en producción ni ejecutes operaciones destructivas sin autorización.
3. Antes de leer capturas confirma que el modelo tiene visión comprobada. Si no puede ver imágenes, pide al orquestador inspección con visión o revisión humana; no deduzcas su contenido del nombre.
4. El revisor es de solo lectura y no tiene shell: recibe del orquestador/frontend las capturas y resultados. Esta skill **no amplía sus permisos** ni lo convierte en operador de navegador.

## Matriz proporcional

| Cambio | Evidencia mínima pertinente |
| --- | --- |
| Texto o estilo localizado | Zona afectada, legibilidad y estado alterado; una captura si se puede obtener. |
| Componente o formulario | Escritorio y móvil; reposo, foco, carga, error, vacío y éxito según corresponda; teclado y validaciones. |
| Página nueva o rediseño relevante | Dirección aprobada; capturas de escritorio, móvil y anchos intermedios que descubran fallos; estados y temas afectados; recorrido principal y refinamiento. |
| Autenticación o permisos | Además, sesión expirada, roles permitidos y denegados, navegación directa y ausencia de filtraciones; la autorización real se verifica en servidor. |

No uses valores de viewport como garantía universal. Registra los reales; si el proyecto no fija otros, propone 390×844 y 1440×900 como puntos de muestreo y revisa alrededor de sus breakpoints. Añade zoom al 200 %, texto largo y orientación/320 CSS px cuando el riesgo de reflow lo exija. Prueba los temas e idiomas afectados, no todos por rutina.

## Comprobación

- **Visual:** jerarquía, alineación, ritmo/espaciado, tipografía, longitud de línea, contraste, densidad, imágenes, recortes, consistencia de tokens y singularidad acorde al producto. No impongas un gusto ajeno al brief.
- **Responsive:** desbordamientos, apilado, navegación, tablas, modales y cabeceras; contenido y foco no deben quedar ocultos.
- **Interacción y accesibilidad:** semántica y nombres accesibles, teclado y foco visible/retorno al cerrar modal, mensajes anunciados, etiquetas y errores, objetivos táctiles, zoom y movimiento reducido. Las capturas complementan estas pruebas, no las sustituyen.
- **Estados:** carga, vacío, errores de red/validación, éxito, permisos y contenido extremo. Usa los que ejercite el cambio.
- **Técnica:** informa de errores relevantes de consola/red observados; comprueba estabilidad de layout y recursos. No declares una mejora de rendimiento sin una medición comparable.

Carga `web-design-guidelines` si corresponde una revisión de UI o accesibilidad; no dupliques su lista en cada encargo.

## Capturas y refinamiento

Guarda evidencia en la ubicación acordada del proyecto o en el temporal aprobado, nunca versiones automáticamente capturas sensibles. Identifica página, viewport, estado/rol, tema, herramienta y revisión de código probada. En comparaciones conserva condiciones equivalentes; describe qué región inspeccionaste.

Contrasta las capturas con la dirección y criterios. Corrige problemas concretos del alcance y vuelve a comprobar los estados afectados. Por defecto basta una pasada inicial y una corrección focalizada; defectos relevantes, riesgo o petición del usuario justifican más. No cambies snapshots para aceptar un defecto ni detengas controles necesarios por ahorrar un ciclo.

## Salida y límites

Entrega una tabla breve: criterio → evidencia/ruta → resultado (**comprobado**, **fallo**, **no comprobado**), hallazgos con ubicación e impacto, correcciones y riesgo residual. Distingue lectura de código, prueba automática, navegación y evaluación real de imagen.

Si no hay navegador o capturas, realiza la comprobación estática/funcional posible, explica qué apariencia o interacción queda sin comprobar y pide capturas o validación humana. No inventes evidencia ni marques un criterio visual como satisfecho. Un resultado parcial no equivale a conformidad WCAG.
