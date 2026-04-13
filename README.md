Biblioteca API - Prueba Técnica
1. Descripción

API desarrollada en .NET 10 (ASP.NET Core) para la gestión de autores dentro de una biblioteca. El proyecto implementa una arquitectura por capas con separación clara de responsabilidades, uso de DTOs, acceso a datos mediante Entity Framework y Dapper, y aplicación de buenas prácticas en el diseño de endpoints.

2. Arquitectura

El sistema está organizado en cuatro capas principales:

Api: expone los endpoints HTTP y maneja la entrada/salida de datos
Application: contiene DTOs y contratos (interfaces)
Core: implementa la lógica de negocio (Domains)
Infrastructure: gestiona persistencia, repositorios y consultas

Flujo de ejecución:

Controller → Domain → Infrastructure → Base de datos

3. Tecnologías

.NET 10 (ASP.NET Core)
Entity Framework Core
Dapper
SQL Server
Swagger (OpenAPI)

4. Funcionalidades implementadas

Creación de autores
Listado de autores
Obtención de autor por Id
Actualización de autores
Eliminación lógica de autores (soft delete)
Paginación de resultados
Filtros dinámicos por nombre y país
Ordenamiento dinámico

Endpoints disponibles:

POST /api/Author/Create
GET /api/Author/List
GET /api/Author/{id}
PUT /api/Author/Update
DELETE /api/Author/{id}

5. Uso de DTOs

Se implementó el uso de DTOs para desacoplar la API de las entidades de base de datos.

CreateAuthorRequestDto define los datos de entrada para creación
UpdateAuthorRequestDto define los datos de actualización
GetAuthorsRequestDto permite manejar paginación, filtros y ordenamiento
AuthorResponseDto define la respuesta al cliente

Esto evita exponer directamente las entidades y mejora la mantenibilidad.

6. Persistencia y consultas

Se utiliza Entity Framework para operaciones de escritura (Create, Update, Delete) y Dapper para consultas (Listados).

Las consultas implementan filtrado directo en base de datos para mejorar el rendimiento y evitar traer información innecesaria.

Se agregó filtrado para excluir registros eliminados lógicamente mediante la propiedad IsDeleted.

7. Reglas de negocio

No se permite eliminar un autor si tiene libros asociados
La eliminación es lógica, utilizando la propiedad IsDeleted
Las consultas excluyen registros eliminados
Las actualizaciones validan la existencia del registro antes de modificarlo

8. Paginación, filtros y ordenamiento

El endpoint de listado permite:

Paginación mediante Page y PageSize
Filtrado por Name y Country
Ordenamiento por columnas como Name o LastName
Dirección de orden ascendente o descendente

Ejemplo de uso:

/api/Author/List?page=1&pageSize=5&name=Gabriel&sortBy=Name&sortDirection=asc

9. Correcciones realizadas

Swagger no estaba habilitado y se agregaron los middlewares necesarios

Se eliminó el uso directo de entidades en los controladores y se implementaron DTOs

Se corrigió un error en la conexión a base de datos debido a restricciones de firewall

Se solucionó la generación de migraciones e inicialización de base de datos

Se corrigió un error donde el Id retornaba en 0 debido a falta de persistencia en base de datos

Se corrigió una consulta SQL incorrecta que apuntaba a una tabla inexistente

Se implementó filtrado de registros eliminados lógicamente

Se corrigieron errores de inyección de dependencias en los dominios

10. Ejecución

Ubicarse en la carpeta Api y ejecutar:

dotnet run

Acceder a:

http://localhost:5088/swagger/index.html

11. Estado del proyecto

El módulo de Authors se encuentra completamente funcional con operaciones CRUD, validaciones básicas y optimización en consultas.

Pendiente:

Módulo de Books (CRUD completo, relación con Author)

Módulo de Loans (creación de préstamos, devolución y estados)

Módulo de Reportes con consultas eficientes que incluya:

Top 5 autores por total de páginas de sus libros
Autores sin libros
Promedio de páginas por libro
Total de libros por autor ordenado de forma descendente

Endpoint requerido:
GET /api/reports/summary

Implementación optimizada evitando problemas de rendimiento como N+1 y asegurando consultas eficientes mediante Dapper o LINQ

Frontend con interfaz mínima que incluya:

Gestión de autores (listar, crear, editar, eliminar)
Gestión de libros con filtro por autor y carga de portada
Gestión de préstamos (activos, devueltos y devolución)
Pantalla de reportes consumiendo el endpoint de resumen

Manejo de estados en UI: loading, empty y error

Validaciones en cliente y mensajes claros al usuario

Documentación completa del proyecto que incluya:

Configuración del entorno
Connection string
Ejecución de migraciones
Uso de Swagger con documentación de endpoints
Explicación de arquitectura y decisiones técnicas