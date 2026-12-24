
namespace SistemaEmpleado
{
    public class Developer :Empleado
    {
        public Developer(string nombre,decimal sueldo) : base (nombre,sueldo) { }

        public override decimal CalcularBono() => Sueldo * 0.1m;
    }
}
