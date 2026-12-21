# ADR 0007: LINQ primero para el tratamiento de datos

- Estado: aceptada.
- Alcance: trabajo nuevo o modificado en C# del workspace.

## Decisión

- Usar LINQ como primera opción para filtrar, proyectar, ordenar, agrupar, agregar y consultar datos, tanto en memoria como en persistencia.
- Con EF Core, componer sobre `IQueryable` mientras las operaciones puedan traducirse al proveedor. Filtrar y proyectar antes de materializar; no usar `ToList` o `AsEnumerable` para trasladar al cliente una consulta que corresponde ejecutar en la base. Usar ejecución asíncrona y cancelación cuando el flujo y el proveedor las admitan.
- Si LINQ no garantiza traducción, corrección, concurrencia o rendimiento, usar la alternativa pertinente. Por ejemplo, SQL parametrizado para una operación específica del motor o una iteración explícita cuando una consulta con efectos secundarios resulte menos clara. Documentar el motivo y comprobarlo con evidencia proporcional: una prueba contra el proveedor, una comprobación de concurrencia o una medición, según el caso.

La regla prioriza LINQ, no lo impone a cualquier algoritmo. No requiere reescribir código existente fuera del alcance de una tarea.
