namespace M1S207.Domain
{
    public class Cliente
    {
        public Guid Id { get; private set; }
        public string Nombre { get; private set; }
        public string Correo { get; private set; }
        public bool Activo { get; private set; }

        public Cliente(Guid id, string nombre, string correo, bool activo = true)
        {
            if (string.IsNullOrWhiteSpace(nombre))
                throw new ArgumentException("El nombre del cliente es obligatorio.", nameof(nombre));

            if (string.IsNullOrWhiteSpace(correo))
                throw new ArgumentException("El correo del cliente es obligatorio.", nameof(correo));

            Id = id;
            Nombre = nombre.Trim();
            Correo = correo.Trim();
            Activo = activo;
        }
    }
}
