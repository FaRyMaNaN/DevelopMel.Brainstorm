# Decisión 0012: ficha compacta de arquitectura por proyecto

## Estado

Aceptada.

## Contexto

El intake de proyecto recoge decisiones que las tareas posteriores necesitan reutilizar. Repetir todas las respuestas aumenta el contexto y puede inducir al agente a tratar preguntas abiertas como decisiones acordadas. A la vez, duplicar las guías de componentes crearía fuentes contradictorias.

## Decisión

- Al completar el intake, el agente propone una única ficha compacta por proyecto, en `docs/architecture.md` del proyecto, usando [`../project-architecture-template.md`](../project-architecture-template.md).
- El usuario aprueba la ficha antes de que se use como contexto vigente. La ficha distingue decisiones aprobadas, pendientes y restricciones, y enlaza las fuentes de verdad.
- La ficha resume propósito/usuarios, alcance/criterios, stack/versiones, arquitectura/módulos, dependencias, seguridad/datos y despliegue/infraestructura.
- No contiene secretos ni duplica documentación detallada de componentes.
- Para cada tarea posterior se lee primero la ficha y luego solo la documentación pertinente enlazada. Se reabre el intake únicamente para una decisión nueva o un cambio fundamental y se actualiza la ficha tras aprobarlo.

## Consecuencias

- Se reutiliza el intake existente; la ficha no es otro cuestionario.
- La plantilla del workspace es la referencia para que futuros scaffolds puedan incluir una ficha base sin inventar otra estructura.
- Un elemento pendiente no autoriza implementación ni se convierte en requisito por inferencia.
- Las decisiones durables siguen registrándose en el mecanismo de decisiones del proyecto; la ficha las enlaza en lugar de reemplazarlas.
- La validación del flujo es documental y de escritorio; no requiere crear una aplicación ni ejecutar pruebas de aplicación.
