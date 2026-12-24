namespace SistemaEmpleado
{
    public  class Manager : Empleado
    {
        public Manager(string nombre, decimal sueldo) : base(nombre,sueldo){ }

        public override decimal CalcularBono() => Sueldo >7000 ? Sueldo * .20m : Sueldo * .15m;
        
    }
}
