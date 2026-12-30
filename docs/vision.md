# Visión del laboratorio

## Propósito

Construir una base práctica y reutilizable para aprender a aplicar IA en proyectos de programación: desde la planificación hasta la implementación, verificación, documentación y reutilización de resultados.

El repositorio debe servir tanto para aprender el concepto como para convertirse progresivamente en una biblioteca útil para nuevos proyectos.

## Objetivos

- Comprender qué es un agente de desarrollo y qué lo diferencia de un prompt aislado.
- Aprender a dividir un trabajo complejo en responsabilidades pequeñas y verificables.
- Especializar responsabilidades full-stack de planificación y arquitectura, backend, frontend y revisión, coordinadas por el orquestador; las pruebas y la documentación forman parte de cada entrega, no requieren un agente adicional por defecto.
- Definir cómo se comunican los agentes y qué información debe pasar de uno a otro.
- Crear componentes, plantillas y patrones reutilizables.
- Reducir trabajo duplicado y consumo de tokens reutilizando conocimiento ya validado.
- Aprender a revisar críticamente las respuestas y cambios producidos por la IA.
- Mantener una documentación que permita recuperar el razonamiento, no solo el resultado final.

## Principios de aprendizaje

### 1. Comprender antes de automatizar

No se creará un agente para ocultar una tarea que todavía no entendemos. Primero describiremos manualmente el objetivo, las entradas, las salidas y la forma de comprobar el resultado.

### 2. Una responsabilidad por agente

Un agente debe hacer una cosa principal. Por ejemplo, un agente planificador no debería modificar código y un agente revisor no debería aprobar sus propios cambios.

### 3. La IA propone; el flujo valida

Las respuestas de la IA no se consideran correctas por defecto. Todo resultado debe tener una forma de revisión: una prueba, una comprobación automática, una inspección humana o una combinación de ellas.

### 4. El contexto debe ser explícito

Cada agente debe recibir solo el contexto que necesita, con instrucciones claras sobre restricciones, archivos relevantes y formato de salida. Esto mejora la precisión y evita gastar tokens innecesariamente.

### 5. Registrar el aprendizaje

Cuando una decisión, técnica o agente sea útil, se documentará junto con sus límites y ejemplos de uso. Cuando falle, se registrará el motivo y la corrección aprendida.

### 6. Reutilizar antes de recrear

Antes de implementar algo nuevo se buscará en la biblioteca de componentes, plantillas, workflows y prompts. Lo reutilizable debe ser fácil de encontrar y tener documentación suficiente para usarlo sin reconstruir su contexto.

## Vocabulario inicial

- **Modelo:** sistema de IA que genera respuestas o ejecuta razonamientos a partir de instrucciones y contexto.
- **Agente:** configuración de modelo, instrucciones, herramientas, contexto y límites orientada a una responsabilidad concreta.
- **Workflow:** secuencia de pasos y agentes para completar un objetivo.
- **Componente reutilizable:** código, configuración o patrón validado que puede incorporarse a más de un proyecto.
- **Contexto:** información que se entrega al modelo para que pueda trabajar correctamente.
- **Herramienta:** capacidad externa del agente, como leer archivos, editar código, ejecutar comandos o consultar servicios.
- **Criterio de aceptación:** condición observable que permite decidir si el resultado cumple el objetivo.
- **Handoff:** transferencia explícita de información y resultado entre agentes o fases.

## Primer hito y evolución

El primer hito previsto fue un flujo pequeño y comprensible que permitiera:

1. describir una tarea,
2. convertirla en un plan,
3. revisar el plan con criterios claros,
4. documentar qué se ha aprendido.

El workspace evoluciona hacia cinco roles: `orchestrator`, `planner`, `implementer` (Backend Developer, conserva su ID), `frontend-developer` y `reviewer`. Combina ingeniería .NET con frontend senior React/TypeScript, dirección artística e identidad visual propia, responsive y accesibilidad; no trata la UI como decoración ni confunde permisos visuales con autorización en servidor.

Las skills locales aportan conocimiento reutilizable bajo demanda, no sustituyen reglas comunes ni amplían permisos. Se reutilizan Tools, la plantilla de API y los componentes y estilos frontend existentes antes de crear nuevas bibliotecas. El catálogo está en [skills](skills.md) y la evolución en la [decisión 0014](decisions/0014-especializacion-full-stack-y-skills.md).

La selección de agentes, modelos y comprobaciones es proporcional: tareas sencillas directas o con un especialista; cambios críticos con plan aprobado y revisión independiente; diseño visual relevante con dirección aprobada y evidencia cuando haya herramientas. Los contratos preceden al paralelismo full-stack y la entrega exige validación integrada. La política detallada vive en [workflow](workflow.md), sin multiplicar delegaciones ni rebajar controles.

Identity está validado como componente reutilizable de `DevelopMel.Tools`. Su API consumidora queda como entorno compartido para integrar y probar los futuros módulos. Cada módulo nuevo tendrá su propia tarea y criterios de aceptación.
