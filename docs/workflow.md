# Flujo de aprendizaje inicial

Este flujo se utilizará para introducir cada nueva capacidad del laboratorio.

## Fases

1. **Objetivo:** describir el problema en lenguaje claro y definir qué queda fuera.
2. **Contexto:** reunir solo los archivos, decisiones y restricciones necesarios.
3. **Plan:** pedir una propuesta estructurada, sin permitir todavía cambios de código.
4. **Revisión:** comprobar si el plan es completo, ejecutable y coherente con el objetivo.
5. **Ejecución:** permitir cambios únicamente después de aprobar el plan.
6. **Verificación:** revisar el impacto y ejecutar solo las pruebas relacionadas con el comportamiento creado o modificado. En `DevelopMel.Tools`, el orden es `dotnet restore` → `dotnet build DevelopMel.Tools.slnx --no-restore` → `dotnet test DevelopMel.Tools.slnx --no-build --filter "<expresión de impacto>"`. Explicar la selección y sus límites; pedir autorización antes de ejecutar toda la batería.
7. **Aprendizaje:** documentar qué funcionó, qué falló y qué se puede reutilizar.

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

El primer agente que construiremos será un **planificador**, porque permite aprender el ciclo de trabajo sin introducir todavía el riesgo de modificar código automáticamente. Antes de construirlo, usaremos el componente `Result<TValue, TError>` para practicar el ciclo completo de un componente reutilizable.
