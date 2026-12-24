
namespace SistemaEmpleado
{
    public  class TeamLeader : Empleado
    {
        public TeamLeader(string nombre, decimal sueldo) : base(nombre, sueldo) { }

        public override decimal CalcularBono() => Sueldo * 0.1m + 500;
    }
}
