namespace M1S103
{
    // Record inmutable
    public record Factura(int Id, decimal Total, string Cliente);

    internal class Program
    {
        static void Main(string[] args)
        {
            var factura = new Factura(1, 1500m, "Empresa SA");

            // Pattern matching avanzado
            string estado = factura switch
            {
                { Total: > 2000 } => "Factura de alto valor",
                { Total: <= 2000 and > 500 } => "Factura estándar",
                _ => "Factura menor"
            };
            Console.WriteLine(estado);
        }
    }
}
