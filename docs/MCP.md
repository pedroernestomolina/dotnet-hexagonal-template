# Integración MCP (Model Context Protocol) con MySQL
El MCP permite que el agente de IA consulte el **esquema real** de la base de datos antes de
escribir SQL para Dapper. Esto evita el error más común al generar repositorios: inventar
nombres de columnas.

## Archivos incluidos
- `.mcp.json`: configuración genérica del servidor MCP, con credenciales tomadas de variables de entorno `MCP_MYSQL_*`.
- `.vscode/mcp.json`: variante para VS Code que solicita las credenciales de forma interactiva (la clave se pide como campo protegido).

## Puesta en marcha
1. Requisito: Node.js instalado (el servidor se ejecuta con `npx`).
2. Complete las variables `MCP_MYSQL_*` en su archivo `.env` (ver `.env.example`).
3. Reinicie el editor/agente para que detecte la configuración MCP.
4. Verifique la conexión pidiendo al agente que liste las tablas de la base de datos.

## Seguridad
- El servidor viene configurado en **solo lectura**: `ALLOW_INSERT_OPERATION`, `ALLOW_UPDATE_OPERATION` y `ALLOW_DELETE_OPERATION` están en `false`.
- Use un usuario de MySQL con permisos mínimos (idealmente solo `SELECT` sobre la base de datos de desarrollo).
- Nunca escriba credenciales reales dentro de `.mcp.json`: use variables de entorno.
- No apunte el MCP a una base de datos de producción.

## Reglas de SQL que debe respetar el código generado
1. Verificar nombres de columnas con el MCP **antes** de escribir la consulta.
2. Usar alias cortos para las tablas (`e` para `ejemplo_recurso`, `u` para `usuarios`).
3. Calificar todas las columnas de `SELECT` y `WHERE` con el alias de su tabla.
4. Renombrar con `AS` cuando dos tablas tengan columnas con el mismo nombre o cuando el nombre de la columna no coincida con la propiedad del modelo.
5. Pasar siempre el `CancellationToken` mediante `CommandDefinition`.

Ejemplo de consulta que cumple las reglas:
```sql
SELECT
    CAST(e.id AS SIGNED) AS Id,
    e.codigo             AS Codigo,
    u.nombre             AS UsuarioNombre
FROM ejemplo_recurso e
INNER JOIN usuarios u ON u.id = e.id_usuario
WHERE e.esta_activo = @Activo
ORDER BY e.id DESC
LIMIT @Take OFFSET @Skip;
```
