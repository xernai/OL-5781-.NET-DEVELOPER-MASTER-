namespace M1S204
{
    // =========================================================
    // 1. CAPA DE DOMINIO: Entidades, reglas de negocio y contratos
    // =========================================================
    namespace Domain
    {
        public class Cliente
        {
            public Guid Id { get; private set; }
            public string Nombre { get; private set; }
            public string Correo { get; private set; }
            public bool Activo { get; private set; }

            public Cliente(Guid id, string nombre, string correo, bool activo = true)
            {
                if (string.IsNullOrWhiteSpace(nombre))
                    throw new ArgumentException("El nombre del cliente es obligatorio.");

                if (string.IsNullOrWhiteSpace(correo))
                    throw new ArgumentException("El correo del cliente es obligatorio.");

                Id = id;
                Nombre = nombre.Trim();
                Correo = correo.Trim();
                Activo = activo;
            }
        }

        public class ItemOrden
        {
            public string Producto { get; private set; }
            public int Cantidad { get; private set; }
            public decimal PrecioUnitario { get; private set; }

            public ItemOrden(string producto, int cantidad, decimal precioUnitario)
            {
                if (string.IsNullOrWhiteSpace(producto))
                    throw new ArgumentException("El nombre del producto es obligatorio.");

                if (cantidad <= 0)
                    throw new ArgumentException("La cantidad debe ser mayor que cero.");

                if (precioUnitario <= 0)
                    throw new ArgumentException("El precio unitario debe ser mayor que cero.");

                Producto = producto.Trim();
                Cantidad = cantidad;
                PrecioUnitario = precioUnitario;
            }

            public decimal Subtotal => Cantidad * PrecioUnitario;
        }

        public class Orden
        {
            private readonly List<ItemOrden> _items = new List<ItemOrden>();

            public Guid Id { get; private set; }
            public Guid ClienteId { get; private set; }
            public DateTime FechaCreacion { get; private set; }
            public IReadOnlyCollection<ItemOrden> Items => _items.AsReadOnly();

            public Orden(Guid clienteId, IEnumerable<ItemOrden> items)
            {
                if (clienteId == Guid.Empty)
                    throw new ArgumentException("El identificador del cliente es obligatorio.");

                if (items == null)
                    throw new ArgumentException("La lista de artículos es obligatoria.");

                _items.AddRange(items);

                if (_items.Count == 0)
                    throw new InvalidOperationException("Una orden debe tener al menos un artículo.");

                Id = Guid.NewGuid();
                ClienteId = clienteId;
                FechaCreacion = DateTime.UtcNow;
            }

            public decimal CalcularTotal()
            {
                return _items.Sum(i => i.Subtotal);
            }
        }

        public interface IClienteRepository
        {
            Cliente? ObtenerPorId(Guid id);
            void Guardar(Cliente cliente);
        }

        public interface IOrdenRepository
        {
            void Guardar(Orden orden);
            IReadOnlyList<Orden> ObtenerPorCliente(Guid clienteId);
        }
    }

    // =========================================================
    // 2. CAPA DE APLICACIÓN: Casos de uso / orquestación
    // =========================================================
    namespace Application
    {
        using Domain;

        public class ItemOrdenInput
        {
            public string Producto { get; set; } = string.Empty;
            public int Cantidad { get; set; }
            public decimal PrecioUnitario { get; set; }
        }

        public class CrearOrdenCommand
        {
            public Guid ClienteId { get; set; }
            public List<ItemOrdenInput> Items { get; set; } = new List<ItemOrdenInput>();
        }

        public class CrearOrdenUseCase
        {
            private readonly IClienteRepository _clienteRepository;
            private readonly IOrdenRepository _ordenRepository;

            public CrearOrdenUseCase(IClienteRepository clienteRepository, IOrdenRepository ordenRepository)
            {
                _clienteRepository = clienteRepository;
                _ordenRepository = ordenRepository;
            }

            public Orden Ejecutar(CrearOrdenCommand command)
            {
                Cliente? cliente = _clienteRepository.ObtenerPorId(command.ClienteId);
                if (cliente == null)
                    throw new KeyNotFoundException($"No existe el cliente con ID {command.ClienteId}.");

                if (!cliente.Activo)
                    throw new InvalidOperationException($"El cliente '{cliente.Nombre}' está inactivo y no puede generar órdenes.");

                var itemsDominio = command.Items
                    .Select(i => new ItemOrden(i.Producto, i.Cantidad, i.PrecioUnitario))
                    .ToList();

                var orden = new Orden(cliente.Id, itemsDominio);
                _ordenRepository.Guardar(orden);

                return orden;
            }
        }
    }

    // =========================================================
    // 3. CAPA DE INFRAESTRUCTURA: Implementación en memoria
    // =========================================================
    namespace Infrastructure
    {
        using Domain;

        public class InMemoryClienteRepository : IClienteRepository
        {
            private readonly Dictionary<Guid, Cliente> _clientes = new Dictionary<Guid, Cliente>();

            public Cliente? ObtenerPorId(Guid id)
            {
                _clientes.TryGetValue(id, out Cliente? cliente);
                return cliente;
            }

            public void Guardar(Cliente cliente)
            {
                _clientes[cliente.Id] = cliente;
            }
        }

        public class InMemoryOrdenRepository : IOrdenRepository
        {
            private readonly List<Orden> _ordenes = new List<Orden>();

            public void Guardar(Orden orden)
            {
                _ordenes.Add(orden);
                Console.WriteLine($"[Infraestructura] Orden {orden.Id} persistida para cliente {orden.ClienteId}.");
            }

            public IReadOnlyList<Orden> ObtenerPorCliente(Guid clienteId)
            {
                return _ordenes.Where(o => o.ClienteId == clienteId).ToList().AsReadOnly();
            }
        }
    }

    // =========================================================
    // 4. PUNTO DE ENTRADA (CONSOLA): Composición y ejecución
    // =========================================================
    class Program
    {
        static void Main(string[] args)
        {
            Domain.IClienteRepository clienteRepo = new Infrastructure.InMemoryClienteRepository();
            Domain.IOrdenRepository ordenRepo = new Infrastructure.InMemoryOrdenRepository();

            var clienteId = Guid.NewGuid();
            clienteRepo.Guardar(new Domain.Cliente(clienteId, "Laura Martínez", "laura@ejemplo.com", activo: true));

            var crearOrdenUseCase = new Application.CrearOrdenUseCase(clienteRepo, ordenRepo);

            try
            {
                var ordenValida = new Application.CrearOrdenCommand
                {
                    ClienteId = clienteId,
                    Items = new List<Application.ItemOrdenInput>
                    {
                        new Application.ItemOrdenInput { Producto = "Teclado Mecánico", Cantidad = 1, PrecioUnitario = 1450.00m },
                        new Application.ItemOrdenInput { Producto = "Mouse Inalámbrico", Cantidad = 2, PrecioUnitario = 480.00m }
                    }
                };

                Domain.Orden creada = crearOrdenUseCase.Ejecutar(ordenValida);
                Console.WriteLine($"Orden #{creada.Id} creada | Artículos: {creada.Items.Count} | Total: ${creada.CalcularTotal():N2}");

                // Ejemplo de regla de dominio: orden sin artículos
                var ordenVacia = new Application.CrearOrdenCommand
                {
                    ClienteId = clienteId,
                    Items = new List<Application.ItemOrdenInput>()
                };

                crearOrdenUseCase.Ejecutar(ordenVacia);
            }
            catch (Exception ex) when (ex is ArgumentException || ex is InvalidOperationException || ex is KeyNotFoundException)
            {
                Console.WriteLine($"Operación rechazada: {ex.Message}");
            }
        }
    }
}
