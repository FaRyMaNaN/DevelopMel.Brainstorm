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

El agente principal se define en `.opencode/agents/orchestrator.md`. El modelo predeterminado del workspace es `github-copilot/gpt-6-luna#medium`; solo se propone un modelo más capaz para una planificación compleja y tras pedir aprobación. Como orquestador, delega en los siguientes subagentes de forma proporcional al riesgo y la complejidad de cada tarea, sin usarlos automáticamente en todas las tareas:

- `planner`: diseña planes verificables sin modificar archivos.
- `implementer`: implementa tareas y planes aprobados dentro del alcance autorizado, con las pruebas y la documentación que correspondan.
- `reviewer`: revisa planes o cambios de forma independiente y comunica hallazgos verificables, sin modificarlos.

El flujo de trabajo y la estrategia de uso de tokens se detallan en [`docs/workflow.md`](docs/workflow.md).

El primer proyecto está en `projects/DevelopMel.Tools` y contiene:

- `src/DevelopMel.Tools`: biblioteca .NET de componentes reutilizables de DevelopMel.
- `tests/DevelopMel.Tools.Tests`: pruebas de esos componentes.

La biblioteca contiene `Result<TValue, TError>`, `Authentication` para sesiones JWT y `Authorization` para comprobar permisos de la sesión. La [documentación del proyecto](projects/DevelopMel.Tools/README.md) explica su integración y sus límites.

Para verificar la solución:

```powershell
dotnet restore projects/DevelopMel.Tools/DevelopMel.Tools.slnx
dotnet build projects/DevelopMel.Tools/DevelopMel.Tools.slnx --no-restore
dotnet test projects/DevelopMel.Tools/DevelopMel.Tools.slnx --no-build --filter "FullyQualifiedName~DevelopMel.Tools.Tests.Authorization.PermissionCacheTests"
```

El filtro es un ejemplo para un cambio aislado de la caché: incluye también las pruebas de servicio o integración si el cambio las afecta. No ejecutes toda la batería sin autorización explícita.

## Estado actual

El workspace contiene un agente principal y una biblioteca base con componentes reutilizables y pruebas. Se pueden delegar revisiones acotadas a subagentes durante la ejecución; aún no hay agentes especialistas configurados en el repositorio ni workflows automatizados.
