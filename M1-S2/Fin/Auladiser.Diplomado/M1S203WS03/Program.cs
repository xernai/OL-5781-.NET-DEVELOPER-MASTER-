namespace M1S203WS03
{
    class Program
    {
        static void Main(string[] args)
        {
            Gorrion gorrion = new Gorrion();
            HacerVolar(gorrion);

            // Al sustituir Ave por Pinguino, se rompe la expectativa del contrato
            Pinguino pinguino = new Pinguino();
            HacerVolar(pinguino);
        }

        static void HacerVolar(Ave ave)
        {
            ave.Volar();
        }
    }

    class Ave
    {
        public virtual void Volar()
        {
            Console.WriteLine("El ave está volando.");
        }
    }

    class Gorrion : Ave
    {
        public override void Volar()
        {
            Console.WriteLine("El gorrión aletea y vuela alto.");
        }
    }

    class Pinguino : Ave
    {
        public override void Volar()
        {
            throw new NotSupportedException("Los pingüinos no pueden volar.");
        }
    }
}
