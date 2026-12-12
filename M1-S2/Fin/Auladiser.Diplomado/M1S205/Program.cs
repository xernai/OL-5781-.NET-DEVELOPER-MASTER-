using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.Extensions.DependencyInjection;

namespace M1S205
{
    class Program
    {
        static void Main(string[] args)
        {
            // 1. Registrar dependencias en el contenedor
            var services = new ServiceCollection();
            services.AddSingleton<IOrdenRepository, InMemoryOrdenRepository>();
            services.AddTransient<OrdenService>();

            using ServiceProvider provider = services.BuildServiceProvider();

            // 2. Resolver OrdenService (el contenedor le inyecta IOrdenRepository automáticamente)
            var ordenService = provider.GetRequiredService<OrdenService>();

            // 3. Crear cliente y su orden
            var cliente = new Cliente { Id = 1, Nombre = "Ana López" };
            var orden = new Orden
            {
                Id = 1001,
                Cliente = cliente,
                Productos = new List<Producto>
                {
                    new Producto { Nombre = "Laptop", Precio = 18500.00m },
                    new Producto { Nombre = "Mouse", Precio = 450.00m }
                }
            };

            ordenService.RegistrarOrden(orden);
        }
    }

    // --- Modelos ---
    public class Cliente
    {
        public int Id { get; set; }
        public string Nombre { get; set; } = string.Empty;
    }

    public class Producto
    {
        public string Nombre { get; set; } = string.Empty;
        public decimal Precio { get; set; }
    }

    public class Orden
    {
        public int Id { get; set; }
        public Cliente Cliente { get; set; } = new Cliente();
        public List<Producto> Productos { get; set; } = new List<Producto>();
        public decimal Total => Productos.Sum(p => p.Precio);
    }

    // --- Contrato e implementación ---
    public interface IOrdenRepository
    {
        void Guardar(Orden orden);
    }

    public class InMemoryOrdenRepository : IOrdenRepository
    {
        private readonly List<Orden> _ordenes = new List<Orden>();

        public void Guardar(Orden orden)
        {
            _ordenes.Add(orden);
            Console.WriteLine($"[Repositorio] Orden #{orden.Id} guardada en memoria.");
        }
    }

    // --- Servicio con dependencia inyectada ---
    public class OrdenService
    {
        private readonly IOrdenRepository _ordenRepository;

        public OrdenService(IOrdenRepository ordenRepository)
        {
            _ordenRepository = ordenRepository;
        }

        public void RegistrarOrden(Orden orden)
        {
            _ordenRepository.Guardar(orden);
            Console.WriteLine($"Cliente: {orden.Cliente.Nombre} | Orden #{orden.Id} | Total: ${orden.Total:N2}");
        }
    }
}
