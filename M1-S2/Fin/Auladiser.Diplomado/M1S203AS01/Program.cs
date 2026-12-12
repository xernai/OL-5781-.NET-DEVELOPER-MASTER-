namespace M1S203AS01
{
    class Program
    {
        static void Main(string[] args)
        {
            var user = new User { Id = 1, Name = "Ana López" };

            var userService = new UserService();
            var repository = new UserRepository();
            var reportService = new UserReportService();

            userService.RegisterUser(user);
            repository.Save(user);
            reportService.GenerateReport(user);
        }
    }

    class User
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
    }

    class UserService
    {
        public void RegisterUser(User user)
        {
            Console.WriteLine($"[Registro] Usuario validado y registrado: {user.Name}");
        }
    }

    class UserRepository
    {
        public void Save(User user)
        {
            Console.WriteLine($"[BD] Persistiendo usuario #{user.Id} ({user.Name})...");
        }
    }

    class UserReportService
    {
        public void GenerateReport(User user)
        {
            Console.WriteLine($"[Reporte] Resumen de usuario: [{user.Id}] {user.Name}");
        }
    }
}
