# Skys

**Skys** es una plataforma full-stack para descubrir, guardar y comprar películas. Combina un frontend rápido y responsive con una API .NET, autenticación JWT, pagos con Stripe, almacenamiento de objetos y observabilidad mediante .NET Aspire.

<p>
  <img src="docs/screenshots/skys-home.png" alt="Pantalla principal de Skys" width="100%">
</p>

## Funcionalidades

- Catálogo de películas con tendencias, estrenos y obras aclamadas.
- Búsqueda por título, director, año y género con tolerancia a errores.
- Motor de búsqueda con fallback JavaScript y módulo WebAssembly.
- Lista personal de favoritos persistida en el navegador.
- Registro, inicio de sesión, edición de perfil y cierre de sesión.
- Tienda con catálogo dinámico, carrito y historial de compras.
- Checkout seguro con Stripe y confirmación mediante webhook.
- Gestión de imágenes, productos y películas desde la API.
- Migraciones automáticas y datos de desarrollo iniciales.

## Capturas

### Catálogo y búsqueda

<p>
  <img src="docs/screenshots/skys-search.png" alt="Búsqueda y catálogo de Skys" width="49%">
  <img src="docs/screenshots/skys-list.png" alt="Lista personal de películas" width="49%">
</p>

### Tienda

<p>
  <img src="docs/screenshots/skys-store.png" alt="Tienda y carrito de Skys" width="100%">
</p>

## Stack tecnológico

### Frontend

- Astro 7
- TypeScript
- Tailwind CSS 4
- Bun
- WebAssembly / Rust

### Backend

- .NET 11
- ASP.NET Core Minimal APIs
- Entity Framework Core
- PostgreSQL
- Redis
- JWT Bearer
- Stripe
- Scalar / OpenAPI
- Serilog

### Infraestructura local

- .NET Aspire
- Docker / containers
- pgAdmin
- RustFS como almacenamiento compatible con S3

## Arquitectura

```mermaid
flowchart LR
    Browser[Astro / Skys] -->|REST + JWT| API[ASP.NET Core API]
    API --> PostgreSQL[(PostgreSQL)]
    API --> Redis[(Redis)]
    API --> RustFS[(RustFS)]
    API -->|Checkout + Webhooks| Stripe[Stripe]
    Aspire[.NET Aspire] -.orquesta.- API
    Aspire -.orquesta.- PostgreSQL
    Aspire -.orquesta.- Redis
    Aspire -.orquesta.- RustFS
    Aspire -.orquesta.- Browser
```

El proyecto está dividido en cuatro áreas principales:

- **Skys**: interfaz web, rutas públicas, búsqueda, favoritos y tienda.
- **Forest.Minimal**: API REST, autenticación, películas, pagos y almacenamiento.
- **Forest.Host**: AppHost de Aspire que orquesta los servicios.
- **RustfsClient**: cliente reutilizable para interactuar con almacenamiento compatible con S3.

## Ejecución local

### Requisitos

- .NET SDK 11
- Docker
- Bun
- Un SDK compatible con compilación WebAssembly / Rust si vas a regenerar el módulo

### Arrancar el entorno

Desde la raíz del repositorio:

```bash
dotnet run --project Forest.Host/Forest.Host.csproj
```

Aspire levantará PostgreSQL, Redis, RustFS, la API y el frontend. La configuración solicita los parámetros sensibles necesarios:

- `BearerKey`
- `AccessKey`
- `SecretKey`
- `PGUSER`
- `PGPASS`
- `StripeS`
- `StripeWebhookSecret`

El panel de Skys estará disponible en `http://localhost:4321` y la API HTTPS se expone en el endpoint configurado por Aspire.

## Comandos útiles

```bash
# Verificar el frontend
cd Skys
bun install
bun run check
bun run build

# Compilar todo el backend
dotnet build Forest.slnx

# Ejecutar el entorno completo
dotnet run --project Forest.Host/Forest.Host.csproj

# Regenerar el módulo de búsqueda WebAssembly
cd Skys
bun run wasm:build
```

## Módulos principales

| Módulo | Responsabilidad |
| --- | --- |
| `Account` | Registro, inicio de sesión, perfil y tokens JWT |
| `Movies` | CRUD y consulta del catálogo |
| `Payment` | Productos, checkout, compras y webhook de Stripe |
| `Storage` | Gestión de imágenes y almacenamiento en RustFS |
| `Skys/src/slices` | Catálogo, autenticación y pagos en el frontend |

## Notas

- Los datos iniciales se cargan en el entorno de desarrollo.
- Las compras y credenciales están pensadas para Stripe en modo de desarrollo/pruebas.
- Las imágenes de demostración pueden provenir de servicios externos.

## Licencia

Este es un proyecto privado destinado a fines educativos y de portafolio.
Consulta los términos completos en [LICENSE](LICENSE). No se autoriza su uso
comercial ni la redistribución sin autorización expresa del titular.
