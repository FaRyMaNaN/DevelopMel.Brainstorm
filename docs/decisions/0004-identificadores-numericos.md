# Decisión 0004: identificadores numéricos de tablas

## Estado

Aceptada el 2026-12-20.

## Contexto

El usuario ha establecido una convención para los identificadores de las tablas que se generen en los proyectos del workspace. La tarea actual de autorización todavía no crea tablas ni selecciona una tecnología de persistencia.

## Decisión

- Cada tabla tendrá un ID numérico autogenerado, con inicio en `1` por tabla. Esto incluye las tablas de relación; las combinaciones de claves que deban ser únicas tendrán además su propia restricción de unicidad.
- En .NET se utilizará `long` con valores positivos; las futuras bases de datos utilizarán un tipo entero firmado de 64 bits equivalente y un mecanismo de generación apropiado a su motor. Las claves foráneas usarán un tipo compatible.
- Los identificadores textuales recibidos de una sesión podrán conservarse como `string` en el límite de autenticación, pero deberán validarse y convertirse sin pérdida ni valores de sustitución antes de utilizarlos como ID numéricos.
- Los códigos funcionales, como `Users.Read`, y los identificadores de tokens `jti` no son claves primarias de tablas y pueden seguir siendo cadenas.

## Consecuencias y límites

- La generación comienza en `1`, pero **no garantiza consecutividad ni ausencia de huecos**: una transacción cancelada, un borrado o el comportamiento del motor pueden producirlos. Un ID no es un número de negocio ni una prueba de orden cronológico.
- Los ID secuenciales son predecibles. Las aplicaciones deben autorizar cada operación y verificar el ámbito de los recursos; no deben depender de que un identificador sea difícil de adivinar.
- Al exponer un `long` a JavaScript debe evitarse la pérdida de precisión de los números superiores a `2^53 - 1`; el contrato de cada API determinará si los transporta como texto.
- Cada proyecto conserva su documentación y repositorio independientes. Una excepción o cambio de esta convención requiere una decisión explícita para el proyecto afectado.
