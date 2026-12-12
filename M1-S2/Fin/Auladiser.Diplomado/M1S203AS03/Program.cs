namespace M1S203AS03
{
    class Program
    {
        static void Main(string[] args)
        {
            List<Ave> aves = new List<Ave>
            {
                new Gorrion(),
                new Pinguino()
            };

            foreach (Ave ave in aves)
            {
                ave.Alimentarse();
            }

            List<IAveVoladora> avesVoladoras = new List<IAveVoladora>
            {
                new Gorrion()
            };

            foreach (IAveVoladora voladora in avesVoladoras)
            {
                HacerVolar(voladora);
            }
        }

        static void HacerVolar(IAveVoladora aveVoladora)
        {
            aveVoladora.Volar();
        }
    }

    abstract class Ave
    {
        public abstract void Alimentarse();
    }

    interface IAveVoladora
    {
        void Volar();
    }

    class Gorrion : Ave, IAveVoladora
    {
        public override void Alimentarse()
        {
            Console.WriteLine("El gorrión come semillas.");
        }

        public void Volar()
        {
            Console.WriteLine("El gorrión está volando.");
        }
    }

    class Pinguino : Ave
    {
        public override void Alimentarse()
        {
            Console.WriteLine("El pingüino come peces.");
        }

        public void Nadar()
        {
            Console.WriteLine("El pingüino nada rápido bajo el agua.");
        }
    }
}
