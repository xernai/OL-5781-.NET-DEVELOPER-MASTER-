namespace M1S203WS02
{
    class Program
    {
        static void Main(string[] args)
        {
            var paymentService = new PaymentService();
            paymentService.ProcessPayment("CreditCard", 150.00m);
            paymentService.ProcessPayment("PayPal", 89.50m);
            paymentService.ProcessPayment("UPI", 45.00m);
            paymentService.ProcessPayment("Efectivo", 120.00m);
        }
    }

    class PaymentService
    {
        public void ProcessPayment(string type, decimal amount)
        {
            if (type == "CreditCard")
            {
                Console.WriteLine($"Cobro de ${amount} con tarjeta de crédito.");
            }
            else if (type == "PayPal")
            {
                Console.WriteLine($"Cobro de ${amount} mediante PayPal.");
            }
            else if (type == "UPI")
            {
                Console.WriteLine($"Cobro de ${amount} mediante UPI.");
            }
            else if (type == "Efectivo")
            {
                Console.WriteLine($"Cobro de ${amount} mediante efectivo.");
            }
            else
            {
                Console.WriteLine($"Método de pago '{type}' no soportado.");
            }
        }
    }
}
