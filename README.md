# Prueba Técnica Full Stack — Cadena de Valor Logística

Aplicación Full Stack para la gestión de **admisión, liquidación, facturación y consulta de envíos**, desarrollada bajo **Arquitectura Hexagonal (.NET 10)** en el backend y **Arquitectura Orientada a Dominios (DDD) con Signals (Angular 22+)** en el frontend, con autenticación **JWT Bearer**.

---

## Stack Tecnológico

* **Backend:** .NET 10 API REST, Arquitectura Hexagonal (Puertos y Adaptadores), EF Core / Dapper, JWT Bearer, `IExceptionHandler` + `ProblemDetails` (RFC 7807), Swagger / OpenAPI, xUnit.
* **Frontend:** Angular 22+ (Standalone Components, `inject()`, `signal()`, `computed()`, `effect()`, Guards `CanActivateFn`, HTTP Interceptor funcional).

---

## Estructura del Repositorio

```text
.
├── backend/
│   ├── Logistics.slnx
│   ├── Logistics.Domain/
│   │   ├── Entities/
│   │   ├── ValueObjects/
│   │   ├── Enums/
│   │   ├── Exceptions/
│   │   └── Services/
│   ├── Logistics.Application/
│   │   ├── Interfaces/
│   │   │   ├── Repositories/
│   │   │   └── Services/
│   │   ├── Features/
│   │   │   ├── Authentication/
│   │   │   ├── Shipments/
│   │   │   ├── Billing/
│   │   │   └── Reports/
│   │   ├── DTOs/
│   │   └── Validators/
│   ├── Logistics.Infrastructure/
│   │   ├── Persistence/
│   │   │   ├── Context/
│   │   │   ├── Configurations/
│   │   │   ├── Repositories/
│   │   │   └── Seed/
│   │   ├── Security/
│   │   └── DependencyInjection.cs
│   └── Logistics.API/
│       ├── Controllers/
│       ├── Middleware/
│       ├── Extensions/
│       └── Program.cs
├── frontend/
└── tests/
    └── Logistics.Domain.Tests/
```

---

## Instrucciones de Ejecución

### 1. Backend (.NET 10)

```powershell
cd backend
dotnet restore
dotnet build
dotnet run --project Logistics.API
```

* **Swagger UI:** `https://localhost:<puerto>/swagger` (soporte para autenticación `Bearer <token>`).

### 2. Frontend (Angular 22+)

```powershell
cd frontend
npm install
ng serve
```

* **Aplicación web:** `http://localhost:4200`

---

## Credenciales de Acceso (Usuario de Prueba)

El sistema aprovisiona automáticamente un usuario de prueba mediante **Data Seeding idempotente** en la capa de Infraestructura (con contraseña almacenada en hash):

* **Usuario:** `operador.logistica`
* **Contraseña:** `Logistica2026!`

---

## Reglas de Negocio

* **Liquidación por peso:** Hasta `5 kg` tarifa base fija (`$45.000`); superior a `5 kg` suma `$2.000` por cada kg adicional.
* **Cargo por valor declarado:** Porcentaje sobre el **Valor Bruto** según rango (`1.0%`, `1.5%`, `2.5%`, `3.0%`, `4.0%`). Tope máximo: `$1.500.000`.
* **Límite volumétrico:** Máximo `1.2 m³` (`Largo × Ancho × Alto`).
* **Impuestos:** IVA del `19%` calculado sobre `Subtotal = Valor Bruto + Cargo por Valor Declarado`.
* **Consecutivo de remesa:** Secuencial iniciando en `1000001`.
* **Facturación:** La factura se emite siempre a nombre del remitente.

---

## Decisiones Arquitectónicas

1. **Arquitectura Hexagonal en .NET 10:** Separación estricta entre `Logistics.Domain` (reglas puras sin dependencias externas), `Logistics.Application` (casos de uso y puertos), `Logistics.Infrastructure` (adaptadores de salida) y `Logistics.API` (controladores, `IExceptionHandler` con `ProblemDetails` y Swagger).
2. **Cero confianza en el cliente:** El frontend realiza pre-cálculo reactivo en vivo, pero al persistir la venta el Dominio en el backend recalcula y valida todas las reglas de negocio.
3. **Angular 22+ con DDD y Signals:** Organización por dominios funcionales con *Standalone Components*, inyección con `inject()`, reactividad con `signal()` / `computed()` / `effect()`, protección de rutas mediante `CanActivateFn` e interceptor funcional para adjuntar el JWT y manejar respuestas `401`.
