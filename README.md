# Prueba Técnica Full Stack — Cadena de Valor Logística

Solución Full Stack para la gestión de **admisión, liquidación tarifaria en vivo, facturación y auditoría de envíos**, implementada bajo **Arquitectura Hexagonal (Puertos y Adaptadores)** en **.NET 10** y **Arquitectura Orientada a Dominios (DDD) con Signals** en **Angular 22+**, protegida con **JWT Bearer** y respaldada por **SQL Server**.

---

## Tabla de Contenidos

1. [Descripción General del Proyecto](#1-descripción-general-del-proyecto)
2. [Tecnologías, Herramientas y Versiones](#2-tecnologías-herramientas-y-versiones)
3. [Arquitectura y Estructura del Repositorio](#3-arquitectura-y-estructura-del-repositorio)
4. [Requisitos Previos e Instalación de Herramientas](#4-requisitos-previos-e-instalación-de-herramientas)
5. [Configuración de SQL Server y Scripts SQL](#5-configuración-de-sql-server-y-scripts-sql)
6. [Configuración del Backend (.NET 10)](#6-configuración-del-backend-net-10)
7. [Configuración del Frontend (Angular 22+)](#7-configuración-del-frontend-angular-22)
8. [Reglas de Negocio y Algoritmos de Liquidación](#8-reglas-de-negocio-y-algoritmos-de-liquidación)
9. [Endpoints y Documentación de API](#9-endpoints-y-documentación-de-api)
10. [Pruebas y Validación](#10-pruebas-y-validación)
11. [Generación e Impresión de Documentos](#11-generación-e-impresión-de-documentos)
12. [Ejecución Completa de la Aplicación (Inicio Rápido)](#12-ejecución-completa-de-la-aplicación-inicio-rápido)
13. [Credenciales de Prueba](#13-credenciales-de-prueba)
14. [Despliegue a Producción](#14-despliegue-a-producción)
15. [Decisiones Arquitectónicas y Justificación Técnica](#15-decisiones-arquitectónicas-y-justificación-técnica)
16. [Observaciones de Ingeniería y Consideraciones Críticas](#16-observaciones-de-ingeniería-y-consideraciones-críticas)
17. [Matriz de Cumplimiento de la Prueba Técnica](#17-matriz-de-cumplimiento-de-la-prueba-técnica)

---

## 1. Descripción General del Proyecto

### Objetivo y Problema que Resuelve
Digitalizar y controlar de extremo a extremo la operación de admisión de paquetes de una cadena logística, eliminando errores de digitación, asegurando que la liquidación de tarifas e impuestos responda en tiempo real a parámetros configurados en base de datos (sin valores quemados en código) y garantizando trazabilidad mediante un consecutivo único de remesa, facturación a nombre del remitente y un módulo de auditoría y reimpresión.

### Flujo Funcional Completo
1. **Autenticación del operador:** El operador inicia sesión en `/login`; el backend valida la contraseña contra el hash PBKDF2-SHA256 almacenado en SQL Server y emite un JWT firmado.
2. **Registro de remitente y destinatario:** Captura estructurada con tipo/número de documento, 4 casillas independientes de nombre y apellido, ciudad capital desde catálogo en BD, dirección y teléfono con controles estrictos de teclado (`appStrictInput`) y revalidación en servidor.
3. **Captura de información del paquete:** Ingreso de largo, ancho, alto (m), peso (kg) y valor declarado (COP).
4. **Validación de dimensiones y peso:** Cálculo reactivo de volumen (`L × A × H`). Se bloquea la operación si supera `1.2 m³` o si el valor declarado supera `$1.500.000 COP`.
5. **Liquidación de tarifas:** Pre-liquidación reactiva en vivo en Angular (`signal()`, `computed()`, `effect()`) alimentada por `GET /api/parameters` (con actualización al enfocar ventana y polling cada 10 segundos).
6. **Cálculo del IVA y principio de cero confianza:** Al confirmar, `Logistics.Domain` recalcula peso, recargo, subtotal e IVA (`19%`) directamente contra los parámetros vigentes en SQL Server.
7. **Confirmación de venta y consecutivo de remesa:** SQL Server asigna el consecutivo mediante `dbo.SeqNumeroRemesa` iniciando en `1000001`.
8. **Generación e impresión de remesa y factura:** Modales independientes para imprimir la Guía/Remesa (con código de barras visual) y la Factura de Venta (siempre a nombre del remitente).
9. **Consulta de reportes y reimpresión:** Módulo `/reports` con tarjetas KPI, buscador, filtro por rango de fechas (`Desde` / `Hasta`), paginación, exportación CSV y botones **Imprimir Guía** e **Imprimir Factura** por transacción.

---

## 2. Tecnologías, Herramientas y Versiones

> Versiones verificadas directamente desde `*.csproj`, `package.json` y el entorno local.

### Backend
| Tecnología | Versión en Proyecto | Uso |
|---|---|---|
| **.NET Target Framework** | `net10.0` (SDK verificado: `11.0.101`) | Runtime y compilación de la API y capas |
| **ASP.NET Core Web API** | `.NET 10` | Controladores REST, `IExceptionHandler`, `ProblemDetails` |
| **C#** | `14` (`ImplicitUsings` + `Nullable` habilitados) | Lenguaje principal |
| **Entity Framework Core (SQL Server)** | `10.0.0` | Persistencia ORM, Fluent API (`IEntityTypeConfiguration`) |
| **Microsoft.AspNetCore.Authentication.JwtBearer** | `10.0.0` | Validación de tokens JWT Bearer |
| **System.IdentityModel.Tokens.Jwt** | `8.25.0` | Generación y firma HMAC-SHA256 de JWT |
| **Swashbuckle.AspNetCore / OpenApi** | `10.1.0` / `10.0.16` | Swagger UI y especificación OpenAPI con esquema Bearer |
| **xUnit + Visual Studio Runner** | `2.9.3` / `3.0.2` | Pruebas unitarias y de integración |
| **EF Core InMemory / Mvc.Testing** | `10.0.0` | Pruebas de repositorios, seeding e integración HTTP |
| **Dapper** | *No utilizado* | Toda la persistencia se implementó con EF Core 10 |

### Frontend
| Tecnología | Versión en `package.json` | Uso |
|---|---|---|
| **Angular** | `^22.3.0` | Standalone Components, Signals, Guards, Interceptor |
| **Angular CLI / Build** | `^22.3.1` | Compilación y servidor de desarrollo |
| **TypeScript** | `~6.0.2` | Tipado estricto en modelos, servicios y componentes |
| **RxJS** | `~7.8.0` | Manejo de flujos HTTP, `interval`, `forkJoin` |
| **Bootstrap Icons** | `^1.13.2` | Iconografía en navegación, formularios, KPIs y modales |
| **SCSS** | Nativo en Angular CLI | Variables CSS (`variables.scss`) y estilos compartidos |
| **Vitest + jsdom** | `^5.0.0` / `^31.0.0` | Pruebas unitarias (`ng test`) |
| **Prettier** | `^3.8.1` | Formateo de código |
| **Node.js / npm** | `v26.13.0` / `11.20.0` | Entorno de ejecución y gestor de paquetes |

### Comandos para verificar versiones instaladas
```powershell
dotnet --version
node -v
npm -v
npx ng version
```

---

## 3. Arquitectura y Estructura del Repositorio

```text
Prueba tecnica - Desarrollo Full Stack/
├── README.md
├── backend/
│   ├── Logistics.slnx
│   ├── Logistics.Domain/                  # Núcleo puro (sin dependencias externas)
│   │   ├── Entities/                      # City, DeclaredValueRange, Shipment, SystemParameter, User
│   │   ├── Enums/                         # DocumentType (CC, CE, NIT, Pasaporte)
│   │   ├── Exceptions/                    # BusinessRuleException, NotFoundDomainException, UnauthorizedDomainException
│   │   ├── Services/                      # LiquidationDomainService
│   │   └── ValueObjects/                  # FullName, IdentityDocument, PackageDimensions, ShipmentLiquidation
│   ├── Logistics.Application/             # Casos de uso y Puertos (entrada/salida)
│   │   ├── DependencyInjection.cs
│   │   ├── DTOs/                          # Auth, Billing, Cities, Parameters, Reports, Shipments
│   │   ├── Features/                      # LoginUseCase, CreateShipmentUseCase, Billing*, Cities*, Parameters*, SalesReport*
│   │   ├── Interfaces/
│   │   │   ├── Repositories/              # ICityRepository, IParameterRepository, IShipmentRepository, IUserRepository
│   │   │   └── Services/                  # IPasswordHasher, ITokenService
│   │   └── Validators/                    # CreateShipmentRequestValidator
│   ├── Logistics.Infrastructure/          # Adaptadores de salida (EF Core, SQL Server, JWT, Hash)
│   │   ├── DependencyInjection.cs
│   │   ├── Persistence/
│   │   │   ├── Configurations/            # Mapeos Fluent API a dbo.*
│   │   │   ├── Context/                   # LogisticsDbContext
│   │   │   ├── Repositories/              # CityRepository, ParameterRepository, ShipmentRepository, UserRepository
│   │   │   └── Seed/                      # DatabaseSeeder (idempotente solo-inserción)
│   │   └── Security/                      # JwtOptions, JwtTokenService, Pbkdf2PasswordHasher
│   ├── Logistics.API/                     # Adaptador de entrada HTTP REST
│   │   ├── Controllers/                   # AuthController, BillingController, CitiesController, ParametersController, ReportsController, ShipmentsController
│   │   ├── Extensions/                    # AddJwtAuthentication, AddSwaggerWithJwt
│   │   ├── Middleware/                    # GlobalExceptionHandler (IExceptionHandler -> RFC 7807)
│   │   ├── appsettings.json
│   │   └── Program.cs
│   └── tests/                             # Suite xUnit por capa hexagonal
│       ├── Logistics.Domain.Tests/        # Services/, Entities/, Exceptions/
│       ├── Logistics.Application.Tests/   # Features/, UseCases/
│       ├── Logistics.Infrastructure.Tests/# Repositories/, Persistence/
│       └── Logistics.API.IntegrationTests/# Authentication/, Controllers/, Middleware/
└── frontend/
    ├── package.json
    ├── angular.json
    └── src/
        ├── styles.scss                    # Importación global de variables, inputs y modals
        ├── theme/variables.scss           # Paleta corporativa (--btn-primary, --bg-second, etc.)
        ├── styles/                        # buttons.scss, inputs.scss, modals.scss
        └── app/
            ├── app.routes.ts              # Rutas protegidas con authGuard / guestGuard
            ├── core/                      # auth/ (AuthStore, AuthApiService), guards/, interceptors/, services/api.config.ts
            ├── shared/                    # components/main-layout/, validators/strict-input.directive.ts
            └── features/                  # Organización DDD por dominio funcional
                ├── login/
                ├── dashboard/
                ├── shipments/             # forms/ (sender, recipient, package), pages/shipment-create, services/, models/
                ├── billing/               # modals/ (waybill-modal, invoice-modal), services/, models/
                └── reports/               # sales-summary/, sales-table/, pages/sales-report, services/, models/
```

### Diagrama de Arquitectura Hexagonal y Dependencias

```mermaid
flowchart LR
    UI["Angular 22+ (DDD + Signals)"] -->|HTTP + Bearer JWT| API["Logistics.API\n(Controllers, Swagger, IExceptionHandler)"]
    API --> APP["Logistics.Application\n(UseCases, DTOs, Validators, Ports)"]
    INFRA["Logistics.Infrastructure\n(EF Core 10, Repositories, JWT, PBKDF2, Seeder)"] -->|Implementa Puertos| APP
    APP --> DOM["Logistics.Domain\n(Entities, ValueObjects, LiquidationDomainService, Exceptions)"]
    INFRA --> DB[("SQL Server\nLogisticaDb")]
```

### Flujo de Comunicación (Registro y Liquidación de Envío)

```mermaid
sequenceDiagram
    actor Op as Operador
    participant NG as Angular (ShipmentCreatePage)
    participant INT as authInterceptor
    participant API as ShipmentsController
    participant UC as CreateShipmentUseCase
    participant DOM as LiquidationDomainService
    participant DB as SQL Server (LogisticaDb)

    Op->>NG: Completa remitente, destinatario y paquete
    NG->>INT: GET /api/parameters (vivo)
    INT->>API: Authorization: Bearer <JWT>
    API-->>NG: Límites, tarifas, IVA y rangos
    Note over NG: signal() / computed() pre-liquida en pantalla
    Op->>NG: Clic en "Registrar envío"
    NG->>INT: POST /api/shipments
    INT->>API: POST /api/shipments + Bearer <JWT>
    API->>UC: ExecuteAsync(request, userId)
    UC->>DB: Verifica ciudades y lee parámetros vigentes
    UC->>DOM: Calculate(dimensions, weight, declaredValue, params, ranges)
    DOM-->>UC: ShipmentLiquidation (o BusinessRuleException -> 422)
    UC->>DB: INSERT dbo.Envios (NEXT VALUE FOR dbo.SeqNumeroRemesa)
    DB-->>UC: WaybillNumber (1000001+)
    UC-->>API: CreateShipmentResponse (201 Created)
    API-->>NG: Muestra remesa y botones Remesa/Factura
```

---

## 4. Requisitos Previos e Instalación de Herramientas

| Herramienta | Mínimo / Recomendado | Enlace Oficial |
|---|---|---|
| **.NET SDK** | `.NET 10.0` (probado con `11.0.101`) | https://dotnet.microsoft.com/download |
| **Node.js & npm** | `Node 22+` / `npm 10+` | https://nodejs.org/ |
| **Angular CLI** | `22.x` (`npx ng` incluido en `devDependencies`) | https://angular.dev/installation |
| **SQL Server** | SQL Server 2019 / 2022 / Express / LocalDB | https://www.microsoft.com/sql-server/sql-server-downloads |
| **SSMS / Azure Data Studio** | Última versión estable | https://learn.microsoft.com/sql/ssms/download-sql-server-management-studio-ssms |
| **Git** | `2.40+` | https://git-scm.com/downloads |

---

## 5. Configuración de SQL Server y Scripts SQL

> **Nota de verificación del repositorio:** Actualmente el proyecto no incluye una carpeta `Migrations/` de EF Core ni archivos `.sql` separados en el repositorio; el esquema se define mediante Fluent API en `Logistics.Infrastructure/Persistence/Configurations/`. A continuación se entregan los **scripts SQL exactos** correspondientes al modelo implementado en `LogisticsDbContext` para crear e inicializar `LogisticaDb`.

### Orden de ejecución SQL
1. Creación de la base de datos `LogisticaDb`.
2. Creación de la secuencia `dbo.SeqNumeroRemesa` (consecutivo `1000001+`).
3. Creación de tablas (`dbo.Usuarios`, `dbo.Ciudades`, `dbo.ParametrosSistema`, `dbo.RangosValorDeclarado`, `dbo.Envios`).
4. Carga inicial idempotente (`IF NOT EXISTS`) de parámetros de negocio, rangos de valor declarado y ciudades capitales de Colombia. *(El usuario de prueba `operador.logistica` se crea automáticamente al arrancar el backend mediante `DatabaseSeeder` con hash PBKDF2-SHA256).*

### 5.1 Creación de Base de Datos y Secuencia

```sql
IF DB_ID(N'LogisticaDb') IS NULL
BEGIN
    CREATE DATABASE [LogisticaDb];
END
GO

USE [LogisticaDb];
GO

-- Secuencia atómica y segura ante concurrencia para el Número de Remesa (inicia en 1000001)
IF OBJECT_ID(N'dbo.SeqNumeroRemesa', N'SO') IS NULL
BEGIN
    CREATE SEQUENCE dbo.SeqNumeroRemesa
        AS BIGINT
        START WITH 1000001
        INCREMENT BY 1
        NO CACHE;
END
GO
```

### 5.2 Estructura Real de Tablas (mapeada a `IEntityTypeConfiguration`)

- **`dbo.Usuarios`**: Almacena operadores autorizados (`Id` PK, `Username` único, `PasswordHash` PBKDF2-SHA256).
- **`dbo.Ciudades`**: Catálogo de ciudades capitales de Colombia (`Codigo` PK).
- **`dbo.ParametrosSistema`**: Parámetros tarifarios y límites modificables en caliente (`Clave` PK).
- **`dbo.RangosValorDeclarado`**: Rangos de recargo porcentual sobre valor bruto (`Codigo` PK).
- **`dbo.Envios`**: Registra cada venta con el consecutivo `NumeroRemesa` (`NEXT VALUE FOR dbo.SeqNumeroRemesa`), snapshot completo de remitente, destinatario, paquete y liquidación financiera (para garantizar inmutabilidad histórica en remesas y facturas).

```sql
IF OBJECT_ID(N'dbo.Usuarios', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.Usuarios (
        Id UNIQUEIDENTIFIER NOT NULL PRIMARY KEY,
        Username NVARCHAR(100) NOT NULL,
        NombreCompleto NVARCHAR(150) NOT NULL,
        Rol NVARCHAR(50) NOT NULL,
        PasswordHash NVARCHAR(255) NOT NULL,
        Activo BIT NOT NULL,
        FechaCreacion DATETIME2 NOT NULL
    );
    CREATE UNIQUE INDEX IX_Usuarios_Username ON dbo.Usuarios (Username);
END
GO

IF OBJECT_ID(N'dbo.Ciudades', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.Ciudades (
        Codigo NVARCHAR(10) NOT NULL PRIMARY KEY,
        Nombre NVARCHAR(100) NOT NULL,
        Departamento NVARCHAR(100) NOT NULL,
        Activo BIT NOT NULL
    );
END
GO

IF OBJECT_ID(N'dbo.ParametrosSistema', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.ParametrosSistema (
        Clave NVARCHAR(100) NOT NULL PRIMARY KEY,
        ValorDecimal DECIMAL(18, 4) NOT NULL,
        Descripcion NVARCHAR(255) NOT NULL,
        Unidad NVARCHAR(30) NULL,
        FechaActualizacion DATETIME2 NOT NULL
    );
END
GO

IF OBJECT_ID(N'dbo.RangosValorDeclarado', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.RangosValorDeclarado (
        Codigo NVARCHAR(50) NOT NULL PRIMARY KEY,
        ValorMinimo DECIMAL(18, 2) NOT NULL,
        ValorMaximo DECIMAL(18, 2) NOT NULL,
        PorcentajeRecargo DECIMAL(5, 2) NOT NULL,
        Activo BIT NOT NULL
    );
END
GO

IF OBJECT_ID(N'dbo.Envios', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.Envios (
        Id UNIQUEIDENTIFIER NOT NULL PRIMARY KEY,
        NumeroRemesa BIGINT NOT NULL CONSTRAINT DF_Envios_NumeroRemesa DEFAULT (NEXT VALUE FOR dbo.SeqNumeroRemesa),
        FechaCreacion DATETIME2 NOT NULL,
        RemitenteTipoDocumento NVARCHAR(20) NOT NULL,
        RemitenteNumeroDocumento NVARCHAR(30) NOT NULL,
        RemitentePrimerNombre NVARCHAR(60) NOT NULL,
        RemitenteSegundoNombre NVARCHAR(60) NULL,
        RemitentePrimerApellido NVARCHAR(60) NOT NULL,
        RemitenteSegundoApellido NVARCHAR(60) NULL,
        RemitenteCiudadCodigo NVARCHAR(10) NOT NULL,
        RemitenteDireccion NVARCHAR(200) NOT NULL,
        RemitenteTelefono NVARCHAR(20) NOT NULL,
        DestinatarioTipoDocumento NVARCHAR(20) NOT NULL,
        DestinatarioNumeroDocumento NVARCHAR(30) NOT NULL,
        DestinatarioPrimerNombre NVARCHAR(60) NOT NULL,
        DestinatarioSegundoNombre NVARCHAR(60) NULL,
        DestinatarioPrimerApellido NVARCHAR(60) NOT NULL,
        DestinatarioSegundoApellido NVARCHAR(60) NULL,
        DestinatarioCiudadCodigo NVARCHAR(10) NOT NULL,
        DestinatarioDireccion NVARCHAR(200) NOT NULL,
        DestinatarioTelefono NVARCHAR(20) NOT NULL,
        LargoM DECIMAL(10, 4) NOT NULL,
        AnchoM DECIMAL(10, 4) NOT NULL,
        AltoM DECIMAL(10, 4) NOT NULL,
        VolumenM3 DECIMAL(10, 4) NOT NULL,
        PesoKg DECIMAL(10, 2) NOT NULL,
        ValorDeclarado DECIMAL(18, 2) NOT NULL,
        ValorBruto DECIMAL(18, 2) NOT NULL,
        PorcentajeRecargoAplicado DECIMAL(5, 2) NOT NULL,
        CargoValorDeclarado DECIMAL(18, 2) NOT NULL,
        Subtotal DECIMAL(18, 2) NOT NULL,
        PorcentajeIvaAplicado DECIMAL(5, 2) NOT NULL,
        ValorIva DECIMAL(18, 2) NOT NULL,
        TotalPagar DECIMAL(18, 2) NOT NULL,
        UsuarioId UNIQUEIDENTIFIER NULL,
        CONSTRAINT FK_Envios_Ciudades_Remitente FOREIGN KEY (RemitenteCiudadCodigo) REFERENCES dbo.Ciudades(Codigo),
        CONSTRAINT FK_Envios_Ciudades_Destinatario FOREIGN KEY (DestinatarioCiudadCodigo) REFERENCES dbo.Ciudades(Codigo)
    );
    CREATE UNIQUE INDEX IX_Envios_NumeroRemesa ON dbo.Envios (NumeroRemesa);
END
GO
```

### 5.3 Data Seeding Idempotente de Parámetros, Rangos y Ciudades

```sql
-- Parámetros de negocio (solo-inserción si la clave no existe; nunca sobrescribe cambios del evaluador)
MERGE dbo.ParametrosSistema AS target
USING (VALUES
    (N'TARIFA_BASE', 45000.0000, N'Tarifa base fija hasta el peso base', N'COP'),
    (N'PESO_BASE_KG', 5.0000, N'Peso máximo incluido en la tarifa base', N'kg'),
    (N'VALOR_KG_ADICIONAL', 2000.0000, N'Valor por cada kilogramo adicional al peso base', N'COP/kg'),
    (N'TOPE_VALOR_DECLARADO', 1500000.0000, N'Valor declarado máximo permitido', N'COP'),
    (N'LIMITE_VOLUMEN_M3', 1.2000, N'Volumen máximo permitido por paquete', N'm3'),
    (N'PORCENTAJE_IVA', 19.0000, N'Porcentaje de IVA aplicable sobre subtotal', N'%')
) AS src (Clave, ValorDecimal, Descripcion, Unidad)
ON target.Clave = src.Clave
WHEN NOT MATCHED THEN
    INSERT (Clave, ValorDecimal, Descripcion, Unidad, FechaActualizacion)
    VALUES (src.Clave, src.ValorDecimal, src.Descripcion, src.Unidad, SYSUTCDATETIME());
GO

-- Rangos de recargo por valor declarado (1%, 1.5%, 2.5%, 3%, 4%)
MERGE dbo.RangosValorDeclarado AS target
USING (VALUES
    (N'R1', 1.00, 100000.00, 1.00, 1),
    (N'R2', 100001.00, 500000.00, 1.50, 1),
    (N'R3', 500001.00, 750000.00, 2.50, 1),
    (N'R4', 750001.00, 1000000.00, 3.00, 1),
    (N'R5', 1000001.00, 1500000.00, 4.00, 1)
) AS src (Codigo, ValorMinimo, ValorMaximo, PorcentajeRecargo, Activo)
ON target.Codigo = src.Codigo
WHEN NOT MATCHED THEN
    INSERT (Codigo, ValorMinimo, ValorMaximo, PorcentajeRecargo, Activo)
    VALUES (src.Codigo, src.ValorMinimo, src.ValorMaximo, src.PorcentajeRecargo, src.Activo);
GO

-- Ciudades capitales de Colombia (32 departamentos + Bogotá D.C.)
MERGE dbo.Ciudades AS target
USING (VALUES
    (N'LET', N'Leticia', N'Amazonas', 1),
    (N'MDE', N'Medellín', N'Antioquia', 1),
    (N'AUC', N'Arauca', N'Arauca', 1),
    (N'BAQ', N'Barranquilla', N'Atlántico', 1),
    (N'BOG', N'Bogotá D.C.', N'Bogotá D.C.', 1),
    (N'CTG', N'Cartagena de Indias', N'Bolívar', 1),
    (N'TUN', N'Tunja', N'Boyacá', 1),
    (N'MZL', N'Manizales', N'Caldas', 1),
    (N'FLA', N'Florencia', N'Caquetá', 1),
    (N'YOP', N'Yopal', N'Casanare', 1),
    (N'PPN', N'Popayán', N'Cauca', 1),
    (N'VUP', N'Valledupar', N'Cesar', 1),
    (N'UIB', N'Quibdó', N'Chocó', 1),
    (N'MTR', N'Montería', N'Córdoba', 1),
    (N'INR', N'Inírida', N'Guainía', 1),
    (N'SJE', N'San José del Guaviare', N'Guaviare', 1),
    (N'NVA', N'Neiva', N'Huila', 1),
    (N'RCH', N'Riohacha', N'La Guajira', 1),
    (N'SMR', N'Santa Marta', N'Magdalena', 1),
    (N'VVC', N'Villavicencio', N'Meta', 1),
    (N'PSO', N'Pasto', N'Nariño', 1),
    (N'CUC', N'Cúcuta', N'Norte de Santander', 1),
    (N'MOC', N'Mocoa', N'Putumayo', 1),
    (N'AXM', N'Armenia', N'Quindío', 1),
    (N'PEI', N'Pereira', N'Risaralda', 1),
    (N'ADZ', N'San Andrés', N'San Andrés y Providencia', 1),
    (N'BGA', N'Bucaramanga', N'Santander', 1),
    (N'SIN', N'Sincelejo', N'Sucre', 1),
    (N'IBE', N'Ibagué', N'Tolima', 1),
    (N'CLO', N'Cali', N'Valle del Cauca', 1),
    (N'MIT', N'Mitú', N'Vaupés', 1),
    (N'PCR', N'Puerto Carreño', N'Vichada', 1)
) AS src (Codigo, Nombre, Departamento, Activo)
ON target.Codigo = src.Codigo
WHEN NOT MATCHED THEN
    INSERT (Codigo, Nombre, Departamento, Activo)
    VALUES (src.Codigo, src.Nombre, src.Departamento, src.Activo);
GO

-- Consultas de verificación
SELECT Clave, ValorDecimal, Unidad, FechaActualizacion FROM dbo.ParametrosSistema;
SELECT Codigo, ValorMinimo, ValorMaximo, PorcentajeRecargo, Activo FROM dbo.RangosValorDeclarado;
SELECT COUNT(*) AS TotalCiudadesActivas FROM dbo.Ciudades WHERE Activo = 1;
```

> **Concurrencia:** El consecutivo `1000001+` se obtiene directamente de `dbo.SeqNumeroRemesa` en SQL Server (`ValueGeneratedOnAdd()`), lo que garantiza atomicidad y ausencia de duplicados ante múltiples peticiones concurrentes.

---

## 6. Configuración del Backend (.NET 10)

### Archivos de configuración
En `backend/Logistics.API/appsettings.json` (se recomienda usar User Secrets o variables de entorno en ambientes reales):
```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Server=localhost,1433;Database=LogisticaDb;User Id=<USUARIO>;Password=<CONTRASEÑA>;TrustServerCertificate=True;"
  },
  "Jwt": {
    "Key": "<CLAVE_SECRETA_MINIMO_32_CARACTERES>",
    "Issuer": "Logistics.API",
    "Audience": "Logistics.Frontend",
    "ExpirationMinutes": 60
  }
}
```

### Características implementadas en `Program.cs`
- **Data Seeding al iniciar:** Ejecuta `DatabaseSeeder.SeedAsync()` de forma idempotente (solo inserta `operador.logistica` si no existe).
- **CORS:** Política `FrontendPolicy` habilitada para `http://localhost:4200`.
- **Excepciones Globales:** `GlobalExceptionHandler` (`IExceptionHandler`) traduce excepciones de dominio a `ProblemDetails` (RFC 7807):
  - `UnauthorizedDomainException` → `401 Unauthorized`
  - `BusinessRuleException` → `422 Unprocessable Entity`
  - `NotFoundDomainException` → `404 Not Found`
  - `ArgumentException` → `400 Bad Request`
  - No controladas → `500 Internal Server Error`
- **Swagger / OpenAPI:** Disponible en desarrollo con soporte `Bearer` en el botón **Authorize**.

### Comandos de restauración, compilación y ejecución
```powershell
cd backend
dotnet restore Logistics.slnx
dotnet build Logistics.slnx
dotnet run --project Logistics.API
```

---

## 7. Configuración del Frontend (Angular 22+)

- **URL de API:** Configurada en `frontend/src/app/core/services/api.config.ts` (`http://localhost:5193/api`).
- **Rutas (`app.routes.ts`):**
  - `/login` protegida con `guestGuard` (redirige a `/dashboard` si ya hay sesión).
  - `/dashboard`, `/shipments` y `/reports` protegidas con `authGuard` (`CanActivateFn`) dentro de `MainLayoutComponent`.
- **Seguridad JWT (`AuthStore` + `authInterceptor`):**
  - `AuthStore` gestiona `token`, `user` e `isAuthenticated` con `signal()` / `computed()` y sincroniza con `sessionStorage` mediante `effect()`.
  - `authInterceptor` adjunta `Authorization: Bearer <token>` a las peticiones salientes (excepto `/api/auth/login`) y ante `HTTP 401` ejecuta `authStore.logout()` redirigiendo a `/login`.
- **Controles de entrada y reactividad:**
  - Directiva `StrictInputDirective` (`[appStrictInput]`) filtra en tiempo real caracteres según modo (`letters`, `digits`, `alphanumeric`, `address`, `decimal`).
  - `PackageFormComponent` usa `signal()`, `computed()` y `effect()` para calcular en vivo volumen, valor bruto, recargo, subtotal, IVA y total con los parámetros de `GET /api/parameters`.

### Comandos de ejecución
```powershell
cd frontend
npm install
npx ng version
npm start
```
Accede en el navegador a **`http://localhost:4200`**.

---

## 8. Reglas de Negocio y Algoritmos de Liquidación

Todas las fórmulas se pre-calculan en `PackageFormComponent` (UX) y se **recalculan y validan obligatoriamente** en `LiquidationDomainService` (Dominio backend):

- **Volumen:** $\text{Volumen} = \text{Largo} \times \text{Ancho} \times \text{Alto}$ (redondeado a 4 decimales, límite $\le 1.2\text{ m}^3$).
- **Valor Bruto:** Si $\text{Peso} \le 5\text{ kg}$ → `$45.000`; si $\text{Peso} > 5\text{ kg}$ → `$45.000 + (\text{Peso} - 5) \times \$2.000$.
- **Cargo por Valor Declarado:** $\text{Valor Bruto} \times \text{Porcentaje según rango}$ (`1.0%`, `1.5%`, `2.5%`, `3.0%`, `4.0%`). Tope máximo: `$1.500.000`.
- **Subtotal:** $\text{Valor Bruto} + \text{Cargo Valor Declarado}$.
- **IVA (19%):** $\text{Subtotal} \times 19\%$.
- **Total a Pagar:** $\text{Subtotal} + \text{IVA}$.

### Escenarios de Referencia Verificados
| Escenario | Peso | Dimensiones | Valor Declarado | Bruto | Recargo | Subtotal | IVA (19%) | Total a Pagar |
|---|---:|---|---:|---:|---:|---:|---:|---:|
| **Ejemplo 1 (1.0%)** | 4 kg | `0.4 × 0.3 × 0.2 m` | `$80.000` | `$45.000,00` | `$450,00` | `$45.450,00` | `$8.635,50` | **`$54.085,50`** |
| **Ejemplo 2 (2.5%)** | 8 kg | `0.5 × 0.5 × 0.4 m` | `$600.000` | `$51.000,00` | `$1.275,00` | `$52.275,00` | `$9.932,25` | **`$62.207,25`** |
| **Ejemplo 3 (4.0%)** | 15 kg | `1.0 × 1.0 × 1.0 m` | `$1.200.000` | `$65.000,00` | `$2.600,00` | `$67.600,00` | `$12.844,00` | **`$80.444,00`** |

### Escenarios de Rechazo
| Escenario | Capa donde se valida | Resultado |
|---|---|---|
| Valor declarado `>= $1.500.001` | Angular (`exceedsDeclaredValueLimit`) + `LiquidationDomainService` | `BusinessRuleException` → `HTTP 422` |
| Volumen `>= 1.21 m³` (ej. `1.35 m³`) | Angular (`exceedsVolumeLimit`) + `LiquidationDomainService` | `BusinessRuleException` → `HTTP 422` |
| Sin JWT / Token expirado | Middleware `[Authorize]` + `authInterceptor` | `HTTP 401 Unauthorized` |

---

## 9. Endpoints y Documentación de API

| Método | Ruta | Descripción | Auth | Respuestas |
|---|---|---|---|---|
| `POST` | `/api/auth/login` | Autentica usuario y emite JWT | No | `200`, `400`, `401` |
| `GET` | `/api/auth/me` | Retorna claims del usuario autenticado | Sí | `200`, `401` |
| `GET` | `/api/cities` | Lista ciudades capitales activas | Sí | `200`, `401` |
| `GET` | `/api/parameters` | Obtiene límites, tarifas, IVA y rangos vigentes en BD | Sí | `200`, `401` |
| `POST` | `/api/shipments` | Valida, liquida en Dominio y registra envío (`1000001+`) | Sí | `201`, `400`, `401`, `422` |
| `GET` | `/api/billing/{waybillNumber}/waybill` | Obtiene datos completos de Remesa (Guía) | Sí | `200`, `401`, `404` |
| `GET` | `/api/billing/{waybillNumber}/invoice` | Genera Factura de Venta a nombre del remitente | Sí | `200`, `401`, `404` |
| `GET` | `/api/reports/sales` | Lista ventas registradas ordenadas por remesa descendente | Sí | `200`, `401` |

### Ejemplo de Login (`POST /api/auth/login`)
```json
// Solicitud
{
  "username": "operador.logistica",
  "password": "Logistica2026!"
}
```
Copia el campo `accessToken` de la respuesta y pégalo en el botón **Authorize** de Swagger (`Bearer <token>`).

### Ejemplo de Error de Regla de Negocio (`HTTP 422 ProblemDetails`)
```json
{
  "title": "Regla de negocio incumplida",
  "status": 422,
  "detail": "El volumen calculado (1.35 m³) excede el límite máximo permitido de 1.2 m³.",
  "instance": "/api/shipments"
}
```

---

## 10. Pruebas y Validación

### Backend (`xUnit` — 41 pruebas superadas)
```powershell
cd backend
dotnet test Logistics.slnx
```
- `Logistics.Domain.Tests` (**23 pruebas**): 3 escenarios oficiales (`$54.085,50`, `$62.207,25`, `$80.444,00`), parámetros dinámicos, Value Objects y excepciones por volumen/tope.
- `Logistics.Application.Tests` (**5 pruebas**): `CreateShipmentUseCase`, `InvoiceDocumentUseCase`, `WaybillDocumentUseCase` y `SalesReportUseCase` con adaptadores en memoria.
- `Logistics.Infrastructure.Tests` (**4 pruebas**): `CityRepository`, `ParameterRepository`, idempotencia de `DatabaseSeeder` y `Pbkdf2PasswordHasher`.
- `Logistics.API.IntegrationTests` (**9 pruebas**): `WebApplicationFactory<Program>` validando `HTTP 401` sin JWT, login, `/api/cities`, `/api/parameters` y `HTTP 422 ProblemDetails`.

### Frontend (`Vitest` — 17 archivos / 27 pruebas superadas)
```powershell
cd frontend
npm test -- --watch=false
```
Cubre `PackageFormComponent` (los 3 escenarios y bloqueos), `SenderFormComponent`, `RecipientFormComponent`, `ShipmentCreatePage`, `SalesReportPage`, `SalesSummaryComponent`, `SalesTableComponent`, `WaybillModalComponent`, `InvoiceModalComponent`, `LoginPage`, `DashboardPage`, `MainLayoutComponent`, `AuthStore`, `authInterceptor`, `authGuard`/`guestGuard` y `StrictInputDirective`.

---

## 11. Generación e Impresión de Documentos

- **Remesa / Guía (`WaybillModalComponent`):** Consume `GET /api/billing/{waybillNumber}/waybill` y muestra número de remesa, código de barras visual, fecha de admisión, origen, destino, peso, dimensiones, volumen y valor declarado.
- **Factura de Venta (`InvoiceModalComponent`):** Consume `GET /api/billing/{waybillNumber}/invoice` emitida **siempre a nombre del remitente**, discriminando Valor Bruto, Cargo por Valor Declarado, Subtotal, IVA (`19%`) y Total a Pagar.
- **Impresión y Reimpresión:** Ambos modales ejecutan `window.print()` con reglas `@media print` que ocultan la navegación, formularios y tablas, imprimiendo únicamente el soporte. Desde `/reports` (**Reporte de Ventas**), cada fila permite reimprimir tanto la Guía como la Factura.

---

## 12. Ejecución Completa de la Aplicación (Inicio Rápido)

1. **Clonar el repositorio:**
   ```powershell
   git clone <URL_DEL_REPOSITORIO>
   cd "Prueba tecnica - Desarrollo Full Stack"
   ```
2. **Crear base de datos en SQL Server:** Ejecutar los scripts de la [Sección 5](#5-configuración-de-sql-server-y-scripts-sql) en SSMS sobre tu instancia de SQL Server.
3. **Configurar cadena de conexión:** Actualizar `ConnectionStrings:DefaultConnection` en `backend/Logistics.API/appsettings.json` (o usar `dotnet user-secrets`).
4. **Ejecutar el Backend:**
   ```powershell
   cd backend
   dotnet restore Logistics.slnx
   dotnet run --project Logistics.API
   ```
   *(El `DatabaseSeeder` creará automáticamente el usuario `operador.logistica` si no existe).*
5. **Ejecutar el Frontend:**
   ```powershell
   cd ../frontend
   npm install
   npm start
   ```
6. **Operar la plataforma:** Abrir `http://localhost:4200`, iniciar sesión, ir a **Registrar Envío** para probar la pre-liquidación en vivo y generar remesa/factura, y auditar en **Reporte de Ventas**.

---

## 13. Credenciales de Prueba

Provisionadas automáticamente por `DatabaseSeeder` (`Logistics.Infrastructure/Persistence/Seed/DatabaseSeeder.cs`) con hash **PBKDF2-SHA256** (`RandomNumberGenerator` salt + 100.000 iteraciones):

- **Usuario:** `operador.logistica`
- **Contraseña:** `Logistica2026!`
- **Rol:** `CoordinadorLogistico`

---

## 14. Despliegue a Producción

### Backend (.NET 10)
```powershell
cd backend
dotnet publish Logistics.API/Logistics.API.csproj -c Release -o ./publish/api
```
- Configurar `ConnectionStrings__DefaultConnection` y `Jwt__Key` mediante **variables de entorno** o Secret Manager (nunca commitear claves productivas).
- Ajustar `WithOrigins(...)` en `Program.cs` al dominio productivo del frontend y asegurar `HTTPS` habilitado.

### Frontend (Angular 22+)
```powershell
cd frontend
npm run build
```
Los artefactos optimizados se generan en `frontend/dist/logistics-app`. Actualizar `API_CONFIG.baseUrl` en `api.config.ts` (o reemplazar mediante `fileReplacements` de `angular.json`) con la URL productiva de la API.

---

## 15. Decisiones Arquitectónicas y Justificación Técnica

- **Arquitectura Hexagonal en .NET:** `Logistics.Domain` no referencia EF Core ni ASP.NET; las reglas de liquidación son 100% puras y testeables en milisegundos. `Logistics.Application` define puertos (`IShipmentRepository`, `IParameterRepository`, etc.) implementados por adaptadores en `Logistics.Infrastructure`.
- **Cero confianza en el cliente:** Aunque Angular muestra el cálculo en vivo para mejor UX, `CreateShipmentUseCase` ignora cualquier total enviado por el cliente y delega el cálculo definitivo a `LiquidationDomainService` leyendo los parámetros vigentes desde SQL Server.
- **Signals en Angular 22:** `signal()`, `computed()` y `effect()` eliminan suscripciones manuales complejas para el estado de sesión (`AuthStore`) y el recálculo tarifario reactivo (`PackageFormComponent`).
- **Snapshot histórico en `dbo.Envios`:** Guardar el valor bruto, porcentaje aplicado, IVA y datos de remitente/destinatario en la fila del envío garantiza que si el evaluador cambia tarifas en `dbo.ParametrosSistema`, las facturas y guías históricas no cambien retroactivamente.

---

## 16. Observaciones de Ingeniería y Consideraciones Críticas

- **Cambios en vivo por el evaluador en SQL Server:** Puedes modificar directamente `dbo.ParametrosSistema` (ej. `TARIFA_BASE`, `PORCENTAJE_IVA`) y `dbo.RangosValorDeclarado`. El frontend refresca cada `10 s` y al volver el foco a la ventana, y el backend lee directo de BD en cada petición sin caché estática ni reinicio obligatorio.
- **Reglas de redondeo:** Todos los montos monetarios se redondean a 2 decimales con `MidpointRounding.AwayFromZero` en `LiquidationDomainService`; el volumen se redondea a 4 decimales.
- **Deuda técnica / puntos a considerar:** No existen archivos `.sql` ni carpeta `Migrations/` versionados en el repo (los scripts DDL equivalentes quedan documentados en la Sección 5). Se detectan comentarios `TODO`/`FIXME`: **ninguno** en el código fuente.

---

## 17. Matriz de Cumplimiento de la Prueba Técnica

| Dimensión (Peso) | Requisito / HU | Componente / Archivo Responsable | Estado |
|---|---|---|---|
| **Arquitectura Backend (25%)** | Hexagonal pura, EF Core desacoplado, Seeding idempotente, Swagger Bearer | `Logistics.Domain`, `Application`, `Infrastructure`, `API` | **Implementado** |
| **Reglas de Negocio y Testing (25%)** | 3 escenarios exactos, parámetros vivos en BD, consecutivo `1000001+`, xUnit | `LiquidationDomainService`, `SeqNumeroRemesa`, `backend/tests/*` (41 tests) | **Implementado** |
| **Arquitectura Frontend (20%)** | Angular 22 Standalone, DDD, `signal/computed/effect`, ciudades, `appStrictInput` | `features/*`, `StrictInputDirective`, Vitest (27 tests) | **Implementado** |
| **Seguridad JWT (15%)** | Hash PBKDF2, JWT firmado, `[Authorize]`, `authGuard`, `authInterceptor` (`401`) | `JwtTokenService`, `AuthController`, `auth.guard.ts`, `auth.interceptor.ts` | **Implementado** |
| **Contratos, Excepciones y UX (15%)** | `ProblemDetails` RFC 7807, HU-04 Remesa/Factura remitente, HU-05 Grid reportes | `GlobalExceptionHandler`, `WaybillModalComponent`, `InvoiceModalComponent`, `SalesReportPage` | **Implementado** |
