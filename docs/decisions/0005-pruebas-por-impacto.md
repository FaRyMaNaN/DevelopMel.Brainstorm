# Decisión 0005: ejecutar pruebas según el impacto del cambio

## Estado

Aceptada el 2026-12-20 a petición del usuario.

## Decisión

- Por defecto se ejecutarán únicamente las pruebas relacionadas con el comportamiento creado o modificado, incluidas las pruebas de regresión existentes que lo ejerciten directamente.
- En .NET se utilizará `dotnet test ... --no-build --filter "<expresión de impacto>"` u otra selección equivalente. No se ejecutará la batería completa de la solución sin autorización explícita del usuario.
- El agente explicará qué pruebas seleccionó, por qué y qué quedó sin ejecutar. Si un cambio transversal o una duda de cobertura aconsejan ampliar la selección, explicará el riesgo y pedirá autorización antes de ejecutar la batería completa.
- Los casos parametrizados se cuentan como ejecuciones individuales. Se revisarán las redundancias reales, pero no se ocultará trabajo agrupando escenarios solo para reducir el contador ni se eliminarán comprobaciones de seguridad necesarias sin explicarlo.

## Consecuencia

Las pruebas focalizadas reducen trabajo y tiempo, pero pueden no detectar una regresión ajena a la selección. La revisión de impacto y la comunicación de ese límite forman parte de la verificación.
