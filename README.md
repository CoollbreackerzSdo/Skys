# 🐾 VetCare — Backend API

Backend para la gestión de una clínica veterinaria multi-sucursal. Este proyecto forma parte de la asignatura **Ingeniería de Software II** y tiene como objetivo demostrar la construcción de un sistema de información funcional que resuelva necesidades reales de una empresa.

---

## 📋 1. Descripción de la empresa

**VetCare** es una clínica veterinaria de tamaño mediano con **3 sucursales** dedicada a la atención de mascotas: consultas generales, vacunación, cirugías menores y venta de medicamentos.

Actualmente la operación se lleva en **cuadernos y hojas de Excel**, lo que ocasiona:

- Pérdida de historiales médicos.
- Doble agendamiento de citas con el mismo veterinario.
- Desabastecimiento de medicamentos sin aviso.
- Falta de control de pagos y recordatorios de vacunas.

## 🎯 2. Necesidad identificada

> *"Necesitamos un sistema web que centralice las citas, el historial clínico de las mascotas, el inventario de medicamentos y la facturación, para que las 3 sucursales trabajen con la misma información en tiempo real."*

## 🧩 3. Objetivo del backend

Desarrollar una API REST funcional que:

- Procese y administre la información de la clínica.
- Aplique **reglas de negocio reales** (no solo CRUD).
- Responda a las solicitudes del sitio web empresarial mediante endpoints documentados.

---

## 🏗️ 4. Arquitectura propuesta

```
┌─────────────────┐      HTTP/JSON      ┌──────────────────┐      ┌──────────────┐
│  Cliente Web    │  ────────────────►  │   API Backend    │ ───► │   Base de    │
│  (React/Vue)    │  ◄────────────────  │  (Node/FastAPI)  │      │    Datos     │
└─────────────────┘      JWT Token      └──────────────────┘      └──────────────┘
                                              │
                                              ▼
                                       ┌──────────────┐
                                       │   Swagger    │
                                       │   /docs      │
                                       └──────────────┘
```

**Capas internas del backend:**

| Capa | Responsabilidad |
|---|---|
| **Routes** | Define los endpoints y valida la petición HTTP |
| **Controllers** | Orquesta la lógica y devuelve respuestas |
| **Services** | Contiene las reglas de negocio |
| **Repositories / ORM** | Acceso a datos |
| **Models** | Definición del dominio |

---

## 📦 5. Módulos del sistema

| Módulo | Qué resuelve |
|---|---|
| 🔐 **Autenticación y roles** | Login con JWT para Veterinario, Recepcionista y Administrador |
| 👥 **Clientes y Mascotas** | Registro de dueños y sus mascotas (1:N) |
| 📅 **Citas** | Agendamiento, reprogramación, cancelación y control de disponibilidad |
| 🩺 **Historial clínico** | Consultas, diagnósticos y tratamientos por mascota |
| 💊 **Inventario** | Medicamentos, stock, alertas y descuento automático |
| 🧾 **Facturación** | Generación de factura a partir de la consulta + medicamentos |
| 🔔 **Recordatorios** | Próximas vacunas y citas programadas |

---

## 🗃️ 6. Modelos de dominio — *libertad de diseño*

> ⚠️ **Nota para el desarrollador:** los modelos NO están cerrados. A continuación se presentan las **entidades mínimas requeridas** con sus campos sugeridos. Puedes:
>
> - **Agregar campos** si tu lógica de negocio lo requiere.
> - **Agregar relaciones** (ej. tabla intermedia, entidades nuevas).
> - **Renombrar** según tu convención (`customer` vs `cliente`, `pet` vs `mascota`, etc.).
> - **Añadir estados/ENUMs** propios (ej. `estado: PENDIENTE | CONFIRMADA | ATENDIDA | CANCELADA | NO_ASISTIO`).
> - **Elegir los tipos de datos** según tu motor de base de datos.
>
> Solo asegúrate de que cada entidad respalde las **reglas de negocio** de la sección 8.

### 6.1 Entidades base sugeridas

```txt
Usuario         → id, nombre, email, password_hash, rol, sucursal_id, activo
Sucursal        → id, nombre, direccion, telefono, horario_apertura, horario_cierre
Cliente         → id, nombre, cedula, telefono, email, direccion
Mascota         → id, cliente_id, nombre, especie, raza, fecha_nacimiento, peso_kg
Cita            → id, mascota_id, veterinario_id, sucursal_id, fecha_hora, motivo, estado
HistorialClinico→ id, cita_id, diagnostico, tratamiento, observaciones, fecha
Medicamento     → id, nombre, descripcion, stock_actual, stock_minimo, precio, sucursal_id
Factura         → id, cliente_id, cita_id, subtotal, impuesto, total, fecha, estado_pago
Vacuna          → id, mascota_id, tipo, fecha_aplicacion, fecha_proxima
```

### 6.2 Relaciones esperadas

- `Sucursal` **1 → N** `Usuario`
- `Cliente` **1 → N** `Mascota`
- `Mascota` **1 → N** `Cita`
- `Mascota` **1 → N** `Vacuna`
- `Cita` **1 → 1** `HistorialClinico`
- `HistorialClinico` **N ↔ N** `Medicamento` *(tabla intermedia `TratamientoMedicamento` con `cantidad`)*
- `Cita` **1 → 1** `Factura`

### 6.3 Entidades que puedes agregar si lo consideras necesario

- `Especie` / `Raza` como catálogos.
- `Proveedor` para el inventario.
- `Pago` separado de `Factura` (para pagos parciales).
- `Bitacora` / `Auditoria` para trazabilidad.
- `Notificacion` para recordatorios enviados.

---

## ⚖️ 7. Reglas de negocio (⭐ criterio clave de evaluación)

Cada regla debe estar implementada en la **capa de servicios**, no en el controlador.

1. ❌ No agendar una cita si el veterinario ya tiene otra en el mismo horario (±30 min).
2. ❌ No agendar citas en una fecha/hora pasada.
3. 💊 Al registrar un tratamiento, descontar automáticamente el stock del medicamento usado.
4. 🚨 Si el stock cae por debajo del mínimo, el medicamento debe aparecer en `/inventario/alertas`.
5. 🧾 No se puede facturar una cita que no esté en estado `ATENDIDA`.
6. 💉 Una mascota no puede tener dos vacunas activas del mismo tipo.
7. 🗑️ Un cliente no puede eliminarse si tiene mascotas con citas pendientes.

---

## 🔌 8. Endpoints mínimos esperados

```http
POST   /api/auth/login
POST   /api/auth/register

GET    /api/clientes
POST   /api/clientes
GET    /api/clientes/:id/mascotas

POST   /api/mascotas
GET    /api/mascotas/:id/historial

POST   /api/citas
PATCH  /api/citas/:id/estado
GET    /api/citas/disponibles?veterinario=1&fecha=2025-06-10

POST   /api/historial
POST   /api/facturas

GET    /api/inventario/alertas
GET    /api/vacunas/proximas
```

---

## 🛠️ 9. Stack tecnológico sugerido

Puedes elegir cualquiera de las siguientes combinaciones:

| Opción | Stack |
|---|---|
| 🟢 **Recomendado** | Node.js + Express + Prisma + PostgreSQL |
| 🐍 | Python + FastAPI + SQLAlchemy + PostgreSQL |
| ☕ | Java + Spring Boot + JPA + MySQL |
| 💠 | C# + ASP.NET Core + EF Core + SQL Server |

**Recomendación práctica:** Node + Express + PostgreSQL + Prisma → deploy gratis en **Render + Neon** y documentación automática con Swagger.

---

## 🎬 10. Guion sugerido para el video (5–8 min)

1. **Contexto** (30 s): presentar la empresa y el problema.
2. **Diagrama** de arquitectura y modelo de datos (1 min).
3. **Demo en Postman/Swagger** (3–4 min):
   - Login → obtener token.
   - Crear cliente + mascota.
   - Intentar cita duplicada → **mostrar error controlado** ✅
   - Agendar cita válida.
   - Marcar cita como atendida + registrar historial → **mostrar stock bajando** ✅
   - Consultar `/inventario/alertas` → mostrar regla 4 ✅
   - Generar factura.
4. **Justificación de utilidad para el negocio** (1 min).

---

## 📁 11. Estructura de carpetas sugerida

```
vetcare-backend/
├── src/
│   ├── config/          # Configuración (env, db, jwt)
│   ├── controllers/     # Controladores HTTP
│   ├── services/        # Reglas de negocio
│   ├── repositories/    # Acceso a datos
│   ├── models/          # Esquemas / entidades
│   ├── routes/          # Definición de endpoints
│   ├── middlewares/     # Auth, validación, errores
│   └── utils/           # Helpers
├── docs/
│   └── er-diagram.png
├── .env.example
├── package.json
└── README.md
```

---

## ✅ 12. Entregables

- [ ] Código fuente del backend funcional.
- [ ] Base de datos modelada (script o migración).
- [ ] Documentación de endpoints (Swagger / Postman Collection).
- [ ] Diagrama entidad-relación.
- [ ] Video explicativo (5–8 min).
- [ ] README con instrucciones de instalación y ejecución.

---

## 🚀 13. Cómo levantar el proyecto (a completar)

```bash
# 1. Clonar el repositorio
git clone <url-del-repo>
cd vetcare-backend

# 2. Instalar dependencias
npm install

# 3. Configurar variables de entorno
cp .env.example .env

# 4. Ejecutar migraciones
npm run migrate

# 5. Levantar el servidor
npm run dev
```

> La API estará disponible en `http://localhost:3000` y la documentación en `http://localhost:3000/docs`.

---

## 👨‍💻 Autor

- **Estudiante:** _(tu nombre)_
- **Asignatura:** Ingeniería de Software II
- **Docente:** _(nombre del docente)_
- **Fecha:** _(fecha de entrega)_

---

> 📝 **Recordatorio:** este README es una guía. La creatividad en el diseño de los modelos y la profundidad de las reglas de negocio serán lo que diferencie tu proyecto. **No tengas miedo de agregar entidades y validaciones propias**, siempre que estén justificadas por una necesidad real de la clínica.