Biblioteca API - Prueba Técnica
1. Descripción

Aplicación full stack desarrollada en .NET 10 (ASP.NET Core) y React para la gestión de una biblioteca.

Incluye módulos de autores, libros, préstamos y reportes, implementando arquitectura por capas, uso de DTOs, separación de responsabilidades y optimización de consultas mediante Entity Framework Core y Dapper.

2. Arquitectura

El sistema está organizado en cuatro capas principales:

Api: expone endpoints HTTP y maneja entrada/salida
Application: contiene DTOs y contratos (interfaces)
Core: implementa la lógica de negocio (Domains)
Infrastructure: gestiona persistencia, repositorios y consultas

Flujo de ejecución:

Controller → Domain → Infrastructure → Base de datos

3. Tecnologías

Backend:

.NET 10 (ASP.NET Core)
Entity Framework Core
Dapper
SQL Server
Swagger (OpenAPI)

Frontend:

React (Vite)
TailwindCSS
Axios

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
Carga de imagen de portada (upload)
Visualización de portada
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

Endpoint:

GET /api/Reports/summary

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
POST /api/Books/{id}/upload-cover

Loans

POST /api/Loans/Create
GET /api/Loans/List
POST /api/Loans/{id}/return

Reports

GET /api/Reports/summary

6. Análisis de queries (reportes)

Las consultas de reportes se implementan con Dapper directamente en SQL para maximizar rendimiento.

Ejemplo conceptual:

Top autores por páginas:

Uso de SUM(NumberOfPages)
GROUP BY AuthorId
ORDER BY DESC
TOP 5

Autores sin libros:

LEFT JOIN Authors - Books
WHERE Book.Id IS NULL

Promedio de páginas:

AVG(NumberOfPages)

Total libros por autor:

COUNT(*)
GROUP BY AuthorId
ORDER BY DESC

Eficiencia:

Las consultas se ejecutan en base de datos evitando traer datos innecesarios
Se utilizan agregaciones SQL (SUM, COUNT, AVG)
Se evita problema N+1 al no iterar entidades en memoria

7. Frontend

La aplicación frontend incluye:

Pantalla de Authors:

Listar
Crear
Editar
Eliminar

Pantalla de Books:

Listar
Crear
Editar
Eliminar
Filtro por autor
Subida de portada
Visualización de imagen

Pantalla de Loans:

Crear préstamo
Listar activos/devueltos
Devolver libro

Pantalla de Reports:

Consumo de /api/reports/summary
Visualización en tabla

Manejo de estados:

Loading
Error
Empty state

Validaciones:

Campos obligatorios
Mensajes claros al usuario

Diseño:

Minimalista
Responsive básico
Enfocado en usabilidad

8. Uso de DTOs

Se implementó el uso de DTOs para desacoplar la API de las entidades de base de datos.

Beneficios:

Evita ciclos de serialización
Mejora la mantenibilidad
Controla la información expuesta

9. Persistencia y consultas

Entity Framework Core se utiliza para:

Create
Update
Delete

Dapper se utiliza para:

Listados
Reportes
Consultas optimizadas

Se evita N+1 mediante:

Consultas directas SQL
Proyecciones controladas
Uso adecuado de Include cuando aplica

10. Reglas de negocio

No se permite eliminar un autor con libros asociados
Eliminación lógica mediante la propiedad IsDeleted
Exclusión de registros eliminados en consultas
Validación de existencia antes de actualizar
Control de disponibilidad en préstamos

11. Paginación, filtros y ordenamiento

El endpoint permite:

Paginación mediante Page y PageSize
Filtrado por Name y Country
Ordenamiento dinámico por columnas
Dirección ascendente o descendente

Ejemplo:

/api/Author/List?page=1&pageSize=5&name=Gabriel&sortBy=Name&sortDirection=asc

12. Migraciones y base de datos

Crear migración:

dotnet ef migrations add InitialCreate --project Infrastructure --startup-project Api

Aplicar migraciones:

dotnet ef database update --project Infrastructure --startup-project Api

13. Configuración

En appsettings.json:

"ConnectionStrings": {
"DefaultConnection": "Server=.;Database=LibraryDb;Trusted_Connection=True;TrustServerCertificate=True;"
}

14. Ejecución

Backend:

cd Api
dotnet run

Swagger:

http://localhost:5088/swagger/index.html

Frontend:

cd frontend
npm install
npm run dev

Aplicación:

http://localhost:5173

15. Manejo de archivos (portadas)

Las imágenes se almacenan en:

wwwroot/covers

Se exponen mediante archivos estáticos:

UseStaticFiles()

La URL se guarda en base de datos como:

/covers/nombre-imagen.jpg

16. Debugging y corrección de bugs

BUG 1: Swagger no aparecía
Causa: middleware no configurado
Solución: habilitación en Program.cs

BUG 2: Error de CORS
Causa: frontend y backend en diferentes puertos
Solución: configuración de política CORS

BUG 3: Conflicto en rutas
Causa: {id} capturaba "List"
Solución: uso de {id:int}

BUG 4: Error tabla inexistente
Causa: migraciones no aplicadas
Solución: ejecutar database update

BUG 5: Datos no renderizados en frontend
Causa: uso incorrecto de res.data.items
Solución: ajuste a res.data

BUG 6: Error carga de imágenes (404)
Causa: ruta incorrecta y static files no configurados
Solución: uso de UseStaticFiles y rutas relativas

17. Documentación Swagger

Swagger disponible en:

/swagger/index.html

Incluye:

Descripción de endpoints
Parámetros
Códigos de respuesta (200, 201, 400, 404, 409)
Ejemplos básicos

Endpoints documentados especialmente:

Carga de portada (multipart/form-data)
/api/Loans/{id}/return

18. Decisiones técnicas

Uso de arquitectura por capas para escalabilidad
Separación de lectura (Dapper) y escritura (EF Core)
Uso de DTOs para desacoplamiento
Consultas optimizadas en base de datos
Validaciones en dominio para reglas de negocio