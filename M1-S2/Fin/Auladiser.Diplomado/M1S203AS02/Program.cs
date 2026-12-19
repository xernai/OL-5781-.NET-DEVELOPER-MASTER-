namespace M1S203AS02
{
    class Program
    {
        static void Main(string[] args)
        {
            var metodos = new List<IPaymentMethod>
            {
                new CreditCardPayment(),
                new PayPalPayment(),
                new UpiPayment(),
                new EfectivoPayment()
            };

            var processor = new CheckoutProcessor();
            foreach (var metodo in metodos)
            {
                processor.Pay(metodo, 120.00m);
            }
        }
    }

    interface IPaymentMethod
    {
        void ProcessPayment(decimal amount);
    }

    class CreditCardPayment : IPaymentMethod
    {
        public void ProcessPayment(decimal amount)
        {
            Console.WriteLine($"Cobro de ${amount} con tarjeta de crédito.");
        }
    }

    class PayPalPayment : IPaymentMethod
    {
        public void ProcessPayment(decimal amount)
        {
            Console.WriteLine($"Cobro de ${amount} mediante PayPal.");
        }
    }

    class UpiPayment : IPaymentMethod
    {
        public void ProcessPayment(decimal amount)
        {
            Console.WriteLine($"Cobro de ${amount} mediante UPI.");
        }
    }

    class CheckoutProcessor
    {
        public void Pay(IPaymentMethod paymentMethod, decimal amount)
        {
            paymentMethod.ProcessPayment(amount);
        }
    }

    class EfectivoPayment : IPaymentMethod
    {
        public void ProcessPayment(decimal amount)
        {
            Console.WriteLine($"Cobro de ${amount} mediante efectivo.");
        }
    }
}
