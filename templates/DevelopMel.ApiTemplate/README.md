# DevelopMel.ApiTemplate

Plantilla `dotnet new` para una API ASP.NET Core `net10.0`. El paquete se distribuye localmente; esta guía no publica paquetes en un feed remoto.

## Empaquetar e instalar

Desde la raíz del workspace, crea el paquete:

```powershell
dotnet pack templates/DevelopMel.ApiTemplate/DevelopMel.ApiTemplate.csproj -c Release -o templates/DevelopMel.ApiTemplate/.artifacts
```

Instala el `.nupkg` localmente:

```powershell
dotnet new install templates/DevelopMel.ApiTemplate/.artifacts/DevelopMel.ApiTemplate.1.0.0.nupkg
```

## Generar y restaurar

```powershell
dotnet new developmel-api -n ventas-api --namespace Ventas.Api
cd ventas-api
dotnet restore --source https://api.nuget.org/v3/index.json --source <ruta-al-workspace>/projects/DevelopMel.Tools/.artifacts/nuget
dotnet build --no-restore
```

`--namespace` define un namespace C# válido independiente del nombre de carpeta/proyecto. La restauración necesita nuget.org y el feed local que contiene `DevelopMel.Tools.1.1.0.nupkg`; no se guarda ninguna ruta absoluta en el proyecto generado. Consulta [NuGet.config de DevelopMel.Tools](../../projects/DevelopMel.Tools/NuGet.config) para la configuración local usada por este workspace.

## Perfiles

`--perfil` acepta únicamente `base`, `persistencia`, `identidad-local` e `identidad-multitenant`; si se omite, se genera `base`.

```powershell
dotnet new developmel-api -n ventas-api --perfil base
```

El perfil `persistencia` añade `Npgsql.EntityFrameworkCore.PostgreSQL` 10.0.4 para EF Core 10 y deja señalado el punto de composición del `DbContext` concreto del host:

```powershell
dotnet new developmel-api -n ventas-api --perfil persistencia
```

La plantilla no inventa entidades ni un `DbContext`. Tras aportar los tipos reales del host, sustituye los placeholders del siguiente ejemplo y agrega la composición en `Program.cs`:

```csharp
using DevelopMel.Tools.Persistence.Repositories;
using Microsoft.EntityFrameworkCore;

var connectionString = builder.Configuration.GetConnectionString("Database")
    ?? throw new InvalidOperationException("No se encontró la cadena de conexión Database.");

builder.Services.AddDbContext<YourDbContext>(options =>
    options.UseNpgsql(connectionString));
builder.Services.AddEfUnitOfWork<YourDbContext>();
builder.Services.AddEfRepository<YourDbContext, YourEntity, long>();
```

`YourDbContext` y `YourEntity` son placeholders, no tipos provistos por la plantilla; `long` es solo un ejemplo del tipo de clave y debe coincidir con la clave real de la entidad. `Database` es la clave de configuración que debe definir el host, nunca una cadena con credenciales. El `DbContext`, las entidades y la configuración deben existir antes de que el registro de repositorios y unit of work pueda operar. Persistencia agrega Npgsql 10.0.4, no entidades/contexto falsos ni repositorios operativos.

### Identidad

Los perfiles Identity agregan `DevelopMel.Tools` 1.1.0, Npgsql EF Core 10.0.4 y MailKit 5.2.1 (MIT). Componen Identity persistido en PostgreSQL, JWT/sesiones y rutas de login, refresh, logout, sesión, cambio de contraseña y confirmación de correo. No habilitan recuperación autoservicio, MFA, roles/grupos sembrados ni administración HTTP. Aceptación de invitación se mantiene deshabilitada y sin mapear.

```powershell
dotnet new developmel-api -n cuentas-api --perfil identidad-local
dotnet new developmel-api -n cuentas-api --perfil identidad-multitenant
```

Configura `ConnectionStrings:IdentityDb`, `Authentication:Issuer`, `Authentication:Audience` y `Authentication:SigningKey` mediante User Secrets en desarrollo o un proveedor administrado en producción. La clave de firma debe ser Base64 de al menos 32 bytes aleatorios. No se incluyen valores dummy ni credenciales. SMTP requiere `Smtp:Host`, `Smtp:Port`, `Smtp:FromAddress`; `Smtp:UserName` y `Smtp:Password` se configuran juntos si el servidor requiere autenticación. La entrega falla si falta configuración o SMTP no está disponible; no se registra el token. Usa TLS y secretos externos al repositorio.

`identidad-local` registra explícitamente scope null. El ejecutable admite `bootstrap catalog`, `bootstrap prepare <guid>`, `bootstrap provision <guid>` y `bootstrap invite <correo>`; no inicia HTTP, solo acepta operación/sujeto exactos autorizados mediante `Identity:Bootstrap:Operator`, `Operation` y `Subject` en el entorno operacional protegido. Para `invite`, configura además `Identity:Bootstrap:Email` con el destinatario aprobado; el correo del argumento debe coincidir exactamente con ese valor antes de emitir la invitación. `prepare` pide contraseña dos veces sin eco; nunca la acepta en argumentos. La coincidencia del usuario de proceso no sustituye control OS/job ni separación de roles de base de datos. Migra el schema Identity con herramientas EF en un paso operacional separado.

`identidad-multitenant` no define tenant store, contexto de negocio ni filtros. Antes de ejecutar la API, el host debe registrar implementaciones propias de `IIdentitySessionScope` e `IIdentityBootstrapAuthority`. El scope debe resolver tenant desde estado confiable de servidor y fallar si no puede hacerlo. La autoridad out-of-band debe comprobar operación, subject y tenant exactos, además de existencia y habilitación del tenant con el store del host; nunca debe aceptar TenantId como prueba de autoridad. No se deriva tenant desde URL, header, body ni token aportado por cliente. El bootstrap generado cubre solo la variante local; el host debe aportar runner/registro de autoridad para aprovisionar o emitir invitaciones multitenant, sin iniciar HTTP.

En ambos perfiles, el limitador de solicitudes sensibles es por proceso y requiere límites en el perímetro para múltiples instancias; proteger/compartir Data Protection entre instancias. El host multitenant debe aplicar y validar filtros por tenant en cada entidad propia. No se considera listo para producción antes de esas integraciones. Pruebas upstream unitarias no demuestran PostgreSQL real, HTTP, concurrencia real ni aislamiento multi-instancia.

## OpenAPI y Swagger UI

En `Development`, el documento se expone en `/openapi/v1.json` y Swagger UI en `/swagger`. En otros entornos no se mapean por defecto.

## Actualización

Al cambiar la versión del paquete de plantilla, actualiza `Version` en el `.csproj`, vuelve a empaquetar e instala la nueva versión indicando el `.nupkg`. Para reemplazar una instalación existente:

```powershell
dotnet new uninstall DevelopMel.ApiTemplate
dotnet new install <ruta-al-paquete-nupkg>
```

## Documentación

- [Catálogo y documentación de los componentes DevelopMel.Tools](https://github.com/FaRyMaNaN/DevelopMel.Tools/blob/develop/README.md)
- [Creación de paquetes de plantillas CLI](https://learn.microsoft.com/en-us/dotnet/core/tutorials/cli-templates-create-template-package)
- [Documentos OpenAPI en ASP.NET Core](https://learn.microsoft.com/en-us/aspnet/core/fundamentals/openapi/using-openapi-documents?view=aspnetcore-11.0)
- [Ficha de arquitectura generada](content/docs/architecture.md)
