EncodeChallenge — Prueba Técnica Fullstack

Stack

Backend: .NET 9, ASP.NET Core Web API, Entity Framework Core, PostgreSQL, MediatR, Repository, Unit of Work, JWT.
Frontend: Angular 20 standalone components + Bootstrap.
Base de datos: PostgreSQL en Docker.


Cómo levantar todo con Docker

Desde la raíz del repositorio:

bash
docker compose up --build


Servicios:

Frontend: http://localhost:4200
API: http://localhost:5000
PostgreSQL: localhost:5432

La API aplica la migración inicial y ejecuta un seed al iniciar.

Usuario de prueba
{

Email: demo@encodechallenge.local
Password: Demo123!
Equipo: Demo Team
}

También podés crear usuarios nuevos desde la pantalla de registro.

Ejecutar backend local sin Docker:

Ejecutar el proyecto webApi
- .NET 9 SDK.
- PostgreSQL local o contenedor PostgreSQL.




Ejecutar frontend local sin Docker:

Requisitos:

- Node.js compatible con Angular 20.

correr npm start


Incluye tests unitarios básicos para reglas de dominio/aplicación y un smoke test de integración para verificar que '/tasks' exige JWT.

Decisiones de diseño:

- Separé Core,Infrastructure y Presentation para no mezclar HTTP, reglas de negocio y acceso a datos.
- Usé CQRS con MediatR para que cada caso de uso tenga un handler claro y testeable.
- Sumé TaskPolicyService para centralizar reglas de acceso/permisos sobre tareas sin convertir los handlers en servicios gigantes.
- Usé repositories específicos y Unit of Work para desacoplar EF Core de la lógica de aplicación sin tratar de caer en algo generico.
- El TeamId se obtiene desde el JWT, nunca desde el frontend, para evitar acceso a tareas de otros equipos.
