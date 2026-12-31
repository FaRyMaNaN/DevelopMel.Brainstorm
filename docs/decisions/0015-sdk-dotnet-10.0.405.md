# Decisión 0015: selección compatible del SDK de .NET 10.0.4xx

## Estado

Aceptada.

## Contexto

La API fijaba exactamente .NET SDK `10.0.405`, pero Visual Studio informó que esa versión no está instalada. El workspace mantiene `10.0.401` como versión base y la API requiere poder usar el patch `10.0.405` cuando esté instalado.

## Decisión

- Fijar `10.0.401` como versión mínima de SDK para las soluciones basadas en `net10.0` y usar `rollForward: latestPatch`.
- Si `10.0.405` está instalado, la banda `10.0.4xx` selecciona ese patch; si no está, se puede usar `10.0.401`.
- Mantener `net10.0` como framework objetivo; este cambio no actualiza el target framework ni los paquetes.
- Mantener `projects/DevelopMel.Restauracion.Api/global.json` alineado con la versión mínima y el roll-forward anteriores.

## Motivo

Evitar un pin exacto a un SDK ausente permite que Visual Studio use `10.0.401` o el patch compatible `10.0.405` si está instalado, sin saltar de banda ni cambiar el framework objetivo.

## Consecuencias y validación

- La guía común y la configuración de la API quedan alineadas con la base `10.0.401` y el uso de patches posteriores del mismo feature band.
- `dotnet --list-sdks` mostró `10.0.405` y `11.0.101`; al ejecutar `dotnet --version` desde la carpeta de la API con `global.json`, se seleccionó `10.0.405`.
- No se verificó el arranque desde Visual Studio. Si persiste un error, hace falta el resultado de `dotnet --list-sdks` y la versión de Visual Studio.
