# Decisión 0013: perfiles Identity de la plantilla API

## Estado

Aceptada el 2026-12-29.

## Contexto

US-DX-04 incorpora perfiles finitos a `DevelopMel.ApiTemplate`. Identity requiere persistencia y entrega de correo reales; en modo multitenant, la biblioteca no posee el registro de tenants ni el contexto de negocio del host.

## Decisión

- La selección se limita a `base`, `persistencia`, `identidad-local` e `identidad-multitenant`; `base` es el valor predeterminado.
- `identidad-local` usa ámbito `null` explícito. Sus operaciones de bootstrap se ejecutan fuera de HTTP, exigen autorización operacional exacta y leen contraseñas de forma interactiva, nunca desde argumentos.
- `identidad-multitenant` no inventa un almacén de tenants ni deriva el tenant de entradas del cliente. El host debe registrar `IIdentitySessionScope` e `IIdentityBootstrapAuthority`; el ámbito y la autoridad deben fallar cerrados y comprobar el tenant exacto existente y habilitado.
- El host multitenant aporta su runner out-of-band y filtros para cada entidad de negocio. Hasta validar esos límites, el perfil es un punto de integración, no una solución lista para producción.
- La entrega de correo usa SMTP configurado externamente y falla si faltan valores o el servidor no permite conexión TLS segura. La aceptación HTTP de invitaciones, recuperación autoservicio, MFA y administración HTTP permanecen deshabilitadas.
- Las versiones aprobadas son `DevelopMel.Tools` 1.1.0, Npgsql EF Core 10.0.4 y MailKit 5.2.1, sobre `net10.0`.

## Consecuencias

- La plantilla compone capacidades reutilizables sin inventar entidades ni un `DbContext` de negocio.
- La configuración de producción, la autoridad del operador, el aislamiento de cada tabla y los límites distribuidos siguen siendo responsabilidad del host.
- Generar y compilar cada perfil no demuestra integración real con PostgreSQL, SMTP, HTTP, concurrencia ni múltiples instancias.
- La plantilla y sus límites se describen en `templates/DevelopMel.ApiTemplate/README.md` y en la ficha de arquitectura generada.
