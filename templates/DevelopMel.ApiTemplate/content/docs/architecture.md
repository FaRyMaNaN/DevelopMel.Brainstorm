# Ficha de arquitectura: [nombre del proyecto]

> Estado de la ficha: [pendiente de aprobación | aprobada]
> Última revisión: [AAAA-MM-DD]
> Fuentes del proyecto: [enlaces a intake, decisiones y documentación relevantes]

Esta ficha resume las decisiones confirmadas para orientar el trabajo del agente. No sustituye sus fuentes de verdad ni contiene secretos. Mantén cada elemento marcado como **Aprobado**, **Pendiente** o **Restricción** y enlaza su fuente.

## Propósito y usuarios

- **Aprobado:** [problema, resultado y usuarios] — [fuente]

## Alcance y criterios

- **Aprobado:** [alcance inicial, exclusiones y criterios de aceptación] — [fuente]
- **Pendiente:** [decisiones no confirmadas]

## Stack y versiones

- **Aprobado:** [backend, frontend, persistencia, pruebas, infraestructura y servicios; versiones elegidas] — [fuente]
- **Pendiente:** [opciones aún por decidir]

## Arquitectura y módulos

- **Aprobado:** [estilo, límites y responsabilidades; dependencias permitidas entre módulos] — [fuente]
- **Pendiente:** [diseño aún no confirmado]

## Integración de persistencia (perfil `persistencia`)

El perfil añade el proveedor `Npgsql.EntityFrameworkCore.PostgreSQL` 10.0.4, compatible con EF Core 10. No crea entidades, `DbContext` ni repositorios. Cuando el host defina sus entidades y un contexto real, registrar ese tipo en `Program.cs` mediante `AddDbContext<TContext>(...)` y configurar `UseNpgsql` con una cadena de conexión obtenida de configuración segura. Hasta esa integración, no hay persistencia operativa.

## Perfiles de identidad

Los perfiles `identidad-local` y `identidad-multitenant` componen `DevelopMel.Tools` 1.1.0 con PostgreSQL/Npgsql 10.0.4 y MailKit 5.2.1 (MIT). El contexto y el esquema de persistencia de Identity pertenecen a la biblioteca; no se crean entidades ni contexto de negocio. Se habilitan sesiones (login, refresh, logout, cambio de contraseña y sesión) y confirmación de correo. SMTP se configura externamente y falla cerrado. Recuperación autoservicio, MFA, administración HTTP, seeds de permisos y aceptación HTTP de invitaciones no se habilitan; esta última no se mapea por defecto.

`identidad-local` usa `IIdentitySessionScope` null explícito. Sus comandos `bootstrap` son out-of-band, construyen un `Host` de aplicación sin arrancarlo ni abrir listener HTTP, aceptan operación y sujeto exactos aprobados desde configuración operativa y comparan el usuario del proceso; el control OS/job y los permisos de DB siguen siendo la frontera real. `prepare` lee contraseña interactivamente sin eco, nunca desde argumentos. `invite` obtiene el destinatario de configuración operacional protegida y exige que el argumento coincida exactamente con ese correo aprobado antes de emitir la invitación; la línea de comandos no concede autoridad por sí sola.

`identidad-multitenant` exige que el host registre `IIdentitySessionScope` e `IIdentityBootstrapAuthority`. El primero debe resolver un tenant existente desde fuente confiable de servidor y fallar cerrado; la segunda debe autorizar operación, tenant y sujeto exactos y comprobar existencia/estado del tenant en el store del host. No se proporciona store ni autoridad genérica. El bootstrap local no concede autoridad multitenant; el host debe aportar su runner out-of-band integrado con su autoridad para aprovisionar o emitir invitaciones. El host también debe implementar filtros y aislamiento en cada entidad propia y validar todas las consultas. Usuario y tenant son identificadores distintos, con pertenencia persistida.

Los dos perfiles de Identity requieren PostgreSQL, SMTP y valores de autenticación configurados en User Secrets/proveedor administrado; no contienen secretos ni valores dummy. El limitador sensible es por proceso (añadir límites de perímetro en despliegues multi-instancia). Compartir y proteger Data Protection entre instancias. No declarar producción segura ni aislamiento probado antes de validar tablas y recorridos HTTP contra PostgreSQL. Las pruebas unitarias upstream no prueban PostgreSQL/HTTP/concurrencia real ni múltiples instancias.

## Dependencias

- **Aprobado:** [paquetes, componentes internos y servicios externos aprobados; versiones cuando correspondan] — [fuente]
- **Restricción:** [licencias, dependencias prohibidas o límites de proveedor] — [fuente]
- **Pendiente:** [dependencias por evaluar]

## Seguridad y datos

- **Aprobado:** [clases de datos, controles y estrategia de secretos, sin incluir valores secretos] — [fuente]
- **Restricción:** [privacidad, cumplimiento o límites de acceso] — [fuente]
- **Pendiente:** [riesgos o controles por decidir]

## Despliegue e infraestructura

- **Aprobado:** [entornos, modelo de despliegue y servicios externos aprobados] — [fuente]
- **Restricción:** [presupuesto, licencias, residencia de datos u otros límites] — [fuente]
- **Pendiente:** [decisiones no confirmadas]

## Guía de contexto para tareas

- **Leer primero:** esta ficha y la descripción/criterios de la tarea.
- **Consultar después:** solo los enlaces a contratos, decisiones o guías relevantes para el cambio.
- **Reabrir decisiones:** preguntar solo cuando aparezca una decisión nueva o cambie una decisión fundamental; actualizar esta ficha tras su aprobación.
- **No inferir:** los elementos pendientes no son requisitos aprobados. No copiar aquí documentación detallada ni secretos.
