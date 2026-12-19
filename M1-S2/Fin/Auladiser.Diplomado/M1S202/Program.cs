namespace M1S202
{
    public abstract class People
    {
        public string Name { get; set; }

        public abstract void TramitarINE();
        
        public virtual void Casarse()
        {
            Console.WriteLine("Casarse");
        }

        protected People()
        {

        }
    }

    public class Trabajador : People
    {
        public Colonia Direccion;
        public Trabajador()
        {

        }
        //public override void Casarse()
        //{
        //    Console.WriteLine("Casarse");
        //}

        public override void TramitarINE()
        {
            throw new NotImplementedException();
        }

        public void PagarISR()
        {
            throw new NotImplementedException();
        }

    }

    public class Colonia
    {
        public int CP { get; set; }
        public string Nombre { get; set; }
    }
    internal class Program
    {
        static void Main(string[] args)
        {
            // People people = new People();
            Trabajador trabajador = new Trabajador();

            //trabajador.Direccion = new Colonia { CP = 12345,
            //    Nombre = "Colonia 1"
            //};

            Colonia colonia = new Colonia();
            colonia.CP = 12345;
            colonia.Nombre = "Colonia 1";

            trabajador.Direccion = colonia;

            trabajador.PagarISR();
        }
    }
}
