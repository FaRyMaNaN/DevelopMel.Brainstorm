# Laboratorio de desarrollo asistido por IA

Este repositorio es el workspace para aprender, diseñar y probar flujos de desarrollo con agentes de programación y desarrollo asistido por IA.

La intención no es acumular prompts sin más, sino comprender cómo se divide un problema, qué responsabilidad tiene cada agente, cómo se valida su trabajo y cómo se conserva el conocimiento para reutilizarlo en proyectos futuros.

## Por dónde empezar

1. Lee [`docs/vision.md`](docs/vision.md) para conocer el propósito y los objetivos.
2. Consulta [`docs/workflow.md`](docs/workflow.md) para entender el ciclo de trabajo que iremos construyendo.
3. Revisa [`docs/project-intake.md`](docs/project-intake.md) antes de iniciar una aplicación.
4. Revisa `AGENTS.md` antes de hacer cambios en el workspace.

## Iniciar OpenCode con el agente principal

Inicia OpenCode desde la raíz `Brainstorm`, no desde `projects/DevelopMel.Tools`, para que cargue `.opencode/agents/orchestrator.md` y `opencode.json`:

```powershell
cd C:\Users\fario\Documents\ProyectosApp\Brainstorm
opencode
```

También puedes iniciarlo desde cualquier carpeta indicando explícitamente el workspace:

```powershell
opencode C:\Users\fario\Documents\ProyectosApp\Brainstorm
```

Si se inicia desde un proyecto hijo con repositorio Git propio, OpenCode puede tratarlo como un proyecto independiente y no mostrar los agentes definidos en el workspace.

## Workspace y proyectos

La raíz no es una aplicación. Es el espacio de coordinación y contiene:

- `.opencode/agents/`: agentes configurados para OpenCode.
- `docs/`: visión, workflows, criterios y decisiones.
- `projects/`: aplicaciones o bibliotecas independientes, cada una con su propio contexto y repositorio cuando corresponda.

El agente principal se define en `.opencode/agents/orchestrator.md` y usa `github-copilot/gpt-6.1-terra#max` cuando ese modelo está disponible.

El primer proyecto está en `projects/DevelopMel.Tools` y contiene:

- `src/DevelopMel.Tools`: biblioteca .NET de componentes reutilizables de DevelopMel.
- `tests/DevelopMel.Tools.Tests`: pruebas de esos componentes.

El primer componente es `Result<TValue, TError>`, una representación explícita de éxito o error. Es deliberadamente pequeño: nos permitirá aprender el ciclo de diseño, implementación, prueba y documentación sin introducir dependencias innecesarias.

Para verificar la solución:

```powershell
dotnet restore projects/DevelopMel.Tools/DevelopMel.Tools.slnx
dotnet build projects/DevelopMel.Tools/DevelopMel.Tools.slnx --no-restore
dotnet test projects/DevelopMel.Tools/DevelopMel.Tools.slnx --no-build
```

## Estado actual

Estamos en la primera fase de implementación. Hay un workspace, un agente principal, una biblioteca base y un componente reutilizable probado, pero todavía no hay agentes especialistas ni workflows automatizados.
