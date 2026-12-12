namespace M1S203WS05
{
    class Program
    {
        static void Main(string[] args)
        {
            var orderService = new OrderService();
            orderService.PlaceOrder("ORD-1001");
        }
    }

    class SqlOrderRepository
    {
        public void Save(string orderId)
        {
            Console.WriteLine($"[SQL Server] Guardando orden {orderId} directamente.");
        }
    }

    class OrderService
    {
        private readonly SqlOrderRepository _repo;

        public OrderService()
        {
            // Acoplamiento rígido a la implementación concreta
            _repo = new SqlOrderRepository();
        }

        public void PlaceOrder(string orderId)
        {
            _repo.Save(orderId);
        }
    }
}
