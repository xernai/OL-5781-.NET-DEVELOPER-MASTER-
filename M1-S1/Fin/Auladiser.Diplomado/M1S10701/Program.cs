using System;
using System.Collections.Generic;
using System.Net.Http;
using System.Text.Json;
using System.Text.Json.Serialization;
using System.Threading.Tasks;

namespace M1S10701
{
    class Program
    {
        private static readonly HttpClient httpClient = new HttpClient();

        static async Task Main(string[] args)
        {
            Console.WriteLine("1. Agente de viajes: recibo al cliente y solicito la lista de pasajeros al sistema.");

            // Iniciamos la consulta sin usar 'await' todavía para que el agente siga libre
            Task<List<Pasajero>?> consultaPasajeros = ObtenerPasajerosAsync();

            // Mientras viaja la solicitud por red, el agente avanza con otras tareas
            Console.WriteLine("3. Agente de viajes: reviso disponibilidad de hoteles y preparo itinerarios mientras llega la respuesta...");

            // Esperamos el resultado cuando ya necesitamos los datos para continuar
            List<Pasajero>? pasajeros = await consultaPasajeros;

            if (pasajeros != null)
            {
                Console.WriteLine($"4. Agente de viajes: llegaron {pasajeros.Count} pasajeros registrados:");
                foreach (Pasajero pasajero in pasajeros)
                {
                    Console.WriteLine($"   - {pasajero.Nombre} ({pasajero.Correo})");
                }
            }

            Console.WriteLine("5. Agente de viajes: cotización lista y cliente atendido.");
        }

        static async Task<List<Pasajero>?> ObtenerPasajerosAsync()
        {
            string url = "https://jsonplaceholder.typicode.com/users";

            Console.WriteLine("2. Agente de viajes: envío la petición GET al servidor de reservas.");

            // 'await' libera al hilo (agente) mientras el servidor responde
            HttpResponseMessage respuesta = await httpClient.GetAsync(url);
            respuesta.EnsureSuccessStatusCode();

            string json = await respuesta.Content.ReadAsStringAsync();

            var opciones = new JsonSerializerOptions
            {
                PropertyNameCaseInsensitive = true
            };

            return JsonSerializer.Deserialize<List<Pasajero>>(json, opciones);
        }
    }

    class Pasajero
    {
        public int Id { get; set; }

        [JsonPropertyName("name")]
        public string Nombre { get; set; } = string.Empty;

        [JsonPropertyName("email")]
        public string Correo { get; set; } = string.Empty;
    }
}
