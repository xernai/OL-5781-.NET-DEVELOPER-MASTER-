namespace M1S203AS05
{
    class Program
    {
        static void Main(string[] args)
        {
            IOrderRepository sqlRepo = new SqlOrderRepository();
            var sqlOrderService = new OrderService(sqlRepo);
            sqlOrderService.PlaceOrder("ORD-2001");

            IOrderRepository memoryRepo = new InMemoryOrderRepository();
            var testOrderService = new OrderService(memoryRepo);
            testOrderService.PlaceOrder("ORD-2002");
        }
    }

    interface IOrderRepository
    {
        void Save(string orderId);
    }

    class SqlOrderRepository : IOrderRepository
    {
        public void Save(string orderId)
        {
            Console.WriteLine($"[SQL] Orden {orderId} guardada en SQL.");
        }
    }

    class InMemoryOrderRepository : IOrderRepository
    {
        public void Save(string orderId)
        {
            Console.WriteLine($"[Memoria] Orden {orderId} guardada en colección en memoria.");
        }
    }

    class OrderService
    {
        private readonly IOrderRepository _repo;

        public OrderService(IOrderRepository repo)
        {
            _repo = repo;
        }

        public void PlaceOrder(string orderId)
        {
            _repo.Save(orderId);
        }
    }
}
