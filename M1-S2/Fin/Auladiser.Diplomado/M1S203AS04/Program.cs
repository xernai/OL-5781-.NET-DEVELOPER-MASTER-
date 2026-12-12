namespace M1S203AS04
{
    class Program
    {
        static void Main(string[] args)
        {
            IPrinter basicPrinter = new SimplePrinter();
            basicPrinter.Print();

            var multiDevice = new MultiFunctionMachine();
            multiDevice.Print();
            multiDevice.Scan();
            multiDevice.Fax();
        }
    }

    interface IPrinter
    {
        void Print();
    }

    interface IScanner
    {
        void Scan();
    }

    interface IFax
    {
        void Fax();
    }

    class SimplePrinter : IPrinter
    {
        public void Print()
        {
            Console.WriteLine("SimplePrinter: imprimiendo página.");
        }
    }

    class MultiFunctionMachine : IPrinter, IScanner, IFax
    {
        public void Print() => Console.WriteLine("MultiFunction: imprimiendo página.");
        public void Scan() => Console.WriteLine("MultiFunction: escaneando documento.");
        public void Fax() => Console.WriteLine("MultiFunction: enviando fax.");
    }
}
