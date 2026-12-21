# Decisión 0008: Piloto de Azure Boards

## Estado

Piloto autorizado; lectura del tablero pendiente de verificar.

## Decisión

- Probar Azure Boards para gestionar historias y tareas hijas en `DevelopMel.Tools`, sin reemplazar la conexión de Trello ni migrar tarjetas.
- Añadir al workspace el MCP local oficial de Azure DevOps con versión fijada y limitar sus herramientas a los dominios `core` y `work-items`. Este filtro no sustituye los permisos de la credencial. Preparar el paquete sin credenciales; la ejecución usa `npx --offline --no --ignore-scripts`, para no descargar paquetes, aceptar instalaciones nuevas ni ejecutar sus scripts de instalación durante la prueba.
- El inicio de sesión interactivo del conector rechazó la cuenta Microsoft personal que sí accede al tablero web. Para el piloto, usar un PAT de corta duración, limitado a la organización del tablero y a `Work Items: Read`. Cargarlo solo para la sesión temporal, sin incluirlo en archivos, historial de comandos ni conversaciones. Los procesos hijos pueden heredar el entorno: no ejecutar otras tareas en esa sesión, cerrarla al terminar y revocar el PAT de prueba.

## Validación

- Se verificó localmente que la entrada de configuración no contiene credenciales y no modifica otros conectores.
- Se verificó sin PAT que la versión fijada está disponible en modo offline y admite el modo `pat`, y que la CLI instalada admite `--standalone`. En la sesión sin PAT, OpenCode detecta la entrada, pero no queda conectada; Trello sigue conectado.
- La validación funcional consiste en listar los niveles del backlog del equipo de `DevelopMel.Tools` sin modificar elementos. Que OpenCode detecte el conector no prueba el acceso al tablero.
- Cualquier ampliación a escritura y sus pruebas requieren una decisión posterior.
