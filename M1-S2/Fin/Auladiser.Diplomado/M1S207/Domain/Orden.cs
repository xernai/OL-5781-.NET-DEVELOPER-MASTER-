namespace M1S207.Domain;

public class Orden
{
    private readonly List<ItemOrden> _items;

    public Guid Id { get; }
    public Guid ClienteId { get; }
    public DateTime FechaCreacion { get; }
    public IReadOnlyCollection<ItemOrden> Items => _items.AsReadOnly();

    public Orden(Guid clienteId, IEnumerable<ItemOrden> items)
    {
        ArgumentNullException.ThrowIfNull(items);

        _items = items.ToList();
        if (_items.Count == 0)
            throw new InvalidOperationException("Una orden debe tener al menos un artículo.");

        Id = Guid.NewGuid();
        ClienteId = clienteId;
        FechaCreacion = DateTime.UtcNow;
    }

    public decimal CalcularTotal()
    {
        return _items.Sum(item => item.Subtotal);
    }
}
