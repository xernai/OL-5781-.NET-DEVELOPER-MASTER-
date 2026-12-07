using System.Text;

namespace M1S107
{
    class Program
    {
        static async Task Main(string[] args)
        {
            // 1. Configurar la consola para soportar caracteres Unicode
            Console.OutputEncoding = Encoding.UTF8;

            Console.WriteLine("1. Mesero: recibo al cliente.");

            // Iniciamos la atención de la mesa (no usamos await todavía para que el mesero siga libre)
            Task tareaMesa1 = AtenderMesaAsync();

            // Mientras el café se prepara en cocina, el mesero sigue haciendo cosas
            Console.WriteLine("3. Mesero: limpio otra mesa y tomo otra orden mientras tanto.");

            // Esperamos a que termine la atención antes de cerrar el programa
            await tareaMesa1;
            Console.WriteLine("5. Mesero: turno terminado.");
        }

        static async Task AtenderMesaAsync()
        {
            Console.WriteLine("2. Mesero: envío la orden del café a cocina.");

            // 'await' libera al hilo (mesero) durante los 2 segundos de espera
            string resultado = await PrepararCafeEnCocinaAsync();

            Console.WriteLine($"4. Mesero: entrego el pedido -> {resultado}");
        }

        // Simula la cocina tardando 2 segundos sin bloquear el hilo
        static async Task<string> PrepararCafeEnCocinaAsync()
        {
            await Task.Delay(2000);
            return "Café listo ☕";
        }
    }
}
