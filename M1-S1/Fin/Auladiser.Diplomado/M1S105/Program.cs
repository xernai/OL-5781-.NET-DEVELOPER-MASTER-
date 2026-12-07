namespace M1S105
{

    public class Usuario
    {

        public int UsuarioID { get; set; }

        public string? Nombre
        {
            get => field;
            set => field = value ?? throw new ArgumentNullException(nameof(value));
        }

        public int Edad
        {
            get => field;
            set => field = value;
        }
    }

    internal class Program
    {
        static void Main(string[] args)
        {
            Usuario usuario = new Usuario();

            usuario.Nombre = "Juan";
            usuario.Edad = 30;

            Console.WriteLine($"Nombre: {usuario.Nombre}, Edad: {usuario.Edad}");

        }
    }
}
