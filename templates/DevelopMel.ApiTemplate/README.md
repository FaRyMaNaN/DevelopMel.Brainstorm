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

`--namespace` define un namespace C# válido independiente del nombre de carpeta/proyecto. La restauración necesita nuget.org y el feed local que contiene `DevelopMel.Tools.1.0.0.nupkg`; no se guarda ninguna ruta absoluta en el proyecto generado. Consulta [NuGet.config de DevelopMel.Tools](../../projects/DevelopMel.Tools/NuGet.config) para la configuración local usada por este workspace.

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
