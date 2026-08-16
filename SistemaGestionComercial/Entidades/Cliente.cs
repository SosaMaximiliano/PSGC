namespace SistemaGestionComercial.Entidades
{
    public class Cliente
    {
        public string Id { get; private set; }
        public string Nombre { get; private set; }
        public string Apellido { get; private set; }
        public int Dni { get; private set; }
        public string? Domicilio { get; private set; }
        public bool EstaActivo { get; private set; }

        public Cliente(string nombre, string apellido, int dni, string? domicilio)
        {
            Id = Auxiliar.GenerarId();
            Nombre = nombre;
            Apellido = apellido;
            Dni = dni;
            Domicilio = domicilio;
            EstaActivo = true;
        }

        public override bool Equals(object? obj)
        {
            if (obj is not null)
            {
                Cliente cli = (Cliente)obj;
                return Dni == cli.Dni;
            }
            return false;
        }

        public override int GetHashCode()
        {
            return (Dni,Nombre).GetHashCode();
        }

        public override string ToString()
        {
            return $"ID: {Id},Nombre: {Nombre} {Apellido}, DNI: {Dni}, Domicilio: {Domicilio}, Activo: {EstaActivo}";
        }
    }
}
