Bloque A — Arquitectura

1. ¿Por qué separás el código en capas?

Separé el backend en Presentation, Application, Domain, Persistence e Identity para que cada parte tenga una responsabilidad clara. WebApi recibe HTTP, Application contiene los casos de uso, Domain contiene las entidades y reglas de negocio, Persistence implementa EF Core/PostgreSQL e Identity implementa JWT y hashing de contraseñas. Esto facilita mantener, testear y cambiar partes del sistema sin romper todo.

2. ¿Qué es Repository? ¿Qué ventaja da y cuándo puede ser sobreingeniería?

Repository es un patrón que encapsula el acceso a datos. En vez de que los handlers usen directamente EF Core, dependen de interfaces como ITaskRepository. La ventaja es desacoplar la lógica de aplicación de la persistencia. Puede ser sobreingeniería cuando la app es muy chica y el repository solo copia métodos de EF Core sin agregar intención ni reglas.

Bloque B — Autenticación

3. ¿Cómo funciona JWT?

Un JWT es un token firmado que contiene claims como el id del usuario, email y equipo. Como está firmado, la API puede validar que no fue modificado sin consultar la base de datos en cada request. En esta app el token incluye `UserId` y `TeamId`, que se usan para filtrar tareas por equipo.
 4. ¿Dónde guardás el JWT en frontend y qué riesgo tiene?

Lo guardo en `localStorage` porque la consigna lo pide y simplifica la prueba. El riesgo es que si la app tiene una vulnerabilidad, un script malicioso podría leer el token. En producción se puede evaluar usar cookies con protección CSRF según el uso.
Bloque C — Angular

7. ¿Qué es un componente Standalone?

Un componente standalone no necesita declararse dentro de un NgModule. Importa directamente lo que necesita, como ReactiveFormsModule o RouterLink. Es el enfoque moderno de Angular.

8. ¿Qué es un Guard y cómo lo usaste?

Un Guard decide si una ruta puede activarse o no. En esta app el `authGuard` revisa si hay JWT válido; si no existe o está vencido, redirige al login.

9. Diferencia entre Service y Component

Un Component maneja la vista, eventos y estado visual. Un Service encapsula lógica reutilizable, como llamadas HTTP o manejo de autenticación. Por ejemplo, `TasksService` habla con la API y `TasksPageComponent` muestra los datos.

Bloque D — Multi-tenancy

 10. ¿Qué es multi-tenant?

Multi-tenant es una arquitectura donde una misma aplicación atiende a varios clientes o equipos manteniendo sus datos separados. Enfoques comunes:

- Base de datos separada por tenant: más aislamiento, más costo operativo.
- Esquema separado por tenant: buen aislamiento intermedio, más complejidad de migraciones.
- Misma tabla con discriminador: más simple y barato, pero hay que filtrar siempre por tenant.

11. ¿Qué cambiarías para aplicar multi-tenancy?

Esta app ya usa un enfoque simple de discriminador porque las tareas tienen TeamId. Para escalarlo, reforzaría filtros globales por tenant en EF Core, centralizaría la obtención del tenant desde el usuario autenticado y agregaría pruebas para garantizar que un equipo no vea datos de otro. Impactaría sobre todo en `AppDbContext`, repositories y autorización.
