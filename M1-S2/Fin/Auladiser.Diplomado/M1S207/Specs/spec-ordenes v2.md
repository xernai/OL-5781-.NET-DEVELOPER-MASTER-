# Especificación y Plan de Tareas: Creación de Órdenes de Compra (`spec-ordenes.md`)

> **Contexto:** Módulo 1 — Sprint 2 (Diseño, arquitectura y desarrollo con IA) · .NET Developer Master

---

## 1. Requerimiento inicial (en bruto)

> "Queremos que los clientes puedan crear órdenes de compra con productos, calculando el total y validando que el cliente exista y esté activo, y que el sistema guarde las órdenes."

---

## 2. Especificación formal (`spec-ordenes.md`)

Una especificación clara fija alcances, reglas, contratos y criterios de aceptación antes de tocar código.

### Objetivo
Permitir la creación de órdenes de compra asociadas a un cliente existente y activo, calculando el importe total de forma consistente.

### Alcance (In / Out)
- **Incluido:** Validar cliente, validar artículos de la orden, calcular subtotales y total, persistir la orden.
- **Fuera de alcance:** Pasarela de pagos real, envío de correos, gestión de inventario/stock y autenticación de usuarios.

### Reglas de negocio (Invariantes)
- **RN-01 (Cliente válido):** El `ClienteId` debe corresponder a un cliente registrado y con `Activo == true`. Si no existe, se rechaza; si está inactivo, se rechaza.
- **RN-02 (Orden no vacía):** Una orden debe contener al menos un artículo (`Items.Count >= 1`).
- **RN-03 (Artículos válidos):** Cada artículo debe tener `Producto` no vacío, `Cantidad > 0` y `PrecioUnitario > 0`.
- **RN-04 (Cálculo de totales):** El subtotal de cada artículo es `Cantidad * PrecioUnitario`. El total de la orden es la suma de los subtotales de todos sus artículos.

### Contratos de entrada y salida
- **Entrada (`CrearOrdenCommand`):**
  - `Guid ClienteId`
  - `List<ItemOrdenInput> Items` (`Producto`, `Cantidad`, `PrecioUnitario`)
- **Salida (`Orden`):**
  - `Guid Id`, `Guid ClienteId`, `DateTime FechaCreacion`, `IReadOnlyCollection<ItemOrden> Items`, `CalcularTotal()`

### Criterios de aceptación (Escenarios)
- **Escenario 1 (Flujo feliz):** Dado un cliente activo y una lista con 2 artículos válidos, cuando se ejecuta la creación de la orden, entonces se genera una orden con total igual a la suma de subtotales y queda almacenada en el repositorio.
- **Escenario 2 (Cliente inexistente o inactivo):** Dado un cliente inexistente o con `Activo == false`, cuando se intenta crear una orden, entonces la operación se rechaza con error y no se guarda ninguna orden.
- **Escenario 3 (Orden sin artículos o cantidades/precios inválidos):** Dado una orden sin artículos o con `Cantidad <= 0` o `PrecioUnitario <= 0`, cuando se intenta crear, entonces se rechaza por regla de dominio.

---

## 3. Diseño arquitectónico (El "Cómo")

Alineado con la arquitectura por capas y la inyección de dependencias en .NET:

- **Dominio:** Entidades `Cliente`, `Orden` e `ItemOrden` (encapsulando validaciones de RN-02, RN-03 y cálculo de RN-04) + interfaces `IClienteRepository` e `IOrdenRepository`.
- **Aplicación:** `CrearOrdenUseCase` que orquesta RN-01 (consultar cliente y verificar `Activo`), construye la `Orden` y llama a `IOrdenRepository.Guardar(...)`.
- **Infraestructura:** Implementaciones concretas (`InMemoryClienteRepository` / `InMemoryOrdenRepository`, o futuras implementaciones de base de datos) registradas en el contenedor de DI.
- **Presentación:** Consola (o endpoint) que arma el `CrearOrdenCommand`, invoca el caso de uso y muestra el resultado o el mensaje de error.

---

## 4. Plan de tareas (Ejecutable y ordenado)

Cada tarea es pequeña, tiene dependencias claras y un criterio concreto para marcarse como hecha:

| # | Tarea | Capa | Depende de | Criterio de hecho (Definition of Done) |
| :--- | :--- | :--- | :--- | :--- |
| **T1** | Crear entidad `Cliente` con validaciones de nombre, correo y estado `Activo`. | Dominio | — | Rechaza nombre/correo vacíos y expone `Activo`. |
| **T2** | Crear `ItemOrden` y `Orden` con RN-02, RN-03 y RN-04 (`Subtotal` y `CalcularTotal()`). | Dominio | — | Rechaza listas vacías, `Cantidad <= 0` o `PrecioUnitario <= 0`; calcula el total exacto. |
| **T3** | Definir interfaces `IClienteRepository` e `IOrdenRepository`. | Dominio | T1, T2 | Contratos compilando sin dependencias externas. |
| **T4** | Implementar `CrearOrdenUseCase` aplicando RN-01 y delegando persistencia a `IOrdenRepository`. | Aplicación | T2, T3 | Rechaza cliente inexistente o inactivo; guarda y retorna `Orden` en flujo válido. |
| **T5** | Implementar repositorios en memoria y configurar registro en `ServiceCollection` (DI). | Infraestructura | T3, T4 | El contenedor resuelve `CrearOrdenUseCase` y guarda/consulta órdenes. |
| **T6** | Conectar en `Program.Main` y ejecutar pruebas de los 3 escenarios de aceptación. | Presentación | T4, T5 | Escenarios 1, 2 y 3 verificados en consola sin errores no controlados. |

### Checklist de ejecución para agentes de IA
- [x] **T1** — Entidad `Cliente` implementada y validada.
- [x] **T2** — Entidades `ItemOrden` y `Orden` implementadas y validadas.
- [ ] **T3** — Interfaces `IClienteRepository` e `IOrdenRepository` creadas.
- [ ] **T4** — `CrearOrdenUseCase` implementado.
- [ ] **T5** — Repositorios en memoria y DI configurados.
- [ ] **T6** — `Program.Main` conectado y escenarios 1, 2 y 3 verificados.
