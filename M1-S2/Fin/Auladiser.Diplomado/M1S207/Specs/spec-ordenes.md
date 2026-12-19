# Especificación: Creación de Órdenes de Compra

## 1. Propósito
Permitir que un cliente existente y activo registre una orden de compra con uno o más artículos, calculando subtotales y el importe total de forma consistente y persistiendo la orden.

## 2. Alcance
### Incluido
- Validación de existencia y estado activo del cliente.
- Validación de artículos de la orden y cálculo de subtotales y total.
- Persistencia de la orden creada mediante repositorio.

### Fuera de alcance
- Cobro en pasarela de pagos o emisión de factura fiscal.
- Envío de notificaciones por correo o mensajería.
- Descuento de inventario o control de stock.
- Autenticación o autorización de usuarios.

## 3. Reglas de negocio (Invariantes)
- **RN-01 (Cliente válido):** `ClienteId` debe corresponder a un cliente registrado con `Activo == true`. Si no existe o está inactivo, se rechaza la creación de la orden.
- **RN-02 (Orden no vacía):** La orden debe incluir al menos un artículo (`Items.Count >= 1`).
- **RN-03 (Artículos válidos):** Cada artículo debe tener `Producto` no vacío ni solo espacios, `Cantidad > 0` y `PrecioUnitario > 0`.
- **RN-04 (Cálculo de totales):**
  - Subtotal por artículo: `Cantidad * PrecioUnitario`.
  - Total de la orden: suma de los subtotales de todos sus artículos.

## 4. Contratos de entrada y salida
### Entrada (`CrearOrdenCommand`)
- `ClienteId` (`Guid`): identificador del cliente que realiza la compra.
- `Items` (`List<ItemOrdenInput>`): lista de artículos con:
  - `Producto` (`string`)
  - `Cantidad` (`int`)
  - `PrecioUnitario` (`decimal`)

### Salida (`Orden`)
- `Id` (`Guid`): identificador único de la orden.
- `ClienteId` (`Guid`): identificador del cliente asociado.
- `FechaCreacion` (`DateTime`): marca de tiempo UTC de creación.
- `Items` (`IReadOnlyCollection<ItemOrden>`): colección de artículos registrados.
- `CalcularTotal()` (`decimal`): devuelve el importe total calculado.

## 5. Criterios de aceptación
### Escenario 1: Creación exitosa de orden
- **Dado** un cliente activo y una lista con al menos un artículo válido (`Cantidad > 0`, `PrecioUnitario > 0`, nombre no vacío),
- **Cuando** se ejecuta la creación de la orden,
- **Entonces** se crea la orden con el total igual a la suma de subtotales y queda guardada en el repositorio.

### Escenario 2: Cliente inexistente o inactivo
- **Dado** un `ClienteId` inexistente o un cliente con `Activo == false`,
- **Cuando** se intenta crear una orden,
- **Entonces** la operación es rechazada y no se persiste ninguna orden.

### Escenario 3: Orden vacía o datos de artículo inválidos
- **Dado** una lista de artículos vacía (`Count == 0`) o un artículo con `Cantidad <= 0`, `PrecioUnitario <= 0` o `Producto` vacío,
- **Cuando** se intenta crear una orden,
- **Entonces** la operación es rechazada por regla de dominio y no se persiste ninguna orden.

## 6. Arquitectura esperada
- **Dominio:** `Cliente`, `Orden`, `ItemOrden`, `IClienteRepository`, `IOrdenRepository`.
- **Aplicación:** `CrearOrdenUseCase`, `CrearOrdenCommand`, `ItemOrdenInput`.
- **Infraestructura:** Implementaciones de repositorios (ej. en memoria o SQL) y registro en DI.
- **Presentación:** Consola o API que recibe la petición, ejecuta el caso de uso y presenta el resultado.