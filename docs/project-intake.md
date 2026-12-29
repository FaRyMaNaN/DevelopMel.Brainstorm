# Cuestionario de inicio de proyecto

Este cuestionario se utiliza **solo al iniciar un proyecto nuevo** bajo `projects/`. No debe repetirse para cada tarea, componente o corrección dentro de un proyecto que ya tenga sus decisiones aprobadas.

El agente principal debe empezar por la finalidad del proyecto y avanzar desde las decisiones de producto hacia las decisiones técnicas. No debe crear la estructura del proyecto hasta que el alcance inicial, el stack, las versiones y los principios principales estén confirmados.

## Cómo debe presentar las preguntas

Para cada decisión relevante, el agente debe:

1. explicar qué decisión se está tomando y por qué importa;
2. presentar una propuesta principal completa, segura, mantenible y adecuada para producción;
3. detallar qué se va a construir, qué archivos o capas afectará, qué dependencias añadirá y cómo se verificará;
4. indicar qué información falta si la propuesta depende de una respuesta anterior;
5. esperar la aprobación del usuario cuando la decisión tenga consecuencias difíciles de revertir.

No se deben ofrecer alternativas artificiales solo para simplificar el aprendizaje. El criterio por defecto es aplicar las mejores prácticas de ingeniería, seguridad, mantenibilidad y operación desde el principio. Solo se presentarán alternativas cuando exista una decisión real, una restricción del proyecto o una diferencia relevante de coste, riesgo, compatibilidad o mantenimiento. En ese caso, la propuesta principal seguirá estando claramente recomendada.

## Puerta 1: definición inicial

### 1. Finalidad

- ¿Qué se quiere construir?
- ¿Qué problema resuelve?
- ¿Es una aplicación, una API, una biblioteca, un componente reutilizable, una herramienta interna u otro tipo?
- ¿Quién lo utilizará?
- ¿Qué resultado demostraría que ha sido útil?

El agente debe proponer un alcance completo y directamente útil. Para una autenticación JWT reutilizable, la propuesta debe contemplar como mínimo el diseño seguro de emisión y validación de tokens, claims mínimas, expiración, gestión de claves, integración con ASP.NET Core, refresh tokens si forman parte del flujo, revocación o estrategia equivalente, protección de secretos, pruebas y documentación. No debe excluir capacidades necesarias solo para reducir el tamaño de la implementación.

El alcance solo se reducirá si el usuario decide explícitamente que el producto no necesita una capacidad concreta, siempre documentando el riesgo y la deuda resultante.

### 2. Alcance de la primera iteración

- Funcionalidades obligatorias.
- Funcionalidades deseables.
- Funcionalidades excluidas.
- Casos de uso principales.
- Criterios de aceptación.

El agente debe proponer un alcance completo pero verificable, separando las entregas por fases sin eliminar requisitos de seguridad. Para el componente JWT, por ejemplo, debe identificar emisión, validación, claims, expiración, rotación de refresh tokens, revocación, gestión de claves, MFA si aplica y gestión de usuarios, indicando cuáles forman parte del objetivo confirmado y cuáles pertenecen a otros límites del sistema.

### 3. Usuarios y datos

- ¿Quién consume el componente o aplicación?
- ¿Qué datos se necesitan?
- ¿Qué datos son sensibles?
- ¿Qué datos deben viajar en el token y cuáles deben permanecer en el servidor?

Para autenticación, el agente debe recomendar por defecto incluir en las claims solo los datos mínimos necesarios, como identificador de usuario, email y nombre si realmente se necesitan, evitando información sensible o mutable innecesaria.

## Puerta 2: diseño técnico

### 4. Stack tecnológico

El agente debe preguntar por el stack completo, ofreciendo opciones contextualizadas:

- backend: versión y tipo de .NET, API, biblioteca o servicio;
- frontend: ninguno, React, Angular, Astro, Blazor u otra opción;
- persistencia: SQL, NoSQL, almacenamiento externo o sin persistencia;
- pruebas: unitarias, integración, contrato, end-to-end;
- infraestructura y despliegue;
- servicios externos y proveedor de identidad, si procede.

Para una biblioteca reutilizable de autenticación JWT en este workspace, el agente debe proponer la arquitectura que cubra de forma segura la integración con ASP.NET Core y `JwtBearer`, manteniendo separadas las responsabilidades que permitan reutilizarla. No debe crear una biblioteca independiente de ASP.NET Core si eso impide resolver correctamente los requisitos de seguridad del proyecto.

### 5. Versiones

Para cada tecnología elegida:

1. comprobar la versión instalada o recomendada;
2. identificar si existe una versión superior estable;
3. comprobar soporte, compatibilidad de paquetes y herramientas;
4. explicar ventajas, riesgos y coste de actualizar;
5. ofrecer la versión actual y la superior como opciones;
6. pedir al usuario que elija;
7. registrar la decisión.

Una versión superior nunca se adopta automáticamente por el mero hecho de existir.

### 6. Arquitectura

El agente debe ofrecer alternativas adecuadas al tamaño del proyecto, por ejemplo:

- diseño mínimo de una biblioteca;
- monolito modular;
- arquitectura por capas;
- arquitectura hexagonal o ports and adapters;
- servicios separados, solo si existe una razón real.

Debe explicar qué complejidad añade cada alternativa y recomendar la más sencilla que cumpla los requisitos.

### 7. Principios y estándares de código

El agente debe preguntar qué principios son obligatorios y ofrecer una selección razonada:

- SOLID y separación de responsabilidades;
- diseño orientado a pruebas;
- simplicidad antes que abstracción prematura;
- validación explícita de entradas;
- gestión tipada de errores;
- análisis estático y formato automático;
- seguridad y gestión de secretos;
- accesibilidad, si existe interfaz;
- logging, métricas y trazabilidad;
- documentación y estilo de commits.

La recomendación por defecto será aplicar principios SOLID, seguridad por diseño, validación, pruebas, observabilidad y separación de responsabilidades, sin crear código o abstracciones que no mejoren la resolución de la tarea.

### 8. Seguridad y datos

El agente debe preguntar, según corresponda:

- cómo se gestionan secretos y claves de firma;
- duración de access tokens;
- uso de refresh tokens;
- almacenamiento y rotación de claves;
- revocación y cierre de sesión;
- claims permitidas;
- protección de datos personales;
- amenazas y requisitos de auditoría.

Para JWT, debe advertir que cerrar sesión en el cliente no revoca por sí solo un token ya emitido y ofrecer opciones como expiración corta, revocación server-side, rotación de refresh tokens o proveedor externo.

## Puerta 3: calidad y entrega

### 9. Verificación

El agente debe proponer una estrategia completa y adecuada al riesgo del sistema:

- pruebas unitarias;
- pruebas de integración;
- pruebas de contrato;
- pruebas end-to-end;
- análisis estático;
- cobertura orientativa;
- revisión humana.

También debe definir los comandos que deben pasar antes de considerar terminado un cambio.

### 10. Flujo de agentes

El agente principal debe proponer qué agentes especialistas hacen falta, por ejemplo:

- planificador;
- arquitecto;
- implementador;
- especialista de seguridad;
- tester;
- revisor;
- documentador.

Para cada agente debe explicar su responsabilidad, entradas, salida, permisos, límites y criterio de validación. No se debe crear un agente si una tarea acotada del agente principal es suficiente.

### 11. Repositorio y mantenimiento

- ¿Tendrá un repositorio Git independiente?
- ¿Qué estrategia de ramas se usará?
- ¿Cómo se documentarán los cambios?
- ¿Se publicará como paquete?
- ¿Cómo se versionará?
- ¿Cómo se actualizarán dependencias y componentes?
- ¿Cómo se incorporarán las mejoras a otros proyectos?

## Aprobación

El proyecto solo pasa a implementación cuando estén confirmados:

- finalidad y usuarios;
- alcance inicial y criterios de aceptación;
- stack;
- versiones elegidas después de comparar alternativas superiores;
- principios de código;
- estrategia de pruebas;
- decisiones de seguridad relevantes;
- flujo de agentes, si se va a usar delegación;
- estructura del repositorio.

Las respuestas confirmadas y sus decisiones se conservarán en la documentación del proyecto. Al terminar el intake, el agente preparará **una ficha compacta por proyecto**, basada únicamente en las respuestas confirmadas y en las fuentes enlazadas. La ubicación propuesta es `docs/architecture.md` en el repositorio del proyecto; el usuario debe aprobar la ficha antes de tratarla como contexto vigente. La plantilla canónica está en [`project-architecture-template.md`](project-architecture-template.md); no es un segundo cuestionario.

La ficha debe distinguir claramente:

- **Aprobado:** decisión confirmada por el usuario, con enlace a su fuente de verdad.
- **Pendiente:** pregunta o decisión aún no confirmada; no se presenta como arquitectura acordada.
- **Restricción:** límite obligatorio de producto, operación, seguridad, licencia o presupuesto.

Debe resumir propósito y usuarios, alcance y criterios, stack y versiones, arquitectura y módulos, dependencias, seguridad y datos, despliegue e infraestructura. No duplicará guías de componentes: enlazará a sus contratos y documentación. No almacenará secretos, credenciales ni valores sensibles; describirá únicamente el mecanismo o ubicación segura pertinente.

En tareas posteriores, el agente leerá primero la ficha y después solo las fuentes enlazadas necesarias para la tarea. No repetirá el cuestionario ni reabrirá decisiones aprobadas salvo que la tarea introduzca una decisión nueva o cambie una decisión fundamental. Si ocurre, preguntará solo lo afectado, registrará la aprobación y actualizará la ficha y su fuente de verdad. Una ficha pendiente de aprobación no autoriza implementación.

La ficha no sustituye el registro de decisiones durables: estas se registran en `docs/decisions/` del proyecto o en la ubicación de decisiones que ese proyecto haya aprobado.

## Regla de alcance de código

La solución debe ser tan completa como exige la tarea y no más extensa sin justificación. El agente debe:

- implementar todo lo necesario para cumplir funcionalidad, seguridad, mantenibilidad y operación;
- evitar funcionalidades especulativas, abstracciones prematuras y código de demostración que no resuelva una necesidad;
- explicar cualquier pieza adicional y qué riesgo, requisito o mantenimiento mejora;
- no omitir controles de seguridad, validaciones, pruebas o documentación necesarios para que la solución sea responsable.
