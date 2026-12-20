# Instrucciones del repositorio

- Este repositorio es un laboratorio de aprendizaje para diseñar flujos de desarrollo asistido por IA y sistemas multiagente.
- La raíz es un workspace de coordinación, no una aplicación; las aplicaciones y bibliotecas independientes deben vivir bajo `projects/`.
- Para utilizar el agente principal del workspace, inicia OpenCode desde `Brainstorm` o pasa explícitamente esa ruta; los repositorios anidados pueden cargar una configuración independiente.
- Antes de crear cualquier commit, pregunta y espera confirmación explícita del usuario; nunca hagas `git commit`, `git push` ni publiques cambios remotos sin esa autorización.
- Antes de crear un proyecto nuevo, el agente principal debe preguntar por el stack, la versión objetivo, las alternativas de versión superior disponibles y los principios de código que se quieren aplicar.
- Una versión superior no se adopta automáticamente: se informa de sus ventajas, riesgos y compatibilidad, y se espera la decisión del usuario.
- La documentación en `docs/` es la fuente de verdad del propósito, el vocabulario y el flujo de trabajo; debe actualizarse cuando cambien las decisiones del proyecto.
- Antes de crear un agente, componente o workflow nuevo, comprueba si existe uno reutilizable y documenta por qué se crea algo nuevo si no existe.
- Cada agente debe tener un objetivo concreto, entradas, salidas, límites, herramientas permitidas y un criterio de validación; no se deben crear agentes genéricos sin responsabilidad definida.
- La solución usa el SDK `10.0.401` disponible localmente y proyectos `net10.0`; no cambies la versión objetivo sin comprobar primero el SDK instalado.
- El proyecto .NET base se llama `DevelopMel.Tools` y está en `projects/DevelopMel.Tools`; sus comandos son `dotnet restore projects/DevelopMel.Tools/DevelopMel.Tools.slnx`, `dotnet build projects/DevelopMel.Tools/DevelopMel.Tools.slnx --no-restore` y `dotnet test projects/DevelopMel.Tools/DevelopMel.Tools.slnx --no-build --filter "<expresión de impacto>"`.
- Ejecuta solo pruebas relacionadas con el comportamiento creado o modificado, incluidas las regresiones existentes que lo ejerciten. No ejecutes toda la batería sin autorización explícita; documenta qué quedó sin verificar.
- La biblioteca reutilizable vive en `projects/DevelopMel.Tools/src/DevelopMel.Tools` y sus pruebas en `projects/DevelopMel.Tools/tests/DevelopMel.Tools.Tests`; los nuevos componentes deben incluir pruebas.
- Las decisiones importantes deben quedar registradas en `docs/decisions/` para que el aprendizaje sea recuperable y no dependa del contexto de una conversación.
