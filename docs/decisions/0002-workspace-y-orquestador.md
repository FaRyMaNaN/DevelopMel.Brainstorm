# Decisión 0002: workspace de proyectos y agente principal

## Estado

Aceptada.

## Contexto

El workspace servirá para varios proyectos independientes: backends .NET, frontends con React, Astro, Angular u otros stacks. Cada proyecto puede tener su propio repositorio y no debe confundirse con la raíz de coordinación.

## Decisión

- La raíz de `Brainstorm` es un workspace de documentación, agentes, plantillas y coordinación.
- Las aplicaciones y bibliotecas viven bajo `projects/`.
- El proyecto .NET inicial se denomina `DevelopMel.Tools` y vive en `projects/DevelopMel.Tools`.
- Cada proyecto puede tener su propio `AGENTS.md`, README, configuración y repositorio.
- Se define el agente principal `orchestrator` en `.opencode/agents/orchestrator.md`.
- El agente principal usa `github-copilot/gpt-6.1-terra#max` como modelo preferido.
- Antes de iniciar un proyecto, el agente debe recopilar y confirmar stack, versiones, principios de código, restricciones y alcance.

## Consecuencias

- La raíz no contiene una solución de aplicación.
- Los comandos de cada proyecto deben ejecutarse desde su propia carpeta o indicando su ruta.
- El agente principal necesita preguntar antes de tomar decisiones de stack o actualización de versiones.
- Los futuros agentes especialistas se añadirán de forma independiente y solo cuando tengan una responsabilidad concreta.
