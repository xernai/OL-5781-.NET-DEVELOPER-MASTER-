namespace M1S201
{
    class Vertebrado
    {

    }

    public class Animal
    {
        public Animal() { }

        public Animal(int edad) { }

        public string Name { get; set; }

        private decimal Costo { get; set; }
        public void Comer()
        {
            Console.WriteLine("Como");
        }

        public void Correr()
        {
            Console.WriteLine("Corro");
        }

        public void Cantar()
        {
            Console.WriteLine("Trino");
        }

        public void Cantar(string nombre)
        {
            Console.WriteLine("Gruño");
        }
    }

    interface Vuelo
    {
        void Volar();
    }

    class Oso : Animal
    {

        public Oso(int edad)
        {


        }
        //public int Nombre { get; set; }
        public void Grunir()
        {
            Console.WriteLine("Gruñir");
        }
    }

    class Pajaro : Animal, Vuelo
    {
        public void Volar()
        {
            Console.WriteLine("Vuelo");
        }
    }

    class Raro : Pajaro
    {
        public Raro(int edad)
        {
        }
    }

    internal class Program
    {
        // OOP
        // Abstraction
        // Encapsulation
        // Inheritance
        // Polimorphism

        // Tipos de datos
        // 1. Tipos por valor: int
        //     1.1 Los valores se guardan en la memoria llamada stack
        // 2. Tipos por referencia: string, class, interface
        //    2.1 Se guarda la dirección de memoria de la llamada memoria heap en la memoria stack
        //    2.2 Los datos que debe almacenar la variable se guardan en la memoria heap

        static void Main(string[] args)
        {
            // Una interfaz no se puede instanciar, solo se puede implementar en una clase
            // Vuelo vuelo = new Vuelo();

            int edad = 20;
            edad = 30;

            string nombre = "Juan";

            Console.WriteLine($"Mi nombre es {nombre} y mi edad es: {edad}");

            // ------- Instancia de la clase animal
            Animal animal = new Animal();
            //animal.Costo = 1000;

            //animal.Correr();

            Oso oso = new Oso(1);
            oso.Comer();
            oso.Correr();
            oso.Grunir();
            oso.Cantar("oso");

            // -- pajaro --
            Pajaro pajaro = new Pajaro();
            pajaro.Comer();
            pajaro.Correr();
            pajaro.Volar();
            pajaro.Cantar();

            Leer();

            string rfc = "xxxx";

            // Como pueden ver las interfaces no se pueden instanciar
            // Vuelo vuelo = new Vuelo();

        }

        private static void Leer()
        {
            int edad = 20;

            Oso oso = new Oso(1);
        }
    }
}
