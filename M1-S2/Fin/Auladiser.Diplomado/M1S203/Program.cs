namespace M1S203WS01
{
    class Program
    {
        static void Main(string[] args)
        {
            var service = new UserService();
            service.RegisterUser("Ana López");
            service.SaveToDatabase();
            service.GenerateReport();
        }
    }

    class UserService
    {
        private string _lastUser = string.Empty;

        public void RegisterUser(string name)
        {
            _lastUser = name;
            Console.WriteLine($"[Registro] Usuario registrado: {name}");
        }

        public void SaveToDatabase()
        {
            Console.WriteLine($"[BD] Guardando '{_lastUser}' en tabla Users...");
        }

        public void GenerateReport()
        {
            Console.WriteLine($"[Reporte] Reporte generado para: {_lastUser}");
        }
    }
}
