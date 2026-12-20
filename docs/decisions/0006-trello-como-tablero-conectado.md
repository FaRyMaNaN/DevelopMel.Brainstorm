# Decisión 0006: Trello como tablero conectado al workspace

## Estado

Aceptada; autenticación completada y herramientas verificadas.

## Decisión

- Conectar este workspace al servidor MCP oficial de Trello (`https://mcp.trello.com/v1`).
- Autorizar mediante OAuth y limitar el acceso a los workspaces que el usuario seleccione.
- Habilitar lectura y escritura para que el agente pueda consultar, crear, editar y mover tarjetas cuando el usuario lo solicite.
- No migrar automáticamente el contenido de GitHub Projects ni crear tableros o tarjetas durante la conexión.
- La capacidad de escritura no autoriza cambios concretos por sí sola; el agente debe actuar sobre tareas que el usuario haya pedido crear o modificar.

## Motivo y consecuencias

Se eligió Trello por su interfaz disponible en español, su vista Kanban y su servidor MCP oficial con operaciones de lectura y escritura. La configuración remota evita mantener tokens de API en el workspace. OAuth solicita al usuario seleccionar el workspace y los permisos.

La conexión pasa de GitHub MCP a Trello MCP en `opencode.json`. Los datos existentes en GitHub no se borran ni se trasladan. El servicio alojado de Atlassian recibe las solicitudes MCP; el acceso y las operaciones siguen limitados por la autorización concedida y los permisos de la cuenta.

## Validación

- El JSON de OpenCode debe parsear correctamente.
- `opencode mcp list` debe mostrar Trello como conectado después de completar OAuth.
- La disponibilidad real de las herramientas de lectura y escritura debe comprobarse después de la autenticación; antes de eso la conexión queda pendiente.
- La conexión se verificó mediante operaciones de lectura y una operación de movimiento de tarjeta.
