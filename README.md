# Sales Commissions Calculator

Aplicación web para calcular comisiones de ventas según el país de operación del vendedor. Desarrollada con arquitectura en capas usando ASP.NET Core Web API y SQL Server.

---

## Descripción

Esta herramienta permite a los vendedores calcular de forma rápida su comisión mensual ingresando sus ventas totales, descuentos aplicados y el país donde operan. El sistema aplica automáticamente la tasa de comisión correspondiente a cada país.

### Reglas de negocio

| País | Tasa de comisión | Fórmula |
|------|-----------------|---------|
| India | 10% | (Ventas - Descuentos) x 0.10 |
| Estados Unidos | 15% | (Ventas - Descuentos) x 0.15 |
| Reino Unido | 12% | (Ventas - Descuentos) x 0.12 |

---

## Arquitectura en capas

El proyecto está organizado en 5 proyectos que representan las 3 capas de la arquitectura:

```
SalesCommissions/
├── SalesCommissions.Domain/         <- Entidades del negocio
├── SalesCommissions.Application/    <- Logica de negocio y casos de uso
├── SalesCommissions.Persistence/    <- Acceso a datos con Entity Framework
├── SalesCommissions.API/            <- Endpoints HTTP (ASP.NET Core)
└── SalesCommissions.Frontend/       <- Interfaz de usuario (HTML/CSS/JS)
```

### Capa de presentacion

Contiene el Frontend (HTML/CSS/JS) que el usuario ve e interactua, y el Controller de la API que recibe y responde las peticiones HTTP.

### Capa de logica de negocio

Contiene `CommissionService` que aplica la formula `(Ventas - Descuentos) x Tasa` usando las reglas de comision por pais consultadas desde la base de datos.

### Capa de datos

Contiene `CountryRuleRepository` y `AppDbContext` que se comunican con SQL Server para leer las reglas de comision registradas por pais.

---

## Tecnologias

- Backend: C# con ASP.NET Core Web API (.NET 8)
- Frontend: HTML5, CSS3, JavaScript
- Base de datos: SQL Server
- ORM: Entity Framework Core 9

---

## Instalacion y ejecucion local

### Requisitos previos

- .NET 8 SDK
- SQL Server (local o Express)
- Visual Studio 2022 o superior

### Pasos

**1. Clona el repositorio**

```bash
git clone https://github.com/TUUSUARIO/SalesCommissions.git
cd SalesCommissions
```

**2. Configura la cadena de conexion**

Abre `SalesCommissions.API/appsettings.json` y ajusta el servidor si es necesario:

```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Server=localhost;Database=SalesCommissionsDB;Trusted_Connection=True;TrustServerCertificate=True"
  }
}
```

**3. Crea la base de datos**

Abre la Consola del Administrador de Paquetes en Visual Studio y ejecuta:

```powershell
Add-Migration InitialCreate -StartupProject SalesCommissions.API
Update-Database -StartupProject SalesCommissions.API
```

Esto crea automaticamente la base de datos `SalesCommissionsDB` e inserta los registros de India, US y UK.

**4. Ejecuta ambos proyectos**

En Visual Studio configura el inicio multiple:
- Click derecho en la solucion -> Propiedades
- Proyectos de inicio multiples -> Pon en Iniciar: `SalesCommissions.API` y `SalesCommissions.Frontend`
- Presiona F5

**5. Abre la aplicacion**

- Frontend: https://localhost:7203
- API: https://localhost:7202/api/commissions/calculate

---

## API Reference

### Calcular comision

```
POST /api/commissions/calculate
Content-Type: application/json
```

Request body:

```json
{
  "country": "US",
  "totalSales": 10000,
  "discounts": 500
}
```

Response:

```json
{
  "country": "US",
  "netSales": 9500.00,
  "commissionRate": 0.15,
  "commissionAmount": 1425.00
}
```

---

## Base de datos

La tabla `CountryRules` almacena las reglas de comision por pais:

```sql
SELECT * FROM CountryRules;
-- Id | Country | CommissionRate
-- 1  | India   | 0.10
-- 2  | US      | 0.15
-- 3  | UK      | 0.12
```

---

## Autor

Desarrollado como proyecto academico - Programacion II
Instituto Tecnologico de Las Americas (ITLA)
