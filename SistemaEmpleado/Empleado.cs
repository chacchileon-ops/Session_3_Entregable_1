

namespace SistemaEmpleado
{
    public class Empleado
    {
        private string _nombre = "";
        private decimal _sueldo;

        public string Nombre
        {
            get => _nombre;
            private set
            {
                if (string.IsNullOrWhiteSpace(value))
                    throw new ArgumentException("El nombre es obligatorio.");
                _nombre = value;
            }
        }

        public decimal Sueldo
        {
            get => _sueldo;
            private set
            {
                if (value <= 0)
                    throw new ArgumentException("El sueldo debe ser mayor a cero.");
                _sueldo = value;
            }
        }

        public Empleado(string nombre, decimal sueldo)
        {
            Nombre = nombre;
            Sueldo = sueldo;
        }

        public virtual decimal CalcularBono() => Sueldo * 0.05m;
    }
}
