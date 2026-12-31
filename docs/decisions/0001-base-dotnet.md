# Decisión 0001: base .NET para componentes reutilizables

## Estado

Aceptada.

## Contexto

El repositorio debe convertirse en una biblioteca de aprendizaje y reutilización para proyectos posteriores. Necesitamos una base ejecutable pequeña, con pruebas, que permita aprender el flujo sin imponer una arquitectura de aplicación completa.

## Decisión

- Usar una solución .NET llamada `DevelopMel.Tools.slnx`.
- Usar el SDK instalado `10.0.401` y proyectos `net10.0`. La selección con roll-forward quedó precisada por [la decisión 0015](0015-sdk-dotnet-10.0.405.md); se conserva aquí el registro histórico inicial.
- Mantener la biblioteca en `src/DevelopMel.Tools`, bajo el namespace `DevelopMel.Tools`.
- Mantener sus pruebas en `tests/DevelopMel.Tools.Tests`.
- Incluir pruebas para cada componente reutilizable.
- Empezar con `Result<TValue, TError>`, que expresa éxito o error sin depender de una aplicación concreta.

## Motivo

Esta estructura separa el código reutilizable de sus pruebas y proporciona un ciclo verificable de restore, build y test. El primer componente tiene un alcance reducido, por lo que permite aprender diseño, API, pruebas y documentación antes de introducir agentes o dependencias más complejas.

## Consecuencias

- La versión de .NET queda ligada inicialmente al SDK disponible localmente.
- La biblioteca no es todavía una aplicación ejecutable.
- Aún no se han elegido framework web, base de datos, proveedor de IA ni sistema de orquestación de agentes.
- Las futuras decisiones sobre esos aspectos deberán justificarse por separado.
