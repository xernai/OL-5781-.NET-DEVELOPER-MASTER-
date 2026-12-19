namespace M1S207.Domain;

public class ItemOrden
{
    public string Producto { get; private set; }
    public int Cantidad { get; private set; }
    public decimal PrecioUnitario { get; private set; }

    public ItemOrden(string producto, int cantidad, decimal precioUnitario)
    {
        if (string.IsNullOrWhiteSpace(producto))
            throw new ArgumentException("El nombre del producto es obligatorio.", nameof(producto));

        if (cantidad <= 0)
            throw new ArgumentOutOfRangeException(nameof(cantidad), "La cantidad debe ser mayor que cero.");

        if (precioUnitario <= 0)
            throw new ArgumentOutOfRangeException(nameof(precioUnitario), "El precio unitario debe ser mayor que cero.");

        Producto = producto.Trim();
        Cantidad = cantidad;
        PrecioUnitario = precioUnitario;
    }

    public decimal Subtotal => Cantidad * PrecioUnitario;
}
