Biblioteca API - Prueba Técnica

1. Descripción

API desarrollada en .NET 10 (ASP.NET Core) para la gestión de una biblioteca, incluyendo autores, libros, préstamos y reportes.

El proyecto implementa una arquitectura por capas con separación clara de responsabilidades, uso de DTOs, acceso a datos mediante Entity Framework Core y Dapper, y aplicación de buenas prácticas en el diseño de endpoints y reglas de negocio.

2. Arquitectura

El sistema está organizado en cuatro capas principales:

Api: expone los endpoints HTTP y maneja la entrada/salida de datos
Application: contiene DTOs y contratos (interfaces)
Core: implementa la lógica de negocio (Domains)
Infrastructure: gestiona persistencia, repositorios y consultas
Flujo de ejecución

Controller → Domain → Infrastructure → Base de datos

3. Tecnologías
.NET 10 (ASP.NET Core)
Entity Framework Core
Dapper
SQL Server
Swagger (OpenAPI)
4. Funcionalidades implementadas
Authors
Creación de autores
Listado de autores
Obtención por Id
Actualización
Eliminación lógica (soft delete)
Paginación, filtros y ordenamiento
Books
CRUD completo de libros
Relación con Author
Validación de existencia de autor
Uso de DTOs para evitar ciclos de serialización
Loans
Creación de préstamos
Listado de préstamos (activos y devueltos)
Devolución de libros

Reglas de negocio:

No se puede prestar un libro que ya está prestado
Solo se pueden prestar libros disponibles
La devolución marca el préstamo como retornado
Reports

Endpoint de resumen:

GET /api/reports/summary

Incluye:

Top 5 autores por total de páginas
Autores sin libros
Promedio de páginas por libro
Total de libros por autor
5. Endpoints disponibles
Authors

POST /api/Author/Create
GET /api/Author/List
GET /api/Author/{id}
PUT /api/Author/Update
DELETE /api/Author/{id}

Books

POST /api/Books/Create
GET /api/Books/List
GET /api/Books/{id}
PUT /api/Books/Update
DELETE /api/Books/{id}

Loans

POST /api/Loans/Create
GET /api/Loans/List
POST /api/Loans/{id}/return

Reports

GET /api/Reports/summary

6. Uso de DTOs

Se implementó el uso de DTOs para desacoplar la API de las entidades de base de datos.

Esto permite evitar ciclos de serialización, mejorar la mantenibilidad y controlar la información expuesta.

7. Persistencia y consultas
Entity Framework Core se utiliza para operaciones de escritura (Create, Update, Delete)
Dapper se utiliza para consultas complejas y reportes

Las consultas se ejecutan directamente en base de datos para mejorar el rendimiento y evitar problemas como N+1.

8. Reglas de negocio
No se permite eliminar un autor con libros asociados
Eliminación lógica mediante la propiedad IsDeleted
Exclusión de registros eliminados en consultas
Validación de existencia antes de actualizar
Control de disponibilidad en préstamos
9. Paginación, filtros y ordenamiento

El endpoint de listado permite:

Paginación mediante Page y PageSize
Filtrado por Name y Country
Ordenamiento dinámico por columnas
Dirección ascendente o descendente

Ejemplo:

/api/Author/List?page=1&pageSize=5&name=Gabriel&sortBy=Name&sortDirection=asc

10. Migraciones y base de datos

Crear migración:

dotnet ef migrations add InitialCreate --project Infrastructure --startup-project Api

Aplicar migraciones:

dotnet ef database update --project Infrastructure --startup-project Api

11. Configuración

En appsettings.json:

"ConnectionStrings": {
"DefaultConnection": "Server=.;Database=LibraryDb;Trusted_Connection=True;TrustServerCertificate=True;"
}

12. Ejecución

Ubicarse en la carpeta Api y ejecutar:

dotnet run

Acceder a Swagger:

http://localhost:5088/swagger/index.html

13. Correcciones realizadas
Se habilitó Swagger
Se reemplazó el uso de entidades por DTOs en controladores
Se corrigieron errores de conexión a base de datos
Se solucionó la generación de migraciones
Se corrigió el retorno de Ids
Se corrigieron consultas SQL incorrectas
Se implementó soft delete
Se corrigieron errores de inyección de dependencias
Se registró IDbConnection para uso con Dapper
14. Estado del proyecto

Completado:

Authors
Books
Loans
Reports

Pendiente:

Frontend básico con gestión de Authors, Books y Loans
Pantalla de reportes
Manejo de estados (loading, empty, error)
15. Decisiones técnicas
Uso de arquitectura por capas para escalabilidad
Separación de lectura (Dapper) y escritura (EF Core)
Uso de DTOs para desacoplamiento
Consultas optimizadas en base de datos
Validaciones en dominio para reglas de negocio