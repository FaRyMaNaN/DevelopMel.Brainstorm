# Decisión 0011: Idioma de comentarios, esquemas y mensajes propios

## Estado

Aprobada por el usuario el 2026-12-22, con aclaración expresa de que en
`DevelopMel.Tools` no se traducen nombres de clases, métodos ni propiedades.

## Contexto

El desarrollo asistido por IA debe mantener en español la documentación del
código, los mensajes propios y los nombres físicos de los datos que definamos,
sin alterar contratos de terceros ni provocar renombrados incompatibles.

## Decisión

- Los comentarios del código que generemos o modifiquemos, incluida la
  documentación XML, se escribirán en español. La regla incluye las pruebas.
- Los mensajes informativos, de advertencia, validación y error que definamos
  nosotros se escribirán en español, tanto en excepciones y logs como en
  respuestas destinadas a personas.
- Los nombres de tablas y columnas que definamos nosotros serán en español,
  aunque una migración o EF Core materialice esos nombres automáticamente.
  Cuando corresponda, se usarán mapeos explícitos para mantener separadas las
  propiedades de sus nombres físicos.
- Se conservarán los nombres y mensajes definidos por .NET, paquetes externos
  y estándares de interoperabilidad. Los identificadores técnicos de protocolos
  o contratos externos no son mensajes para traducir.
- Los nombres de clases, métodos y propiedades solo se traducirán por petición
  explícita del usuario para el proyecto correspondiente, que podrá decidirse
  al iniciar un proyecto nuevo. En `DevelopMel.Tools` no se aplica esa traducción.
- No se modificarán mensajes de paquetes externos ni se renombrarán elementos
  existentes ajenos a la tarea para aplicar esta regla. Los cambios sobre
  esquemas desplegados requieren evaluar compatibilidad y aprobar las
  migraciones necesarias; la regla no autoriza migraciones retroactivas.

## Consecuencias y validación

- Se reutilizan las instrucciones `AGENTS.md` del workspace y del proyecto,
  sin añadir agentes ni herramientas de traducción.
- La revisión de cada tarea comprobará comentarios, mensajes propios y nombres
  de tablas y columnas nuevos o afectados, incluidos los del código de pruebas.
- La historia US-OBS-04 debe revisar también el prototipo ya generado en su
  alcance. Esta decisión no afirma que esa adecuación esté completada.
- La validación de esta actualización es documental. Los cambios posteriores
  de mensajes, mapeos o contratos tendrán sus propias comprobaciones de impacto.
