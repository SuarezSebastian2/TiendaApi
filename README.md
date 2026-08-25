# TiendaApi

API REST CRUD sobre la entidad `Producto`, hecha con ASP.NET Core 8 + Entity Framework Core + SQL Server LocalDB.

## Cómo abrir y correr el proyecto en Visual Studio

1. Abre la carpeta `TiendaApi` en Visual Studio (Archivo → Abrir → Carpeta), o haz doble clic en `TiendaApi.csproj`.
2. Visual Studio restaurará automáticamente los paquetes NuGet (EF Core, Swashbuckle). Si no lo hace solo, clic derecho en el proyecto → **Restaurar paquetes NuGet**.
3. Abre la **Consola del Administrador de paquetes** (Herramientas → Administrador de paquetes NuGet → Consola del Administrador de paquetes) y ejecuta:
   ```
   Add-Migration InicialCreate
   Update-Database
   ```
   Esto crea la base `TiendaDb` y la tabla `Productos` en LocalDB usando el ORM (no necesitas correr el DDL a mano, pero lo tienes más abajo por si quieres revisarlo o crear la BD manualmente).
4. Presiona **F5**. Se abrirá el navegador en `/swagger` con los endpoints listos para probar.

## Endpoints

| Método | Ruta | Descripción |
|---|---|---|
| GET | /api/Productos | Lista todos los productos |
| GET | /api/Productos/{id} | Obtiene un producto por id |
| POST | /api/Productos | Crea un producto |
| PUT | /api/Productos/{id} | Actualiza un producto |
| DELETE | /api/Productos/{id} | Elimina un producto |
