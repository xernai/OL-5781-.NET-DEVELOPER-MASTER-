namespace M1S203WS04
{
    class Program
    {
        static void Main(string[] args)
        {
            IPrinter printer = new SimplePrinter();
            printer.Print();

            try
            {
                printer.Scan();
            }
            catch (NotImplementedException ex)
            {
                Console.WriteLine($"Error al escanear: {ex.Message}");
            }
        }
    }

    interface IPrinter
    {
        void Print();
        void Scan();
        void Fax();
    }

    class SimplePrinter : IPrinter
    {
        public void Print()
        {
            Console.WriteLine("Imprimiendo documento...");
        }

        public void Scan()
        {
            throw new NotImplementedException("Esta impresora básica no escanea.");
        }

        public void Fax()
        {
            throw new NotImplementedException("Esta impresora básica no envía fax.");
        }
    }
}
